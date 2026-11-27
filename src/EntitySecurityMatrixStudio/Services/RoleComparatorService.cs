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

            // Query roleprivileges for both roles
            var qe = new QueryExpression("roleprivileges")
            {
                ColumnSet = new ColumnSet("roleid", "privilegeid", "privilegedepthmask"),
                Criteria = new FilterExpression(LogicalOperator.And)
            };
            qe.Criteria.AddCondition("roleid", ConditionOperator.In, roleAId, roleBId);

            var resp = _service.RetrieveMultiple(qe);
            var mapA = new Dictionary<Guid, int>();
            var mapB = new Dictionary<Guid, int>();

            foreach (var rp in resp.Entities)
            {
                var rId = rp.GetAttributeValue<Guid>("roleid");
                var pId = rp.GetAttributeValue<Guid>("privilegeid");
                int mask = rp.GetAttributeValue<int>("privilegedepthmask");

                if (rId == roleAId) mapA[pId] = mask;
                else if (rId == roleBId) mapB[pId] = mask;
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
                "account", "contact", "lead", "opportunity", "invoice", "quote", "salesorder", "systemuser"
            };

            var nonAdminRoles = roles.Where(r => 
                !r.RoleName.Equals("System Administrator", StringComparison.OrdinalIgnoreCase) &&
                !r.RoleName.Equals("System Customizer", StringComparison.OrdinalIgnoreCase)
            ).ToList();

            var risks = new List<SecurityRiskItem>();
            if (nonAdminRoles.Count == 0) return risks;

            var roleIds = nonAdminRoles.Select(r => r.RoleId).Cast<object>().ToArray();

            // Query roleprivileges for non-admin roles
            var qe = new QueryExpression("roleprivileges")
            {
                ColumnSet = new ColumnSet("roleid", "privilegeid", "privilegedepthmask"),
                Criteria = new FilterExpression(LogicalOperator.And)
            };
            qe.Criteria.AddCondition("roleid", ConditionOperator.In, roleIds);

            var resp = _service.RetrieveMultiple(qe);
            var roleDict = nonAdminRoles.ToDictionary(r => r.RoleId, r => r.RoleName);

            // Reverse map PrivilegeId -> (Verb, Entity)
            var privIdMap = new Dictionary<Guid, (string verb, string entity)>();
            foreach (var kvp in _privilegeMap)
            {
                string name = kvp.Key;
                foreach (var v in new[] { "Delete", "Share", "Assign", "Write" })
                {
                    if (name.StartsWith($"prv{v}", StringComparison.OrdinalIgnoreCase))
                    {
                        string ent = name.Substring($"prv{v}".Length);
                        privIdMap[kvp.Value.PrivilegeId] = (v, ent);
                        break;
                    }
                }
            }

            foreach (var rp in resp.Entities)
            {
                var rId = rp.GetAttributeValue<Guid>("roleid");
                var pId = rp.GetAttributeValue<Guid>("privilegeid");
                int mask = rp.GetAttributeValue<int>("privilegedepthmask");
                var depth = (PrivilegeDepth)mask;

                if (depth == PrivilegeDepth.Organization && privIdMap.TryGetValue(pId, out var tuple))
                {
                    if (sensitiveEntities.Contains(tuple.entity))
                    {
                        string rName = roleDict.TryGetValue(rId, out var rn) ? rn : "Role";
                        string sev = tuple.verb == "Delete" ? "Critical" : "High";

                        risks.Add(new SecurityRiskItem
                        {
                            Severity = sev,
                            RoleName = rName,
                            TableName = tuple.entity,
                            RiskType = $"Over-Privileged Organization {tuple.verb}",
                            Description = $"Role '{rName}' grants full Organization-level {tuple.verb} privilege on sensitive table '{tuple.entity}'.",
                            Recommendation = $"Reduce {tuple.verb} privilege depth from Organization to Business Unit (Local) or User (Basic) to prevent data loss or unauthorized access."
                        });
                    }
                }
            }

            return risks.OrderByDescending(r => r.Severity).ToList();
        }
    }
}
