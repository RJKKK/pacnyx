namespace PACNyx_
{
	// Token: 0x02000003 RID: 3
	public partial class SetEffectBasePointForm : global::System.Windows.Forms.Form
	{
		// Token: 0x06000006 RID: 6 RVA: 0x000023A3 File Offset: 0x000005A3
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000023C4 File Offset: 0x000005C4
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::PACNyx_.SetEffectBasePointForm));
			this.OK = new global::System.Windows.Forms.Button();
			this.Cancel = new global::System.Windows.Forms.Button();
			this.PreviewPictureBox = new global::System.Windows.Forms.PictureBox();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.BasePointNudgeDownButton = new global::System.Windows.Forms.Button();
			this.BasePointNudgeUpButton = new global::System.Windows.Forms.Button();
			this.BasePointNudgeRightButton = new global::System.Windows.Forms.Button();
			this.BasePointNudgeLeftButton = new global::System.Windows.Forms.Button();
			this.label1 = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.PreviewPictureBox).BeginInit();
			this.groupBox1.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.OK, "OK");
			this.OK.Name = "OK";
			this.OK.UseVisualStyleBackColor = true;
			this.OK.Click += new global::System.EventHandler(this.OK_Click);
			componentResourceManager.ApplyResources(this.Cancel, "Cancel");
			this.Cancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.Cancel.Name = "Cancel";
			this.Cancel.UseVisualStyleBackColor = true;
			this.Cancel.Click += new global::System.EventHandler(this.Cancel_Click);
			componentResourceManager.ApplyResources(this.PreviewPictureBox, "PreviewPictureBox");
			this.PreviewPictureBox.BackColor = global::System.Drawing.Color.Black;
			this.PreviewPictureBox.Name = "PreviewPictureBox";
			this.PreviewPictureBox.TabStop = false;
			this.PreviewPictureBox.MouseMove += new global::System.Windows.Forms.MouseEventHandler(this.PreviewPictureBox_MouseMove);
			this.PreviewPictureBox.MouseClick += new global::System.Windows.Forms.MouseEventHandler(this.PreviewPictureBox_MouseClick);
			this.PreviewPictureBox.Paint += new global::System.Windows.Forms.PaintEventHandler(this.PreviewPictureBox_Paint);
			componentResourceManager.ApplyResources(this.groupBox1, "groupBox1");
			this.groupBox1.Controls.Add(this.BasePointNudgeDownButton);
			this.groupBox1.Controls.Add(this.BasePointNudgeUpButton);
			this.groupBox1.Controls.Add(this.BasePointNudgeRightButton);
			this.groupBox1.Controls.Add(this.BasePointNudgeLeftButton);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.TabStop = false;
			componentResourceManager.ApplyResources(this.BasePointNudgeDownButton, "BasePointNudgeDownButton");
			this.BasePointNudgeDownButton.Name = "BasePointNudgeDownButton";
			this.BasePointNudgeDownButton.UseVisualStyleBackColor = true;
			this.BasePointNudgeDownButton.Click += new global::System.EventHandler(this.BasePointNudgeDownButton_Click);
			componentResourceManager.ApplyResources(this.BasePointNudgeUpButton, "BasePointNudgeUpButton");
			this.BasePointNudgeUpButton.Name = "BasePointNudgeUpButton";
			this.BasePointNudgeUpButton.UseVisualStyleBackColor = true;
			this.BasePointNudgeUpButton.Click += new global::System.EventHandler(this.BasePointNudgeUpButton_Click);
			componentResourceManager.ApplyResources(this.BasePointNudgeRightButton, "BasePointNudgeRightButton");
			this.BasePointNudgeRightButton.Name = "BasePointNudgeRightButton";
			this.BasePointNudgeRightButton.UseVisualStyleBackColor = true;
			this.BasePointNudgeRightButton.Click += new global::System.EventHandler(this.BasePointNudgeRightButton_Click);
			componentResourceManager.ApplyResources(this.BasePointNudgeLeftButton, "BasePointNudgeLeftButton");
			this.BasePointNudgeLeftButton.Name = "BasePointNudgeLeftButton";
			this.BasePointNudgeLeftButton.UseVisualStyleBackColor = true;
			this.BasePointNudgeLeftButton.Click += new global::System.EventHandler(this.BasePointNudgeLeftButton_Click);
			componentResourceManager.ApplyResources(this.label1, "label1");
			this.label1.Name = "label1";
			base.AcceptButton = this.OK;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.Cancel;
			base.Controls.Add(this.label1);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.PreviewPictureBox);
			base.Controls.Add(this.Cancel);
			base.Controls.Add(this.OK);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.SizableToolWindow;
			base.Name = "SetEffectBasePointForm";
			base.ShowInTaskbar = false;
			((global::System.ComponentModel.ISupportInitialize)this.PreviewPictureBox).EndInit();
			this.groupBox1.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400000A RID: 10
		private global::System.ComponentModel.IContainer components;

		// Token: 0x0400000B RID: 11
		private global::System.Windows.Forms.Button OK;

		// Token: 0x0400000C RID: 12
		private global::System.Windows.Forms.Button Cancel;

		// Token: 0x0400000D RID: 13
		private global::System.Windows.Forms.PictureBox PreviewPictureBox;

		// Token: 0x0400000E RID: 14
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x0400000F RID: 15
		private global::System.Windows.Forms.Button BasePointNudgeDownButton;

		// Token: 0x04000010 RID: 16
		private global::System.Windows.Forms.Button BasePointNudgeUpButton;

		// Token: 0x04000011 RID: 17
		private global::System.Windows.Forms.Button BasePointNudgeRightButton;

		// Token: 0x04000012 RID: 18
		private global::System.Windows.Forms.Button BasePointNudgeLeftButton;

		// Token: 0x04000013 RID: 19
		private global::System.Windows.Forms.Label label1;
	}
}
