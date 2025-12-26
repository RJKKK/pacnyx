namespace PACNyx_
{
	// Token: 0x0200001B RID: 27
	public partial class AddPoseForm : global::System.Windows.Forms.Form
	{
		// Token: 0x06000194 RID: 404 RVA: 0x00013206 File Offset: 0x00011406
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00013228 File Offset: 0x00011428
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::PACNyx_.AddPoseForm));
			this.label1 = new global::System.Windows.Forms.Label();
			this.PoseNameTextBox = new global::System.Windows.Forms.TextBox();
			this.CopyPoseCheckBox = new global::System.Windows.Forms.CheckBox();
			this.OK = new global::System.Windows.Forms.Button();
			this.Cancel = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.label1, "label1");
			this.label1.Name = "label1";
			componentResourceManager.ApplyResources(this.PoseNameTextBox, "PoseNameTextBox");
			this.PoseNameTextBox.Name = "PoseNameTextBox";
			componentResourceManager.ApplyResources(this.CopyPoseCheckBox, "CopyPoseCheckBox");
			this.CopyPoseCheckBox.Name = "CopyPoseCheckBox";
			this.CopyPoseCheckBox.UseVisualStyleBackColor = true;
			this.CopyPoseCheckBox.CheckedChanged += new global::System.EventHandler(this.CopyPoseCheckBox_CheckedChanged);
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
			base.Controls.Add(this.CopyPoseCheckBox);
			base.Controls.Add(this.PoseNameTextBox);
			base.Controls.Add(this.label1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "AddPoseForm";
			base.ShowInTaskbar = false;
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000178 RID: 376
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000179 RID: 377
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400017A RID: 378
		private global::System.Windows.Forms.TextBox PoseNameTextBox;

		// Token: 0x0400017B RID: 379
		private global::System.Windows.Forms.CheckBox CopyPoseCheckBox;

		// Token: 0x0400017C RID: 380
		private global::System.Windows.Forms.Button OK;

		// Token: 0x0400017D RID: 381
		private global::System.Windows.Forms.Button Cancel;
	}
}
