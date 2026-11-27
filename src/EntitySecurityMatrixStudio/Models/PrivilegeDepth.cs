using System;

namespace EntitySecurityMatrixStudio.Models
{
    [Flags]
    public enum PrivilegeDepth
    {
        None = 0,
        User = 1,
        BusinessUnit = 2,
        ParentChild = 4,
        Organization = 8
    }

    public static class PrivilegeDepthExtensions
    {
        public static string GetDisplayName(this PrivilegeDepth depth) => depth switch
        {
            PrivilegeDepth.None => "No Access",
            PrivilegeDepth.User => "User Level (Basic)",
            PrivilegeDepth.BusinessUnit => "Business Unit Level (Local)",
            PrivilegeDepth.ParentChild => "Parent: Child BU Level (Deep)",
            PrivilegeDepth.Organization => "Organization Level (Global)",
            _ => depth.ToString()
        };

        public static string GetShortSymbol(this PrivilegeDepth depth) => depth switch
        {
            PrivilegeDepth.None => "○ None",
            PrivilegeDepth.User => "¼ User",
            PrivilegeDepth.BusinessUnit => "½ BU",
            PrivilegeDepth.ParentChild => "¾ Child",
            PrivilegeDepth.Organization => "● Org",
            _ => "○"
        };
    }
}
