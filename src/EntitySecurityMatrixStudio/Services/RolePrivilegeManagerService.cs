using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Crm.Sdk.Messages;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using EntitySecurityMatrixStudio.Models;
using AppPrivilegeDepth = EntitySecurityMatrixStudio.Models.PrivilegeDepth;
using SdkPrivilegeDepth = Microsoft.Crm.Sdk.Messages.PrivilegeDepth;

namespace EntitySecurityMatrixStudio.Services
{
    public class RolePrivilegeManagerService
    {
        private readonly IOrganizationService _service;
        private readonly Dictionary<string, PrivilegeMeta> _privilegeMap;

        public RolePrivilegeManagerService(IOrganizationService service, Dictionary<string, PrivilegeMeta> privilegeMap)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _privilegeMap = privilegeMap ?? throw new ArgumentNullException(nameof(privilegeMap));
        }

        private PrivilegeMeta? FindPrivilegeMeta(string verb, string entityLogicalName)
        {
            string exactKey = $"prv{verb}{entityLogicalName}";
            if (_privilegeMap.TryGetValue(exactKey, out var meta)) return meta;

            // Some standard entities have casing or prefix variations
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

        private static PrivilegeMeta? SafeGetMeta(Dictionary<string, PrivilegeMeta> dict, string key)
        {
            return dict.TryGetValue(key, out var val) ? val : null;
        }

        public List<MatrixRowItem> BuildEntityRoleMatrix(string entityLogicalName, List<RoleItem> roles)
        {
            var verbs = new[] { "Create", "Read", "Write", "Delete", "Append", "AppendTo", "Assign", "Share" };
            var metas = new Dictionary<string, PrivilegeMeta>(StringComparer.OrdinalIgnoreCase);

            foreach (var v in verbs)
            {
                var m = FindPrivilegeMeta(v, entityLogicalName);
                if (m != null) metas[v] = m;
            }

            var privIds = metas.Values.Select(m => m.PrivilegeId).Distinct().ToArray();
            var rolePrivDict = new Dictionary<string, int>(); // Key: "RoleId:PrivilegeId" -> depthMask

            if (privIds.Length > 0)
            {
                var qe = new QueryExpression("roleprivileges")
                {
                    ColumnSet = new ColumnSet("roleid", "privilegeid", "privilegedepthmask"),
                    Criteria = new FilterExpression(LogicalOperator.And)
                };
                qe.Criteria.AddCondition("privilegeid", ConditionOperator.In, privIds.Cast<object>().ToArray());

                var resp = _service.RetrieveMultiple(qe);
                foreach (var rp in resp.Entities)
                {
                    var rId = rp.GetAttributeValue<Guid>("roleid");
                    var pId = rp.GetAttributeValue<Guid>("privilegeid");
                    int depth = rp.GetAttributeValue<int>("privilegedepthmask");
                    rolePrivDict[$"{rId}:{pId}"] = depth;
                }
            }

            var rows = new List<MatrixRowItem>();
            foreach (var role in roles)
            {
                var row = new MatrixRowItem
                {
                    RowKey = role.RoleId.ToString(),
                    DisplayName = role.RoleName,
                    SecondaryName = role.BusinessUnitName,
                    IsCustomOrManaged = role.IsManaged
                };

                row.Create = CreateCell("Create", role.RoleId, SafeGetMeta(metas, "Create"), rolePrivDict);
                row.Read = CreateCell("Read", role.RoleId, SafeGetMeta(metas, "Read"), rolePrivDict);
                row.Write = CreateCell("Write", role.RoleId, SafeGetMeta(metas, "Write"), rolePrivDict);
                row.Delete = CreateCell("Delete", role.RoleId, SafeGetMeta(metas, "Delete"), rolePrivDict);
                row.Append = CreateCell("Append", role.RoleId, SafeGetMeta(metas, "Append"), rolePrivDict);
                row.AppendTo = CreateCell("AppendTo", role.RoleId, SafeGetMeta(metas, "AppendTo"), rolePrivDict);
                row.Assign = CreateCell("Assign", role.RoleId, SafeGetMeta(metas, "Assign"), rolePrivDict);
                row.Share = CreateCell("Share", role.RoleId, SafeGetMeta(metas, "Share"), rolePrivDict);

                rows.Add(row);
            }

            return rows;
        }

        public List<MatrixRowItem> BuildRoleEntityMatrix(Guid roleId, List<EntityItem> entities)
        {
            var qe = new QueryExpression("roleprivileges")
            {
                ColumnSet = new ColumnSet("roleid", "privilegeid", "privilegedepthmask"),
                Criteria = new FilterExpression(LogicalOperator.And)
            };
            qe.Criteria.AddCondition("roleid", ConditionOperator.Equal, roleId);

            var resp = _service.RetrieveMultiple(qe);
            var privMaskMap = new Dictionary<Guid, int>();
            foreach (var rp in resp.Entities)
            {
                var pId = rp.GetAttributeValue<Guid>("privilegeid");
                int mask = rp.GetAttributeValue<int>("privilegedepthmask");
                privMaskMap[pId] = mask;
            }

            var rows = new List<MatrixRowItem>();
            foreach (var ent in entities)
            {
                var row = new MatrixRowItem
                {
                    RowKey = ent.LogicalName,
                    DisplayName = ent.DisplayName,
                    SecondaryName = ent.LogicalName,
                    IsCustomOrManaged = ent.IsCustom
                };

                row.Create = CreateEntityCell("Create", ent.LogicalName, privMaskMap);
                row.Read = CreateEntityCell("Read", ent.LogicalName, privMaskMap);
                row.Write = CreateEntityCell("Write", ent.LogicalName, privMaskMap);
                row.Delete = CreateEntityCell("Delete", ent.LogicalName, privMaskMap);
                row.Append = CreateEntityCell("Append", ent.LogicalName, privMaskMap);
                row.AppendTo = CreateEntityCell("AppendTo", ent.LogicalName, privMaskMap);
                row.Assign = CreateEntityCell("Assign", ent.LogicalName, privMaskMap);
                row.Share = CreateEntityCell("Share", ent.LogicalName, privMaskMap);

                rows.Add(row);
            }

            return rows;
        }

        public List<MatrixRowItem> BuildUserEffectiveMatrix(Guid principalId, bool isTeam, List<EntityItem> entities, List<RoleItem> allRoles)
        {
            var roleNames = allRoles.ToDictionary(r => r.RoleId, r => r.RoleName);
            var applicableRoleIds = new List<Guid>();

            if (isTeam)
            {
                var qeTeamRoles = new QueryExpression("teamroles")
                {
                    ColumnSet = new ColumnSet("roleid"),
                    Criteria = new FilterExpression(LogicalOperator.And)
                };
                qeTeamRoles.Criteria.AddCondition("teamid", ConditionOperator.Equal, principalId);
                var resp = _service.RetrieveMultiple(qeTeamRoles);
                applicableRoleIds.AddRange(resp.Entities.Select(e => e.GetAttributeValue<Guid>("roleid")));
            }
            else
            {
                var qeUserRoles = new QueryExpression("systemuserroles")
                {
                    ColumnSet = new ColumnSet("roleid"),
                    Criteria = new FilterExpression(LogicalOperator.And)
                };
                qeUserRoles.Criteria.AddCondition("systemuserid", ConditionOperator.Equal, principalId);
                var respUserRoles = _service.RetrieveMultiple(qeUserRoles);
                applicableRoleIds.AddRange(respUserRoles.Entities.Select(e => e.GetAttributeValue<Guid>("roleid")));

                var qeTeams = new QueryExpression("teammembership")
                {
                    ColumnSet = new ColumnSet("teamid"),
                    Criteria = new FilterExpression(LogicalOperator.And)
                };
                qeTeams.Criteria.AddCondition("systemuserid", ConditionOperator.Equal, principalId);
                var respTeams = _service.RetrieveMultiple(qeTeams);
                var teamIds = respTeams.Entities.Select(e => e.GetAttributeValue<Guid>("teamid")).ToArray();

                if (teamIds.Length > 0)
                {
                    var qeTeamRoles = new QueryExpression("teamroles")
                    {
                        ColumnSet = new ColumnSet("roleid"),
                        Criteria = new FilterExpression(LogicalOperator.And)
                    };
                    qeTeamRoles.Criteria.AddCondition("teamid", ConditionOperator.In, teamIds.Cast<object>().ToArray());
                    var respTeamRoles = _service.RetrieveMultiple(qeTeamRoles);
                    applicableRoleIds.AddRange(respTeamRoles.Entities.Select(e => e.GetAttributeValue<Guid>("roleid")));
                }
            }

            applicableRoleIds = applicableRoleIds.Distinct().ToList();

            var effectivePrivileges = new Dictionary<Guid, (int depth, string roleName)>();

            if (applicableRoleIds.Count > 0)
            {
                var qePrivs = new QueryExpression("roleprivileges")
                {
                    ColumnSet = new ColumnSet("roleid", "privilegeid", "privilegedepthmask"),
                    Criteria = new FilterExpression(LogicalOperator.And)
                };
                qePrivs.Criteria.AddCondition("roleid", ConditionOperator.In, applicableRoleIds.Cast<object>().ToArray());
                var respPrivs = _service.RetrieveMultiple(qePrivs);

                foreach (var rp in respPrivs.Entities)
                {
                    var pId = rp.GetAttributeValue<Guid>("privilegeid");
                    var rId = rp.GetAttributeValue<Guid>("roleid");
                    int depth = rp.GetAttributeValue<int>("privilegedepthmask");
                    string rName = roleNames.TryGetValue(rId, out var rn) ? rn : "Unknown Role";

                    if (!effectivePrivileges.TryGetValue(pId, out var current) || depth > current.depth)
                    {
                        effectivePrivileges[pId] = (depth, rName);
                    }
                }
            }

            var rows = new List<MatrixRowItem>();
            foreach (var ent in entities)
            {
                var row = new MatrixRowItem
                {
                    RowKey = ent.LogicalName,
                    DisplayName = ent.DisplayName,
                    SecondaryName = ent.LogicalName,
                    IsCustomOrManaged = ent.IsCustom
                };

                row.Create = CreateEffectiveCell("Create", ent.LogicalName, effectivePrivileges);
                row.Read = CreateEffectiveCell("Read", ent.LogicalName, effectivePrivileges);
                row.Write = CreateEffectiveCell("Write", ent.LogicalName, effectivePrivileges);
                row.Delete = CreateEffectiveCell("Delete", ent.LogicalName, effectivePrivileges);
                row.Append = CreateEffectiveCell("Append", ent.LogicalName, effectivePrivileges);
                row.AppendTo = CreateEffectiveCell("AppendTo", ent.LogicalName, effectivePrivileges);
                row.Assign = CreateEffectiveCell("Assign", ent.LogicalName, effectivePrivileges);
                row.Share = CreateEffectiveCell("Share", ent.LogicalName, effectivePrivileges);

                rows.Add(row);
            }

            return rows;
        }

        private PrivilegeCell CreateCell(string verb, Guid roleId, PrivilegeMeta? meta, Dictionary<string, int> rolePrivDict)
        {
            if (meta == null)
            {
                return new PrivilegeCell { AllowedDepths = new List<AppPrivilegeDepth> { AppPrivilegeDepth.None } };
            }

            int depthMask = 0;
            string key = $"{roleId}:{meta.PrivilegeId}";
            if (rolePrivDict.TryGetValue(key, out int mask))
            {
                depthMask = mask;
            }

            var cellDepth = (AppPrivilegeDepth)depthMask;
            return new PrivilegeCell
            {
                PrivilegeName = meta.Name,
                PrivilegeId = meta.PrivilegeId,
                Depth = cellDepth,
                InitialDepth = cellDepth,
                AllowedDepths = meta.AllowedDepths
            };
        }

        private PrivilegeCell CreateEntityCell(string verb, string entityLogicalName, Dictionary<Guid, int> privMaskMap)
        {
            var meta = FindPrivilegeMeta(verb, entityLogicalName);
            if (meta == null)
            {
                return new PrivilegeCell { AllowedDepths = new List<AppPrivilegeDepth> { AppPrivilegeDepth.None } };
            }

            int depthMask = 0;
            if (privMaskMap.TryGetValue(meta.PrivilegeId, out int mask))
            {
                depthMask = mask;
            }

            var cellDepth = (AppPrivilegeDepth)depthMask;
            return new PrivilegeCell
            {
                PrivilegeName = meta.Name,
                PrivilegeId = meta.PrivilegeId,
                Depth = cellDepth,
                InitialDepth = cellDepth,
                AllowedDepths = meta.AllowedDepths
            };
        }

        private PrivilegeCell CreateEffectiveCell(string verb, string entityLogicalName, Dictionary<Guid, (int depth, string roleName)> effectiveMap)
        {
            var meta = FindPrivilegeMeta(verb, entityLogicalName);
            if (meta == null)
            {
                return new PrivilegeCell { AllowedDepths = new List<AppPrivilegeDepth> { AppPrivilegeDepth.None } };
            }

            int depthMask = 0;
            string grantedBy = "None";
            if (effectiveMap.TryGetValue(meta.PrivilegeId, out var item))
            {
                depthMask = item.depth;
                grantedBy = item.roleName;
            }

            var cellDepth = (AppPrivilegeDepth)depthMask;
            return new PrivilegeCell
            {
                PrivilegeName = meta.Name,
                PrivilegeId = meta.PrivilegeId,
                Depth = cellDepth,
                InitialDepth = cellDepth,
                AllowedDepths = meta.AllowedDepths,
                GrantedByRole = grantedBy
            };
        }

        public int SavePrivilegeChanges(Guid roleId, List<PrivilegeCell> changedCells, Action<int, string>? progress = null)
        {
            if (changedCells == null || changedCells.Count == 0) return 0;

            int count = 0;
            for (int i = 0; i < changedCells.Count; i++)
            {
                var cell = changedCells[i];
                int pct = (int)((i + 1.0) / changedCells.Count * 100);
                progress?.Invoke(pct, $"Updating privilege '{cell.PrivilegeName}' to {cell.Depth.GetShortSymbol()}...");

                if (cell.Depth == AppPrivilegeDepth.None)
                {
                    var req = new RemovePrivilegeRoleRequest
                    {
                        RoleId = roleId,
                        PrivilegeId = cell.PrivilegeId
                    };
                    _service.Execute(req);
                }
                else
                {
                    var rolePriv = new RolePrivilege
                    {
                        PrivilegeId = cell.PrivilegeId,
                        Depth = (SdkPrivilegeDepth)(int)cell.Depth
                    };

                    var req = new AddPrivilegesRoleRequest
                    {
                        RoleId = roleId,
                        Privileges = new[] { rolePriv }
                    };
                    _service.Execute(req);
                }

                cell.InitialDepth = cell.Depth; // Reset dirty state
                count++;
            }

            return count;
        }
    }
}
