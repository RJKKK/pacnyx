namespace PACNyx_
{
	// Token: 0x02000004 RID: 4
	public partial class NewBodyPartForm : global::System.Windows.Forms.Form
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00002B0A File Offset: 0x00000D0A
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002B2C File Offset: 0x00000D2C
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::PACNyx_.NewBodyPartForm));
			this.SpriteSheetPictureBox = new global::System.Windows.Forms.PictureBox();
			this.OK = new global::System.Windows.Forms.Button();
			this.Cancel = new global::System.Windows.Forms.Button();
			this.SpriteSheetComboBox = new global::System.Windows.Forms.ComboBox();
			this.label3 = new global::System.Windows.Forms.Label();
			this.InstructionLabel = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.SpriteSheetPictureBox).BeginInit();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.SpriteSheetPictureBox, "SpriteSheetPictureBox");
			this.SpriteSheetPictureBox.Name = "SpriteSheetPictureBox";
			this.SpriteSheetPictureBox.TabStop = false;
			this.SpriteSheetPictureBox.MouseMove += new global::System.Windows.Forms.MouseEventHandler(this.SpriteSheetPictureBox_MouseMove);
			this.SpriteSheetPictureBox.MouseClick += new global::System.Windows.Forms.MouseEventHandler(this.SpriteSheetPictureBox_MouseClick);
			this.SpriteSheetPictureBox.Paint += new global::System.Windows.Forms.PaintEventHandler(this.SpriteSheetPictureBox_Paint);
			componentResourceManager.ApplyResources(this.OK, "OK");
			this.OK.Name = "OK";
			this.OK.UseVisualStyleBackColor = true;
			this.OK.Click += new global::System.EventHandler(this.OKButton_Click);
			componentResourceManager.ApplyResources(this.Cancel, "Cancel");
			this.Cancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.Cancel.Name = "Cancel";
			this.Cancel.UseVisualStyleBackColor = true;
			this.Cancel.Click += new global::System.EventHandler(this.CancelButton_Click);
			this.SpriteSheetComboBox.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.SpriteSheetComboBox.FormattingEnabled = true;
			componentResourceManager.ApplyResources(this.SpriteSheetComboBox, "SpriteSheetComboBox");
			this.SpriteSheetComboBox.Name = "SpriteSheetComboBox";
			this.SpriteSheetComboBox.SelectedIndexChanged += new global::System.EventHandler(this.SpriteSheetComboBox_SelectedIndexChanged);
			componentResourceManager.ApplyResources(this.label3, "label3");
			this.label3.Name = "label3";
			componentResourceManager.ApplyResources(this.InstructionLabel, "InstructionLabel");
			this.InstructionLabel.Name = "InstructionLabel";
			base.AcceptButton = this.OK;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.Cancel;
			base.Controls.Add(this.InstructionLabel);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.SpriteSheetComboBox);
			base.Controls.Add(this.Cancel);
			base.Controls.Add(this.OK);
			base.Controls.Add(this.SpriteSheetPictureBox);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "NewBodyPartForm";
			base.ShowInTaskbar = false;
			((global::System.ComponentModel.ISupportInitialize)this.SpriteSheetPictureBox).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000018 RID: 24
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000019 RID: 25
		public global::System.Windows.Forms.PictureBox SpriteSheetPictureBox;

		// Token: 0x0400001A RID: 26
		private global::System.Windows.Forms.Button OK;

		// Token: 0x0400001B RID: 27
		private global::System.Windows.Forms.Button Cancel;

		// Token: 0x0400001C RID: 28
		public global::System.Windows.Forms.ComboBox SpriteSheetComboBox;

		// Token: 0x0400001D RID: 29
		private global::System.Windows.Forms.Label label3;

		// Token: 0x0400001E RID: 30
		private global::System.Windows.Forms.Label InstructionLabel;
	}
}
