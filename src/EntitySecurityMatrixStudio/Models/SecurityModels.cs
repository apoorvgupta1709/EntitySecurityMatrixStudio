using System;
using System.Collections.Generic;

namespace EntitySecurityMatrixStudio.Models
{
    public class EntityItem
    {
        public string LogicalName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public bool IsCustom { get; set; }
        public bool IsUserOwned { get; set; } = true;

        public override string ToString() => $"{DisplayName} ({LogicalName})";
    }

    public class RoleItem
    {
        public Guid RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public Guid BusinessUnitId { get; set; }
        public string BusinessUnitName { get; set; } = string.Empty;
        public bool IsManaged { get; set; }
        public Guid? ParentRootRoleId { get; set; }

        public override string ToString() => $"{RoleName} ({BusinessUnitName})";
    }

    public class UserOrTeamItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DomainName { get; set; } = string.Empty;
        public bool IsTeam { get; set; }
        public string BusinessUnitName { get; set; } = string.Empty;

        public override string ToString() => $"{(IsTeam ? "👥 [Team]" : "👤 [User]")} {Name} ({BusinessUnitName})";
    }

    public class PrivilegeCell
    {
        public string PrivilegeName { get; set; } = string.Empty;
        public Guid PrivilegeId { get; set; }
        public PrivilegeDepth Depth { get; set; } = PrivilegeDepth.None;
        public PrivilegeDepth InitialDepth { get; set; } = PrivilegeDepth.None;
        public List<PrivilegeDepth> AllowedDepths { get; set; } = new List<PrivilegeDepth> { PrivilegeDepth.None, PrivilegeDepth.User, PrivilegeDepth.BusinessUnit, PrivilegeDepth.ParentChild, PrivilegeDepth.Organization };
        public bool IsDirty => Depth != InitialDepth;
        public string GrantedByRole { get; set; } = string.Empty;

        public void CycleNextDepth()
        {
            if (AllowedDepths.Count == 0) return;
            int currentIndex = AllowedDepths.IndexOf(Depth);
            if (currentIndex < 0)
            {
                Depth = AllowedDepths[0];
            }
            else
            {
                int nextIndex = (currentIndex + 1) % AllowedDepths.Count;
                Depth = AllowedDepths[nextIndex];
            }
        }
    }

    public class MatrixRowItem
    {
        public string RowKey { get; set; } = string.Empty; // RoleId or EntityLogicalName
        public string DisplayName { get; set; } = string.Empty;
        public string SecondaryName { get; set; } = string.Empty; // Schema or BU Name
        public bool IsCustomOrManaged { get; set; }

        public PrivilegeCell Create { get; set; } = new PrivilegeCell();
        public PrivilegeCell Read { get; set; } = new PrivilegeCell();
        public PrivilegeCell Write { get; set; } = new PrivilegeCell();
        public PrivilegeCell Delete { get; set; } = new PrivilegeCell();
        public PrivilegeCell Append { get; set; } = new PrivilegeCell();
        public PrivilegeCell AppendTo { get; set; } = new PrivilegeCell();
        public PrivilegeCell Assign { get; set; } = new PrivilegeCell();
        public PrivilegeCell Share { get; set; } = new PrivilegeCell();

        public bool HasDirtyPrivileges => Create.IsDirty || Read.IsDirty || Write.IsDirty || Delete.IsDirty ||
                                          Append.IsDirty || AppendTo.IsDirty || Assign.IsDirty || Share.IsDirty;

        public bool HasAnyAssignedPrivilege =>
            Create.Depth != PrivilegeDepth.None ||
            Read.Depth != PrivilegeDepth.None ||
            Write.Depth != PrivilegeDepth.None ||
            Delete.Depth != PrivilegeDepth.None ||
            Append.Depth != PrivilegeDepth.None ||
            AppendTo.Depth != PrivilegeDepth.None ||
            Assign.Depth != PrivilegeDepth.None ||
            Share.Depth != PrivilegeDepth.None;
    }

    public class ComparisonRowItem
    {
        public string EntityLogicalName { get; set; } = string.Empty;
        public string EntityDisplayName { get; set; } = string.Empty;
        public string PrivilegeType { get; set; } = string.Empty; // Create, Read, Write, Delete...
        public PrivilegeDepth DepthRoleA { get; set; } = PrivilegeDepth.None;
        public PrivilegeDepth DepthRoleB { get; set; } = PrivilegeDepth.None;
        public string RoleADepthDisplay => DepthRoleA.GetDisplayName();
        public string RoleBDepthDisplay => DepthRoleB.GetDisplayName();
        public bool IsDifferent => DepthRoleA != DepthRoleB;
        public string DifferenceSummary => IsDifferent ? $"{DepthRoleA.GetDisplayName()} ➔ {DepthRoleB.GetDisplayName()}" : "Identical (Match)";
    }

    public class SecurityRiskItem
    {
        public string Severity { get; set; } = "High"; // Critical, High, Medium, Info
        public string RoleName { get; set; } = string.Empty;
        public string TableName { get; set; } = string.Empty;
        public string RiskType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Recommendation { get; set; } = string.Empty;
    }
}
