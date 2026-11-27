using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using EntitySecurityMatrixStudio.Models;

namespace EntitySecurityMatrixStudio.Services
{
    public class RoleComparatorService
    {
        private readonly IOrganizationService _service;
        private readonly Dictionary<string, PrivilegeMeta> _privilegeMap;

        public RoleComparatorService(IOrganizationService service, Dictionary<string, PrivilegeMeta> privilegeMap)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _privilegeMap = privilegeMap ?? throw new ArgumentNullException(nameof(privilegeMap));
        }

        private PrivilegeMeta? FindPrivilegeMeta(string verb, string entityLogicalName)
        {
            string exactKey = $"prv{verb}{entityLogicalName}";
            if (_privilegeMap.TryGetValue(exactKey, out var meta)) return meta;

            foreach (var kvp in _privilegeMap)
            {
                if (kvp.Key.StartsWith($"prv{verb}", StringComparison.OrdinalIgnoreCase) &&
                    kvp.Key.EndsWith(entityLogicalName, StringComparison.OrdinalIgnoreCase))
                {
                    return kvp.Value;
                }
            }

            return null;
        }

        public List<ComparisonRowItem> CompareRoles(Guid roleAId, Guid roleBId, List<EntityItem> entities)
        {
            var verbs = new[] { "Create", "Read", "Write", "Delete", "Append", "AppendTo", "Assign", "Share" };

            // Query roleprivileges for both roles with paging support
            var qe = new QueryExpression("roleprivileges")
            {
                ColumnSet = new ColumnSet("roleid", "privilegeid", "privilegedepthmask"),
                Criteria = new FilterExpression(LogicalOperator.And),
                PageInfo = new PagingInfo { PageNumber = 1, Count = 5000 }
            };
            qe.Criteria.AddCondition("roleid", ConditionOperator.In, roleAId, roleBId);

            var mapA = new Dictionary<Guid, int>();
            var mapB = new Dictionary<Guid, int>();

            while (true)
            {
                var resp = _service.RetrieveMultiple(qe);
                foreach (var rp in resp.Entities)
                {
                    var rId = rp.GetAttributeValue<Guid>("roleid");
                    var pId = rp.GetAttributeValue<Guid>("privilegeid");
                    int mask = rp.GetAttributeValue<int>("privilegedepthmask");

                    if (rId == roleAId) mapA[pId] = mask;
                    else if (rId == roleBId) mapB[pId] = mask;
                }

                if (!resp.MoreRecords) break;
                qe.PageInfo.PageNumber++;
                qe.PageInfo.PagingCookie = resp.PagingCookie;
            }

            var results = new List<ComparisonRowItem>();
            foreach (var ent in entities)
            {
                foreach (var verb in verbs)
                {
                    var meta = FindPrivilegeMeta(verb, ent.LogicalName);
                    if (meta == null) continue;

                    int maskA = mapA.TryGetValue(meta.PrivilegeId, out int a) ? a : 0;
                    int maskB = mapB.TryGetValue(meta.PrivilegeId, out int b) ? b : 0;

                    var depthA = (PrivilegeDepth)maskA;
                    var depthB = (PrivilegeDepth)maskB;

                    results.Add(new ComparisonRowItem
                    {
                        EntityLogicalName = ent.LogicalName,
                        EntityDisplayName = ent.DisplayName,
                        PrivilegeType = verb,
                        DepthRoleA = depthA,
                        DepthRoleB = depthB
                    });
                }
            }

            return results;
        }

        public List<SecurityRiskItem> AuditSecurityRisks(List<RoleItem> roles)
        {
            var sensitiveEntities = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "account", "contact", "lead", "opportunity", "invoice", "quote", "salesorder", "systemuser", "businessunit", "role"
            };

            var nonAdminRoles = roles.Where(r => 
                !r.RoleName.Equals("System Administrator", StringComparison.OrdinalIgnoreCase) &&
                !r.RoleName.Equals("System Customizer", StringComparison.OrdinalIgnoreCase)
            ).ToList();

            var risks = new List<SecurityRiskItem>();
            if (nonAdminRoles.Count == 0) return risks;

            var roleIds = nonAdminRoles.Select(r => r.RoleId).Cast<object>().ToArray();

            // Reverse map PrivilegeId -> (Verb, Entity)
            var privIdMap = new Dictionary<Guid, (string verb, string entity)>();
            foreach (var kvp in _privilegeMap)
            {
                string name = kvp.Key;
                foreach (var v in new[] { "Delete", "Share", "Assign", "Write", "Create" })
                {
                    if (name.StartsWith($"prv{v}", StringComparison.OrdinalIgnoreCase))
                    {
                        string ent = name.Substring($"prv{v}".Length);
                        privIdMap[kvp.Value.PrivilegeId] = (v, ent);
                        break;
                    }
                }
            }

            // Retrieve roleprivileges in batches of 100 role IDs to prevent query overflow
            var roleDict = nonAdminRoles.ToDictionary(r => r.RoleId, r => r.RoleName);
            int batchSize = 100;
            for (int i = 0; i < roleIds.Length; i += batchSize)
            {
                var batch = roleIds.Skip(i).Take(batchSize).ToArray();
                var qe = new QueryExpression("roleprivileges")
                {
                    ColumnSet = new ColumnSet("roleid", "privilegeid", "privilegedepthmask"),
                    Criteria = new FilterExpression(LogicalOperator.And),
                    PageInfo = new PagingInfo { PageNumber = 1, Count = 5000 }
                };
                qe.Criteria.AddCondition("roleid", ConditionOperator.In, batch);

                while (true)
                {
                    var resp = _service.RetrieveMultiple(qe);
                    foreach (var rp in resp.Entities)
                    {
                        var rId = rp.GetAttributeValue<Guid>("roleid");
                        var pId = rp.GetAttributeValue<Guid>("privilegeid");
                        int mask = rp.GetAttributeValue<int>("privilegedepthmask");
                        var depth = (PrivilegeDepth)mask;

                        if (depth == PrivilegeDepth.None) continue;

                        if (privIdMap.TryGetValue(pId, out var tuple))
                        {
                            string rName = roleDict.TryGetValue(rId, out var rn) ? rn : "Role";
                            bool isSensitive = sensitiveEntities.Contains(tuple.entity);

                            // Risk 1: Organization Delete
                            if (tuple.verb == "Delete" && depth == PrivilegeDepth.Organization)
                            {
                                risks.Add(new SecurityRiskItem
                                {
                                    Severity = isSensitive ? "Critical" : "High",
                                    RoleName = rName,
                                    TableName = tuple.entity,
                                    RiskType = $"Organization-Level Delete ({tuple.entity})",
                                    Description = $"Non-admin role '{rName}' has Organization-level Delete on '{tuple.entity}'. Any user with this role can permanently delete any record across the entire organization.",
                                    Recommendation = $"Reduce Delete depth to Business Unit (Local) or User (Basic) to prevent irreversible organization-wide data deletion."
                                });
                            }
                            // Risk 2: Organization Share
                            else if (tuple.verb == "Share" && depth == PrivilegeDepth.Organization && isSensitive)
                            {
                                risks.Add(new SecurityRiskItem
                                {
                                    Severity = "High",
                                    RoleName = rName,
                                    TableName = tuple.entity,
                                    RiskType = $"Organization-Level Share ({tuple.entity})",
                                    Description = $"Non-admin role '{rName}' has Organization-level Share on sensitive table '{tuple.entity}'. Users can share records with unauthorized users or external principals.",
                                    Recommendation = $"Restrict Share privilege to Business Unit or User level, or remove Share to enforce Access Team / Security Role boundaries."
                                });
                            }
                            // Risk 3: Organization Assign on sensitive tables
                            else if (tuple.verb == "Assign" && depth == PrivilegeDepth.Organization && isSensitive)
                            {
                                risks.Add(new SecurityRiskItem
                                {
                                    Severity = "Medium",
                                    RoleName = rName,
                                    TableName = tuple.entity,
                                    RiskType = $"Organization-Level Assign ({tuple.entity})",
                                    Description = $"Role '{rName}' has Organization-level Assign on '{tuple.entity}'. Users can reassign ownership of sensitive records across arbitrary business units.",
                                    Recommendation = $"Limit Assign privilege to Business Unit or Parent-Child Business Unit to preserve record ownership governance."
                                });
                            }
                            // Risk 4: System User / Role / Business Unit modification
                            else if ((tuple.entity.Equals("systemuser", StringComparison.OrdinalIgnoreCase) ||
                                      tuple.entity.Equals("role", StringComparison.OrdinalIgnoreCase) ||
                                      tuple.entity.Equals("businessunit", StringComparison.OrdinalIgnoreCase)) &&
                                     (tuple.verb == "Write" || tuple.verb == "Delete" || tuple.verb == "Create") &&
                                     depth >= PrivilegeDepth.BusinessUnit)
                            {
                                risks.Add(new SecurityRiskItem
                                {
                                    Severity = "Critical",
                                    RoleName = rName,
                                    TableName = tuple.entity,
                                    RiskType = $"Security Administration Privilege ({tuple.verb} {tuple.entity})",
                                    Description = $"Non-admin role '{rName}' grants {depth} {tuple.verb} on security entity '{tuple.entity}'. This could permit privilege escalation.",
                                    Recommendation = $"Remove {tuple.verb} privilege on '{tuple.entity}' from this role. Security administration should be restricted to System Administrator."
                                });
                            }
                        }
                    }

                    if (!resp.MoreRecords) break;
                    qe.PageInfo.PageNumber++;
                    qe.PageInfo.PagingCookie = resp.PagingCookie;
                }
            }

            return risks.OrderBy(r => r.Severity == "Critical" ? 0 : r.Severity == "High" ? 1 : 2).ToList();
        }
    }
}
