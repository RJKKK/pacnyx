namespace PACNyx_
{
	// Token: 0x02000002 RID: 2
	public partial class SpriteSheetSelectForm : global::System.Windows.Forms.Form
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002070 File Offset: 0x00000270
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::PACNyx_.SpriteSheetSelectForm));
			this.OK = new global::System.Windows.Forms.Button();
			this.Cancel = new global::System.Windows.Forms.Button();
			this.label1 = new global::System.Windows.Forms.Label();
			this.SpriteSheetNameListBox = new global::System.Windows.Forms.ListBox();
			this.PreviewPictureBox = new global::System.Windows.Forms.PictureBox();
			((global::System.ComponentModel.ISupportInitialize)this.PreviewPictureBox).BeginInit();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.OK, "OK");
			this.OK.Name = "OK";
			this.OK.UseVisualStyleBackColor = true;
			this.OK.Click += new global::System.EventHandler(this.OK_Click);
			componentResourceManager.ApplyResources(this.Cancel, "Cancel");
			this.Cancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.Cancel.Name = "Cancel";
			this.Cancel.UseVisualStyleBackColor = true;
			componentResourceManager.ApplyResources(this.label1, "label1");
			this.label1.Name = "label1";
			componentResourceManager.ApplyResources(this.SpriteSheetNameListBox, "SpriteSheetNameListBox");
			this.SpriteSheetNameListBox.FormattingEnabled = true;
			this.SpriteSheetNameListBox.Name = "SpriteSheetNameListBox";
			this.SpriteSheetNameListBox.SelectedIndexChanged += new global::System.EventHandler(this.SpriteSheetNameListBox_SelectedIndexChanged);
			componentResourceManager.ApplyResources(this.PreviewPictureBox, "PreviewPictureBox");
			this.PreviewPictureBox.Name = "PreviewPictureBox";
			this.PreviewPictureBox.TabStop = false;
			base.AcceptButton = this.OK;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.Cancel;
			base.Controls.Add(this.PreviewPictureBox);
			base.Controls.Add(this.SpriteSheetNameListBox);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.Cancel);
			base.Controls.Add(this.OK);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "SpriteSheetSelectForm";
			base.ShowInTaskbar = false;
			((global::System.ComponentModel.ISupportInitialize)this.PreviewPictureBox).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000001 RID: 1
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000002 RID: 2
		private global::System.Windows.Forms.Button OK;

		// Token: 0x04000003 RID: 3
		private global::System.Windows.Forms.Button Cancel;

		// Token: 0x04000004 RID: 4
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000005 RID: 5
		private global::System.Windows.Forms.ListBox SpriteSheetNameListBox;

		// Token: 0x04000006 RID: 6
		private global::System.Windows.Forms.PictureBox PreviewPictureBox;
	}
}
