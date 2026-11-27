using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using EntitySecurityMatrixStudio.Models;

namespace EntitySecurityMatrixStudio.Helpers
{
    public static class CsvExporter
    {
        public static void ExportMatrixCsv(List<MatrixRowItem> rows, string title, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Name,Secondary Name,Create,Read,Write,Delete,Append,Append To,Assign,Share");

            foreach (var r in rows)
            {
                sb.AppendLine(string.Format("\"{0}\",\"{1}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\",\"{6}\",\"{7}\",\"{8}\",\"{9}\"",
                    Escape(r.DisplayName),
                    Escape(r.SecondaryName),
                    r.Create.Depth.GetShortSymbol(),
                    r.Read.Depth.GetShortSymbol(),
                    r.Write.Depth.GetShortSymbol(),
                    r.Delete.Depth.GetShortSymbol(),
                    r.Append.Depth.GetShortSymbol(),
                    r.AppendTo.Depth.GetShortSymbol(),
                    r.Assign.Depth.GetShortSymbol(),
                    r.Share.Depth.GetShortSymbol()));
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public static void ExportExecutiveHtmlReport(List<MatrixRowItem> rows, string contextTitle, List<SecurityRiskItem> risks, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang='en'>");
            sb.AppendLine("<head>");
            sb.AppendLine("<meta charset='utf-8'/>");
            sb.AppendLine($"<title>Security Privilege Matrix Report - {contextTitle}</title>");
            sb.AppendLine("<style>");
            sb.AppendLine("body { font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; background-color: #f8fafc; color: #0f172a; margin: 0; padding: 24px; }");
            sb.AppendLine(".container { max-width: 1400px; margin: 0 auto; background: #fff; padding: 32px; border-radius: 12px; box-shadow: 0 4px 6px -1px rgb(0 0 0 / 0.1); }");
            sb.AppendLine("h1 { color: #1e3a8a; margin-top: 0; font-size: 24px; }");
            sb.AppendLine(".legend { display: flex; gap: 16px; margin-bottom: 24px; padding: 12px 16px; background: #f1f5f9; border-radius: 8px; font-size: 13px; font-weight: 600; }");
            sb.AppendLine("table { width: 100%; border-collapse: collapse; margin-top: 16px; font-size: 13px; }");
            sb.AppendLine("th, td { padding: 10px 12px; border-bottom: 1px solid #e2e8f0; text-align: center; }");
            sb.AppendLine("th { background-color: #f8fafc; color: #475569; font-weight: 700; }");
            sb.AppendLine("th:first-child, td:first-child { text-align: left; }");
            sb.AppendLine("th:nth-child(2), td:nth-child(2) { text-align: left; }");
            sb.AppendLine(".badge { padding: 4px 8px; border-radius: 6px; font-weight: 600; font-size: 11px; }");
            sb.AppendLine(".badge-org { background: #dcfce7; color: #166534; }");
            sb.AppendLine(".badge-bu { background: #fef3c7; color: #92400e; }");
            sb.AppendLine(".badge-user { background: #fef9c3; color: #854d0e; }");
            sb.AppendLine(".badge-none { background: #fee2e2; color: #991b1b; }");
            sb.AppendLine(".risk-card { padding: 12px 16px; margin-bottom: 10px; border-radius: 8px; border-left: 4px solid #ef4444; background: #fef2f2; }");
            sb.AppendLine("</style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine("<div class='container'>");
            sb.AppendLine($"<h1>🛡 Security Privilege Matrix Audit: {contextTitle}</h1>");
            sb.AppendLine($"<p style='color:#64748b;'>Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss} | Total Matrix Rows: {rows.Count}</p>");

            // Legend
            sb.AppendLine("<div class='legend'>");
            sb.AppendLine("<span>Depth Legend:</span>");
            sb.AppendLine("<span class='badge badge-org'>● Organization</span>");
            sb.AppendLine("<span class='badge badge-bu'>½ Business Unit</span>");
            sb.AppendLine("<span class='badge badge-user'>¼ User</span>");
            sb.AppendLine("<span class='badge badge-none'>○ None</span>");
            sb.AppendLine("</div>");

            // Risks
            if (risks != null && risks.Count > 0)
            {
                sb.AppendLine("<h2>⚠️ Security & Over-Privilege Alerts</h2>");
                foreach (var r in risks)
                {
                    sb.AppendLine($"<div class='risk-card'><strong>[{r.Severity}] {r.RoleName} ➔ {r.TableName}:</strong> {r.Description}<br/><small style='color:#7f1d1d;'>Recommendation: {r.Recommendation}</small></div>");
                }
            }

            // Table
            sb.AppendLine("<table>");
            sb.AppendLine("<thead><tr><th>Name</th><th>Context / BU</th><th>Create</th><th>Read</th><th>Write</th><th>Delete</th><th>Append</th><th>Append To</th><th>Assign</th><th>Share</th></tr></thead>");
            sb.AppendLine("<tbody>");

            foreach (var r in rows)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td><strong>{r.DisplayName}</strong></td>");
                sb.AppendLine($"<td style='color:#64748b;'>{r.SecondaryName}</td>");
                sb.AppendLine($"<td>{FormatBadge(r.Create.Depth)}</td>");
                sb.AppendLine($"<td>{FormatBadge(r.Read.Depth)}</td>");
                sb.AppendLine($"<td>{FormatBadge(r.Write.Depth)}</td>");
                sb.AppendLine($"<td>{FormatBadge(r.Delete.Depth)}</td>");
                sb.AppendLine($"<td>{FormatBadge(r.Append.Depth)}</td>");
                sb.AppendLine($"<td>{FormatBadge(r.AppendTo.Depth)}</td>");
                sb.AppendLine($"<td>{FormatBadge(r.Assign.Depth)}</td>");
                sb.AppendLine($"<td>{FormatBadge(r.Share.Depth)}</td>");
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</tbody></table>");
            sb.AppendLine("</div></body></html>");

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        private static string FormatBadge(PrivilegeDepth depth) => depth switch
        {
            PrivilegeDepth.Organization => "<span class='badge badge-org'>● Org</span>",
            PrivilegeDepth.ParentChild => "<span class='badge badge-bu'>¾ Child</span>",
            PrivilegeDepth.BusinessUnit => "<span class='badge badge-bu'>½ BU</span>",
            PrivilegeDepth.User => "<span class='badge badge-user'>¼ User</span>",
            _ => "<span class='badge badge-none'>○ None</span>"
        };

        private static string Escape(string text) => (text ?? "").Replace("\"", "\"\"");
    }
}
