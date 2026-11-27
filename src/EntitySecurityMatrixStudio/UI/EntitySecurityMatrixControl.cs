using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Xrm.Sdk;
using McTools.Xrm.Connection;
using XrmToolBox.Extensibility;
using XrmToolBox.Extensibility.Interfaces;
using EntitySecurityMatrixStudio.Helpers;
using EntitySecurityMatrixStudio.Models;
using EntitySecurityMatrixStudio.Services;

namespace EntitySecurityMatrixStudio.UI
{
    public partial class EntitySecurityMatrixControl : PluginControlBase, IXrmToolBoxPluginControl
    {
        private SecurityMetadataService? _metaService;
        private RolePrivilegeManagerService? _roleManager;
        private RoleComparatorService? _comparator;

        private List<EntityItem> _entities = new List<EntityItem>();
        private List<RoleItem> _roles = new List<RoleItem>();
        private List<UserOrTeamItem> _usersAndTeams = new List<UserOrTeamItem>();
        private Dictionary<string, PrivilegeMeta> _privilegeMap = new Dictionary<string, PrivilegeMeta>(StringComparer.OrdinalIgnoreCase);

        private List<MatrixRowItem> _currentMatrixRows = new List<MatrixRowItem>();
        private List<ComparisonRowItem> _currentComparisonRows = new List<ComparisonRowItem>();
        private List<SecurityRiskItem> _currentRisks = new List<SecurityRiskItem>();

        public EntitySecurityMatrixControl()
        {
            InitializeComponent();
            EnableDoubleBuffering(dgvMatrix);
            EnableDoubleBuffering(dgvCompare);
            EnableDoubleBuffering(dgvRisks);
        }

        private static void EnableDoubleBuffering(Control control)
        {
            try
            {
                typeof(Control).InvokeMember(
                    "DoubleBuffered",
                    BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                    null,
                    control,
                    new object[] { true });
            }
            catch
            {
                // Ignore
            }
        }

        public override void UpdateConnection(IOrganizationService newService, ConnectionDetail detail, string actionName = "", object? parameter = null)
        {
            base.UpdateConnection(newService, detail, actionName, parameter);
            if (newService != null)
            {
                _metaService = new SecurityMetadataService(newService);
                lblStatus.Text = $"Connected to {detail?.ConnectionName ?? "Dataverse"}. Loading metadata...";
                LoadInitialMetadata();
            }
        }

        private void EntitySecurityMatrixControl_Load(object sender, EventArgs e)
        {
            SetupGridColumns();

            if (Service != null)
            {
                _metaService = new SecurityMetadataService(Service);
                LoadInitialMetadata();
            }
            else
            {
                lblStatus.Text = "Please connect to Dataverse to inspect security roles and privileges.";
            }
        }

        private void SetupGridColumns()
        {
            // 1. dgvMatrix Columns
            dgvMatrix.AutoGenerateColumns = false;
            dgvMatrix.Columns.Clear();

            dgvMatrix.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDisplayName", DataPropertyName = "DisplayName", HeaderText = "Security Role / Table", Width = 230 });
            dgvMatrix.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSecondaryName", DataPropertyName = "SecondaryName", HeaderText = "Context / BU", Width = 160 });

            string[] verbs = { "Create", "Read", "Write", "Delete", "Append", "AppendTo", "Assign", "Share" };
            foreach (var v in verbs)
            {
                var col = new DataGridViewTextBoxColumn
                {
                    Name = $"col{v}",
                    HeaderText = v,
                    Width = 85,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                };
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvMatrix.Columns.Add(col);
            }

            // 2. dgvCompare Columns
            dgvCompare.AutoGenerateColumns = false;
            dgvCompare.Columns.Clear();
            dgvCompare.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EntityDisplayName", HeaderText = "Table Display Name", Width = 200 });
            dgvCompare.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EntityLogicalName", HeaderText = "Table Schema Name", Width = 180 });
            dgvCompare.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PrivilegeType", HeaderText = "Privilege", Width = 110 });
            dgvCompare.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RoleADepthDisplay", HeaderText = "Role A Privilege", Width = 160 });
            dgvCompare.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RoleBDepthDisplay", HeaderText = "Role B Privilege", Width = 160 });
            dgvCompare.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DifferenceSummary", HeaderText = "Privilege Delta", Width = 160 });

            // 3. dgvRisks Columns
            dgvRisks.AutoGenerateColumns = false;
            dgvRisks.Columns.Clear();
            dgvRisks.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Severity", HeaderText = "Severity", Width = 100 });
            dgvRisks.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RoleName", HeaderText = "Security Role", Width = 200 });
            dgvRisks.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TableName", HeaderText = "Target Table", Width = 150 });
            dgvRisks.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RiskType", HeaderText = "Risk Category", Width = 220 });
            dgvRisks.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Description", HeaderText = "Detected Exposure", Width = 320 });
            dgvRisks.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Recommendation", HeaderText = "Prescribed Remediation", Width = 340 });
        }

        private void LoadInitialMetadata()
        {
            if (Service == null || _metaService == null) return;

            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;
            lblStatus.Text = "Loading Dataverse tables, security roles, and privilege schemas...";

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Retrieving security metadata...",
                Work = (worker, args) =>
                {
                    worker.ReportProgress(15, "Loading entities...");
                    var entities = _metaService.RetrieveEntities();

                    worker.ReportProgress(40, "Loading security roles...");
                    var roles = _metaService.RetrieveRoles();

                    worker.ReportProgress(65, "Loading users and teams...");
                    var usersAndTeams = _metaService.RetrieveUsersAndTeams();

                    worker.ReportProgress(85, "Mapping privilege metadata...");
                    var privMap = _metaService.RetrievePrivilegeDefinitions();

                    args.Result = Tuple.Create(entities, roles, usersAndTeams, privMap);
                },
                ProgressChanged = (args) =>
                {
                    lblStatus.Text = args.UserState?.ToString() ?? "Loading...";
                },
                PostWorkCallBack = (args) =>
                {
                    progressBar.Visible = false;
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Failed to load security metadata: {args.Error.Message}", "Metadata Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        lblStatus.Text = "Metadata load failed.";
                        return;
                    }

                    var tuple = (Tuple<List<EntityItem>, List<RoleItem>, List<UserOrTeamItem>, Dictionary<string, PrivilegeMeta>>)args.Result;
                    _entities = tuple.Item1;
                    _roles = tuple.Item2;
                    _usersAndTeams = tuple.Item3;
                    _privilegeMap = tuple.Item4;

                    _roleManager = new RolePrivilegeManagerService(Service, _privilegeMap);
                    _comparator = new RoleComparatorService(Service, _privilegeMap);

                    lblCardTotalVal.Text = $"{_entities.Count:N0} Tables | {_roles.Count:N0} Roles";
                    lblStatus.Text = $"Loaded {_entities.Count} tables, {_roles.Count} security roles, and {_usersAndTeams.Count} principals.";

                    // Pre-populate comparison selectors and risk severity
                    cbCompareRoleA.Items.Clear();
                    cbCompareRoleB.Items.Clear();
                    cbCompareRoleA.Items.AddRange(_roles.ToArray());
                    cbCompareRoleB.Items.AddRange(_roles.ToArray());
                    if (_roles.Count > 0) cbCompareRoleA.SelectedIndex = 0;
                    if (_roles.Count > 1) cbCompareRoleB.SelectedIndex = 1;
                    if (cbRiskSeverity.SelectedIndex < 0) cbRiskSeverity.SelectedIndex = 0;

                    UpdateViewModeControls();
                    LoadMatrixData();
                }
            });
        }

        private void ViewMode_CheckedChanged(object sender, EventArgs e)
        {
            if (!((RadioButton)sender).Checked) return;
            UpdateViewModeControls();
            LoadMatrixData();
        }

        private void UpdateViewModeControls()
        {
            cbPrimarySelect.Items.Clear();
            cbSecondarySelect.Items.Clear();

            if (rbEntityView.Checked)
            {
                lblPrimary.Text = "Target Table:";
                chkAssignedOnly.Text = "Show Only Assigned Roles (Hide No Access)";
                chkCustomOnly.Text = "Custom Roles Only";
                cbPrimarySelect.Items.AddRange(_entities.ToArray());
                lblSecondary.Visible = false;
                cbSecondarySelect.Visible = false;
                tabControlMain.SelectedTab = tabMatrix;

                int accountIdx = _entities.FindIndex(e => e.LogicalName.Equals("account", StringComparison.OrdinalIgnoreCase));
                cbPrimarySelect.SelectedIndex = accountIdx >= 0 ? accountIdx : 0;
            }
            else if (rbRoleView.Checked)
            {
                lblPrimary.Text = "Security Role:";
                chkAssignedOnly.Text = "Show Only Assigned Tables (Hide No Access)";
                chkCustomOnly.Text = "Custom Tables Only";
                cbPrimarySelect.Items.AddRange(_roles.ToArray());
                lblSecondary.Visible = false;
                cbSecondarySelect.Visible = false;
                tabControlMain.SelectedTab = tabMatrix;

                if (_roles.Count > 0) cbPrimarySelect.SelectedIndex = 0;
            }
            else if (rbUserView.Checked)
            {
                lblPrimary.Text = "User / Team:";
                chkAssignedOnly.Text = "Show Only Assigned Tables (Hide No Access)";
                chkCustomOnly.Text = "Custom Tables Only";
                cbPrimarySelect.Items.AddRange(_usersAndTeams.ToArray());
                lblSecondary.Visible = false;
                cbSecondarySelect.Visible = false;
                tabControlMain.SelectedTab = tabMatrix;

                if (_usersAndTeams.Count > 0) cbPrimarySelect.SelectedIndex = 0;
            }
            else if (rbCompareView.Checked)
            {
                lblPrimary.Text = "Role A:";
                lblSecondary.Text = "Compare To (Role B):";
                cbPrimarySelect.Items.AddRange(_roles.ToArray());
                cbSecondarySelect.Items.AddRange(_roles.ToArray());

                lblSecondary.Visible = true;
                cbSecondarySelect.Visible = true;
                tabControlMain.SelectedTab = tabCompare;

                if (_roles.Count > 0) cbPrimarySelect.SelectedIndex = 0;
                if (_roles.Count > 1) cbSecondarySelect.SelectedIndex = 1;

                EnsureComparisonLoadedAndRun();
            }
        }

        private void tabControlMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControlMain.SelectedTab == tabMatrix)
            {
                if (rbCompareView.Checked)
                {
                    rbEntityView.Checked = true;
                }
            }
            else if (tabControlMain.SelectedTab == tabCompare)
            {
                if (!rbCompareView.Checked)
                {
                    rbCompareView.Checked = true;
                }
                EnsureComparisonLoadedAndRun();
            }
            else if (tabControlMain.SelectedTab == tabRisks)
            {
                if (_currentRisks == null || _currentRisks.Count == 0)
                {
                    RunSecurityAudit();
                }
            }
        }

        private void EnsureComparisonLoadedAndRun()
        {
            if (_roles == null || _roles.Count < 2) return;

            if (cbCompareRoleA.Items.Count == 0)
            {
                cbCompareRoleA.Items.AddRange(_roles.ToArray());
                cbCompareRoleB.Items.AddRange(_roles.ToArray());
                cbCompareRoleA.SelectedIndex = 0;
                cbCompareRoleB.SelectedIndex = Math.Min(1, _roles.Count - 1);
            }

            if (_currentComparisonRows == null || _currentComparisonRows.Count == 0)
            {
                RunRoleComparison();
            }
        }

        private void cbPrimarySelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMatrixData();
        }

        private void tsbLoad_Click(object sender, EventArgs e)
        {
            LoadMatrixData();
        }

        private void LoadMatrixData()
        {
            if (_roleManager == null || _comparator == null || cbPrimarySelect.SelectedItem == null) return;

            if (rbCompareView.Checked)
            {
                RunRoleComparison();
                return;
            }

            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;
            lblStatus.Text = "Querying security matrix privileges...";

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Building security matrix...",
                Work = (worker, args) =>
                {
                    if (rbEntityView.Checked && cbPrimarySelect.SelectedItem is EntityItem selectedEntity)
                    {
                        args.Result = _roleManager.BuildEntityRoleMatrix(selectedEntity.LogicalName, _roles);
                    }
                    else if (rbRoleView.Checked && cbPrimarySelect.SelectedItem is RoleItem selectedRole)
                    {
                        args.Result = _roleManager.BuildRoleEntityMatrix(selectedRole.RoleId, _entities);
                    }
                    else if (rbUserView.Checked && cbPrimarySelect.SelectedItem is UserOrTeamItem selectedPrincipal)
                    {
                        args.Result = _roleManager.BuildUserEffectiveMatrix(selectedPrincipal.Id, selectedPrincipal.IsTeam, _entities, _roles);
                    }
                },
                PostWorkCallBack = (args) =>
                {
                    progressBar.Visible = false;
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Matrix query failed: {args.Error.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _currentMatrixRows = (List<MatrixRowItem>)args.Result ?? new List<MatrixRowItem>();
                    FilterMatrixGrid();
                    UpdatePendingBadge();
                    lblStatus.Text = $"Security matrix loaded: {_currentMatrixRows.Count} rows. Click any cell to cycle privilege depth.";
                }
            });
        }

        public void RunRoleComparison()
        {
            if (_comparator == null || _entities == null || _entities.Count == 0) return;

            var roleA = cbCompareRoleA.SelectedItem as RoleItem;
            var roleB = cbCompareRoleB.SelectedItem as RoleItem;

            if (roleA == null || roleB == null)
            {
                roleA = cbPrimarySelect.SelectedItem as RoleItem;
                roleB = cbSecondarySelect.SelectedItem as RoleItem;
            }

            if (roleA == null || roleB == null)
            {
                MessageBox.Show("Please select Role A and Role B to compare.", "Select Roles", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;
            lblStatus.Text = $"Comparing privileges between '{roleA.RoleName}' and '{roleB.RoleName}'...";

            WorkAsync(new WorkAsyncInfo
            {
                Message = $"Comparing '{roleA.RoleName}' vs '{roleB.RoleName}'...",
                Work = (worker, args) =>
                {
                    args.Result = _comparator.CompareRoles(roleA.RoleId, roleB.RoleId, _entities);
                },
                PostWorkCallBack = (args) =>
                {
                    progressBar.Visible = false;
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Comparison failed: {args.Error.Message}", "Comparison Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _currentComparisonRows = (List<ComparisonRowItem>)args.Result ?? new List<ComparisonRowItem>();
                    FilterCompareGrid();
                    int diffCount = _currentComparisonRows.Count(r => r.IsDifferent);
                    lblStatus.Text = $"Comparison complete: found {diffCount} privilege differences across {_entities.Count} tables.";
                }
            });
        }

        private void btnRunCompare_Click(object sender, EventArgs e)
        {
            RunRoleComparison();
        }

        private void FilterMatrixGrid()
        {
            if (_currentMatrixRows == null) return;

            string query = txtSearchMatrix.Text.Trim();
            bool customOnly = chkCustomOnly.Checked;
            bool assignedOnly = chkAssignedOnly.Checked;

            var filtered = _currentMatrixRows.Where(r =>
            {
                if (assignedOnly && !r.HasAnyAssignedPrivilege) return false;
                if (customOnly && !r.IsCustomOrManaged) return false;
                if (string.IsNullOrEmpty(query)) return true;

                return r.DisplayName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                       r.SecondaryName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
            }).ToList();

            dgvMatrix.DataSource = filtered;
            lblStatus.Text = $"Showing {filtered.Count} of {_currentMatrixRows.Count} rows. Click any cell to cycle privilege depth.";
        }

        private void FilterCompareGrid()
        {
            if (_currentComparisonRows == null) return;

            string query = txtSearchCompare.Text.Trim();
            bool diffOnly = chkShowDiffOnly.Checked;

            var filtered = _currentComparisonRows.Where(r =>
            {
                if (diffOnly && !r.IsDifferent) return false;
                if (string.IsNullOrEmpty(query)) return true;

                return r.EntityDisplayName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                       r.EntityLogicalName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                       r.PrivilegeType.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
            }).ToList();

            dgvCompare.DataSource = filtered;
            int totalDiff = _currentComparisonRows.Count(r => r.IsDifferent);
            lblStatus.Text = $"Showing {filtered.Count} comparison rows ({totalDiff} total differences across {_entities.Count} tables).";
        }

        private void dgvMatrix_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 2) return;

            if (rbUserView.Checked)
            {
                // In User Effective view, display who granted this privilege
                if (dgvMatrix.Rows[e.RowIndex].DataBoundItem is MatrixRowItem userRow)
                {
                    var cell = GetCellByIndex(userRow, e.ColumnIndex);
                    string verb = dgvMatrix.Columns[e.ColumnIndex].HeaderText;
                    string granter = string.IsNullOrWhiteSpace(cell.GrantedByRole) ? "None (No role grants this privilege)" : cell.GrantedByRole;
                    MessageBox.Show(
                        $"Entity: {userRow.DisplayName}\nPrivilege: {verb}\nEffective Depth: {cell.Depth.GetDisplayName()}\n\nGranted By Role:\n👉 {granter}\n\nNote: To modify this privilege, switch to Role view and edit the granting role.",
                        "Effective Permission Provenance",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                return;
            }

            if (dgvMatrix.Rows[e.RowIndex].DataBoundItem is MatrixRowItem row)
            {
                var cell = GetCellByIndex(row, e.ColumnIndex);
                cell.CycleNextDepth();

                // Re-paint just this cell
                dgvMatrix.InvalidateCell(e.ColumnIndex, e.RowIndex);
                UpdatePendingBadge();
            }
        }

        private static PrivilegeCell GetCellByIndex(MatrixRowItem row, int colIndex) => colIndex switch
        {
            2 => row.Create,
            3 => row.Read,
            4 => row.Write,
            5 => row.Delete,
            6 => row.Append,
            7 => row.AppendTo,
            8 => row.Assign,
            9 => row.Share,
            _ => row.Read
        };

        private void UpdatePendingBadge()
        {
            int dirtyCount = 0;
            foreach (var r in _currentMatrixRows)
            {
                if (r.Create.IsDirty) dirtyCount++;
                if (r.Read.IsDirty) dirtyCount++;
                if (r.Write.IsDirty) dirtyCount++;
                if (r.Delete.IsDirty) dirtyCount++;
                if (r.Append.IsDirty) dirtyCount++;
                if (r.AppendTo.IsDirty) dirtyCount++;
                if (r.Assign.IsDirty) dirtyCount++;
                if (r.Share.IsDirty) dirtyCount++;
            }

            lblCardPendingVal.Text = dirtyCount.ToString("N0");
            tsbSaveChanges.Enabled = dirtyCount > 0;
        }

        private void dgvMatrix_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 2) return;

            e.Handled = true;
            if (dgvMatrix.Rows[e.RowIndex].DataBoundItem is MatrixRowItem row)
            {
                var cell = GetCellByIndex(row, e.ColumnIndex);
                bool isSelected = (e.State & DataGridViewElementStates.Selected) != 0;
                MatrixDrawingHelper.PaintPrivilegeCell(e.Graphics, e.CellBounds, cell, isSelected);
            }
        }

        private void tsbSaveChanges_Click(object sender, EventArgs e)
        {
            if (_roleManager == null) return;

            var dirtyCellsByRole = new Dictionary<Guid, List<PrivilegeCell>>();

            if (rbRoleView.Checked && cbPrimarySelect.SelectedItem is RoleItem activeRole)
            {
                var changed = new List<PrivilegeCell>();
                foreach (var r in _currentMatrixRows)
                {
                    if (r.Create.IsDirty) changed.Add(r.Create);
                    if (r.Read.IsDirty) changed.Add(r.Read);
                    if (r.Write.IsDirty) changed.Add(r.Write);
                    if (r.Delete.IsDirty) changed.Add(r.Delete);
                    if (r.Append.IsDirty) changed.Add(r.Append);
                    if (r.AppendTo.IsDirty) changed.Add(r.AppendTo);
                    if (r.Assign.IsDirty) changed.Add(r.Assign);
                    if (r.Share.IsDirty) changed.Add(r.Share);
                }
                if (changed.Count > 0) dirtyCellsByRole[activeRole.RoleId] = changed;
            }
            else if (rbEntityView.Checked)
            {
                foreach (var r in _currentMatrixRows)
                {
                    if (Guid.TryParse(r.RowKey, out Guid rId) && r.HasDirtyPrivileges)
                    {
                        var list = new List<PrivilegeCell>();
                        if (r.Create.IsDirty) list.Add(r.Create);
                        if (r.Read.IsDirty) list.Add(r.Read);
                        if (r.Write.IsDirty) list.Add(r.Write);
                        if (r.Delete.IsDirty) list.Add(r.Delete);
                        if (r.Append.IsDirty) list.Add(r.Append);
                        if (r.AppendTo.IsDirty) list.Add(r.AppendTo);
                        if (r.Assign.IsDirty) list.Add(r.Assign);
                        if (r.Share.IsDirty) list.Add(r.Share);
                        dirtyCellsByRole[rId] = list;
                    }
                }
            }

            int totalChanges = dirtyCellsByRole.Values.Sum(v => v.Count);
            if (totalChanges == 0)
            {
                MessageBox.Show("No pending privilege edits to save.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to write {totalChanges} privilege change(s) directly to Dataverse across {dirtyCellsByRole.Count} security role(s)?",
                "Confirm Save Privileges",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Blocks;
            progressBar.Value = 10;
            lblStatus.Text = $"Writing {totalChanges} privilege modifications to Dataverse...";

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Saving privileges...",
                Work = (worker, args) =>
                {
                    int savedCount = 0;
                    foreach (var kvp in dirtyCellsByRole)
                    {
                        savedCount += _roleManager.SavePrivilegeChanges(kvp.Key, kvp.Value, (pct, msg) => worker.ReportProgress(pct, msg));
                    }
                    args.Result = savedCount;
                },
                ProgressChanged = (args) =>
                {
                    progressBar.Value = Math.Min(100, Math.Max(0, args.ProgressPercentage));
                    lblStatus.Text = args.UserState?.ToString() ?? "Saving...";
                },
                PostWorkCallBack = (args) =>
                {
                    progressBar.Visible = false;
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Failed to save privileges: {args.Error.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        lblStatus.Text = "Save error.";
                        return;
                    }

                    int saved = (int)args.Result;
                    UpdatePendingBadge();
                    dgvMatrix.Invalidate();

                    MessageBox.Show($"Successfully applied and committed {saved} privilege changes to Dataverse!", "Save Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblStatus.Text = $"Committed {saved} privilege updates to Dataverse.";
                }
            });
        }

        private void tsbAuditRisks_Click(object sender, EventArgs e)
        {
            RunSecurityAudit();
        }

        private void btnRunAudit_Click(object sender, EventArgs e)
        {
            RunSecurityAudit();
        }

        public void RunSecurityAudit()
        {
            if (_comparator == null || _roles == null || _roles.Count == 0) return;

            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;
            lblStatus.Text = "Scanning security roles for over-privileged access risks...";

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Auditing over-privileged security roles...",
                Work = (worker, args) =>
                {
                    args.Result = _comparator.AuditSecurityRisks(_roles);
                },
                PostWorkCallBack = (args) =>
                {
                    progressBar.Visible = false;
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Audit failed: {args.Error.Message}", "Audit Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        lblStatus.Text = "Security audit failed.";
                        return;
                    }

                    _currentRisks = (List<SecurityRiskItem>)args.Result ?? new List<SecurityRiskItem>();
                    FilterRisksGrid();
                    lblCardRisksVal.Text = _currentRisks.Count.ToString("N0");

                    tabControlMain.SelectedTab = tabRisks;
                    lblStatus.Text = $"Security audit complete: flagged {_currentRisks.Count} over-privileged risk assignments.";
                }
            });
        }

        private void FilterRisksGrid()
        {
            if (_currentRisks == null) return;

            string query = txtSearchRisks.Text.Trim();
            string sevFilter = cbRiskSeverity.SelectedItem?.ToString() ?? "All Severities";

            var filtered = _currentRisks.Where(r =>
            {
                if (sevFilter == "Critical Only" && r.Severity != "Critical") return false;
                if (sevFilter == "High Only" && r.Severity != "High") return false;
                if (sevFilter == "Medium Only" && r.Severity != "Medium") return false;

                if (string.IsNullOrEmpty(query)) return true;

                return r.RoleName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                       r.TableName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                       r.RiskType.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                       r.Description.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
            }).ToList();

            dgvRisks.DataSource = filtered;
            lblRiskCount.Text = $"Flagged Risks: {filtered.Count} (Total {_currentRisks.Count})";
        }

        private void txtSearchRisks_TextChanged(object sender, EventArgs e)
        {
            FilterRisksGrid();
        }

        private void cbRiskSeverity_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterRisksGrid();
        }

        private void chkAssignedOnly_CheckedChanged(object sender, EventArgs e)
        {
            FilterMatrixGrid();
        }

        private void tsbRevertChanges_Click(object sender, EventArgs e)
        {
            foreach (var r in _currentMatrixRows)
            {
                r.Create.Depth = r.Create.InitialDepth;
                r.Read.Depth = r.Read.InitialDepth;
                r.Write.Depth = r.Write.InitialDepth;
                r.Delete.Depth = r.Delete.InitialDepth;
                r.Append.Depth = r.Append.InitialDepth;
                r.AppendTo.Depth = r.AppendTo.InitialDepth;
                r.Assign.Depth = r.Assign.InitialDepth;
                r.Share.Depth = r.Share.InitialDepth;
            }

            UpdatePendingBadge();
            dgvMatrix.Invalidate();
            lblStatus.Text = "All pending edits discarded.";
        }

        private void tsmiExportCsv_Click(object sender, EventArgs e)
        {
            if (_currentMatrixRows.Count == 0) return;

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV File (*.csv)|*.csv",
                FileName = $"SecurityMatrix_{cbPrimarySelect.Text.Split(' ')[0]}_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                CsvExporter.ExportMatrixCsv(_currentMatrixRows, cbPrimarySelect.Text, sfd.FileName);
                MessageBox.Show($"Security matrix exported successfully to:\n{sfd.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void tsmiExportHtml_Click(object sender, EventArgs e)
        {
            if (_currentMatrixRows.Count == 0) return;

            using var sfd = new SaveFileDialog
            {
                Filter = "HTML Report (*.html)|*.html",
                FileName = $"SecurityMatrixReport_{cbPrimarySelect.Text.Split(' ')[0]}_{DateTime.Now:yyyyMMdd_HHmmss}.html"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                CsvExporter.ExportExecutiveHtmlReport(_currentMatrixRows, cbPrimarySelect.Text, _currentRisks, sfd.FileName);
                MessageBox.Show($"Executive HTML report generated successfully:\n{sfd.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRefreshMetadata_Click(object sender, EventArgs e)
        {
            LoadInitialMetadata();
        }

        private void txtSearchMatrix_TextChanged(object sender, EventArgs e)
        {
            FilterMatrixGrid();
        }

        private void chkCustomOnly_CheckedChanged(object sender, EventArgs e)
        {
            FilterMatrixGrid();
        }

        private void txtSearchCompare_TextChanged(object sender, EventArgs e)
        {
            FilterCompareGrid();
        }

        private void chkShowDiffOnly_CheckedChanged(object sender, EventArgs e)
        {
            FilterCompareGrid();
        }

        private void dgvCompare_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _currentComparisonRows.Count) return;

            var row = _currentComparisonRows[e.RowIndex];
            if (row.IsDifferent)
            {
                e.CellStyle.BackColor = Color.FromArgb(254, 252, 232);
                if (dgvCompare.Columns[e.ColumnIndex].DataPropertyName == "DifferenceSummary")
                {
                    e.CellStyle.Font = new Font(dgvCompare.Font, FontStyle.Bold);
                    e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                }
            }
        }

        private void dgvRisks_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _currentRisks.Count) return;

            var risk = _currentRisks[e.RowIndex];
            if (dgvRisks.Columns[e.ColumnIndex].DataPropertyName == "Severity")
            {
                if (risk.Severity == "Critical")
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 242, 242);
                    e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                    e.CellStyle.Font = new Font(dgvRisks.Font, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 252, 232);
                    e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);
                    e.CellStyle.Font = new Font(dgvRisks.Font, FontStyle.Bold);
                }
            }
        }

        private void tsbClose_Click(object sender, EventArgs e)
        {
            CloseTool();
        }

        private void tsbLinkedIn_Click(object sender, EventArgs e)
        {
            SponsorHelper.OpenLinkedInPage();
        }

        private void tsbSponsor_Click(object sender, EventArgs e)
        {
            SponsorHelper.OpenSponsorPage();
        }
    }
}
