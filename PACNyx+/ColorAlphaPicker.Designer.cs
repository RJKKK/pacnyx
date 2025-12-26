namespace PACNyx_
{
	// Token: 0x02000006 RID: 6
	public partial class ColorAlphaPicker : global::System.Windows.Forms.Form
	{
		// Token: 0x06000044 RID: 68 RVA: 0x000049E8 File Offset: 0x00002BE8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00004A08 File Offset: 0x00002C08
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::PACNyx_.ColorAlphaPicker));
			this.OK = new global::System.Windows.Forms.Button();
			this.Cancel = new global::System.Windows.Forms.Button();
			this.SVPictureBox = new global::System.Windows.Forms.PictureBox();
			this.HuePictureBox = new global::System.Windows.Forms.PictureBox();
			this.SelectedColorPictureBox = new global::System.Windows.Forms.PictureBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.AScrollBar = new global::System.Windows.Forms.HScrollBar();
			this.BScrollBar = new global::System.Windows.Forms.HScrollBar();
			this.label4 = new global::System.Windows.Forms.Label();
			this.GScrollBar = new global::System.Windows.Forms.HScrollBar();
			this.RScrollBar = new global::System.Windows.Forms.HScrollBar();
			this.label3 = new global::System.Windows.Forms.Label();
			this.AlphaValue = new global::System.Windows.Forms.Label();
			this.BlueValue = new global::System.Windows.Forms.Label();
			this.GreenValue = new global::System.Windows.Forms.Label();
			this.RedValue = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.AlphaPictureBox = new global::System.Windows.Forms.PictureBox();
			((global::System.ComponentModel.ISupportInitialize)this.SVPictureBox).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.HuePictureBox).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.SelectedColorPictureBox).BeginInit();
			this.groupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.AlphaPictureBox).BeginInit();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.OK, "OK");
			this.OK.Name = "OK";
			this.OK.UseVisualStyleBackColor = true;
			this.OK.Click += new global::System.EventHandler(this.OK_Click);
			componentResourceManager.ApplyResources(this.Cancel, "Cancel");
			this.Cancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.Cancel.Name = "Cancel";
			this.Cancel.UseVisualStyleBackColor = true;
			this.SVPictureBox.BorderStyle = global::System.Windows.Forms.BorderStyle.Fixed3D;
			componentResourceManager.ApplyResources(this.SVPictureBox, "SVPictureBox");
			this.SVPictureBox.Name = "SVPictureBox";
			this.SVPictureBox.TabStop = false;
			this.SVPictureBox.MouseLeave += new global::System.EventHandler(this.ColorFieldPictureBox_MouseLeave);
			this.SVPictureBox.MouseMove += new global::System.Windows.Forms.MouseEventHandler(this.ColorFieldPictureBox_MouseMove);
			this.SVPictureBox.MouseDown += new global::System.Windows.Forms.MouseEventHandler(this.ColorFieldPictureBox_MouseDown);
			this.SVPictureBox.Paint += new global::System.Windows.Forms.PaintEventHandler(this.ColorFieldPictureBox_Paint);
			this.SVPictureBox.MouseUp += new global::System.Windows.Forms.MouseEventHandler(this.ColorFieldPictureBox_MouseUp);
			this.HuePictureBox.BorderStyle = global::System.Windows.Forms.BorderStyle.Fixed3D;
			componentResourceManager.ApplyResources(this.HuePictureBox, "HuePictureBox");
			this.HuePictureBox.Name = "HuePictureBox";
			this.HuePictureBox.TabStop = false;
			this.HuePictureBox.MouseLeave += new global::System.EventHandler(this.HuePictureBox_MouseLeave);
			this.HuePictureBox.MouseMove += new global::System.Windows.Forms.MouseEventHandler(this.HuePictureBox_MouseMove);
			this.HuePictureBox.MouseDown += new global::System.Windows.Forms.MouseEventHandler(this.HuePictureBox_MouseDown);
			this.HuePictureBox.Paint += new global::System.Windows.Forms.PaintEventHandler(this.HuePictureBox_Paint);
			this.HuePictureBox.MouseUp += new global::System.Windows.Forms.MouseEventHandler(this.HuePictureBox_MouseUp);
			componentResourceManager.ApplyResources(this.SelectedColorPictureBox, "SelectedColorPictureBox");
			this.SelectedColorPictureBox.BorderStyle = global::System.Windows.Forms.BorderStyle.Fixed3D;
			this.SelectedColorPictureBox.Name = "SelectedColorPictureBox";
			this.SelectedColorPictureBox.TabStop = false;
			this.SelectedColorPictureBox.Paint += new global::System.Windows.Forms.PaintEventHandler(this.SelectedColorPictureBox_Paint);
			componentResourceManager.ApplyResources(this.label1, "label1");
			this.label1.Name = "label1";
			componentResourceManager.ApplyResources(this.groupBox1, "groupBox1");
			this.groupBox1.Controls.Add(this.AScrollBar);
			this.groupBox1.Controls.Add(this.BScrollBar);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.GScrollBar);
			this.groupBox1.Controls.Add(this.RScrollBar);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.AlphaValue);
			this.groupBox1.Controls.Add(this.BlueValue);
			this.groupBox1.Controls.Add(this.GreenValue);
			this.groupBox1.Controls.Add(this.RedValue);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.TabStop = false;
			componentResourceManager.ApplyResources(this.AScrollBar, "AScrollBar");
			this.AScrollBar.Maximum = 255;
			this.AScrollBar.Name = "AScrollBar";
			this.AScrollBar.ValueChanged += new global::System.EventHandler(this.hScrollBar_ValueChanged);
			componentResourceManager.ApplyResources(this.BScrollBar, "BScrollBar");
			this.BScrollBar.Maximum = 255;
			this.BScrollBar.Name = "BScrollBar";
			this.BScrollBar.ValueChanged += new global::System.EventHandler(this.hScrollBar_ValueChanged);
			componentResourceManager.ApplyResources(this.label4, "label4");
			this.label4.Name = "label4";
			componentResourceManager.ApplyResources(this.GScrollBar, "GScrollBar");
			this.GScrollBar.Maximum = 255;
			this.GScrollBar.Name = "GScrollBar";
			this.GScrollBar.ValueChanged += new global::System.EventHandler(this.hScrollBar_ValueChanged);
			componentResourceManager.ApplyResources(this.RScrollBar, "RScrollBar");
			this.RScrollBar.Maximum = 255;
			this.RScrollBar.Name = "RScrollBar";
			this.RScrollBar.ValueChanged += new global::System.EventHandler(this.hScrollBar_ValueChanged);
			componentResourceManager.ApplyResources(this.label3, "label3");
			this.label3.Name = "label3";
			componentResourceManager.ApplyResources(this.AlphaValue, "AlphaValue");
			this.AlphaValue.Name = "AlphaValue";
			componentResourceManager.ApplyResources(this.BlueValue, "BlueValue");
			this.BlueValue.Name = "BlueValue";
			componentResourceManager.ApplyResources(this.GreenValue, "GreenValue");
			this.GreenValue.Name = "GreenValue";
			componentResourceManager.ApplyResources(this.RedValue, "RedValue");
			this.RedValue.Name = "RedValue";
			componentResourceManager.ApplyResources(this.label2, "label2");
			this.label2.Name = "label2";
			this.AlphaPictureBox.BorderStyle = global::System.Windows.Forms.BorderStyle.Fixed3D;
			componentResourceManager.ApplyResources(this.AlphaPictureBox, "AlphaPictureBox");
			this.AlphaPictureBox.Name = "AlphaPictureBox";
			this.AlphaPictureBox.TabStop = false;
			this.AlphaPictureBox.MouseLeave += new global::System.EventHandler(this.AlphaPictureBox_MouseLeave);
			this.AlphaPictureBox.MouseMove += new global::System.Windows.Forms.MouseEventHandler(this.AlphaPictureBox_MouseMove);
			this.AlphaPictureBox.MouseDown += new global::System.Windows.Forms.MouseEventHandler(this.AlphaPictureBox_MouseDown);
			this.AlphaPictureBox.Paint += new global::System.Windows.Forms.PaintEventHandler(this.AlphaPictureBox_Paint);
			this.AlphaPictureBox.MouseUp += new global::System.Windows.Forms.MouseEventHandler(this.AlphaPictureBox_MouseUp);
			base.AcceptButton = this.OK;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.Cancel;
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.SelectedColorPictureBox);
			base.Controls.Add(this.AlphaPictureBox);
			base.Controls.Add(this.HuePictureBox);
			base.Controls.Add(this.SVPictureBox);
			base.Controls.Add(this.Cancel);
			base.Controls.Add(this.OK);
			this.DoubleBuffered = true;
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "ColorAlphaPicker";
			base.ShowInTaskbar = false;
			base.Paint += new global::System.Windows.Forms.PaintEventHandler(this.ColorAlphaPicker_Paint);
			((global::System.ComponentModel.ISupportInitialize)this.SVPictureBox).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.HuePictureBox).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.SelectedColorPictureBox).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.AlphaPictureBox).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000036 RID: 54
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000037 RID: 55
		private global::System.Windows.Forms.Button OK;

		// Token: 0x04000038 RID: 56
		private global::System.Windows.Forms.Button Cancel;

		// Token: 0x04000039 RID: 57
		private global::System.Windows.Forms.PictureBox SVPictureBox;

		// Token: 0x0400003A RID: 58
		private global::System.Windows.Forms.PictureBox HuePictureBox;

		// Token: 0x0400003B RID: 59
		private global::System.Windows.Forms.PictureBox SelectedColorPictureBox;

		// Token: 0x0400003C RID: 60
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400003D RID: 61
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x0400003E RID: 62
		private global::System.Windows.Forms.HScrollBar RScrollBar;

		// Token: 0x0400003F RID: 63
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000040 RID: 64
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000041 RID: 65
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000042 RID: 66
		private global::System.Windows.Forms.Label RedValue;

		// Token: 0x04000043 RID: 67
		private global::System.Windows.Forms.HScrollBar AScrollBar;

		// Token: 0x04000044 RID: 68
		private global::System.Windows.Forms.HScrollBar BScrollBar;

		// Token: 0x04000045 RID: 69
		private global::System.Windows.Forms.HScrollBar GScrollBar;

		// Token: 0x04000046 RID: 70
		private global::System.Windows.Forms.Label AlphaValue;

		// Token: 0x04000047 RID: 71
		private global::System.Windows.Forms.Label BlueValue;

		// Token: 0x04000048 RID: 72
		private global::System.Windows.Forms.Label GreenValue;

		// Token: 0x04000049 RID: 73
		private global::System.Windows.Forms.PictureBox AlphaPictureBox;
	}
}
