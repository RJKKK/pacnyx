namespace PACNyx_
{
	// Token: 0x02000010 RID: 16
	public partial class SavePACForm : global::System.Windows.Forms.Form
	{
		// Token: 0x06000121 RID: 289 RVA: 0x0000F2DC File Offset: 0x0000D4DC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000F2FC File Offset: 0x0000D4FC
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::PACNyx_.SavePACForm));
			this.MessageLabel = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.MessageLabel, "MessageLabel");
			this.MessageLabel.Name = "MessageLabel";
			componentResourceManager.ApplyResources(this.label1, "label1");
			this.label1.Name = "label1";
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.label1);
			base.Controls.Add(this.MessageLabel);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.Name = "SavePACForm";
			base.ShowInTaskbar = false;
			base.Shown += new global::System.EventHandler(this.SavePACForm_Shown);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400010E RID: 270
		private global::System.ComponentModel.IContainer components;

		// Token: 0x0400010F RID: 271
		private global::System.Windows.Forms.Label MessageLabel;

		// Token: 0x04000110 RID: 272
		private global::System.Windows.Forms.Label label1;
	}
}
