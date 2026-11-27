using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Metadata;
using Microsoft.Xrm.Sdk.Query;
using EntitySecurityMatrixStudio.Models;

namespace EntitySecurityMatrixStudio.Services
{
    public class PrivilegeMeta
    {
        public Guid PrivilegeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<PrivilegeDepth> AllowedDepths { get; set; } = new List<PrivilegeDepth>();
    }

    public class SecurityMetadataService
    {
        private readonly IOrganizationService _service;

        public SecurityMetadataService(IOrganizationService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        public List<EntityItem> RetrieveEntities(Action<int, string>? progress = null)
        {
            progress?.Invoke(20, "Loading Dataverse tables...");

            var req = new RetrieveAllEntitiesRequest
            {
                EntityFilters = EntityFilters.Entity,
                RetrieveAsIfPublished = true
            };

            var resp = (RetrieveAllEntitiesResponse)_service.Execute(req);
            var results = new List<EntityItem>();

            if (resp.EntityMetadata != null)
            {
                foreach (var em in resp.EntityMetadata)
                {
                    if (em.IsPrivate == true) continue;
                    if (em.IsIntersect == true) continue;

                    string dispName = em.DisplayName?.UserLocalizedLabel?.Label 
                                      ?? em.SchemaName 
                                      ?? em.LogicalName;

                    bool isUserOwned = em.OwnershipType.HasValue && em.OwnershipType.Value == OwnershipTypes.UserOwned;

                    results.Add(new EntityItem
                    {
                        LogicalName = em.LogicalName,
                        DisplayName = dispName,
                        IsCustom = em.IsCustomEntity ?? false,
                        IsUserOwned = isUserOwned
                    });
                }
            }

            return results.OrderBy(e => e.DisplayName).ToList();
        }

        public List<RoleItem> RetrieveRoles(Action<int, string>? progress = null)
        {
            progress?.Invoke(40, "Loading security roles...");

            var qe = new QueryExpression("role")
            {
                ColumnSet = new ColumnSet("roleid", "name", "businessunitid", "ismanaged", "parentrootroleid"),
                Criteria = new FilterExpression(LogicalOperator.And)
            };
            qe.Orders.Add(new OrderExpression("name", OrderType.Ascending));

            var resp = _service.RetrieveMultiple(qe);
            var results = new List<RoleItem>();

            foreach (var r in resp.Entities)
            {
                var buRef = r.GetAttributeValue<EntityReference>("businessunitid");
                results.Add(new RoleItem
                {
                    RoleId = r.Id,
                    RoleName = r.GetAttributeValue<string>("name") ?? "Untitled Role",
                    BusinessUnitId = buRef?.Id ?? Guid.Empty,
                    BusinessUnitName = buRef?.Name ?? "Root BU",
                    IsManaged = r.GetAttributeValue<bool>("ismanaged"),
                    ParentRootRoleId = r.GetAttributeValue<EntityReference>("parentrootroleid")?.Id
                });
            }

            return results;
        }

        public List<UserOrTeamItem> RetrieveUsersAndTeams(Action<int, string>? progress = null)
        {
            progress?.Invoke(60, "Loading users and teams...");

            var results = new List<UserOrTeamItem>();

            // 1. Users
            var qeUsers = new QueryExpression("systemuser")
            {
                ColumnSet = new ColumnSet("systemuserid", "fullname", "domainname", "businessunitid", "isdisabled"),
                Criteria = new FilterExpression(LogicalOperator.And)
            };
            qeUsers.Criteria.AddCondition("isdisabled", ConditionOperator.Equal, false);
            qeUsers.Orders.Add(new OrderExpression("fullname", OrderType.Ascending));

            var respUsers = _service.RetrieveMultiple(qeUsers);
            foreach (var u in respUsers.Entities)
            {
                results.Add(new UserOrTeamItem
                {
                    Id = u.Id,
                    Name = u.GetAttributeValue<string>("fullname") ?? "Unknown User",
                    DomainName = u.GetAttributeValue<string>("domainname") ?? string.Empty,
                    IsTeam = false,
                    BusinessUnitName = u.GetAttributeValue<EntityReference>("businessunitid")?.Name ?? "BU"
                });
            }

            // 2. Teams
            var qeTeams = new QueryExpression("team")
            {
                ColumnSet = new ColumnSet("teamid", "name", "businessunitid"),
                Criteria = new FilterExpression(LogicalOperator.And)
            };
            qeTeams.Orders.Add(new OrderExpression("name", OrderType.Ascending));

            var respTeams = _service.RetrieveMultiple(qeTeams);
            foreach (var t in respTeams.Entities)
            {
                results.Add(new UserOrTeamItem
                {
                    Id = t.Id,
                    Name = t.GetAttributeValue<string>("name") ?? "Untitled Team",
                    IsTeam = true,
                    BusinessUnitName = t.GetAttributeValue<EntityReference>("businessunitid")?.Name ?? "BU"
                });
            }

            return results.OrderBy(x => x.Name).ToList();
        }

        public Dictionary<string, PrivilegeMeta> RetrievePrivilegeDefinitions(Action<int, string>? progress = null)
        {
            progress?.Invoke(80, "Mapping Dataverse privilege definitions...");

            var qe = new QueryExpression("privilege")
            {
                ColumnSet = new ColumnSet("privilegeid", "name", "canbebasic", "canbelocal", "canbedeep", "canbeglobal"),
                Criteria = new FilterExpression(LogicalOperator.And)
            };

            var resp = _service.RetrieveMultiple(qe);
            var map = new Dictionary<string, PrivilegeMeta>(StringComparer.OrdinalIgnoreCase);

            foreach (var p in resp.Entities)
            {
                string name = p.GetAttributeValue<string>("name") ?? string.Empty;
                if (string.IsNullOrEmpty(name)) continue;

                var depths = new List<PrivilegeDepth> { PrivilegeDepth.None };

                if (p.GetAttributeValue<bool>("canbebasic")) depths.Add(PrivilegeDepth.User);
                if (p.GetAttributeValue<bool>("canbelocal")) depths.Add(PrivilegeDepth.BusinessUnit);
                if (p.GetAttributeValue<bool>("canbedeep")) depths.Add(PrivilegeDepth.ParentChild);
                if (p.GetAttributeValue<bool>("canbeglobal")) depths.Add(PrivilegeDepth.Organization);

                map[name] = new PrivilegeMeta
                {
                    PrivilegeId = p.Id,
                    Name = name,
                    AllowedDepths = depths
                };
            }

            return map;
        }
    }
}
