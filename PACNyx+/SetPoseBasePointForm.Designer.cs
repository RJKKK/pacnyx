namespace PACNyx_
{
	// Token: 0x0200000F RID: 15
	public partial class SetPoseBasePointForm : global::System.Windows.Forms.Form
	{
		// Token: 0x06000113 RID: 275 RVA: 0x0000E8C2 File Offset: 0x0000CAC2
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000E8E4 File Offset: 0x0000CAE4
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::PACNyx_.SetPoseBasePointForm));
			this.label1 = new global::System.Windows.Forms.Label();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.BasePointNudgeDownButton = new global::System.Windows.Forms.Button();
			this.BasePointNudgeUpButton = new global::System.Windows.Forms.Button();
			this.BasePointNudgeRightButton = new global::System.Windows.Forms.Button();
			this.BasePointNudgeLeftButton = new global::System.Windows.Forms.Button();
			this.PreviewPictureBox = new global::System.Windows.Forms.PictureBox();
			this.Cancel = new global::System.Windows.Forms.Button();
			this.OK = new global::System.Windows.Forms.Button();
			this.groupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.PreviewPictureBox).BeginInit();
			base.SuspendLayout();
			this.label1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.label1.AutoSize = true;
			this.label1.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.label1.Location = new global::System.Drawing.Point(12, 10);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(418, 39);
			this.label1.TabIndex = 12;
			this.label1.Text = componentResourceManager.GetString("label1.Text");
			this.groupBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.groupBox1.Controls.Add(this.BasePointNudgeDownButton);
			this.groupBox1.Controls.Add(this.BasePointNudgeUpButton);
			this.groupBox1.Controls.Add(this.BasePointNudgeRightButton);
			this.groupBox1.Controls.Add(this.BasePointNudgeLeftButton);
			this.groupBox1.Location = new global::System.Drawing.Point(433, 52);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(111, 72);
			this.groupBox1.TabIndex = 11;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Nudge Base Point";
			this.BasePointNudgeDownButton.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.BasePointNudgeDownButton.Font = new global::System.Drawing.Font("Wingdings", 8.25f);
			this.BasePointNudgeDownButton.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.BasePointNudgeDownButton.Location = new global::System.Drawing.Point(33, 45);
			this.BasePointNudgeDownButton.Name = "BasePointNudgeDownButton";
			this.BasePointNudgeDownButton.Size = new global::System.Drawing.Size(46, 20);
			this.BasePointNudgeDownButton.TabIndex = 4;
			this.BasePointNudgeDownButton.Text = "Ú";
			this.BasePointNudgeDownButton.UseVisualStyleBackColor = true;
			this.BasePointNudgeDownButton.Click += new global::System.EventHandler(this.BasePointNudgeDownButton_Click);
			this.BasePointNudgeUpButton.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.BasePointNudgeUpButton.Font = new global::System.Drawing.Font("Wingdings", 8.25f);
			this.BasePointNudgeUpButton.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.BasePointNudgeUpButton.Location = new global::System.Drawing.Point(33, 19);
			this.BasePointNudgeUpButton.Name = "BasePointNudgeUpButton";
			this.BasePointNudgeUpButton.Size = new global::System.Drawing.Size(46, 20);
			this.BasePointNudgeUpButton.TabIndex = 3;
			this.BasePointNudgeUpButton.Text = "Ù";
			this.BasePointNudgeUpButton.UseVisualStyleBackColor = true;
			this.BasePointNudgeUpButton.Click += new global::System.EventHandler(this.BasePointNudgeUpButton_Click);
			this.BasePointNudgeRightButton.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.BasePointNudgeRightButton.Font = new global::System.Drawing.Font("Wingdings", 8.25f);
			this.BasePointNudgeRightButton.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.BasePointNudgeRightButton.Location = new global::System.Drawing.Point(85, 19);
			this.BasePointNudgeRightButton.Name = "BasePointNudgeRightButton";
			this.BasePointNudgeRightButton.Size = new global::System.Drawing.Size(20, 46);
			this.BasePointNudgeRightButton.TabIndex = 5;
			this.BasePointNudgeRightButton.Text = "Ø";
			this.BasePointNudgeRightButton.UseVisualStyleBackColor = true;
			this.BasePointNudgeRightButton.Click += new global::System.EventHandler(this.BasePointNudgeRightButton_Click);
			this.BasePointNudgeLeftButton.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.BasePointNudgeLeftButton.Font = new global::System.Drawing.Font("Wingdings", 8.25f);
			this.BasePointNudgeLeftButton.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.BasePointNudgeLeftButton.Location = new global::System.Drawing.Point(6, 19);
			this.BasePointNudgeLeftButton.Name = "BasePointNudgeLeftButton";
			this.BasePointNudgeLeftButton.Size = new global::System.Drawing.Size(20, 46);
			this.BasePointNudgeLeftButton.TabIndex = 2;
			this.BasePointNudgeLeftButton.Text = "×";
			this.BasePointNudgeLeftButton.UseVisualStyleBackColor = true;
			this.BasePointNudgeLeftButton.Click += new global::System.EventHandler(this.BasePointNudgeLeftButton_Click);
			this.PreviewPictureBox.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.PreviewPictureBox.BackColor = global::System.Drawing.Color.Black;
			this.PreviewPictureBox.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.PreviewPictureBox.Location = new global::System.Drawing.Point(12, 52);
			this.PreviewPictureBox.Name = "PreviewPictureBox";
			this.PreviewPictureBox.Size = new global::System.Drawing.Size(415, 247);
			this.PreviewPictureBox.TabIndex = 10;
			this.PreviewPictureBox.TabStop = false;
			this.PreviewPictureBox.MouseMove += new global::System.Windows.Forms.MouseEventHandler(this.PreviewPictureBox_MouseMove);
			this.PreviewPictureBox.MouseClick += new global::System.Windows.Forms.MouseEventHandler(this.PreviewPictureBox_MouseClick);
			this.PreviewPictureBox.Paint += new global::System.Windows.Forms.PaintEventHandler(this.PreviewPictureBox_Paint);
			this.Cancel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.Cancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.Cancel.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.Cancel.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.Cancel.Location = new global::System.Drawing.Point(469, 304);
			this.Cancel.Name = "Cancel";
			this.Cancel.Size = new global::System.Drawing.Size(75, 23);
			this.Cancel.TabIndex = 1;
			this.Cancel.Text = "Cancel";
			this.Cancel.UseVisualStyleBackColor = true;
			this.Cancel.Click += new global::System.EventHandler(this.Cancel_Click);
			this.OK.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.OK.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.OK.ImeMode = global::System.Windows.Forms.ImeMode.NoControl;
			this.OK.Location = new global::System.Drawing.Point(388, 304);
			this.OK.Name = "OK";
			this.OK.Size = new global::System.Drawing.Size(75, 23);
			this.OK.TabIndex = 0;
			this.OK.Text = "OK";
			this.OK.UseVisualStyleBackColor = true;
			this.OK.Click += new global::System.EventHandler(this.OK_Click);
			base.AcceptButton = this.OK;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.Cancel;
			base.ClientSize = new global::System.Drawing.Size(556, 339);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.PreviewPictureBox);
			base.Controls.Add(this.Cancel);
			base.Controls.Add(this.OK);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.SizableToolWindow;
			base.Name = "SetPoseBasePointForm";
			base.ShowInTaskbar = false;
			this.Text = "Set Base Point";
			this.groupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.PreviewPictureBox).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040000FF RID: 255
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000100 RID: 256
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000101 RID: 257
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04000102 RID: 258
		private global::System.Windows.Forms.Button BasePointNudgeDownButton;

		// Token: 0x04000103 RID: 259
		private global::System.Windows.Forms.Button BasePointNudgeUpButton;

		// Token: 0x04000104 RID: 260
		private global::System.Windows.Forms.Button BasePointNudgeRightButton;

		// Token: 0x04000105 RID: 261
		private global::System.Windows.Forms.Button BasePointNudgeLeftButton;

		// Token: 0x04000106 RID: 262
		private global::System.Windows.Forms.PictureBox PreviewPictureBox;

		// Token: 0x04000107 RID: 263
		private global::System.Windows.Forms.Button Cancel;

		// Token: 0x04000108 RID: 264
		private global::System.Windows.Forms.Button OK;
	}
}
