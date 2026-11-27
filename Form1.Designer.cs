namespace File_explorer_project
{
    partial class Form1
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            ListViewItem listViewItem1 = new ListViewItem(new string[] { "[08:45:12 PM] [Thread-1]", "Application initialized with Mutex synchronization" }, -1);
            pnlTitleBar = new Panel();
            lblAppIcon = new Label();
            lblAppTitle = new Label();
            btnMinimize = new Button();
            btnMaximize = new Button();
            btnClose = new Button();
            pnlSidebar = new Panel();
            picBrandLogo = new PictureBox();
            lblBrandTitle = new Label();
            lblBrandSub = new Label();
            pnlActiveNav = new Panel();
            btnThisPC = new Button();
            btnDesktop = new Button();
            btnDocuments = new Button();
            btnPictures = new Button();
            btnMusic = new Button();
            btnVideos = new Button();
            btnLocalDisk = new Button();
            btnRecycleBin = new Button();
            lblOperationsTitle = new Label();
            cmbOperations = new ComboBox();
            pnlStatusBar = new Panel();
            lblStatusIcon = new Label();
            lblStatusText = new Label();
            lblStatsSummary = new Label();
            lblMutexStatus = new Label();
            lblDiskLabel = new Label();
            picDiskGraphic = new PictureBox();
            lblDiskText = new Label();
            pnlWorkspace = new Panel();
            lblPath = new Label();
            btnBackUp = new Button();
            cmbPath = new ComboBox();
            btnBrowse = new Button();
            pnlSearch = new Panel();
            txtSearch = new TextBox();
            btnSearch = new Button();
            pnlFilesCard = new Panel();
            lvFiles = new ListView();
            colName = new ColumnHeader();
            colType = new ColumnHeader();
            colSize = new ColumnHeader();
            colModified = new ColumnHeader();
            pnlFilesHeader = new Panel();
            lblFolderHeader = new Label();
            btnGridView = new Button();
            btnListView = new Button();
            pnlDetailsCard = new Panel();
            pnlDetailsHeader = new Panel();
            lblDetailsHeader = new Label();
            picDetailIcon = new PictureBox();
            lblDetailName = new Label();
            lblDetailType = new Label();
            lblSizeTitle = new Label();
            lblSizeValue = new Label();
            lblLocTitle = new Label();
            lblLocValue = new Label();
            lblModTitle = new Label();
            lblModValue = new Label();
            lblCreatedTitle = new Label();
            lblCreatedValue = new Label();
            lblAttrTitle = new Label();
            lblAttrValue = new Label();
            pnlLogCard = new Panel();
            lvOperationsLog = new ListView();
            colLogTime = new ColumnHeader();
            colLogAction = new ColumnHeader();
            pnlLogHeader = new Panel();
            lblLogHeader = new Label();
            btnClearLog = new Button();
            pnlCurrentOpCard = new Panel();
            pnlCurrentOpHeader = new Panel();
            lblCurrentOpHeader = new Label();
            lblOpTitle = new Label();
            prgOperation = new ProgressBar();
            lblOpPercent = new Label();
            lblOpTimer = new Label();
            btnCancelOp = new Button();
            pnlTitleBar.SuspendLayout();
            pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBrandLogo).BeginInit();
            pnlStatusBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picDiskGraphic).BeginInit();
            pnlWorkspace.SuspendLayout();
            pnlSearch.SuspendLayout();
            pnlFilesCard.SuspendLayout();
            pnlFilesHeader.SuspendLayout();
            pnlDetailsCard.SuspendLayout();
            pnlDetailsHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picDetailIcon).BeginInit();
            pnlLogCard.SuspendLayout();
            pnlLogHeader.SuspendLayout();
            pnlCurrentOpCard.SuspendLayout();
            pnlCurrentOpHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTitleBar
            // 
            pnlTitleBar.BackColor = Color.FromArgb(30, 39, 56);
            pnlTitleBar.Controls.Add(lblAppIcon);
            pnlTitleBar.Controls.Add(lblAppTitle);
            pnlTitleBar.Controls.Add(btnMinimize);
            pnlTitleBar.Controls.Add(btnMaximize);
            pnlTitleBar.Controls.Add(btnClose);
            pnlTitleBar.Dock = DockStyle.Top;
            pnlTitleBar.Location = new Point(0, 0);
            pnlTitleBar.Margin = new Padding(4, 5, 4, 5);
            pnlTitleBar.Name = "pnlTitleBar";
            pnlTitleBar.Size = new Size(1493, 58);
            pnlTitleBar.TabIndex = 0;
            pnlTitleBar.MouseDown += pnlTitleBar_MouseDown;
            // 
            // lblAppIcon
            // 
            lblAppIcon.BackColor = Color.FromArgb(245, 158, 11);
            lblAppIcon.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblAppIcon.ForeColor = Color.FromArgb(30, 39, 56);
            lblAppIcon.Location = new Point(19, 12);
            lblAppIcon.Margin = new Padding(4, 0, 4, 0);
            lblAppIcon.Name = "lblAppIcon";
            lblAppIcon.Size = new Size(29, 34);
            lblAppIcon.TabIndex = 0;
            lblAppIcon.Text = "✌";
            lblAppIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAppTitle
            // 
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(59, 15);
            lblAppTitle.Margin = new Padding(4, 0, 4, 0);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(433, 23);
            lblAppTitle.TabIndex = 1;
            lblAppTitle.Text = "File & Folder Manager  —  Powered by Multithreading";
            // 
            // btnMinimize
            // 
            btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.Font = new Font("Segoe UI", 10F);
            btnMinimize.ForeColor = Color.White;
            btnMinimize.Location = new Point(1317, 0);
            btnMinimize.Margin = new Padding(4, 5, 4, 5);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(59, 58);
            btnMinimize.TabIndex = 2;
            btnMinimize.Text = "—";
            btnMinimize.UseVisualStyleBackColor = true;
            btnMinimize.Click += btnMinimize_Click;
            // 
            // btnMaximize
            // 
            btnMaximize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMaximize.FlatAppearance.BorderSize = 0;
            btnMaximize.FlatStyle = FlatStyle.Flat;
            btnMaximize.Font = new Font("Segoe UI", 10F);
            btnMaximize.ForeColor = Color.White;
            btnMaximize.Location = new Point(1376, 0);
            btnMaximize.Margin = new Padding(4, 5, 4, 5);
            btnMaximize.Name = "btnMaximize";
            btnMaximize.Size = new Size(59, 58);
            btnMaximize.TabIndex = 3;
            btnMaximize.Text = "☐";
            btnMaximize.UseVisualStyleBackColor = true;
            btnMaximize.Click += btnMaximize_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 38, 38);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(1435, 0);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(59, 58);
            btnClose.TabIndex = 4;
            btnClose.Text = "✕";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(35, 48, 68);
            pnlSidebar.Controls.Add(picBrandLogo);
            pnlSidebar.Controls.Add(lblBrandTitle);
            pnlSidebar.Controls.Add(lblBrandSub);
            pnlSidebar.Controls.Add(pnlActiveNav);
            pnlSidebar.Controls.Add(btnThisPC);
            pnlSidebar.Controls.Add(btnDesktop);
            pnlSidebar.Controls.Add(btnDocuments);
            pnlSidebar.Controls.Add(btnPictures);
            pnlSidebar.Controls.Add(btnMusic);
            pnlSidebar.Controls.Add(btnVideos);
            pnlSidebar.Controls.Add(btnLocalDisk);
            pnlSidebar.Controls.Add(btnRecycleBin);
            pnlSidebar.Controls.Add(lblOperationsTitle);
            pnlSidebar.Controls.Add(cmbOperations);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 58);
            pnlSidebar.Margin = new Padding(4, 5, 4, 5);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(287, 976);
            pnlSidebar.TabIndex = 1;
            // 
            // picBrandLogo
            // 
            picBrandLogo.BackColor = Color.Transparent;
            picBrandLogo.Location = new Point(27, 31);
            picBrandLogo.Margin = new Padding(4, 5, 4, 5);
            picBrandLogo.Name = "picBrandLogo";
            picBrandLogo.Size = new Size(56, 65);
            picBrandLogo.TabIndex = 0;
            picBrandLogo.TabStop = false;
            picBrandLogo.Paint += picBrandLogo_Paint;
            // 
            // lblBrandTitle
            // 
            lblBrandTitle.AutoSize = true;
            lblBrandTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBrandTitle.ForeColor = Color.White;
            lblBrandTitle.Location = new Point(96, 31);
            lblBrandTitle.Margin = new Padding(4, 0, 4, 0);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(84, 30);
            lblBrandTitle.TabIndex = 1;
            lblBrandTitle.Text = "CTRL Z";
            // 
            // lblBrandSub
            // 
            lblBrandSub.AutoSize = true;
            lblBrandSub.Font = new Font("Segoe UI", 8.5F);
            lblBrandSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblBrandSub.Location = new Point(97, 68);
            lblBrandSub.Margin = new Padding(4, 0, 4, 0);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(95, 20);
            lblBrandSub.TabIndex = 2;
            lblBrandSub.Text = "File Manager";
            // 
            // pnlActiveNav
            // 
            pnlActiveNav.BackColor = Color.FromArgb(245, 158, 11);
            pnlActiveNav.Location = new Point(0, 265);
            pnlActiveNav.Margin = new Padding(4, 5, 4, 5);
            pnlActiveNav.Name = "pnlActiveNav";
            pnlActiveNav.Size = new Size(7, 62);
            pnlActiveNav.TabIndex = 12;
            // 
            // btnThisPC
            // 
            btnThisPC.BackColor = Color.FromArgb(35, 48, 68);
            btnThisPC.FlatAppearance.BorderSize = 0;
            btnThisPC.FlatStyle = FlatStyle.Flat;
            btnThisPC.Font = new Font("Segoe UI", 10F);
            btnThisPC.ForeColor = Color.FromArgb(226, 232, 240);
            btnThisPC.Location = new Point(13, 129);
            btnThisPC.Margin = new Padding(4, 5, 4, 5);
            btnThisPC.Name = "btnThisPC";
            btnThisPC.Padding = new Padding(19, 0, 0, 0);
            btnThisPC.Size = new Size(256, 62);
            btnThisPC.TabIndex = 3;
            btnThisPC.Text = "🏠   This PC";
            btnThisPC.TextAlign = ContentAlignment.MiddleLeft;
            btnThisPC.UseVisualStyleBackColor = false;
            btnThisPC.Click += SidebarButton_Click;
            // 
            // btnDesktop
            // 
            btnDesktop.BackColor = Color.FromArgb(35, 48, 68);
            btnDesktop.FlatAppearance.BorderSize = 0;
            btnDesktop.FlatStyle = FlatStyle.Flat;
            btnDesktop.Font = new Font("Segoe UI", 10F);
            btnDesktop.ForeColor = Color.FromArgb(226, 232, 240);
            btnDesktop.Location = new Point(13, 197);
            btnDesktop.Margin = new Padding(4, 5, 4, 5);
            btnDesktop.Name = "btnDesktop";
            btnDesktop.Padding = new Padding(19, 0, 0, 0);
            btnDesktop.Size = new Size(256, 62);
            btnDesktop.TabIndex = 4;
            btnDesktop.Text = "🖥️   Desktop";
            btnDesktop.TextAlign = ContentAlignment.MiddleLeft;
            btnDesktop.UseVisualStyleBackColor = false;
            btnDesktop.Click += SidebarButton_Click;
            // 
            // btnDocuments
            // 
            btnDocuments.BackColor = Color.FromArgb(43, 84, 142);
            btnDocuments.FlatAppearance.BorderSize = 0;
            btnDocuments.FlatStyle = FlatStyle.Flat;
            btnDocuments.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDocuments.ForeColor = Color.White;
            btnDocuments.Location = new Point(13, 265);
            btnDocuments.Margin = new Padding(4, 5, 4, 5);
            btnDocuments.Name = "btnDocuments";
            btnDocuments.Padding = new Padding(19, 0, 0, 0);
            btnDocuments.Size = new Size(256, 62);
            btnDocuments.TabIndex = 5;
            btnDocuments.Text = "📄   Documents";
            btnDocuments.TextAlign = ContentAlignment.MiddleLeft;
            btnDocuments.UseVisualStyleBackColor = false;
            btnDocuments.Click += SidebarButton_Click;
            // 
            // btnPictures
            // 
            btnPictures.BackColor = Color.FromArgb(35, 48, 68);
            btnPictures.FlatAppearance.BorderSize = 0;
            btnPictures.FlatStyle = FlatStyle.Flat;
            btnPictures.Font = new Font("Segoe UI", 10F);
            btnPictures.ForeColor = Color.FromArgb(226, 232, 240);
            btnPictures.Location = new Point(13, 332);
            btnPictures.Margin = new Padding(4, 5, 4, 5);
            btnPictures.Name = "btnPictures";
            btnPictures.Padding = new Padding(19, 0, 0, 0);
            btnPictures.Size = new Size(256, 62);
            btnPictures.TabIndex = 6;
            btnPictures.Text = "🖼️   Pictures";
            btnPictures.TextAlign = ContentAlignment.MiddleLeft;
            btnPictures.UseVisualStyleBackColor = false;
            btnPictures.Click += SidebarButton_Click;
            // 
            // btnMusic
            // 
            btnMusic.BackColor = Color.FromArgb(35, 48, 68);
            btnMusic.FlatAppearance.BorderSize = 0;
            btnMusic.FlatStyle = FlatStyle.Flat;
            btnMusic.Font = new Font("Segoe UI", 10F);
            btnMusic.ForeColor = Color.FromArgb(226, 232, 240);
            btnMusic.Location = new Point(13, 400);
            btnMusic.Margin = new Padding(4, 5, 4, 5);
            btnMusic.Name = "btnMusic";
            btnMusic.Padding = new Padding(19, 0, 0, 0);
            btnMusic.Size = new Size(256, 62);
            btnMusic.TabIndex = 7;
            btnMusic.Text = "🎵   Music";
            btnMusic.TextAlign = ContentAlignment.MiddleLeft;
            btnMusic.UseVisualStyleBackColor = false;
            btnMusic.Click += SidebarButton_Click;
            // 
            // btnVideos
            // 
            btnVideos.BackColor = Color.FromArgb(35, 48, 68);
            btnVideos.FlatAppearance.BorderSize = 0;
            btnVideos.FlatStyle = FlatStyle.Flat;
            btnVideos.Font = new Font("Segoe UI", 10F);
            btnVideos.ForeColor = Color.FromArgb(226, 232, 240);
            btnVideos.Location = new Point(13, 468);
            btnVideos.Margin = new Padding(4, 5, 4, 5);
            btnVideos.Name = "btnVideos";
            btnVideos.Padding = new Padding(19, 0, 0, 0);
            btnVideos.Size = new Size(256, 62);
            btnVideos.TabIndex = 8;
            btnVideos.Text = "▶️   Videos";
            btnVideos.TextAlign = ContentAlignment.MiddleLeft;
            btnVideos.UseVisualStyleBackColor = false;
            btnVideos.Click += SidebarButton_Click;
            // 
            // btnLocalDisk
            // 
            btnLocalDisk.BackColor = Color.FromArgb(35, 48, 68);
            btnLocalDisk.FlatAppearance.BorderSize = 0;
            btnLocalDisk.FlatStyle = FlatStyle.Flat;
            btnLocalDisk.Font = new Font("Segoe UI", 10F);
            btnLocalDisk.ForeColor = Color.FromArgb(226, 232, 240);
            btnLocalDisk.Location = new Point(13, 535);
            btnLocalDisk.Margin = new Padding(4, 5, 4, 5);
            btnLocalDisk.Name = "btnLocalDisk";
            btnLocalDisk.Padding = new Padding(19, 0, 0, 0);
            btnLocalDisk.Size = new Size(256, 62);
            btnLocalDisk.TabIndex = 9;
            btnLocalDisk.Text = "💾   Local Disk (C:)";
            btnLocalDisk.TextAlign = ContentAlignment.MiddleLeft;
            btnLocalDisk.UseVisualStyleBackColor = false;
            btnLocalDisk.Click += SidebarButton_Click;
            // 
            // btnRecycleBin
            // 
            btnRecycleBin.BackColor = Color.FromArgb(35, 48, 68);
            btnRecycleBin.FlatAppearance.BorderSize = 0;
            btnRecycleBin.FlatStyle = FlatStyle.Flat;
            btnRecycleBin.Font = new Font("Segoe UI", 10F);
            btnRecycleBin.ForeColor = Color.FromArgb(226, 232, 240);
            btnRecycleBin.Location = new Point(13, 603);
            btnRecycleBin.Margin = new Padding(4, 5, 4, 5);
            btnRecycleBin.Name = "btnRecycleBin";
            btnRecycleBin.Padding = new Padding(19, 0, 0, 0);
            btnRecycleBin.Size = new Size(256, 62);
            btnRecycleBin.TabIndex = 10;
            btnRecycleBin.Text = "🗑️   Temp Folder";
            btnRecycleBin.TextAlign = ContentAlignment.MiddleLeft;
            btnRecycleBin.UseVisualStyleBackColor = false;
            btnRecycleBin.Click += SidebarButton_Click;
            // 
            // lblOperationsTitle
            // 
            lblOperationsTitle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblOperationsTitle.AutoSize = true;
            lblOperationsTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblOperationsTitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblOperationsTitle.Location = new Point(24, 846);
            lblOperationsTitle.Margin = new Padding(4, 0, 4, 0);
            lblOperationsTitle.Name = "lblOperationsTitle";
            lblOperationsTitle.Size = new Size(135, 20);
            lblOperationsTitle.TabIndex = 13;
            lblOperationsTitle.Text = "FILE OPERATIONS";
            // 
            // cmbOperations
            // 
            cmbOperations.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cmbOperations.BackColor = Color.FromArgb(245, 166, 35);
            cmbOperations.Cursor = Cursors.Hand;
            cmbOperations.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOperations.FlatStyle = FlatStyle.Flat;
            cmbOperations.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            cmbOperations.ForeColor = Color.FromArgb(30, 39, 56);
            cmbOperations.FormattingEnabled = true;
            cmbOperations.Items.AddRange(new object[] { "⚡  Select Operation...", "Create File", "Create Folder", "Delete", "Read File", "Write File", "Copy/Move", "Open", "Search Files", "Get Drive Info" });
            cmbOperations.Location = new Point(24, 880);
            cmbOperations.Margin = new Padding(4, 5, 4, 5);
            cmbOperations.Name = "cmbOperations";
            cmbOperations.Size = new Size(236, 31);
            cmbOperations.TabIndex = 11;
            cmbOperations.SelectedIndexChanged += cmbOperations_SelectedIndexChanged;
            // 
            // pnlStatusBar
            // 
            pnlStatusBar.BackColor = Color.FromArgb(228, 235, 245);
            pnlStatusBar.Controls.Add(lblStatusIcon);
            pnlStatusBar.Controls.Add(lblStatusText);
            pnlStatusBar.Controls.Add(lblStatsSummary);
            pnlStatusBar.Controls.Add(lblMutexStatus);
            pnlStatusBar.Controls.Add(lblDiskLabel);
            pnlStatusBar.Controls.Add(picDiskGraphic);
            pnlStatusBar.Controls.Add(lblDiskText);
            pnlStatusBar.Dock = DockStyle.Bottom;
            pnlStatusBar.Location = new Point(0, 1034);
            pnlStatusBar.Margin = new Padding(4, 5, 4, 5);
            pnlStatusBar.Name = "pnlStatusBar";
            pnlStatusBar.Size = new Size(1493, 68);
            pnlStatusBar.TabIndex = 2;
            // 
            // lblStatusIcon
            // 
            lblStatusIcon.BackColor = Color.FromArgb(34, 197, 94);
            lblStatusIcon.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatusIcon.ForeColor = Color.White;
            lblStatusIcon.Location = new Point(21, 14);
            lblStatusIcon.Margin = new Padding(4, 0, 4, 0);
            lblStatusIcon.Name = "lblStatusIcon";
            lblStatusIcon.Size = new Size(35, 40);
            lblStatusIcon.TabIndex = 0;
            lblStatusIcon.Text = "✓";
            lblStatusIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatusText
            // 
            lblStatusText.AutoSize = true;
            lblStatusText.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatusText.ForeColor = Color.FromArgb(30, 41, 59);
            lblStatusText.Location = new Point(67, 22);
            lblStatusText.Margin = new Padding(4, 0, 4, 0);
            lblStatusText.Name = "lblStatusText";
            lblStatusText.Size = new Size(68, 21);
            lblStatusText.TabIndex = 1;
            lblStatusText.Text = "Ready...";
            // 
            // lblStatsSummary
            // 
            lblStatsSummary.AutoSize = true;
            lblStatsSummary.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            lblStatsSummary.ForeColor = Color.FromArgb(30, 41, 59);
            lblStatsSummary.Location = new Point(260, 22);
            lblStatsSummary.Margin = new Padding(4, 0, 4, 0);
            lblStatsSummary.Name = "lblStatsSummary";
            lblStatsSummary.Size = new Size(430, 21);
            lblStatsSummary.TabIndex = 2;
            lblStatsSummary.Text = "📊 Operations: 0  |  Created: 0  |  Deleted: 0  |  Opened: 0";
            // 
            // lblMutexStatus
            // 
            lblMutexStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblMutexStatus.AutoSize = true;
            lblMutexStatus.BackColor = Color.FromArgb(254, 243, 199);
            lblMutexStatus.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblMutexStatus.ForeColor = Color.FromArgb(146, 64, 14);
            lblMutexStatus.Location = new Point(753, 20);
            lblMutexStatus.Margin = new Padding(4, 0, 4, 0);
            lblMutexStatus.Name = "lblMutexStatus";
            lblMutexStatus.Padding = new Padding(8, 3, 8, 3);
            lblMutexStatus.Size = new Size(212, 26);
            lblMutexStatus.TabIndex = 3;
            lblMutexStatus.Text = "🔒 Synchronization: Mutex";
            // 
            // lblDiskLabel
            // 
            lblDiskLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDiskLabel.AutoSize = true;
            lblDiskLabel.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            lblDiskLabel.ForeColor = Color.FromArgb(30, 41, 59);
            lblDiskLabel.Location = new Point(1007, 22);
            lblDiskLabel.Margin = new Padding(4, 0, 4, 0);
            lblDiskLabel.Name = "lblDiskLabel";
            lblDiskLabel.Size = new Size(122, 21);
            lblDiskLabel.TabIndex = 4;
            lblDiskLabel.Text = "💾 Disk Space:";
            // 
            // picDiskGraphic
            // 
            picDiskGraphic.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picDiskGraphic.Cursor = Cursors.Hand;
            picDiskGraphic.Location = new Point(1139, 22);
            picDiskGraphic.Margin = new Padding(4, 5, 4, 5);
            picDiskGraphic.Name = "picDiskGraphic";
            picDiskGraphic.Size = new Size(112, 25);
            picDiskGraphic.TabIndex = 5;
            picDiskGraphic.TabStop = false;
            picDiskGraphic.Click += picDiskGraphic_Click;
            picDiskGraphic.Paint += picDiskGraphic_Paint;
            // 
            // lblDiskText
            // 
            lblDiskText.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDiskText.AutoSize = true;
            lblDiskText.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDiskText.ForeColor = Color.FromArgb(30, 41, 59);
            lblDiskText.Location = new Point(1259, 22);
            lblDiskText.Margin = new Padding(4, 0, 4, 0);
            lblDiskText.Name = "lblDiskText";
            lblDiskText.Size = new Size(166, 20);
            lblDiskText.TabIndex = 6;
            lblDiskText.Text = "68% (68 GB / 100 GB)";
            // 
            // pnlWorkspace
            // 
            pnlWorkspace.BackColor = Color.FromArgb(238, 242, 247);
            pnlWorkspace.Controls.Add(lblPath);
            pnlWorkspace.Controls.Add(btnBackUp);
            pnlWorkspace.Controls.Add(cmbPath);
            pnlWorkspace.Controls.Add(btnBrowse);
            pnlWorkspace.Controls.Add(pnlSearch);
            pnlWorkspace.Controls.Add(pnlFilesCard);
            pnlWorkspace.Controls.Add(pnlDetailsCard);
            pnlWorkspace.Controls.Add(pnlLogCard);
            pnlWorkspace.Controls.Add(pnlCurrentOpCard);
            pnlWorkspace.Dock = DockStyle.Fill;
            pnlWorkspace.Location = new Point(287, 58);
            pnlWorkspace.Margin = new Padding(4, 5, 4, 5);
            pnlWorkspace.Name = "pnlWorkspace";
            pnlWorkspace.Size = new Size(1206, 976);
            pnlWorkspace.TabIndex = 3;
            // 
            // lblPath
            // 
            lblPath.AutoSize = true;
            lblPath.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPath.ForeColor = Color.FromArgb(30, 41, 59);
            lblPath.Location = new Point(24, 32);
            lblPath.Margin = new Padding(4, 0, 4, 0);
            lblPath.Name = "lblPath";
            lblPath.Size = new Size(51, 23);
            lblPath.TabIndex = 0;
            lblPath.Text = "Path:";
            // 
            // btnBackUp
            // 
            btnBackUp.BackColor = Color.White;
            btnBackUp.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBackUp.FlatStyle = FlatStyle.Flat;
            btnBackUp.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBackUp.ForeColor = Color.FromArgb(30, 41, 59);
            btnBackUp.Location = new Point(88, 25);
            btnBackUp.Margin = new Padding(4, 5, 4, 5);
            btnBackUp.Name = "btnBackUp";
            btnBackUp.Size = new Size(45, 45);
            btnBackUp.TabIndex = 8;
            btnBackUp.Text = "⬆";
            btnBackUp.UseVisualStyleBackColor = false;
            btnBackUp.Click += btnBackUp_Click;
            // 
            // cmbPath
            // 
            cmbPath.Font = new Font("Segoe UI", 9.75F);
            cmbPath.FormattingEnabled = true;
            cmbPath.Location = new Point(141, 26);
            cmbPath.Margin = new Padding(4, 5, 4, 5);
            cmbPath.Name = "cmbPath";
            cmbPath.Size = new Size(457, 29);
            cmbPath.TabIndex = 1;
            cmbPath.KeyDown += cmbPath_KeyDown;
            // 
            // btnBrowse
            // 
            btnBrowse.BackColor = Color.White;
            btnBrowse.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBrowse.FlatStyle = FlatStyle.Flat;
            btnBrowse.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBrowse.ForeColor = Color.FromArgb(30, 41, 59);
            btnBrowse.Location = new Point(611, 25);
            btnBrowse.Margin = new Padding(4, 5, 4, 5);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(149, 45);
            btnBrowse.TabIndex = 2;
            btnBrowse.Text = "📁 Browse...";
            btnBrowse.UseVisualStyleBackColor = false;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // pnlSearch
            // 
            pnlSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlSearch.BackColor = Color.White;
            pnlSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(btnSearch);
            pnlSearch.Location = new Point(779, 25);
            pnlSearch.Margin = new Padding(4, 5, 4, 5);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(402, 44);
            pnlSearch.TabIndex = 3;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 9.75F);
            txtSearch.ForeColor = Color.FromArgb(100, 116, 139);
            txtSearch.Location = new Point(13, 8);
            txtSearch.Margin = new Padding(4, 5, 4, 5);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(333, 22);
            txtSearch.TabIndex = 0;
            txtSearch.Text = "Search files...";
            txtSearch.Enter += txtSearch_Enter;
            txtSearch.KeyDown += txtSearch_KeyDown;
            txtSearch.Leave += txtSearch_Leave;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(241, 245, 249);
            btnSearch.Dock = DockStyle.Right;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.5F);
            btnSearch.Location = new Point(352, 0);
            btnSearch.Margin = new Padding(4, 5, 4, 5);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(48, 42);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "🔍";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // pnlFilesCard
            // 
            pnlFilesCard.BackColor = Color.White;
            pnlFilesCard.BorderStyle = BorderStyle.FixedSingle;
            pnlFilesCard.Controls.Add(lvFiles);
            pnlFilesCard.Controls.Add(pnlFilesHeader);
            pnlFilesCard.Location = new Point(24, 92);
            pnlFilesCard.Margin = new Padding(4, 5, 4, 5);
            pnlFilesCard.Name = "pnlFilesCard";
            pnlFilesCard.Size = new Size(762, 580);
            pnlFilesCard.TabIndex = 4;
            // 
            // lvFiles
            // 
            lvFiles.BorderStyle = BorderStyle.None;
            lvFiles.Columns.AddRange(new ColumnHeader[] { colName, colType, colSize, colModified });
            lvFiles.Dock = DockStyle.Fill;
            lvFiles.Font = new Font("Segoe UI", 9.5F);
            lvFiles.FullRowSelect = true;
            lvFiles.Location = new Point(0, 62);
            lvFiles.Margin = new Padding(4, 5, 4, 5);
            lvFiles.Name = "lvFiles";
            lvFiles.Size = new Size(760, 516);
            lvFiles.TabIndex = 1;
            lvFiles.UseCompatibleStateImageBehavior = false;
            lvFiles.View = View.Details;
            lvFiles.SelectedIndexChanged += lvFiles_SelectedIndexChanged;
            lvFiles.DoubleClick += lvFiles_DoubleClick;
            // 
            // colName
            // 
            colName.Text = "Name";
            colName.Width = 185;
            // 
            // colType
            // 
            colType.Text = "Type";
            colType.Width = 145;
            // 
            // colSize
            // 
            colSize.Text = "Size";
            colSize.Width = 80;
            // 
            // colModified
            // 
            colModified.Text = "Modified Date";
            colModified.Width = 155;
            // 
            // pnlFilesHeader
            // 
            pnlFilesHeader.BackColor = Color.FromArgb(226, 234, 245);
            pnlFilesHeader.Controls.Add(lblFolderHeader);
            pnlFilesHeader.Controls.Add(btnGridView);
            pnlFilesHeader.Controls.Add(btnListView);
            pnlFilesHeader.Dock = DockStyle.Top;
            pnlFilesHeader.Location = new Point(0, 0);
            pnlFilesHeader.Margin = new Padding(4, 5, 4, 5);
            pnlFilesHeader.Name = "pnlFilesHeader";
            pnlFilesHeader.Size = new Size(760, 62);
            pnlFilesHeader.TabIndex = 0;
            // 
            // lblFolderHeader
            // 
            lblFolderHeader.AutoSize = true;
            lblFolderHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFolderHeader.ForeColor = Color.FromArgb(30, 41, 59);
            lblFolderHeader.Location = new Point(19, 15);
            lblFolderHeader.Margin = new Padding(4, 0, 4, 0);
            lblFolderHeader.Name = "lblFolderHeader";
            lblFolderHeader.Size = new Size(144, 25);
            lblFolderHeader.TabIndex = 0;
            lblFolderHeader.Text = "📁  Documents";
            // 
            // btnGridView
            // 
            btnGridView.BackColor = Color.White;
            btnGridView.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnGridView.FlatStyle = FlatStyle.Flat;
            btnGridView.Font = new Font("Segoe UI", 10F);
            btnGridView.ForeColor = Color.FromArgb(51, 65, 85);
            btnGridView.Location = new Point(661, 9);
            btnGridView.Margin = new Padding(4, 5, 4, 5);
            btnGridView.Name = "btnGridView";
            btnGridView.Size = new Size(40, 43);
            btnGridView.TabIndex = 1;
            btnGridView.Text = "⊞";
            btnGridView.UseVisualStyleBackColor = false;
            btnGridView.Click += btnGridView_Click;
            // 
            // btnListView
            // 
            btnListView.BackColor = Color.FromArgb(37, 99, 235);
            btnListView.FlatAppearance.BorderSize = 0;
            btnListView.FlatStyle = FlatStyle.Flat;
            btnListView.Font = new Font("Segoe UI", 10F);
            btnListView.ForeColor = Color.White;
            btnListView.Location = new Point(707, 9);
            btnListView.Margin = new Padding(4, 5, 4, 5);
            btnListView.Name = "btnListView";
            btnListView.Size = new Size(40, 43);
            btnListView.TabIndex = 2;
            btnListView.Text = "☰";
            btnListView.UseVisualStyleBackColor = false;
            btnListView.Click += btnListView_Click;
            // 
            // pnlDetailsCard
            // 
            pnlDetailsCard.BackColor = Color.White;
            pnlDetailsCard.BorderStyle = BorderStyle.FixedSingle;
            pnlDetailsCard.Controls.Add(pnlDetailsHeader);
            pnlDetailsCard.Controls.Add(picDetailIcon);
            pnlDetailsCard.Controls.Add(lblDetailName);
            pnlDetailsCard.Controls.Add(lblDetailType);
            pnlDetailsCard.Controls.Add(lblSizeTitle);
            pnlDetailsCard.Controls.Add(lblSizeValue);
            pnlDetailsCard.Controls.Add(lblLocTitle);
            pnlDetailsCard.Controls.Add(lblLocValue);
            pnlDetailsCard.Controls.Add(lblModTitle);
            pnlDetailsCard.Controls.Add(lblModValue);
            pnlDetailsCard.Controls.Add(lblCreatedTitle);
            pnlDetailsCard.Controls.Add(lblCreatedValue);
            pnlDetailsCard.Controls.Add(lblAttrTitle);
            pnlDetailsCard.Controls.Add(lblAttrValue);
            pnlDetailsCard.Location = new Point(805, 92);
            pnlDetailsCard.Margin = new Padding(4, 5, 4, 5);
            pnlDetailsCard.Name = "pnlDetailsCard";
            pnlDetailsCard.Size = new Size(377, 580);
            pnlDetailsCard.TabIndex = 5;
            // 
            // pnlDetailsHeader
            // 
            pnlDetailsHeader.BackColor = Color.FromArgb(35, 48, 68);
            pnlDetailsHeader.Controls.Add(lblDetailsHeader);
            pnlDetailsHeader.Dock = DockStyle.Top;
            pnlDetailsHeader.Location = new Point(0, 0);
            pnlDetailsHeader.Margin = new Padding(4, 5, 4, 5);
            pnlDetailsHeader.Name = "pnlDetailsHeader";
            pnlDetailsHeader.Size = new Size(375, 62);
            pnlDetailsHeader.TabIndex = 0;
            // 
            // lblDetailsHeader
            // 
            lblDetailsHeader.AutoSize = true;
            lblDetailsHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDetailsHeader.ForeColor = Color.White;
            lblDetailsHeader.Location = new Point(19, 15);
            lblDetailsHeader.Margin = new Padding(4, 0, 4, 0);
            lblDetailsHeader.Name = "lblDetailsHeader";
            lblDetailsHeader.Size = new Size(136, 25);
            lblDetailsHeader.TabIndex = 0;
            lblDetailsHeader.Text = "ⓘ   File Details";
            // 
            // picDetailIcon
            // 
            picDetailIcon.BackColor = Color.Transparent;
            picDetailIcon.Location = new Point(27, 86);
            picDetailIcon.Margin = new Padding(4, 5, 4, 5);
            picDetailIcon.Name = "picDetailIcon";
            picDetailIcon.Size = new Size(77, 108);
            picDetailIcon.TabIndex = 1;
            picDetailIcon.TabStop = false;
            picDetailIcon.Paint += picDetailIcon_Paint;
            // 
            // lblDetailName
            // 
            lblDetailName.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblDetailName.ForeColor = Color.FromArgb(15, 23, 42);
            lblDetailName.Location = new Point(117, 98);
            lblDetailName.Margin = new Padding(4, 0, 4, 0);
            lblDetailName.Name = "lblDetailName";
            lblDetailName.Size = new Size(243, 40);
            lblDetailName.TabIndex = 2;
            lblDetailName.Text = "Select an item";
            // 
            // lblDetailType
            // 
            lblDetailType.AutoSize = true;
            lblDetailType.Font = new Font("Segoe UI", 9.5F);
            lblDetailType.ForeColor = Color.FromArgb(71, 85, 105);
            lblDetailType.Location = new Point(120, 145);
            lblDetailType.Margin = new Padding(4, 0, 4, 0);
            lblDetailType.Name = "lblDetailType";
            lblDetailType.Size = new Size(126, 21);
            lblDetailType.TabIndex = 3;
            lblDetailType.Text = "No item selected";
            // 
            // lblSizeTitle
            // 
            lblSizeTitle.AutoSize = true;
            lblSizeTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSizeTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblSizeTitle.Location = new Point(21, 234);
            lblSizeTitle.Margin = new Padding(4, 0, 4, 0);
            lblSizeTitle.Name = "lblSizeTitle";
            lblSizeTitle.Size = new Size(45, 21);
            lblSizeTitle.TabIndex = 4;
            lblSizeTitle.Text = "Size:";
            // 
            // lblSizeValue
            // 
            lblSizeValue.AutoSize = true;
            lblSizeValue.Font = new Font("Segoe UI", 9.25F);
            lblSizeValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblSizeValue.Location = new Point(128, 234);
            lblSizeValue.Margin = new Padding(4, 0, 4, 0);
            lblSizeValue.Name = "lblSizeValue";
            lblSizeValue.Size = new Size(16, 21);
            lblSizeValue.TabIndex = 5;
            lblSizeValue.Text = "-";
            // 
            // lblLocTitle
            // 
            lblLocTitle.AutoSize = true;
            lblLocTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblLocTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblLocTitle.Location = new Point(21, 286);
            lblLocTitle.Margin = new Padding(4, 0, 4, 0);
            lblLocTitle.Name = "lblLocTitle";
            lblLocTitle.Size = new Size(80, 21);
            lblLocTitle.TabIndex = 6;
            lblLocTitle.Text = "Location:";
            // 
            // lblLocValue
            // 
            lblLocValue.Font = new Font("Segoe UI", 8.5F);
            lblLocValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblLocValue.Location = new Point(128, 286);
            lblLocValue.Margin = new Padding(4, 0, 4, 0);
            lblLocValue.Name = "lblLocValue";
            lblLocValue.Size = new Size(235, 58);
            lblLocValue.TabIndex = 7;
            lblLocValue.Text = "-";
            // 
            // lblModTitle
            // 
            lblModTitle.AutoSize = true;
            lblModTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblModTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblModTitle.Location = new Point(21, 357);
            lblModTitle.Margin = new Padding(4, 0, 4, 0);
            lblModTitle.Name = "lblModTitle";
            lblModTitle.Size = new Size(84, 21);
            lblModTitle.TabIndex = 8;
            lblModTitle.Text = "Modified:";
            // 
            // lblModValue
            // 
            lblModValue.AutoSize = true;
            lblModValue.Font = new Font("Segoe UI", 9.25F);
            lblModValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblModValue.Location = new Point(128, 357);
            lblModValue.Margin = new Padding(4, 0, 4, 0);
            lblModValue.Name = "lblModValue";
            lblModValue.Size = new Size(16, 21);
            lblModValue.TabIndex = 9;
            lblModValue.Text = "-";
            // 
            // lblCreatedTitle
            // 
            lblCreatedTitle.AutoSize = true;
            lblCreatedTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCreatedTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblCreatedTitle.Location = new Point(21, 412);
            lblCreatedTitle.Margin = new Padding(4, 0, 4, 0);
            lblCreatedTitle.Name = "lblCreatedTitle";
            lblCreatedTitle.Size = new Size(73, 21);
            lblCreatedTitle.TabIndex = 10;
            lblCreatedTitle.Text = "Created:";
            // 
            // lblCreatedValue
            // 
            lblCreatedValue.AutoSize = true;
            lblCreatedValue.Font = new Font("Segoe UI", 9.25F);
            lblCreatedValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblCreatedValue.Location = new Point(128, 412);
            lblCreatedValue.Margin = new Padding(4, 0, 4, 0);
            lblCreatedValue.Name = "lblCreatedValue";
            lblCreatedValue.Size = new Size(16, 21);
            lblCreatedValue.TabIndex = 11;
            lblCreatedValue.Text = "-";
            // 
            // lblAttrTitle
            // 
            lblAttrTitle.AutoSize = true;
            lblAttrTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAttrTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblAttrTitle.Location = new Point(21, 468);
            lblAttrTitle.Margin = new Padding(4, 0, 4, 0);
            lblAttrTitle.Name = "lblAttrTitle";
            lblAttrTitle.Size = new Size(90, 21);
            lblAttrTitle.TabIndex = 12;
            lblAttrTitle.Text = "Attributes:";
            // 
            // lblAttrValue
            // 
            lblAttrValue.AutoSize = true;
            lblAttrValue.Font = new Font("Segoe UI", 9.25F);
            lblAttrValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblAttrValue.Location = new Point(128, 468);
            lblAttrValue.Margin = new Padding(4, 0, 4, 0);
            lblAttrValue.Name = "lblAttrValue";
            lblAttrValue.Size = new Size(16, 21);
            lblAttrValue.TabIndex = 13;
            lblAttrValue.Text = "-";
            // 
            // pnlLogCard
            // 
            pnlLogCard.BackColor = Color.White;
            pnlLogCard.BorderStyle = BorderStyle.FixedSingle;
            pnlLogCard.Controls.Add(lvOperationsLog);
            pnlLogCard.Controls.Add(pnlLogHeader);
            pnlLogCard.Location = new Point(24, 695);
            pnlLogCard.Margin = new Padding(4, 5, 4, 5);
            pnlLogCard.Name = "pnlLogCard";
            pnlLogCard.Size = new Size(762, 264);
            pnlLogCard.TabIndex = 6;
            // 
            // lvOperationsLog
            // 
            lvOperationsLog.BorderStyle = BorderStyle.None;
            lvOperationsLog.Columns.AddRange(new ColumnHeader[] { colLogTime, colLogAction });
            lvOperationsLog.Dock = DockStyle.Fill;
            lvOperationsLog.Font = new Font("Segoe UI", 9F);
            lvOperationsLog.FullRowSelect = true;
            lvOperationsLog.HeaderStyle = ColumnHeaderStyle.None;
            lvOperationsLog.Items.AddRange(new ListViewItem[] { listViewItem1 });
            lvOperationsLog.Location = new Point(0, 58);
            lvOperationsLog.Margin = new Padding(4, 5, 4, 5);
            lvOperationsLog.Name = "lvOperationsLog";
            lvOperationsLog.Size = new Size(760, 204);
            lvOperationsLog.TabIndex = 1;
            lvOperationsLog.UseCompatibleStateImageBehavior = false;
            lvOperationsLog.View = View.Details;
            // 
            // colLogTime
            // 
            colLogTime.Text = "Time & Thread";
            colLogTime.Width = 175;
            // 
            // colLogAction
            // 
            colLogAction.Text = "Action";
            colLogAction.Width = 385;
            // 
            // pnlLogHeader
            // 
            pnlLogHeader.BackColor = Color.FromArgb(35, 48, 68);
            pnlLogHeader.Controls.Add(lblLogHeader);
            pnlLogHeader.Controls.Add(btnClearLog);
            pnlLogHeader.Dock = DockStyle.Top;
            pnlLogHeader.Location = new Point(0, 0);
            pnlLogHeader.Margin = new Padding(4, 5, 4, 5);
            pnlLogHeader.Name = "pnlLogHeader";
            pnlLogHeader.Size = new Size(760, 58);
            pnlLogHeader.TabIndex = 0;
            // 
            // lblLogHeader
            // 
            lblLogHeader.AutoSize = true;
            lblLogHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblLogHeader.ForeColor = Color.White;
            lblLogHeader.Location = new Point(19, 14);
            lblLogHeader.Margin = new Padding(4, 0, 4, 0);
            lblLogHeader.Name = "lblLogHeader";
            lblLogHeader.Size = new Size(179, 25);
            lblLogHeader.TabIndex = 0;
            lblLogHeader.Text = "📋   Operations Log";
            // 
            // btnClearLog
            // 
            btnClearLog.BackColor = Color.FromArgb(226, 232, 240);
            btnClearLog.FlatAppearance.BorderSize = 0;
            btnClearLog.FlatStyle = FlatStyle.Flat;
            btnClearLog.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnClearLog.ForeColor = Color.FromArgb(30, 41, 59);
            btnClearLog.Location = new Point(624, 9);
            btnClearLog.Margin = new Padding(4, 5, 4, 5);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Size = new Size(120, 40);
            btnClearLog.TabIndex = 1;
            btnClearLog.Text = "🗑️ Clear Log";
            btnClearLog.UseVisualStyleBackColor = false;
            btnClearLog.Click += btnClearLog_Click;
            // 
            // pnlCurrentOpCard
            // 
            pnlCurrentOpCard.BackColor = Color.White;
            pnlCurrentOpCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCurrentOpCard.Controls.Add(pnlCurrentOpHeader);
            pnlCurrentOpCard.Controls.Add(lblOpTitle);
            pnlCurrentOpCard.Controls.Add(prgOperation);
            pnlCurrentOpCard.Controls.Add(lblOpPercent);
            pnlCurrentOpCard.Controls.Add(lblOpTimer);
            pnlCurrentOpCard.Controls.Add(btnCancelOp);
            pnlCurrentOpCard.Location = new Point(805, 695);
            pnlCurrentOpCard.Margin = new Padding(4, 5, 4, 5);
            pnlCurrentOpCard.Name = "pnlCurrentOpCard";
            pnlCurrentOpCard.Size = new Size(377, 264);
            pnlCurrentOpCard.TabIndex = 7;
            // 
            // pnlCurrentOpHeader
            // 
            pnlCurrentOpHeader.BackColor = Color.FromArgb(35, 48, 68);
            pnlCurrentOpHeader.Controls.Add(lblCurrentOpHeader);
            pnlCurrentOpHeader.Dock = DockStyle.Top;
            pnlCurrentOpHeader.Location = new Point(0, 0);
            pnlCurrentOpHeader.Margin = new Padding(4, 5, 4, 5);
            pnlCurrentOpHeader.Name = "pnlCurrentOpHeader";
            pnlCurrentOpHeader.Size = new Size(375, 58);
            pnlCurrentOpHeader.TabIndex = 0;
            // 
            // lblCurrentOpHeader
            // 
            lblCurrentOpHeader.AutoSize = true;
            lblCurrentOpHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCurrentOpHeader.ForeColor = Color.White;
            lblCurrentOpHeader.Location = new Point(19, 14);
            lblCurrentOpHeader.Margin = new Padding(4, 0, 4, 0);
            lblCurrentOpHeader.Name = "lblCurrentOpHeader";
            lblCurrentOpHeader.Size = new Size(206, 25);
            lblCurrentOpHeader.TabIndex = 0;
            lblCurrentOpHeader.Text = "⚡   Current Operation";
            // 
            // lblOpTitle
            // 
            lblOpTitle.AutoSize = true;
            lblOpTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblOpTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblOpTitle.Location = new Point(21, 80);
            lblOpTitle.Margin = new Padding(4, 0, 4, 0);
            lblOpTitle.Name = "lblOpTitle";
            lblOpTitle.Size = new Size(168, 23);
            lblOpTitle.TabIndex = 1;
            lblOpTitle.Text = "Idle — Waiting task";
            // 
            // prgOperation
            // 
            prgOperation.Location = new Point(21, 123);
            prgOperation.Margin = new Padding(4, 5, 4, 5);
            prgOperation.Name = "prgOperation";
            prgOperation.Size = new Size(273, 25);
            prgOperation.Style = ProgressBarStyle.Continuous;
            prgOperation.TabIndex = 2;
            // 
            // lblOpPercent
            // 
            lblOpPercent.AutoSize = true;
            lblOpPercent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOpPercent.ForeColor = Color.FromArgb(15, 23, 42);
            lblOpPercent.Location = new Point(304, 120);
            lblOpPercent.Margin = new Padding(4, 0, 4, 0);
            lblOpPercent.Name = "lblOpPercent";
            lblOpPercent.Size = new Size(35, 23);
            lblOpPercent.TabIndex = 3;
            lblOpPercent.Text = "0%";
            // 
            // lblOpTimer
            // 
            lblOpTimer.AutoSize = true;
            lblOpTimer.Font = new Font("Segoe UI", 9.25F);
            lblOpTimer.ForeColor = Color.FromArgb(51, 65, 85);
            lblOpTimer.Location = new Point(21, 166);
            lblOpTimer.Margin = new Padding(4, 0, 4, 0);
            lblOpTimer.Name = "lblOpTimer";
            lblOpTimer.Size = new Size(179, 21);
            lblOpTimer.TabIndex = 4;
            lblOpTimer.Text = "🔄  Running in: Main-UI";
            // 
            // btnCancelOp
            // 
            btnCancelOp.BackColor = Color.White;
            btnCancelOp.Enabled = false;
            btnCancelOp.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancelOp.FlatStyle = FlatStyle.Flat;
            btnCancelOp.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancelOp.ForeColor = Color.FromArgb(220, 38, 38);
            btnCancelOp.Location = new Point(233, 200);
            btnCancelOp.Margin = new Padding(4, 5, 4, 5);
            btnCancelOp.Name = "btnCancelOp";
            btnCancelOp.Size = new Size(120, 46);
            btnCancelOp.TabIndex = 5;
            btnCancelOp.Text = "✕  Cancel";
            btnCancelOp.UseVisualStyleBackColor = false;
            btnCancelOp.Click += btnCancelOp_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1493, 1102);
            Controls.Add(pnlWorkspace);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlStatusBar);
            Controls.Add(pnlTitleBar);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "File & Folder Manager";
            Load += Form1_Load;
            pnlTitleBar.ResumeLayout(false);
            pnlTitleBar.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picBrandLogo).EndInit();
            pnlStatusBar.ResumeLayout(false);
            pnlStatusBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picDiskGraphic).EndInit();
            pnlWorkspace.ResumeLayout(false);
            pnlWorkspace.PerformLayout();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            pnlFilesCard.ResumeLayout(false);
            pnlFilesHeader.ResumeLayout(false);
            pnlFilesHeader.PerformLayout();
            pnlDetailsCard.ResumeLayout(false);
            pnlDetailsCard.PerformLayout();
            pnlDetailsHeader.ResumeLayout(false);
            pnlDetailsHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picDetailIcon).EndInit();
            pnlLogCard.ResumeLayout(false);
            pnlLogHeader.ResumeLayout(false);
            pnlLogHeader.PerformLayout();
            pnlCurrentOpCard.ResumeLayout(false);
            pnlCurrentOpCard.PerformLayout();
            pnlCurrentOpHeader.ResumeLayout(false);
            pnlCurrentOpHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTitleBar;
        private System.Windows.Forms.Label lblAppIcon;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button btnMaximize;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.PictureBox picBrandLogo;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Panel pnlActiveNav;
        private System.Windows.Forms.Button btnThisPC;
        private System.Windows.Forms.Button btnDesktop;
        private System.Windows.Forms.Button btnDocuments;
        private System.Windows.Forms.Button btnPictures;
        private System.Windows.Forms.Button btnMusic;
        private System.Windows.Forms.Button btnVideos;
        private System.Windows.Forms.Button btnLocalDisk;
        private System.Windows.Forms.Button btnRecycleBin;
        private System.Windows.Forms.Label lblOperationsTitle;
        private System.Windows.Forms.ComboBox cmbOperations;
        private System.Windows.Forms.Panel pnlStatusBar;
        private System.Windows.Forms.Label lblStatusIcon;
        private System.Windows.Forms.Label lblStatusText;
        private System.Windows.Forms.Label lblStatsSummary;
        private System.Windows.Forms.Label lblMutexStatus;
        private System.Windows.Forms.Label lblDiskLabel;
        private System.Windows.Forms.PictureBox picDiskGraphic;
        private System.Windows.Forms.Label lblDiskText;
        private System.Windows.Forms.Panel pnlWorkspace;
        private System.Windows.Forms.Label lblPath;
        private System.Windows.Forms.Button btnBackUp;
        private System.Windows.Forms.ComboBox cmbPath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Panel pnlFilesCard;
        private System.Windows.Forms.Panel pnlFilesHeader;
        private System.Windows.Forms.Label lblFolderHeader;
        private System.Windows.Forms.Button btnGridView;
        private System.Windows.Forms.Button btnListView;
        private System.Windows.Forms.ListView lvFiles;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colType;
        private System.Windows.Forms.ColumnHeader colSize;
        private System.Windows.Forms.ColumnHeader colModified;
        private System.Windows.Forms.Panel pnlDetailsCard;
        private System.Windows.Forms.Panel pnlDetailsHeader;
        private System.Windows.Forms.Label lblDetailsHeader;
        private System.Windows.Forms.PictureBox picDetailIcon;
        private System.Windows.Forms.Label lblDetailName;
        private System.Windows.Forms.Label lblDetailType;
        private System.Windows.Forms.Label lblSizeTitle;
        private System.Windows.Forms.Label lblSizeValue;
        private System.Windows.Forms.Label lblLocTitle;
        private System.Windows.Forms.Label lblLocValue;
        private System.Windows.Forms.Label lblModTitle;
        private System.Windows.Forms.Label lblModValue;
        private System.Windows.Forms.Label lblCreatedTitle;
        private System.Windows.Forms.Label lblCreatedValue;
        private System.Windows.Forms.Label lblAttrTitle;
        private System.Windows.Forms.Label lblAttrValue;
        private System.Windows.Forms.Panel pnlLogCard;
        private System.Windows.Forms.Panel pnlLogHeader;
        private System.Windows.Forms.Label lblLogHeader;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.ListView lvOperationsLog;
        private System.Windows.Forms.ColumnHeader colLogTime;
        private System.Windows.Forms.ColumnHeader colLogAction;
        private System.Windows.Forms.Panel pnlCurrentOpCard;
        private System.Windows.Forms.Panel pnlCurrentOpHeader;
        private System.Windows.Forms.Label lblCurrentOpHeader;
        private System.Windows.Forms.Label lblOpTitle;
        private System.Windows.Forms.ProgressBar prgOperation;
        private System.Windows.Forms.Label lblOpPercent;
        private System.Windows.Forms.Label lblOpTimer;
        private System.Windows.Forms.Button btnCancelOp;
    }
}