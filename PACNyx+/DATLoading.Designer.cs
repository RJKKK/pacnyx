namespace PACNyx_
{
	// Token: 0x02000017 RID: 23
	public partial class DATLoading : global::System.Windows.Forms.Form
	{
		// Token: 0x06000171 RID: 369 RVA: 0x00012764 File Offset: 0x00010964
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00012784 File Offset: 0x00010984
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::PACNyx_.DATLoading));
			this.ProgressBar = new global::System.Windows.Forms.ProgressBar();
			this.LoadingLabel = new global::System.Windows.Forms.Label();
			this.ProgressLabel = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.ProgressBar, "ProgressBar");
			this.ProgressBar.Maximum = 1000;
			this.ProgressBar.Name = "ProgressBar";
			this.ProgressBar.UseWaitCursor = true;
			componentResourceManager.ApplyResources(this.LoadingLabel, "LoadingLabel");
			this.LoadingLabel.Name = "LoadingLabel";
			this.LoadingLabel.UseWaitCursor = true;
			componentResourceManager.ApplyResources(this.ProgressLabel, "ProgressLabel");
			this.ProgressLabel.Name = "ProgressLabel";
			this.ProgressLabel.UseWaitCursor = true;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.SystemColors.ControlDark;
			base.Controls.Add(this.ProgressLabel);
			base.Controls.Add(this.LoadingLabel);
			base.Controls.Add(this.ProgressBar);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.Name = "DATLoading";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.UseWaitCursor = true;
			base.Load += new global::System.EventHandler(this.DATLoading_Load);
			base.ResumeLayout(false);
		}

		// Token: 0x04000165 RID: 357
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000166 RID: 358
		private global::System.Windows.Forms.ProgressBar ProgressBar;

		// Token: 0x04000167 RID: 359
		private global::System.Windows.Forms.Label LoadingLabel;

		// Token: 0x04000168 RID: 360
		private global::System.Windows.Forms.Label ProgressLabel;
	}
}
