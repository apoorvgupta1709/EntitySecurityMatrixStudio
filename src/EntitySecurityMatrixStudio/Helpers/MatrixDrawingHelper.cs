using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using EntitySecurityMatrixStudio.Models;

namespace EntitySecurityMatrixStudio.Helpers
{
    public static class MatrixDrawingHelper
    {
        private static readonly Brush NoneRingBrush = new SolidBrush(Color.FromArgb(239, 68, 68));
        private static readonly Pen NonePen = new Pen(Color.FromArgb(239, 68, 68), 1.8f);

        private static readonly Brush UserBrush = new SolidBrush(Color.FromArgb(245, 158, 11));
        private static readonly Pen UserPen = new Pen(Color.FromArgb(217, 119, 6), 1.5f);

        private static readonly Brush BuBrush = new SolidBrush(Color.FromArgb(217, 119, 6));
        private static readonly Pen BuPen = new Pen(Color.FromArgb(180, 83, 9), 1.5f);

        private static readonly Brush DeepBrush = new SolidBrush(Color.FromArgb(16, 185, 129));
        private static readonly Pen DeepPen = new Pen(Color.FromArgb(5, 150, 105), 1.5f);

        private static readonly Brush OrgBrush = new SolidBrush(Color.FromArgb(22, 163, 74));
        private static readonly Pen OrgPen = new Pen(Color.FromArgb(21, 128, 61), 1.5f);

        private static readonly Pen EmptyRingPen = new Pen(Color.FromArgb(148, 163, 184), 1.2f);
        private static readonly Pen DirtyBorderPen = new Pen(Color.FromArgb(37, 99, 235), 2.2f) { DashStyle = DashStyle.Dot };

        public static void PaintPrivilegeCell(Graphics g, Rectangle bounds, PrivilegeCell cell, bool isSelected)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Background
            Color bg = isSelected ? Color.FromArgb(239, 246, 255) : Color.White;
            if (cell.IsDirty)
            {
                bg = Color.FromArgb(254, 252, 232); // Light yellow highlight for unsaved changes
            }
            using (var bgBrush = new SolidBrush(bg))
            {
                g.FillRectangle(bgBrush, bounds);
            }

            int diameter = Math.Min(bounds.Width, bounds.Height) - 18;
            diameter = Math.Max(12, Math.Min(18, diameter));

            int cx = bounds.Left + (bounds.Width - diameter) / 2;
            int cy = bounds.Top + (bounds.Height - diameter) / 2;
            var circleRect = new Rectangle(cx, cy, diameter, diameter);

            switch (cell.Depth)
            {
                case PrivilegeDepth.None:
                    // Hollow red circle
                    g.DrawEllipse(NonePen, circleRect);
                    break;

                case PrivilegeDepth.User:
                    // Outline with 1/4 pie (bottom-right / 4th quadrant)
                    g.DrawEllipse(EmptyRingPen, circleRect);
                    g.FillPie(UserBrush, cx, cy, diameter, diameter, 270, 90);
                    g.DrawEllipse(UserPen, circleRect);
                    break;

                case PrivilegeDepth.BusinessUnit:
                    // Outline with half circle (bottom half)
                    g.DrawEllipse(EmptyRingPen, circleRect);
                    g.FillPie(BuBrush, cx, cy, diameter, diameter, 0, 180);
                    g.DrawEllipse(BuPen, circleRect);
                    break;

                case PrivilegeDepth.ParentChild:
                    // Outline with 3/4 circle
                    g.DrawEllipse(EmptyRingPen, circleRect);
                    g.FillPie(DeepBrush, cx, cy, diameter, diameter, 270, 270);
                    g.DrawEllipse(DeepPen, circleRect);
                    break;

                case PrivilegeDepth.Organization:
                    // Full solid green circle
                    g.FillEllipse(OrgBrush, circleRect);
                    g.DrawEllipse(OrgPen, circleRect);
                    break;
            }

            // Draw Dirty / Modified indicator
            if (cell.IsDirty)
            {
                var dirtyRect = new Rectangle(bounds.Left + 2, bounds.Top + 2, bounds.Width - 4, bounds.Height - 4);
                g.DrawRectangle(DirtyBorderPen, dirtyRect);
            }

            // Subtle cell grid border
            using var borderPen = new Pen(Color.FromArgb(241, 245, 249));
            g.DrawLine(borderPen, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
            g.DrawLine(borderPen, bounds.Right - 1, bounds.Top, bounds.Right - 1, bounds.Bottom);
        }
    }
}
