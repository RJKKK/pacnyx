namespace PACNyx_
{
	// Token: 0x02000012 RID: 18
	public partial class CreatePACForm : global::System.Windows.Forms.Form
	{
		// Token: 0x06000148 RID: 328 RVA: 0x00010538 File Offset: 0x0000E738
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00010558 File Offset: 0x0000E758
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::PACNyx_.CreatePACForm));
			this.OK_Button = new global::System.Windows.Forms.Button();
			this.Cancel_Button = new global::System.Windows.Forms.Button();
			this.pacFileListView = new global::System.Windows.Forms.ListView();
			this.columnHeader1 = new global::System.Windows.Forms.ColumnHeader();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.RemoveAllSelectedFilesButton = new global::System.Windows.Forms.Button();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.AddSelectedFileButton = new global::System.Windows.Forms.Button();
			this.SelectDirectoryButton = new global::System.Windows.Forms.Button();
			this.SingleFileButton = new global::System.Windows.Forms.Button();
			this.workingFolderTreeView = new global::System.Windows.Forms.TreeView();
			this.openFileDialog1 = new global::System.Windows.Forms.OpenFileDialog();
			this.folderBrowserDialog1 = new global::System.Windows.Forms.FolderBrowserDialog();
			this.saveFileDialog1 = new global::System.Windows.Forms.SaveFileDialog();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.OK_Button, "OK_Button");
			this.OK_Button.Name = "OK_Button";
			this.OK_Button.UseVisualStyleBackColor = true;
			this.OK_Button.Click += new global::System.EventHandler(this.OK_Button_Click);
			componentResourceManager.ApplyResources(this.Cancel_Button, "Cancel_Button");
			this.Cancel_Button.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.Cancel_Button.Name = "Cancel_Button";
			this.Cancel_Button.UseVisualStyleBackColor = true;
			componentResourceManager.ApplyResources(this.pacFileListView, "pacFileListView");
			this.pacFileListView.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[]
			{
				this.columnHeader1
			});
			this.pacFileListView.HeaderStyle = global::System.Windows.Forms.ColumnHeaderStyle.None;
			this.pacFileListView.Name = "pacFileListView";
			this.pacFileListView.UseCompatibleStateImageBehavior = false;
			this.pacFileListView.View = global::System.Windows.Forms.View.Details;
			this.pacFileListView.ItemActivate += new global::System.EventHandler(this.pacFileListView_ItemActivate);
			componentResourceManager.ApplyResources(this.columnHeader1, "columnHeader1");
			componentResourceManager.ApplyResources(this.groupBox1, "groupBox1");
			this.groupBox1.Controls.Add(this.RemoveAllSelectedFilesButton);
			this.groupBox1.Controls.Add(this.pacFileListView);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.TabStop = false;
			componentResourceManager.ApplyResources(this.RemoveAllSelectedFilesButton, "RemoveAllSelectedFilesButton");
			this.RemoveAllSelectedFilesButton.Name = "RemoveAllSelectedFilesButton";
			this.RemoveAllSelectedFilesButton.UseVisualStyleBackColor = true;
			this.RemoveAllSelectedFilesButton.Click += new global::System.EventHandler(this.RemoveAllSelectedFilesButton_Click);
			componentResourceManager.ApplyResources(this.groupBox2, "groupBox2");
			this.groupBox2.Controls.Add(this.AddSelectedFileButton);
			this.groupBox2.Controls.Add(this.SelectDirectoryButton);
			this.groupBox2.Controls.Add(this.SingleFileButton);
			this.groupBox2.Controls.Add(this.workingFolderTreeView);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.TabStop = false;
			componentResourceManager.ApplyResources(this.AddSelectedFileButton, "AddSelectedFileButton");
			this.AddSelectedFileButton.Name = "AddSelectedFileButton";
			this.AddSelectedFileButton.UseVisualStyleBackColor = true;
			this.AddSelectedFileButton.Click += new global::System.EventHandler(this.AddSelectedFileButton_Click);
			componentResourceManager.ApplyResources(this.SelectDirectoryButton, "SelectDirectoryButton");
			this.SelectDirectoryButton.Name = "SelectDirectoryButton";
			this.SelectDirectoryButton.UseVisualStyleBackColor = true;
			this.SelectDirectoryButton.Click += new global::System.EventHandler(this.SelectDirectoryButton_Click);
			componentResourceManager.ApplyResources(this.SingleFileButton, "SingleFileButton");
			this.SingleFileButton.Name = "SingleFileButton";
			this.SingleFileButton.UseVisualStyleBackColor = true;
			this.SingleFileButton.Click += new global::System.EventHandler(this.SingleFileButton_Click);
			componentResourceManager.ApplyResources(this.workingFolderTreeView, "workingFolderTreeView");
			this.workingFolderTreeView.Name = "workingFolderTreeView";
			this.workingFolderTreeView.NodeMouseDoubleClick += new global::System.Windows.Forms.TreeNodeMouseClickEventHandler(this.workingFolderTreeView_NodeMouseDoubleClick);
			componentResourceManager.ApplyResources(this.openFileDialog1, "openFileDialog1");
			componentResourceManager.ApplyResources(this.folderBrowserDialog1, "folderBrowserDialog1");
			this.folderBrowserDialog1.ShowNewFolderButton = false;
			this.saveFileDialog1.DefaultExt = "PAC";
			this.saveFileDialog1.FileName = "unknown.PAC";
			componentResourceManager.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
			base.AcceptButton = this.OK_Button;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.Cancel_Button;
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.groupBox2);
			base.Controls.Add(this.OK_Button);
			base.Controls.Add(this.Cancel_Button);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "CreatePACForm";
			base.ShowInTaskbar = false;
			this.groupBox1.ResumeLayout(false);
			this.groupBox2.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0400012B RID: 299
		private global::System.ComponentModel.IContainer components;

		// Token: 0x0400012C RID: 300
		private global::System.Windows.Forms.Button OK_Button;

		// Token: 0x0400012D RID: 301
		private global::System.Windows.Forms.Button Cancel_Button;

		// Token: 0x0400012E RID: 302
		private global::System.Windows.Forms.ListView pacFileListView;

		// Token: 0x0400012F RID: 303
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04000130 RID: 304
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x04000131 RID: 305
		private global::System.Windows.Forms.TreeView workingFolderTreeView;

		// Token: 0x04000132 RID: 306
		private global::System.Windows.Forms.Button SelectDirectoryButton;

		// Token: 0x04000133 RID: 307
		private global::System.Windows.Forms.Button SingleFileButton;

		// Token: 0x04000134 RID: 308
		private global::System.Windows.Forms.Button RemoveAllSelectedFilesButton;

		// Token: 0x04000135 RID: 309
		private global::System.Windows.Forms.Button AddSelectedFileButton;

		// Token: 0x04000136 RID: 310
		private global::System.Windows.Forms.ColumnHeader columnHeader1;

		// Token: 0x04000137 RID: 311
		private global::System.Windows.Forms.OpenFileDialog openFileDialog1;

		// Token: 0x04000138 RID: 312
		private global::System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;

		// Token: 0x04000139 RID: 313
		private global::System.Windows.Forms.SaveFileDialog saveFileDialog1;
	}
}
