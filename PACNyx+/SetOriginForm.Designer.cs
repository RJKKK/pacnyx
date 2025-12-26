namespace PACNyx_
{
	// Token: 0x0200001D RID: 29
	public partial class SetOriginForm : global::System.Windows.Forms.Form
	{
		// Token: 0x060001A6 RID: 422 RVA: 0x00013996 File Offset: 0x00011B96
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x000139B8 File Offset: 0x00011BB8
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::PACNyx_.SetOriginForm));
			this.label1 = new global::System.Windows.Forms.Label();
			this.PartPictureBox = new global::System.Windows.Forms.PictureBox();
			this.OK = new global::System.Windows.Forms.Button();
			this.Cancel = new global::System.Windows.Forms.Button();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.BodyPartNudgeDownButton = new global::System.Windows.Forms.Button();
			this.BodyPartNudgeUpButton = new global::System.Windows.Forms.Button();
			this.BodyPartNudgeRightButton = new global::System.Windows.Forms.Button();
			this.BodyPartNudgeLeftButton = new global::System.Windows.Forms.Button();
			((global::System.ComponentModel.ISupportInitialize)this.PartPictureBox).BeginInit();
			this.groupBox1.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.label1, "label1");
			this.label1.Name = "label1";
			componentResourceManager.ApplyResources(this.PartPictureBox, "PartPictureBox");
			this.PartPictureBox.Name = "PartPictureBox";
			this.PartPictureBox.TabStop = false;
			this.PartPictureBox.MouseMove += new global::System.Windows.Forms.MouseEventHandler(this.PartPictureBox_MouseMove);
			this.PartPictureBox.MouseClick += new global::System.Windows.Forms.MouseEventHandler(this.PartPictureBox_MouseClick);
			this.PartPictureBox.Paint += new global::System.Windows.Forms.PaintEventHandler(this.PartPictureBox_Paint);
			componentResourceManager.ApplyResources(this.OK, "OK");
			this.OK.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.OK.Name = "OK";
			this.OK.UseVisualStyleBackColor = true;
			this.OK.Click += new global::System.EventHandler(this.OK_Click);
			componentResourceManager.ApplyResources(this.Cancel, "Cancel");
			this.Cancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.Cancel.Name = "Cancel";
			this.Cancel.UseVisualStyleBackColor = true;
			this.Cancel.Click += new global::System.EventHandler(this.Cancel_Click);
			componentResourceManager.ApplyResources(this.groupBox1, "groupBox1");
			this.groupBox1.Controls.Add(this.BodyPartNudgeDownButton);
			this.groupBox1.Controls.Add(this.BodyPartNudgeUpButton);
			this.groupBox1.Controls.Add(this.BodyPartNudgeRightButton);
			this.groupBox1.Controls.Add(this.BodyPartNudgeLeftButton);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.TabStop = false;
			componentResourceManager.ApplyResources(this.BodyPartNudgeDownButton, "BodyPartNudgeDownButton");
			this.BodyPartNudgeDownButton.Name = "BodyPartNudgeDownButton";
			this.BodyPartNudgeDownButton.UseVisualStyleBackColor = true;
			this.BodyPartNudgeDownButton.Click += new global::System.EventHandler(this.BodyPartNudgeDownButton_Click);
			componentResourceManager.ApplyResources(this.BodyPartNudgeUpButton, "BodyPartNudgeUpButton");
			this.BodyPartNudgeUpButton.Name = "BodyPartNudgeUpButton";
			this.BodyPartNudgeUpButton.UseVisualStyleBackColor = true;
			this.BodyPartNudgeUpButton.Click += new global::System.EventHandler(this.BodyPartNudgeUpButton_Click);
			componentResourceManager.ApplyResources(this.BodyPartNudgeRightButton, "BodyPartNudgeRightButton");
			this.BodyPartNudgeRightButton.Name = "BodyPartNudgeRightButton";
			this.BodyPartNudgeRightButton.UseVisualStyleBackColor = true;
			this.BodyPartNudgeRightButton.Click += new global::System.EventHandler(this.BodyPartNudgeRightButton_Click);
			componentResourceManager.ApplyResources(this.BodyPartNudgeLeftButton, "BodyPartNudgeLeftButton");
			this.BodyPartNudgeLeftButton.Name = "BodyPartNudgeLeftButton";
			this.BodyPartNudgeLeftButton.UseVisualStyleBackColor = true;
			this.BodyPartNudgeLeftButton.Click += new global::System.EventHandler(this.BodyPartNudgeLeftButton_Click);
			base.AcceptButton = this.OK;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.Cancel;
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.Cancel);
			base.Controls.Add(this.OK);
			base.Controls.Add(this.PartPictureBox);
			base.Controls.Add(this.label1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.SizableToolWindow;
			base.Name = "SetOriginForm";
			base.ShowInTaskbar = false;
			((global::System.ComponentModel.ISupportInitialize)this.PartPictureBox).EndInit();
			this.groupBox1.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000189 RID: 393
		private global::System.ComponentModel.IContainer components;

		// Token: 0x0400018A RID: 394
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400018B RID: 395
		private global::System.Windows.Forms.PictureBox PartPictureBox;

		// Token: 0x0400018C RID: 396
		private global::System.Windows.Forms.Button OK;

		// Token: 0x0400018D RID: 397
		private global::System.Windows.Forms.Button Cancel;

		// Token: 0x0400018E RID: 398
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x0400018F RID: 399
		private global::System.Windows.Forms.Button BodyPartNudgeDownButton;

		// Token: 0x04000190 RID: 400
		private global::System.Windows.Forms.Button BodyPartNudgeUpButton;

		// Token: 0x04000191 RID: 401
		private global::System.Windows.Forms.Button BodyPartNudgeRightButton;

		// Token: 0x04000192 RID: 402
		private global::System.Windows.Forms.Button BodyPartNudgeLeftButton;
	}
}
