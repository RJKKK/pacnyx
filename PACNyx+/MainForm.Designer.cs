namespace PACNyx_
{
	// Token: 0x02000015 RID: 21
	public partial class MainForm : global::System.Windows.Forms.Form
	{
		// Token: 0x0600016F RID: 367 RVA: 0x00011CD2 File Offset: 0x0000FED2
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00011CF4 File Offset: 0x0000FEF4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::PACNyx_.MainForm));
			this.splitContainer1 = new global::System.Windows.Forms.SplitContainer();
			this.FileToolStrip = new global::System.Windows.Forms.ToolStrip();
			this.SelectFolderButton = new global::System.Windows.Forms.ToolStripButton();
			this.RefreshFolderButton = new global::System.Windows.Forms.ToolStripButton();
			this.FolderLabel = new global::System.Windows.Forms.ToolStripLabel();
			this.FileTreeView = new global::System.Windows.Forms.TreeView();
			this.TreeContextMenu = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.extractFileToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.MainTabControl = new global::System.Windows.Forms.TabControl();
			this.tabMenuStrip = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.closeTabToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.closeAllTabsToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.MainMenu = new global::System.Windows.Forms.MenuStrip();
			this.fileToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.newToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.iMGToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.dATToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.pACToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.openToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.saveToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.saveAsToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.exitToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.languageToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.englishToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.nihongoToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.FolderBrowser = new global::System.Windows.Forms.FolderBrowserDialog();
			this.openFileDialog1 = new global::System.Windows.Forms.OpenFileDialog();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			this.FileToolStrip.SuspendLayout();
			this.TreeContextMenu.SuspendLayout();
			this.tabMenuStrip.SuspendLayout();
			this.MainMenu.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.splitContainer1, "splitContainer1");
			this.splitContainer1.FixedPanel = global::System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.FileToolStrip);
			this.splitContainer1.Panel1.Controls.Add(this.FileTreeView);
			this.splitContainer1.Panel2.Controls.Add(this.MainTabControl);
			this.splitContainer1.Panel2.Controls.Add(this.MainMenu);
			this.FileToolStrip.GripStyle = global::System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.FileToolStrip.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.SelectFolderButton,
				this.RefreshFolderButton,
				this.FolderLabel
			});
			componentResourceManager.ApplyResources(this.FileToolStrip, "FileToolStrip");
			this.FileToolStrip.Name = "FileToolStrip";
			this.FileToolStrip.RenderMode = global::System.Windows.Forms.ToolStripRenderMode.System;
			this.SelectFolderButton.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			componentResourceManager.ApplyResources(this.SelectFolderButton, "SelectFolderButton");
			this.SelectFolderButton.Name = "SelectFolderButton";
			this.SelectFolderButton.Click += new global::System.EventHandler(this.SelectFolderButton_Click);
			this.RefreshFolderButton.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			componentResourceManager.ApplyResources(this.RefreshFolderButton, "RefreshFolderButton");
			this.RefreshFolderButton.Name = "RefreshFolderButton";
			this.RefreshFolderButton.Click += new global::System.EventHandler(this.RefreshFolderButton_Click);
			this.FolderLabel.AutoToolTip = true;
			this.FolderLabel.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			componentResourceManager.ApplyResources(this.FolderLabel, "FolderLabel");
			this.FolderLabel.Name = "FolderLabel";
			componentResourceManager.ApplyResources(this.FileTreeView, "FileTreeView");
			this.FileTreeView.ContextMenuStrip = this.TreeContextMenu;
			this.FileTreeView.HideSelection = false;
			this.FileTreeView.Name = "FileTreeView";
			this.FileTreeView.NodeMouseDoubleClick += new global::System.Windows.Forms.TreeNodeMouseClickEventHandler(this.FileTreeView_NodeMouseDoubleClick);
			this.TreeContextMenu.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.extractFileToolStripMenuItem
			});
			this.TreeContextMenu.Name = "TreeContextMenu";
			this.TreeContextMenu.RenderMode = global::System.Windows.Forms.ToolStripRenderMode.System;
			this.TreeContextMenu.ShowImageMargin = false;
			componentResourceManager.ApplyResources(this.TreeContextMenu, "TreeContextMenu");
			this.TreeContextMenu.Opening += new global::System.ComponentModel.CancelEventHandler(this.TreeContextMenu_Opening);
			this.extractFileToolStripMenuItem.Name = "extractFileToolStripMenuItem";
			componentResourceManager.ApplyResources(this.extractFileToolStripMenuItem, "extractFileToolStripMenuItem");
			this.extractFileToolStripMenuItem.Click += new global::System.EventHandler(this.extractFileToolStripMenuItem_Click);
			componentResourceManager.ApplyResources(this.MainTabControl, "MainTabControl");
			this.MainTabControl.ContextMenuStrip = this.tabMenuStrip;
			this.MainTabControl.Name = "MainTabControl";
			this.MainTabControl.SelectedIndex = 0;
			this.MainTabControl.ControlAdded += new global::System.Windows.Forms.ControlEventHandler(this.MainTabControl_ControlAdded);
			this.MainTabControl.SelectedIndexChanged += new global::System.EventHandler(this.MainTabControl_SelectedIndexChanged);
			this.MainTabControl.ControlRemoved += new global::System.Windows.Forms.ControlEventHandler(this.MainTabControl_ControlRemoved);
			this.tabMenuStrip.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.closeTabToolStripMenuItem,
				this.closeAllTabsToolStripMenuItem
			});
			this.tabMenuStrip.Name = "tabMenuStrip";
			this.tabMenuStrip.RenderMode = global::System.Windows.Forms.ToolStripRenderMode.System;
			this.tabMenuStrip.ShowImageMargin = false;
			componentResourceManager.ApplyResources(this.tabMenuStrip, "tabMenuStrip");
			this.tabMenuStrip.Opening += new global::System.ComponentModel.CancelEventHandler(this.tabMenuStrip_Opening);
			this.closeTabToolStripMenuItem.Name = "closeTabToolStripMenuItem";
			componentResourceManager.ApplyResources(this.closeTabToolStripMenuItem, "closeTabToolStripMenuItem");
			this.closeTabToolStripMenuItem.Click += new global::System.EventHandler(this.closeTabToolStripMenuItem_Click);
			this.closeAllTabsToolStripMenuItem.Name = "closeAllTabsToolStripMenuItem";
			componentResourceManager.ApplyResources(this.closeAllTabsToolStripMenuItem, "closeAllTabsToolStripMenuItem");
			this.closeAllTabsToolStripMenuItem.Click += new global::System.EventHandler(this.closeAllTabsToolStripMenuItem_Click);
			this.MainMenu.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.fileToolStripMenuItem,
				this.languageToolStripMenuItem
			});
			componentResourceManager.ApplyResources(this.MainMenu, "MainMenu");
			this.MainMenu.Name = "MainMenu";
			this.MainMenu.RenderMode = global::System.Windows.Forms.ToolStripRenderMode.System;
			this.fileToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.newToolStripMenuItem,
				this.openToolStripMenuItem,
				this.saveToolStripMenuItem,
				this.saveAsToolStripMenuItem,
				this.exitToolStripMenuItem
			});
			this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
			componentResourceManager.ApplyResources(this.fileToolStripMenuItem, "fileToolStripMenuItem");
			this.newToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.iMGToolStripMenuItem,
				this.dATToolStripMenuItem,
				this.pACToolStripMenuItem
			});
			this.newToolStripMenuItem.Name = "newToolStripMenuItem";
			componentResourceManager.ApplyResources(this.newToolStripMenuItem, "newToolStripMenuItem");
			this.iMGToolStripMenuItem.Name = "iMGToolStripMenuItem";
			componentResourceManager.ApplyResources(this.iMGToolStripMenuItem, "iMGToolStripMenuItem");
			this.iMGToolStripMenuItem.Click += new global::System.EventHandler(this.NewIMGToolStripMenuItem_Click);
			componentResourceManager.ApplyResources(this.dATToolStripMenuItem, "dATToolStripMenuItem");
			this.dATToolStripMenuItem.Name = "dATToolStripMenuItem";
			this.dATToolStripMenuItem.Click += new global::System.EventHandler(this.NewDATToolStripMenuItem_Click);
			this.pACToolStripMenuItem.Name = "pACToolStripMenuItem";
			componentResourceManager.ApplyResources(this.pACToolStripMenuItem, "pACToolStripMenuItem");
			this.pACToolStripMenuItem.Click += new global::System.EventHandler(this.pACToolStripMenuItem_Click);
			this.openToolStripMenuItem.Name = "openToolStripMenuItem";
			componentResourceManager.ApplyResources(this.openToolStripMenuItem, "openToolStripMenuItem");
			this.openToolStripMenuItem.Click += new global::System.EventHandler(this.OpenToolStripMenuItem_Click);
			componentResourceManager.ApplyResources(this.saveToolStripMenuItem, "saveToolStripMenuItem");
			this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
			this.saveToolStripMenuItem.Click += new global::System.EventHandler(this.SaveToolStripMenuItem_Click);
			componentResourceManager.ApplyResources(this.saveAsToolStripMenuItem, "saveAsToolStripMenuItem");
			this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
			this.saveAsToolStripMenuItem.Click += new global::System.EventHandler(this.saveAsToolStripMenuItem_Click);
			this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
			componentResourceManager.ApplyResources(this.exitToolStripMenuItem, "exitToolStripMenuItem");
			this.exitToolStripMenuItem.Click += new global::System.EventHandler(this.ExitToolStripMenuItem_Click);
			this.languageToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.englishToolStripMenuItem,
				this.nihongoToolStripMenuItem
			});
			this.languageToolStripMenuItem.Name = "languageToolStripMenuItem";
			componentResourceManager.ApplyResources(this.languageToolStripMenuItem, "languageToolStripMenuItem");
			this.englishToolStripMenuItem.Name = "englishToolStripMenuItem";
			componentResourceManager.ApplyResources(this.englishToolStripMenuItem, "englishToolStripMenuItem");
			this.englishToolStripMenuItem.Click += new global::System.EventHandler(this.englishToolStripMenuItem_Click);
			this.nihongoToolStripMenuItem.Name = "nihongoToolStripMenuItem";
			componentResourceManager.ApplyResources(this.nihongoToolStripMenuItem, "nihongoToolStripMenuItem");
			this.nihongoToolStripMenuItem.Click += new global::System.EventHandler(this.nihongoToolStripMenuItem_Click);
			componentResourceManager.ApplyResources(this.openFileDialog1, "openFileDialog1");
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.splitContainer1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.SizableToolWindow;
			base.MainMenuStrip = this.MainMenu;
			base.Name = "MainForm";
			base.Load += new global::System.EventHandler(this.MainForm_Load);
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.PerformLayout();
			this.splitContainer1.Panel2.ResumeLayout(false);
			this.splitContainer1.Panel2.PerformLayout();
			this.splitContainer1.ResumeLayout(false);
			this.FileToolStrip.ResumeLayout(false);
			this.FileToolStrip.PerformLayout();
			this.TreeContextMenu.ResumeLayout(false);
			this.tabMenuStrip.ResumeLayout(false);
			this.MainMenu.ResumeLayout(false);
			this.MainMenu.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04000144 RID: 324
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000145 RID: 325
		private global::System.Windows.Forms.SplitContainer splitContainer1;

		// Token: 0x04000146 RID: 326
		private global::System.Windows.Forms.ToolStrip FileToolStrip;

		// Token: 0x04000147 RID: 327
		private global::System.Windows.Forms.TreeView FileTreeView;

		// Token: 0x04000148 RID: 328
		private global::System.Windows.Forms.FolderBrowserDialog FolderBrowser;

		// Token: 0x04000149 RID: 329
		private global::System.Windows.Forms.ToolStripButton SelectFolderButton;

		// Token: 0x0400014A RID: 330
		private global::System.Windows.Forms.TabControl MainTabControl;

		// Token: 0x0400014B RID: 331
		private global::System.Windows.Forms.ToolStripLabel FolderLabel;

		// Token: 0x0400014C RID: 332
		private global::System.Windows.Forms.ContextMenuStrip tabMenuStrip;

		// Token: 0x0400014D RID: 333
		private global::System.Windows.Forms.ToolStripMenuItem closeTabToolStripMenuItem;

		// Token: 0x0400014E RID: 334
		private global::System.Windows.Forms.MenuStrip MainMenu;

		// Token: 0x0400014F RID: 335
		private global::System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;

		// Token: 0x04000150 RID: 336
		private global::System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;

		// Token: 0x04000151 RID: 337
		private global::System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;

		// Token: 0x04000152 RID: 338
		private global::System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;

		// Token: 0x04000153 RID: 339
		private global::System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;

		// Token: 0x04000154 RID: 340
		private global::System.Windows.Forms.ToolStripMenuItem iMGToolStripMenuItem;

		// Token: 0x04000155 RID: 341
		private global::System.Windows.Forms.ToolStripMenuItem dATToolStripMenuItem;

		// Token: 0x04000156 RID: 342
		private global::System.Windows.Forms.OpenFileDialog openFileDialog1;

		// Token: 0x04000157 RID: 343
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;

		// Token: 0x04000158 RID: 344
		private global::System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;

		// Token: 0x04000159 RID: 345
		private global::System.Windows.Forms.ToolStripMenuItem closeAllTabsToolStripMenuItem;

		// Token: 0x0400015A RID: 346
		private global::System.Windows.Forms.ToolStripButton RefreshFolderButton;

		// Token: 0x0400015B RID: 347
		private global::System.Windows.Forms.ContextMenuStrip TreeContextMenu;

		// Token: 0x0400015C RID: 348
		private global::System.Windows.Forms.ToolStripMenuItem extractFileToolStripMenuItem;

		// Token: 0x0400015D RID: 349
		private global::System.Windows.Forms.ToolStripMenuItem pACToolStripMenuItem;

		// Token: 0x0400015E RID: 350
		private global::System.Windows.Forms.ToolStripMenuItem languageToolStripMenuItem;

		// Token: 0x0400015F RID: 351
		private global::System.Windows.Forms.ToolStripMenuItem englishToolStripMenuItem;

		// Token: 0x04000160 RID: 352
		private global::System.Windows.Forms.ToolStripMenuItem nihongoToolStripMenuItem;
	}
}
