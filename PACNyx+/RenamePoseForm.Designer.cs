namespace PACNyx_
{
	// Token: 0x0200000C RID: 12
	public partial class RenamePoseForm : global::System.Windows.Forms.Form
	{
		// Token: 0x060000E0 RID: 224 RVA: 0x0000E262 File Offset: 0x0000C462
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000E284 File Offset: 0x0000C484
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::PACNyx_.RenamePoseForm));
			this.label1 = new global::System.Windows.Forms.Label();
			this.NameTextBox = new global::System.Windows.Forms.TextBox();
			this.OK = new global::System.Windows.Forms.Button();
			this.Cancel = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.label1, "label1");
			this.label1.Name = "label1";
			componentResourceManager.ApplyResources(this.NameTextBox, "NameTextBox");
			this.NameTextBox.Name = "NameTextBox";
			componentResourceManager.ApplyResources(this.OK, "OK");
			this.OK.Name = "OK";
			this.OK.UseVisualStyleBackColor = true;
			this.OK.Click += new global::System.EventHandler(this.OK_Click);
			componentResourceManager.ApplyResources(this.Cancel, "Cancel");
			this.Cancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.Cancel.Name = "Cancel";
			this.Cancel.UseVisualStyleBackColor = true;
			this.Cancel.Click += new global::System.EventHandler(this.Cancel_Click);
			base.AcceptButton = this.OK;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.Cancel;
			base.Controls.Add(this.Cancel);
			base.Controls.Add(this.OK);
			base.Controls.Add(this.NameTextBox);
			base.Controls.Add(this.label1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "RenamePoseForm";
			base.ShowInTaskbar = false;
			base.Shown += new global::System.EventHandler(this.RenamePoseForm_Shown);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040000F2 RID: 242
		private global::System.ComponentModel.IContainer components;

		// Token: 0x040000F3 RID: 243
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040000F4 RID: 244
		private global::System.Windows.Forms.TextBox NameTextBox;

		// Token: 0x040000F5 RID: 245
		private global::System.Windows.Forms.Button OK;

		// Token: 0x040000F6 RID: 246
		private global::System.Windows.Forms.Button Cancel;
	}
}
