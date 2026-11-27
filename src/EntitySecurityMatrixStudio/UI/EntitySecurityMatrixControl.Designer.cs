namespace EntitySecurityMatrixStudio.UI
{
    partial class EntitySecurityMatrixControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.toolStripMain = new System.Windows.Forms.ToolStrip();
            this.tsbLoad = new System.Windows.Forms.ToolStripButton();
            this.tsbSaveChanges = new System.Windows.Forms.ToolStripButton();
            this.tsbAuditRisks = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsddbExport = new System.Windows.Forms.ToolStripDropDownButton();
            this.tsmiExportCsv = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiExportHtml = new System.Windows.Forms.ToolStripMenuItem();
            this.tsbRevertChanges = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbClose = new System.Windows.Forms.ToolStripButton();
            this.tsbLinkedIn = new System.Windows.Forms.ToolStripButton();
            this.tsbSponsor = new System.Windows.Forms.ToolStripButton();
            this.pnlSelection = new System.Windows.Forms.Panel();
            this.btnRefreshMetadata = new System.Windows.Forms.Button();
            this.cbSecondarySelect = new System.Windows.Forms.ComboBox();
            this.lblSecondary = new System.Windows.Forms.Label();
            this.cbPrimarySelect = new System.Windows.Forms.ComboBox();
            this.lblPrimary = new System.Windows.Forms.Label();
            this.pnlViewModes = new System.Windows.Forms.Panel();
            this.rbCompareView = new System.Windows.Forms.RadioButton();
            this.rbUserView = new System.Windows.Forms.RadioButton();
            this.rbRoleView = new System.Windows.Forms.RadioButton();
            this.rbEntityView = new System.Windows.Forms.RadioButton();
            this.pnlCards = new System.Windows.Forms.Panel();
            this.pnlCardTotal = new System.Windows.Forms.Panel();
            this.lblCardTotalVal = new System.Windows.Forms.Label();
            this.lblCardTotalTitle = new System.Windows.Forms.Label();
            this.pnlCardPending = new System.Windows.Forms.Panel();
            this.lblCardPendingVal = new System.Windows.Forms.Label();
            this.lblCardPendingTitle = new System.Windows.Forms.Label();
            this.pnlCardRisks = new System.Windows.Forms.Panel();
            this.lblCardRisksVal = new System.Windows.Forms.Label();
            this.lblCardRisksTitle = new System.Windows.Forms.Label();
            this.pnlCardEditing = new System.Windows.Forms.Panel();
            this.lblCardEditingVal = new System.Windows.Forms.Label();
            this.lblCardEditingTitle = new System.Windows.Forms.Label();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabMatrix = new System.Windows.Forms.TabPage();
            this.dgvMatrix = new System.Windows.Forms.DataGridView();
            this.pnlMatrixFilter = new System.Windows.Forms.Panel();
            this.lblHintClickToEdit = new System.Windows.Forms.Label();
            this.chkAssignedOnly = new System.Windows.Forms.CheckBox();
            this.chkCustomOnly = new System.Windows.Forms.CheckBox();
            this.txtSearchMatrix = new System.Windows.Forms.TextBox();
            this.lblSearchMatrix = new System.Windows.Forms.Label();
            this.tabCompare = new System.Windows.Forms.TabPage();
            this.dgvCompare = new System.Windows.Forms.DataGridView();
            this.pnlCompareFilter = new System.Windows.Forms.Panel();
            this.lblCompareRoleA = new System.Windows.Forms.Label();
            this.cbCompareRoleA = new System.Windows.Forms.ComboBox();
            this.lblCompareVs = new System.Windows.Forms.Label();
            this.lblCompareRoleB = new System.Windows.Forms.Label();
            this.cbCompareRoleB = new System.Windows.Forms.ComboBox();
            this.btnRunCompare = new System.Windows.Forms.Button();
            this.chkShowDiffOnly = new System.Windows.Forms.CheckBox();
            this.txtSearchCompare = new System.Windows.Forms.TextBox();
            this.lblSearchCompare = new System.Windows.Forms.Label();
            this.tabRisks = new System.Windows.Forms.TabPage();
            this.pnlRisksFilter = new System.Windows.Forms.Panel();
            this.btnRunAudit = new System.Windows.Forms.Button();
            this.lblRiskSeverity = new System.Windows.Forms.Label();
            this.cbRiskSeverity = new System.Windows.Forms.ComboBox();
            this.lblSearchRisks = new System.Windows.Forms.Label();
            this.txtSearchRisks = new System.Windows.Forms.TextBox();
            this.lblRiskCount = new System.Windows.Forms.Label();
            this.dgvRisks = new System.Windows.Forms.DataGridView();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.progressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.toolStripMain.SuspendLayout();
            this.pnlSelection.SuspendLayout();
            this.pnlViewModes.SuspendLayout();
            this.pnlCards.SuspendLayout();
            this.pnlCardTotal.SuspendLayout();
            this.pnlCardPending.SuspendLayout();
            this.pnlCardRisks.SuspendLayout();
            this.pnlCardEditing.SuspendLayout();
            this.tabControlMain.SuspendLayout();
            this.tabMatrix.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatrix)).BeginInit();
            this.pnlMatrixFilter.SuspendLayout();
            this.tabCompare.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompare)).BeginInit();
            this.pnlCompareFilter.SuspendLayout();
            this.tabRisks.SuspendLayout();
            this.pnlRisksFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRisks)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStripMain
            // 
            this.toolStripMain.BackColor = System.Drawing.Color.White;
            this.toolStripMain.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStripMain.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbLoad,
            this.tsbSaveChanges,
            this.tsbAuditRisks,
            this.toolStripSeparator1,
            this.tsddbExport,
            this.tsbRevertChanges,
            this.toolStripSeparator2,
            this.tsbClose,
            this.tsbLinkedIn,
            this.tsbSponsor});
            this.toolStripMain.Location = new System.Drawing.Point(0, 0);
            this.toolStripMain.Name = "toolStripMain";
            this.toolStripMain.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.toolStripMain.Size = new System.Drawing.Size(1250, 41);
            this.toolStripMain.TabIndex = 0;
            // 
            // tsbLoad
            // 
            this.tsbLoad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tsbLoad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.tsbLoad.Name = "tsbLoad";
            this.tsbLoad.Size = new System.Drawing.Size(130, 28);
            this.tsbLoad.Text = "⚡ Load Matrix";
            this.tsbLoad.Click += new System.EventHandler(this.tsbLoad_Click);
            // 
            // tsbSaveChanges
            // 
            this.tsbSaveChanges.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tsbSaveChanges.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.tsbSaveChanges.Name = "tsbSaveChanges";
            this.tsbSaveChanges.Size = new System.Drawing.Size(205, 28);
            this.tsbSaveChanges.Text = "💾 Save Privilege Changes";
            this.tsbSaveChanges.Click += new System.EventHandler(this.tsbSaveChanges_Click);
            // 
            // tsbAuditRisks
            // 
            this.tsbAuditRisks.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tsbAuditRisks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.tsbAuditRisks.Name = "tsbAuditRisks";
            this.tsbAuditRisks.Size = new System.Drawing.Size(175, 28);
            this.tsbAuditRisks.Text = "🛡 Security Risk Audit";
            this.tsbAuditRisks.Click += new System.EventHandler(this.tsbAuditRisks_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 31);
            // 
            // tsddbExport
            // 
            this.tsddbExport.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiExportCsv,
            this.tsmiExportHtml});
            this.tsddbExport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tsddbExport.Name = "tsddbExport";
            this.tsddbExport.Size = new System.Drawing.Size(135, 28);
            this.tsddbExport.Text = "📥 Export Matrix";
            // 
            // tsmiExportCsv
            // 
            this.tsmiExportCsv.Name = "tsmiExportCsv";
            this.tsmiExportCsv.Size = new System.Drawing.Size(270, 26);
            this.tsmiExportCsv.Text = "📊 Export Matrix to CSV";
            this.tsmiExportCsv.Click += new System.EventHandler(this.tsmiExportCsv_Click);
            // 
            // tsmiExportHtml
            // 
            this.tsmiExportHtml.Name = "tsmiExportHtml";
            this.tsmiExportHtml.Size = new System.Drawing.Size(270, 26);
            this.tsmiExportHtml.Text = "🌐 Executive HTML Report";
            this.tsmiExportHtml.Click += new System.EventHandler(this.tsmiExportHtml_Click);
            // 
            // tsbRevertChanges
            // 
            this.tsbRevertChanges.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.tsbRevertChanges.Name = "tsbRevertChanges";
            this.tsbRevertChanges.Size = new System.Drawing.Size(185, 28);
            this.tsbRevertChanges.Text = "↩ Discard Pending Edits";
            this.tsbRevertChanges.Click += new System.EventHandler(this.tsbRevertChanges_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 31);
            // 
            // tsbClose
            // 
            this.tsbClose.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.tsbClose.Name = "tsbClose";
            this.tsbClose.Size = new System.Drawing.Size(59, 28);
            this.tsbClose.Text = "✕ Close";
            this.tsbClose.Click += new System.EventHandler(this.tsbClose_Click);
            // 
            // tsbLinkedIn
            // 
            this.tsbLinkedIn.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbLinkedIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tsbLinkedIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(102)))), ((int)(((byte)(194)))));
            this.tsbLinkedIn.Name = "tsbLinkedIn";
            this.tsbLinkedIn.Size = new System.Drawing.Size(100, 28);
            this.tsbLinkedIn.Text = "🔗 LinkedIn";
            this.tsbLinkedIn.ToolTipText = "Connect with Apoorv Gupta on LinkedIn (https://www.linkedin.com/in/apoorv-gupta-298825185/)";
            this.tsbLinkedIn.Click += new System.EventHandler(this.tsbLinkedIn_Click);
            // 
            // tsbSponsor
            // 
            this.tsbSponsor.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbSponsor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tsbSponsor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(39)))), ((int)(((byte)(119)))));
            this.tsbSponsor.Name = "tsbSponsor";
            this.tsbSponsor.Size = new System.Drawing.Size(155, 28);
            this.tsbSponsor.Text = "❤ Sponsor / Pro";
            this.tsbSponsor.ToolTipText = "Support developer on GitHub Sponsors & unlock Pro capabilities";
            this.tsbSponsor.Click += new System.EventHandler(this.tsbSponsor_Click);
            // 
            // pnlSelection
            // 
            this.pnlSelection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlSelection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSelection.Controls.Add(this.btnRefreshMetadata);
            this.pnlSelection.Controls.Add(this.cbSecondarySelect);
            this.pnlSelection.Controls.Add(this.lblSecondary);
            this.pnlSelection.Controls.Add(this.cbPrimarySelect);
            this.pnlSelection.Controls.Add(this.lblPrimary);
            this.pnlSelection.Controls.Add(this.pnlViewModes);
            this.pnlSelection.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSelection.Location = new System.Drawing.Point(0, 41);
            this.pnlSelection.Name = "pnlSelection";
            this.pnlSelection.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.pnlSelection.Size = new System.Drawing.Size(1250, 52);
            this.pnlSelection.TabIndex = 1;
            // 
            // btnRefreshMetadata
            // 
            this.btnRefreshMetadata.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshMetadata.BackColor = System.Drawing.Color.White;
            this.btnRefreshMetadata.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshMetadata.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnRefreshMetadata.Location = new System.Drawing.Point(1140, 9);
            this.btnRefreshMetadata.Name = "btnRefreshMetadata";
            this.btnRefreshMetadata.Size = new System.Drawing.Size(95, 30);
            this.btnRefreshMetadata.TabIndex = 5;
            this.btnRefreshMetadata.Text = "🔄 Refresh";
            this.btnRefreshMetadata.UseVisualStyleBackColor = false;
            this.btnRefreshMetadata.Click += new System.EventHandler(this.btnRefreshMetadata_Click);
            // 
            // cbSecondarySelect
            // 
            this.cbSecondarySelect.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbSecondarySelect.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbSecondarySelect.FormattingEnabled = true;
            this.cbSecondarySelect.Location = new System.Drawing.Point(900, 10);
            this.cbSecondarySelect.Name = "cbSecondarySelect";
            this.cbSecondarySelect.Size = new System.Drawing.Size(220, 28);
            this.cbSecondarySelect.TabIndex = 4;
            this.cbSecondarySelect.Visible = false;
            // 
            // lblSecondary
            // 
            this.lblSecondary.AutoSize = true;
            this.lblSecondary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSecondary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSecondary.Location = new System.Drawing.Point(795, 14);
            this.lblSecondary.Name = "lblSecondary";
            this.lblSecondary.Size = new System.Drawing.Size(100, 20);
            this.lblSecondary.TabIndex = 3;
            this.lblSecondary.Text = "Compare To:";
            this.lblSecondary.Visible = false;
            // 
            // cbPrimarySelect
            // 
            this.cbPrimarySelect.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbPrimarySelect.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbPrimarySelect.FormattingEnabled = true;
            this.cbPrimarySelect.Location = new System.Drawing.Point(545, 10);
            this.cbPrimarySelect.Name = "cbPrimarySelect";
            this.cbPrimarySelect.Size = new System.Drawing.Size(240, 28);
            this.cbPrimarySelect.TabIndex = 2;
            this.cbPrimarySelect.SelectedIndexChanged += new System.EventHandler(this.cbPrimarySelect_SelectedIndexChanged);
            // 
            // lblPrimary
            // 
            this.lblPrimary.AutoSize = true;
            this.lblPrimary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPrimary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblPrimary.Location = new System.Drawing.Point(445, 14);
            this.lblPrimary.Name = "lblPrimary";
            this.lblPrimary.Size = new System.Drawing.Size(95, 20);
            this.lblPrimary.TabIndex = 1;
            this.lblPrimary.Text = "Target Table:";
            // 
            // pnlViewModes
            // 
            this.pnlViewModes.Controls.Add(this.rbCompareView);
            this.pnlViewModes.Controls.Add(this.rbUserView);
            this.pnlViewModes.Controls.Add(this.rbRoleView);
            this.pnlViewModes.Controls.Add(this.rbEntityView);
            this.pnlViewModes.Location = new System.Drawing.Point(10, 5);
            this.pnlViewModes.Name = "pnlViewModes";
            this.pnlViewModes.Size = new System.Drawing.Size(430, 38);
            this.pnlViewModes.TabIndex = 0;
            // 
            // rbCompareView
            // 
            this.rbCompareView.AutoSize = true;
            this.rbCompareView.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.rbCompareView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(40)))), ((int)(((byte)(217)))));
            this.rbCompareView.Location = new System.Drawing.Point(320, 9);
            this.rbCompareView.Name = "rbCompareView";
            this.rbCompareView.Size = new System.Drawing.Size(103, 23);
            this.rbCompareView.TabIndex = 3;
            this.rbCompareView.Text = "⚖ Role Diff";
            this.rbCompareView.UseVisualStyleBackColor = true;
            this.rbCompareView.CheckedChanged += new System.EventHandler(this.ViewMode_CheckedChanged);
            // 
            // rbUserView
            // 
            this.rbUserView.AutoSize = true;
            this.rbUserView.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.rbUserView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.rbUserView.Location = new System.Drawing.Point(195, 9);
            this.rbUserView.Name = "rbUserView";
            this.rbUserView.Size = new System.Drawing.Size(120, 23);
            this.rbUserView.TabIndex = 2;
            this.rbUserView.Text = "👤 User Access";
            this.rbUserView.UseVisualStyleBackColor = true;
            this.rbUserView.CheckedChanged += new System.EventHandler(this.ViewMode_CheckedChanged);
            // 
            // rbRoleView
            // 
            this.rbRoleView.AutoSize = true;
            this.rbRoleView.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.rbRoleView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.rbRoleView.Location = new System.Drawing.Point(115, 9);
            this.rbRoleView.Name = "rbRoleView";
            this.rbRoleView.Size = new System.Drawing.Size(76, 23);
            this.rbRoleView.TabIndex = 1;
            this.rbRoleView.Text = "🛡 Role";
            this.rbRoleView.UseVisualStyleBackColor = true;
            this.rbRoleView.CheckedChanged += new System.EventHandler(this.ViewMode_CheckedChanged);
            // 
            // rbEntityView
            // 
            this.rbEntityView.AutoSize = true;
            this.rbEntityView.Checked = true;
            this.rbEntityView.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.rbEntityView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.rbEntityView.Location = new System.Drawing.Point(5, 9);
            this.rbEntityView.Name = "rbEntityView";
            this.rbEntityView.Size = new System.Drawing.Size(81, 23);
            this.rbEntityView.TabIndex = 0;
            this.rbEntityView.TabStop = true;
            this.rbEntityView.Text = "📋 Table";
            this.rbEntityView.UseVisualStyleBackColor = true;
            this.rbEntityView.CheckedChanged += new System.EventHandler(this.ViewMode_CheckedChanged);
            // 
            // pnlCards
            // 
            this.pnlCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlCards.Controls.Add(this.pnlCardTotal);
            this.pnlCards.Controls.Add(this.pnlCardPending);
            this.pnlCards.Controls.Add(this.pnlCardRisks);
            this.pnlCards.Controls.Add(this.pnlCardEditing);
            this.pnlCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCards.Location = new System.Drawing.Point(0, 93);
            this.pnlCards.Name = "pnlCards";
            this.pnlCards.Padding = new System.Windows.Forms.Padding(12);
            this.pnlCards.Size = new System.Drawing.Size(1250, 95);
            this.pnlCards.TabIndex = 2;
            // 
            // pnlCardTotal
            // 
            this.pnlCardTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.pnlCardTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardTotal.Controls.Add(this.lblCardTotalVal);
            this.pnlCardTotal.Controls.Add(this.lblCardTotalTitle);
            this.pnlCardTotal.Location = new System.Drawing.Point(12, 12);
            this.pnlCardTotal.Name = "pnlCardTotal";
            this.pnlCardTotal.Padding = new System.Windows.Forms.Padding(10);
            this.pnlCardTotal.Size = new System.Drawing.Size(270, 70);
            this.pnlCardTotal.TabIndex = 0;
            // 
            // lblCardTotalVal
            // 
            this.lblCardTotalVal.AutoSize = true;
            this.lblCardTotalVal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCardTotalVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.lblCardTotalVal.Location = new System.Drawing.Point(8, 28);
            this.lblCardTotalVal.Name = "lblCardTotalVal";
            this.lblCardTotalVal.Size = new System.Drawing.Size(32, 37);
            this.lblCardTotalVal.TabIndex = 1;
            this.lblCardTotalVal.Text = "0";
            // 
            // lblCardTotalTitle
            // 
            this.lblCardTotalTitle.AutoSize = true;
            this.lblCardTotalTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCardTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.lblCardTotalTitle.Location = new System.Drawing.Point(8, 8);
            this.lblCardTotalTitle.Name = "lblCardTotalTitle";
            this.lblCardTotalTitle.Size = new System.Drawing.Size(183, 19);
            this.lblCardTotalTitle.TabIndex = 0;
            this.lblCardTotalTitle.Text = "TOTAL ITEMS ANALYZED";
            // 
            // pnlCardPending
            // 
            this.pnlCardPending.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(252)))), ((int)(((byte)(232)))));
            this.pnlCardPending.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardPending.Controls.Add(this.lblCardPendingVal);
            this.pnlCardPending.Controls.Add(this.lblCardPendingTitle);
            this.pnlCardPending.Location = new System.Drawing.Point(298, 12);
            this.pnlCardPending.Name = "pnlCardPending";
            this.pnlCardPending.Padding = new System.Windows.Forms.Padding(10);
            this.pnlCardPending.Size = new System.Drawing.Size(270, 70);
            this.pnlCardPending.TabIndex = 1;
            // 
            // lblCardPendingVal
            // 
            this.lblCardPendingVal.AutoSize = true;
            this.lblCardPendingVal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCardPendingVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.lblCardPendingVal.Location = new System.Drawing.Point(8, 28);
            this.lblCardPendingVal.Name = "lblCardPendingVal";
            this.lblCardPendingVal.Size = new System.Drawing.Size(32, 37);
            this.lblCardPendingVal.TabIndex = 1;
            this.lblCardPendingVal.Text = "0";
            // 
            // lblCardPendingTitle
            // 
            this.lblCardPendingTitle.AutoSize = true;
            this.lblCardPendingTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCardPendingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(64)))), ((int)(((byte)(14)))));
            this.lblCardPendingTitle.Location = new System.Drawing.Point(8, 8);
            this.lblCardPendingTitle.Name = "lblCardPendingTitle";
            this.lblCardPendingTitle.Size = new System.Drawing.Size(206, 19);
            this.lblCardPendingTitle.TabIndex = 0;
            this.lblCardPendingTitle.Text = "UNSAVED EDITS (PENDING)";
            // 
            // pnlCardRisks
            // 
            this.pnlCardRisks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.pnlCardRisks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardRisks.Controls.Add(this.lblCardRisksVal);
            this.pnlCardRisks.Controls.Add(this.lblCardRisksTitle);
            this.pnlCardRisks.Location = new System.Drawing.Point(584, 12);
            this.pnlCardRisks.Name = "pnlCardRisks";
            this.pnlCardRisks.Padding = new System.Windows.Forms.Padding(10);
            this.pnlCardRisks.Size = new System.Drawing.Size(270, 70);
            this.pnlCardRisks.TabIndex = 2;
            // 
            // lblCardRisksVal
            // 
            this.lblCardRisksVal.AutoSize = true;
            this.lblCardRisksVal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCardRisksVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblCardRisksVal.Location = new System.Drawing.Point(8, 28);
            this.lblCardRisksVal.Name = "lblCardRisksVal";
            this.lblCardRisksVal.Size = new System.Drawing.Size(32, 37);
            this.lblCardRisksVal.TabIndex = 1;
            this.lblCardRisksVal.Text = "0";
            // 
            // lblCardRisksTitle
            // 
            this.lblCardRisksTitle.AutoSize = true;
            this.lblCardRisksTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCardRisksTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblCardRisksTitle.Location = new System.Drawing.Point(8, 8);
            this.lblCardRisksTitle.Name = "lblCardRisksTitle";
            this.lblCardRisksTitle.Size = new System.Drawing.Size(184, 19);
            this.lblCardRisksTitle.TabIndex = 0;
            this.lblCardRisksTitle.Text = "OVER-PRIVILEGED RISKS";
            // 
            // pnlCardEditing
            // 
            this.pnlCardEditing.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(253)))), ((int)(((byte)(244)))));
            this.pnlCardEditing.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardEditing.Controls.Add(this.lblCardEditingVal);
            this.pnlCardEditing.Controls.Add(this.lblCardEditingTitle);
            this.pnlCardEditing.Location = new System.Drawing.Point(870, 12);
            this.pnlCardEditing.Name = "pnlCardEditing";
            this.pnlCardEditing.Padding = new System.Windows.Forms.Padding(10);
            this.pnlCardEditing.Size = new System.Drawing.Size(270, 70);
            this.pnlCardEditing.TabIndex = 3;
            // 
            // lblCardEditingVal
            // 
            this.lblCardEditingVal.AutoSize = true;
            this.lblCardEditingVal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCardEditingVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblCardEditingVal.Location = new System.Drawing.Point(8, 34);
            this.lblCardEditingVal.Name = "lblCardEditingVal";
            this.lblCardEditingVal.Size = new System.Drawing.Size(225, 25);
            this.lblCardEditingVal.TabIndex = 1;
            this.lblCardEditingVal.Text = "✓ Interactive (Click Cell)";
            // 
            // lblCardEditingTitle
            // 
            this.lblCardEditingTitle.AutoSize = true;
            this.lblCardEditingTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCardEditingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(83)))), ((int)(((byte)(45)))));
            this.lblCardEditingTitle.Location = new System.Drawing.Point(8, 8);
            this.lblCardEditingTitle.Name = "lblCardEditingTitle";
            this.lblCardEditingTitle.Size = new System.Drawing.Size(155, 19);
            this.lblCardEditingTitle.TabIndex = 0;
            this.lblCardEditingTitle.Text = "IN-GRID EDIT MODE";
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabMatrix);
            this.tabControlMain.Controls.Add(this.tabCompare);
            this.tabControlMain.Controls.Add(this.tabRisks);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabControlMain.Location = new System.Drawing.Point(0, 188);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(1250, 478);
            this.tabControlMain.TabIndex = 3;
            this.tabControlMain.SelectedIndexChanged += new System.EventHandler(this.tabControlMain_SelectedIndexChanged);
            // 
            // tabMatrix
            // 
            this.tabMatrix.Controls.Add(this.dgvMatrix);
            this.tabMatrix.Controls.Add(this.pnlMatrixFilter);
            this.tabMatrix.Location = new System.Drawing.Point(4, 29);
            this.tabMatrix.Name = "tabMatrix";
            this.tabMatrix.Padding = new System.Windows.Forms.Padding(3);
            this.tabMatrix.Size = new System.Drawing.Size(1242, 445);
            this.tabMatrix.Text = "📋 Security Privilege Matrix";
            this.tabMatrix.UseVisualStyleBackColor = true;
            // 
            // dgvMatrix
            // 
            this.dgvMatrix.AllowUserToAddRows = false;
            this.dgvMatrix.AllowUserToDeleteRows = false;
            this.dgvMatrix.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMatrix.BackgroundColor = System.Drawing.Color.White;
            this.dgvMatrix.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMatrix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMatrix.Location = new System.Drawing.Point(3, 44);
            this.dgvMatrix.Name = "dgvMatrix";
            this.dgvMatrix.ReadOnly = true;
            this.dgvMatrix.RowHeadersVisible = false;
            this.dgvMatrix.RowHeadersWidth = 51;
            this.dgvMatrix.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvMatrix.Size = new System.Drawing.Size(1236, 398);
            this.dgvMatrix.TabIndex = 1;
            this.dgvMatrix.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMatrix_CellClick);
            this.dgvMatrix.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvMatrix_CellPainting);
            // 
            // pnlMatrixFilter
            // 
            this.pnlMatrixFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlMatrixFilter.Controls.Add(this.lblHintClickToEdit);
            this.pnlMatrixFilter.Controls.Add(this.chkAssignedOnly);
            this.pnlMatrixFilter.Controls.Add(this.chkCustomOnly);
            this.pnlMatrixFilter.Controls.Add(this.txtSearchMatrix);
            this.pnlMatrixFilter.Controls.Add(this.lblSearchMatrix);
            this.pnlMatrixFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMatrixFilter.Location = new System.Drawing.Point(3, 3);
            this.pnlMatrixFilter.Name = "pnlMatrixFilter";
            this.pnlMatrixFilter.Size = new System.Drawing.Size(1236, 41);
            this.pnlMatrixFilter.TabIndex = 0;
            // 
            // lblHintClickToEdit
            // 
            this.lblHintClickToEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHintClickToEdit.AutoSize = true;
            this.lblHintClickToEdit.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblHintClickToEdit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblHintClickToEdit.Location = new System.Drawing.Point(640, 10);
            this.lblHintClickToEdit.Name = "lblHintClickToEdit";
            this.lblHintClickToEdit.Size = new System.Drawing.Size(585, 19);
            this.lblHintClickToEdit.TabIndex = 4;
            this.lblHintClickToEdit.Text = "💡 Click circle to cycle: None ○ ➔ User ¼ ➔ BU ½ ➔ Child BU ¾ ➔ Org ● (Click Save)";
            // 
            // chkAssignedOnly
            // 
            this.chkAssignedOnly.AutoSize = true;
            this.chkAssignedOnly.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkAssignedOnly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(116)))), ((int)(((byte)(144)))));
            this.chkAssignedOnly.Location = new System.Drawing.Point(285, 9);
            this.chkAssignedOnly.Name = "chkAssignedOnly";
            this.chkAssignedOnly.Size = new System.Drawing.Size(325, 24);
            this.chkAssignedOnly.TabIndex = 2;
            this.chkAssignedOnly.Text = "Show Only Assigned Roles (Hide No Access)";
            this.chkAssignedOnly.UseVisualStyleBackColor = true;
            this.chkAssignedOnly.CheckedChanged += new System.EventHandler(this.chkAssignedOnly_CheckedChanged);
            // 
            // chkCustomOnly
            // 
            this.chkCustomOnly.AutoSize = true;
            this.chkCustomOnly.Location = new System.Drawing.Point(620, 9);
            this.chkCustomOnly.Name = "chkCustomOnly";
            this.chkCustomOnly.Size = new System.Drawing.Size(120, 24);
            this.chkCustomOnly.TabIndex = 3;
            this.chkCustomOnly.Text = "Custom Only";
            this.chkCustomOnly.UseVisualStyleBackColor = true;
            this.chkCustomOnly.CheckedChanged += new System.EventHandler(this.chkCustomOnly_CheckedChanged);
            // 
            // txtSearchMatrix
            // 
            this.txtSearchMatrix.Location = new System.Drawing.Point(95, 7);
            this.txtSearchMatrix.Name = "txtSearchMatrix";
            this.txtSearchMatrix.Size = new System.Drawing.Size(175, 27);
            this.txtSearchMatrix.TabIndex = 1;
            this.txtSearchMatrix.TextChanged += new System.EventHandler(this.txtSearchMatrix_TextChanged);
            // 
            // lblSearchMatrix
            // 
            this.lblSearchMatrix.AutoSize = true;
            this.lblSearchMatrix.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSearchMatrix.Location = new System.Drawing.Point(10, 10);
            this.lblSearchMatrix.Name = "lblSearchMatrix";
            this.lblSearchMatrix.Size = new System.Drawing.Size(91, 20);
            this.lblSearchMatrix.TabIndex = 0;
            this.lblSearchMatrix.Text = "Filter Rows:";
            // 
            // tabCompare
            // 
            this.tabCompare.Controls.Add(this.dgvCompare);
            this.tabCompare.Controls.Add(this.pnlCompareFilter);
            this.tabCompare.Location = new System.Drawing.Point(4, 29);
            this.tabCompare.Name = "tabCompare";
            this.tabCompare.Padding = new System.Windows.Forms.Padding(3);
            this.tabCompare.Size = new System.Drawing.Size(1242, 445);
            this.tabCompare.Text = "⚖ Role-to-Role Comparator Diff";
            this.tabCompare.UseVisualStyleBackColor = true;
            // 
            // dgvCompare
            // 
            this.dgvCompare.AllowUserToAddRows = false;
            this.dgvCompare.AllowUserToDeleteRows = false;
            this.dgvCompare.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCompare.BackgroundColor = System.Drawing.Color.White;
            this.dgvCompare.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCompare.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCompare.Location = new System.Drawing.Point(3, 47);
            this.dgvCompare.Name = "dgvCompare";
            this.dgvCompare.ReadOnly = true;
            this.dgvCompare.RowHeadersVisible = false;
            this.dgvCompare.RowHeadersWidth = 51;
            this.dgvCompare.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCompare.Size = new System.Drawing.Size(1236, 395);
            this.dgvCompare.TabIndex = 1;
            this.dgvCompare.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCompare_CellFormatting);
            // 
            // pnlCompareFilter
            // 
            this.pnlCompareFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlCompareFilter.Controls.Add(this.lblCompareRoleA);
            this.pnlCompareFilter.Controls.Add(this.cbCompareRoleA);
            this.pnlCompareFilter.Controls.Add(this.lblCompareVs);
            this.pnlCompareFilter.Controls.Add(this.lblCompareRoleB);
            this.pnlCompareFilter.Controls.Add(this.cbCompareRoleB);
            this.pnlCompareFilter.Controls.Add(this.btnRunCompare);
            this.pnlCompareFilter.Controls.Add(this.chkShowDiffOnly);
            this.pnlCompareFilter.Controls.Add(this.txtSearchCompare);
            this.pnlCompareFilter.Controls.Add(this.lblSearchCompare);
            this.pnlCompareFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCompareFilter.Location = new System.Drawing.Point(3, 3);
            this.pnlCompareFilter.Name = "pnlCompareFilter";
            this.pnlCompareFilter.Size = new System.Drawing.Size(1236, 44);
            this.pnlCompareFilter.TabIndex = 0;
            // 
            // lblCompareRoleA
            // 
            this.lblCompareRoleA.AutoSize = true;
            this.lblCompareRoleA.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCompareRoleA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCompareRoleA.Location = new System.Drawing.Point(8, 12);
            this.lblCompareRoleA.Name = "lblCompareRoleA";
            this.lblCompareRoleA.Size = new System.Drawing.Size(56, 19);
            this.lblCompareRoleA.TabIndex = 0;
            this.lblCompareRoleA.Text = "Role A:";
            // 
            // cbCompareRoleA
            // 
            this.cbCompareRoleA.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbCompareRoleA.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbCompareRoleA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCompareRoleA.Location = new System.Drawing.Point(68, 8);
            this.cbCompareRoleA.Name = "cbCompareRoleA";
            this.cbCompareRoleA.Size = new System.Drawing.Size(210, 28);
            this.cbCompareRoleA.TabIndex = 1;
            // 
            // lblCompareVs
            // 
            this.lblCompareVs.AutoSize = true;
            this.lblCompareVs.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCompareVs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCompareVs.Location = new System.Drawing.Point(283, 12);
            this.lblCompareVs.Name = "lblCompareVs";
            this.lblCompareVs.Size = new System.Drawing.Size(24, 20);
            this.lblCompareVs.TabIndex = 2;
            this.lblCompareVs.Text = "vs";
            // 
            // lblCompareRoleB
            // 
            this.lblCompareRoleB.AutoSize = true;
            this.lblCompareRoleB.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCompareRoleB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCompareRoleB.Location = new System.Drawing.Point(310, 12);
            this.lblCompareRoleB.Name = "lblCompareRoleB";
            this.lblCompareRoleB.Size = new System.Drawing.Size(55, 19);
            this.lblCompareRoleB.TabIndex = 3;
            this.lblCompareRoleB.Text = "Role B:";
            // 
            // cbCompareRoleB
            // 
            this.cbCompareRoleB.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbCompareRoleB.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbCompareRoleB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCompareRoleB.Location = new System.Drawing.Point(370, 8);
            this.cbCompareRoleB.Name = "cbCompareRoleB";
            this.cbCompareRoleB.Size = new System.Drawing.Size(210, 28);
            this.cbCompareRoleB.TabIndex = 4;
            // 
            // btnRunCompare
            // 
            this.btnRunCompare.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnRunCompare.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRunCompare.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRunCompare.ForeColor = System.Drawing.Color.White;
            this.btnRunCompare.Location = new System.Drawing.Point(590, 7);
            this.btnRunCompare.Name = "btnRunCompare";
            this.btnRunCompare.Size = new System.Drawing.Size(125, 29);
            this.btnRunCompare.TabIndex = 5;
            this.btnRunCompare.Text = "⚡ Compare";
            this.btnRunCompare.UseVisualStyleBackColor = false;
            this.btnRunCompare.Click += new System.EventHandler(this.btnRunCompare_Click);
            // 
            // chkShowDiffOnly
            // 
            this.chkShowDiffOnly.AutoSize = true;
            this.chkShowDiffOnly.Checked = true;
            this.chkShowDiffOnly.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowDiffOnly.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.chkShowDiffOnly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(40)))), ((int)(((byte)(217)))));
            this.chkShowDiffOnly.Location = new System.Drawing.Point(725, 10);
            this.chkShowDiffOnly.Name = "chkShowDiffOnly";
            this.chkShowDiffOnly.Size = new System.Drawing.Size(185, 23);
            this.chkShowDiffOnly.TabIndex = 6;
            this.chkShowDiffOnly.Text = "Show Differences Only";
            this.chkShowDiffOnly.UseVisualStyleBackColor = true;
            this.chkShowDiffOnly.CheckedChanged += new System.EventHandler(this.chkShowDiffOnly_CheckedChanged);
            // 
            // lblSearchCompare
            // 
            this.lblSearchCompare.AutoSize = true;
            this.lblSearchCompare.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSearchCompare.Location = new System.Drawing.Point(920, 12);
            this.lblSearchCompare.Name = "lblSearchCompare";
            this.lblSearchCompare.Size = new System.Drawing.Size(45, 20);
            this.lblSearchCompare.TabIndex = 7;
            this.lblSearchCompare.Text = "Filter:";
            // 
            // txtSearchCompare
            // 
            this.txtSearchCompare.Location = new System.Drawing.Point(970, 8);
            this.txtSearchCompare.Name = "txtSearchCompare";
            this.txtSearchCompare.Size = new System.Drawing.Size(150, 27);
            this.txtSearchCompare.TabIndex = 8;
            this.txtSearchCompare.TextChanged += new System.EventHandler(this.txtSearchCompare_TextChanged);
            // 
            // tabRisks
            // 
            this.tabRisks.Controls.Add(this.dgvRisks);
            this.tabRisks.Controls.Add(this.pnlRisksFilter);
            this.tabRisks.Location = new System.Drawing.Point(4, 29);
            this.tabRisks.Name = "tabRisks";
            this.tabRisks.Padding = new System.Windows.Forms.Padding(3);
            this.tabRisks.Size = new System.Drawing.Size(1242, 445);
            this.tabRisks.Text = "🛡 Security Risk & Over-Privilege Advisor";
            this.tabRisks.UseVisualStyleBackColor = true;
            // 
            // pnlRisksFilter
            // 
            this.pnlRisksFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlRisksFilter.Controls.Add(this.btnRunAudit);
            this.pnlRisksFilter.Controls.Add(this.lblRiskSeverity);
            this.pnlRisksFilter.Controls.Add(this.cbRiskSeverity);
            this.pnlRisksFilter.Controls.Add(this.lblSearchRisks);
            this.pnlRisksFilter.Controls.Add(this.txtSearchRisks);
            this.pnlRisksFilter.Controls.Add(this.lblRiskCount);
            this.pnlRisksFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRisksFilter.Location = new System.Drawing.Point(3, 3);
            this.pnlRisksFilter.Name = "pnlRisksFilter";
            this.pnlRisksFilter.Size = new System.Drawing.Size(1236, 44);
            this.pnlRisksFilter.TabIndex = 0;
            // 
            // btnRunAudit
            // 
            this.btnRunAudit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnRunAudit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRunAudit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRunAudit.ForeColor = System.Drawing.Color.White;
            this.btnRunAudit.Location = new System.Drawing.Point(8, 7);
            this.btnRunAudit.Name = "btnRunAudit";
            this.btnRunAudit.Size = new System.Drawing.Size(185, 29);
            this.btnRunAudit.TabIndex = 0;
            this.btnRunAudit.Text = "🛡 Run Security Audit";
            this.btnRunAudit.UseVisualStyleBackColor = false;
            this.btnRunAudit.Click += new System.EventHandler(this.btnRunAudit_Click);
            // 
            // lblRiskSeverity
            // 
            this.lblRiskSeverity.AutoSize = true;
            this.lblRiskSeverity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblRiskSeverity.Location = new System.Drawing.Point(205, 12);
            this.lblRiskSeverity.Name = "lblRiskSeverity";
            this.lblRiskSeverity.Size = new System.Drawing.Size(64, 20);
            this.lblRiskSeverity.TabIndex = 1;
            this.lblRiskSeverity.Text = "Severity:";
            // 
            // cbRiskSeverity
            // 
            this.cbRiskSeverity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbRiskSeverity.Items.AddRange(new object[] {
            "All Severities",
            "Critical Only",
            "High Only",
            "Medium Only"});
            this.cbRiskSeverity.Location = new System.Drawing.Point(275, 8);
            this.cbRiskSeverity.Name = "cbRiskSeverity";
            this.cbRiskSeverity.Size = new System.Drawing.Size(130, 28);
            this.cbRiskSeverity.TabIndex = 2;
            this.cbRiskSeverity.SelectedIndexChanged += new System.EventHandler(this.cbRiskSeverity_SelectedIndexChanged);
            // 
            // lblSearchRisks
            // 
            this.lblSearchRisks.AutoSize = true;
            this.lblSearchRisks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSearchRisks.Location = new System.Drawing.Point(420, 12);
            this.lblSearchRisks.Name = "lblSearchRisks";
            this.lblSearchRisks.Size = new System.Drawing.Size(45, 20);
            this.lblSearchRisks.TabIndex = 3;
            this.lblSearchRisks.Text = "Filter:";
            // 
            // txtSearchRisks
            // 
            this.txtSearchRisks.Location = new System.Drawing.Point(470, 8);
            this.txtSearchRisks.Name = "txtSearchRisks";
            this.txtSearchRisks.Size = new System.Drawing.Size(180, 27);
            this.txtSearchRisks.TabIndex = 4;
            this.txtSearchRisks.TextChanged += new System.EventHandler(this.txtSearchRisks_TextChanged);
            // 
            // lblRiskCount
            // 
            this.lblRiskCount.AutoSize = true;
            this.lblRiskCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRiskCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblRiskCount.Location = new System.Drawing.Point(665, 12);
            this.lblRiskCount.Name = "lblRiskCount";
            this.lblRiskCount.Size = new System.Drawing.Size(136, 20);
            this.lblRiskCount.TabIndex = 5;
            this.lblRiskCount.Text = "Flagged Risks: 0";
            // 
            // dgvRisks
            // 
            this.dgvRisks.AllowUserToAddRows = false;
            this.dgvRisks.AllowUserToDeleteRows = false;
            this.dgvRisks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRisks.BackgroundColor = System.Drawing.Color.White;
            this.dgvRisks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRisks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRisks.Location = new System.Drawing.Point(3, 47);
            this.dgvRisks.Name = "dgvRisks";
            this.dgvRisks.ReadOnly = true;
            this.dgvRisks.RowHeadersVisible = false;
            this.dgvRisks.RowHeadersWidth = 51;
            this.dgvRisks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRisks.Size = new System.Drawing.Size(1236, 395);
            this.dgvRisks.TabIndex = 1;
            this.dgvRisks.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvRisks_CellFormatting);
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.progressBar});
            this.statusStrip1.Location = new System.Drawing.Point(0, 666);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 14, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1250, 26);
            this.statusStrip1.TabIndex = 4;
            // 
            // lblStatus
            // 
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(1035, 20);
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Ready. Connect to Dataverse to inspect security matrices and edit privileges.";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // progressBar
            // 
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(200, 18);
            this.progressBar.Visible = false;
            // 
            // EntitySecurityMatrixControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.pnlCards);
            this.Controls.Add(this.pnlSelection);
            this.Controls.Add(this.toolStripMain);
            this.Controls.Add(this.statusStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "EntitySecurityMatrixControl";
            this.Size = new System.Drawing.Size(1250, 692);
            this.Load += new System.EventHandler(this.EntitySecurityMatrixControl_Load);
            this.toolStripMain.ResumeLayout(false);
            this.toolStripMain.PerformLayout();
            this.pnlSelection.ResumeLayout(false);
            this.pnlSelection.PerformLayout();
            this.pnlViewModes.ResumeLayout(false);
            this.pnlViewModes.PerformLayout();
            this.pnlCards.ResumeLayout(false);
            this.pnlCardTotal.ResumeLayout(false);
            this.pnlCardTotal.PerformLayout();
            this.pnlCardPending.ResumeLayout(false);
            this.pnlCardPending.PerformLayout();
            this.pnlCardRisks.ResumeLayout(false);
            this.pnlCardRisks.PerformLayout();
            this.pnlCardEditing.ResumeLayout(false);
            this.pnlCardEditing.PerformLayout();
            this.tabControlMain.ResumeLayout(false);
            this.tabMatrix.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatrix)).EndInit();
            this.pnlMatrixFilter.ResumeLayout(false);
            this.pnlMatrixFilter.PerformLayout();
            this.tabCompare.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompare)).EndInit();
            this.pnlCompareFilter.ResumeLayout(false);
            this.pnlCompareFilter.PerformLayout();
            this.tabRisks.ResumeLayout(false);
            this.pnlRisksFilter.ResumeLayout(false);
            this.pnlRisksFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRisks)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStripMain;
        private System.Windows.Forms.ToolStripButton tsbLoad;
        private System.Windows.Forms.ToolStripButton tsbSaveChanges;
        private System.Windows.Forms.ToolStripButton tsbAuditRisks;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripDropDownButton tsddbExport;
        private System.Windows.Forms.ToolStripMenuItem tsmiExportCsv;
        private System.Windows.Forms.ToolStripMenuItem tsmiExportHtml;
        private System.Windows.Forms.ToolStripButton tsbRevertChanges;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton tsbClose;
        private System.Windows.Forms.ToolStripButton tsbLinkedIn;
        private System.Windows.Forms.ToolStripButton tsbSponsor;
        private System.Windows.Forms.Panel pnlSelection;
        private System.Windows.Forms.Panel pnlViewModes;
        private System.Windows.Forms.RadioButton rbEntityView;
        private System.Windows.Forms.RadioButton rbRoleView;
        private System.Windows.Forms.RadioButton rbUserView;
        private System.Windows.Forms.RadioButton rbCompareView;
        private System.Windows.Forms.Label lblPrimary;
        private System.Windows.Forms.ComboBox cbPrimarySelect;
        private System.Windows.Forms.Label lblSecondary;
        private System.Windows.Forms.ComboBox cbSecondarySelect;
        private System.Windows.Forms.Button btnRefreshMetadata;
        private System.Windows.Forms.Panel pnlCards;
        private System.Windows.Forms.Panel pnlCardTotal;
        private System.Windows.Forms.Label lblCardTotalVal;
        private System.Windows.Forms.Label lblCardTotalTitle;
        private System.Windows.Forms.Panel pnlCardPending;
        private System.Windows.Forms.Label lblCardPendingVal;
        private System.Windows.Forms.Label lblCardPendingTitle;
        private System.Windows.Forms.Panel pnlCardRisks;
        private System.Windows.Forms.Label lblCardRisksVal;
        private System.Windows.Forms.Label lblCardRisksTitle;
        private System.Windows.Forms.Panel pnlCardEditing;
        private System.Windows.Forms.Label lblCardEditingVal;
        private System.Windows.Forms.Label lblCardEditingTitle;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabMatrix;
        private System.Windows.Forms.DataGridView dgvMatrix;
        private System.Windows.Forms.Panel pnlMatrixFilter;
        private System.Windows.Forms.Label lblHintClickToEdit;
        private System.Windows.Forms.CheckBox chkAssignedOnly;
        private System.Windows.Forms.CheckBox chkCustomOnly;
        private System.Windows.Forms.TextBox txtSearchMatrix;
        private System.Windows.Forms.Label lblSearchMatrix;
        private System.Windows.Forms.TabPage tabCompare;
        private System.Windows.Forms.DataGridView dgvCompare;
        private System.Windows.Forms.Panel pnlCompareFilter;
        private System.Windows.Forms.Label lblCompareRoleA;
        private System.Windows.Forms.ComboBox cbCompareRoleA;
        private System.Windows.Forms.Label lblCompareVs;
        private System.Windows.Forms.Label lblCompareRoleB;
        private System.Windows.Forms.ComboBox cbCompareRoleB;
        private System.Windows.Forms.Button btnRunCompare;
        private System.Windows.Forms.CheckBox chkShowDiffOnly;
        private System.Windows.Forms.TextBox txtSearchCompare;
        private System.Windows.Forms.Label lblSearchCompare;
        private System.Windows.Forms.TabPage tabRisks;
        private System.Windows.Forms.Panel pnlRisksFilter;
        private System.Windows.Forms.Button btnRunAudit;
        private System.Windows.Forms.Label lblRiskSeverity;
        private System.Windows.Forms.ComboBox cbRiskSeverity;
        private System.Windows.Forms.Label lblSearchRisks;
        private System.Windows.Forms.TextBox txtSearchRisks;
        private System.Windows.Forms.Label lblRiskCount;
        private System.Windows.Forms.DataGridView dgvRisks;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripProgressBar progressBar;
    }
}
