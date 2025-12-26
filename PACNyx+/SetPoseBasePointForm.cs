using System;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace PACNyx_
{
	// Token: 0x0200000F RID: 15
	public partial class SetPoseBasePointForm : Form
	{
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000115 RID: 277 RVA: 0x0000F06A File Offset: 0x0000D26A
		// (set) Token: 0x06000116 RID: 278 RVA: 0x0000F072 File Offset: 0x0000D272
		public Point SelectedBasePoint
		{
			get
			{
				return this._SelectedBasePoint;
			}
			set
			{
				this._SelectedBasePoint = value;
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000F07C File Offset: 0x0000D27C
		public SetPoseBasePointForm(Image preview)
		{
			this.PreviewImage = preview;
			this.InitializeComponent();
			this._OriginalBasePoint = this._SelectedBasePoint;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000F0DC File Offset: 0x0000D2DC
		private void PreviewPictureBox_Paint(object sender, PaintEventArgs e)
		{
			e.Graphics.DrawImage(this.PreviewImage, new Rectangle(0, 0, this.PreviewImage.Width, this.PreviewImage.Height), new Rectangle(0, 0, this.PreviewImage.Width, this.PreviewImage.Height), GraphicsUnit.Pixel);
			e.Graphics.DrawLine(Pens.Cyan, new Point(this._SelectedBasePoint.X, 0), new Point(this._SelectedBasePoint.X, this.PreviewPictureBox.Height));
			e.Graphics.DrawLine(Pens.Cyan, new Point(0, this._SelectedBasePoint.Y), new Point(this.PreviewPictureBox.Width, this._SelectedBasePoint.Y));
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000F1AD File Offset: 0x0000D3AD
		private void PreviewPictureBox_MouseMove(object sender, MouseEventArgs e)
		{
			if (!this._LockBasePoint)
			{
				this._SelectedBasePoint = e.Location;
				this.PreviewPictureBox.Invalidate();
			}
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000F1CE File Offset: 0x0000D3CE
		private void PreviewPictureBox_MouseClick(object sender, MouseEventArgs e)
		{
			this._LockBasePoint = !this._LockBasePoint;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000F1DF File Offset: 0x0000D3DF
		private void BasePointNudgeLeftButton_Click(object sender, EventArgs e)
		{
			this._SelectedBasePoint = new Point(this._SelectedBasePoint.X - 1, this._SelectedBasePoint.Y);
			this.PreviewPictureBox.Invalidate();
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000F20F File Offset: 0x0000D40F
		private void BasePointNudgeRightButton_Click(object sender, EventArgs e)
		{
			this._SelectedBasePoint = new Point(this._SelectedBasePoint.X + 1, this._SelectedBasePoint.Y);
			this.PreviewPictureBox.Invalidate();
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000F23F File Offset: 0x0000D43F
		private void BasePointNudgeUpButton_Click(object sender, EventArgs e)
		{
			this._SelectedBasePoint = new Point(this._SelectedBasePoint.X, this._SelectedBasePoint.Y - 1);
			this.PreviewPictureBox.Invalidate();
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000F26F File Offset: 0x0000D46F
		private void BasePointNudgeDownButton_Click(object sender, EventArgs e)
		{
			this._SelectedBasePoint = new Point(this._SelectedBasePoint.X, this._SelectedBasePoint.Y + 1);
			this.PreviewPictureBox.Invalidate();
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000F29F File Offset: 0x0000D49F
		private void OK_Click(object sender, EventArgs e)
		{
			if (!this._LockBasePoint)
			{
				MessageBox.Show(this.LocRM.GetString("SetBasePoint_MustLock"));
				return;
			}
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0000F2C7 File Offset: 0x0000D4C7
		private void Cancel_Click(object sender, EventArgs e)
		{
			this._SelectedBasePoint = this._OriginalBasePoint;
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x04000109 RID: 265
		private ResourceManager LocRM = new ResourceManager("PACNyx_.UIStrings", typeof(MainForm).Assembly);

		// Token: 0x0400010A RID: 266
		private Point _SelectedBasePoint = Point.Empty;

		// Token: 0x0400010B RID: 267
		private bool _LockBasePoint = true;

		// Token: 0x0400010C RID: 268
		private Point _OriginalBasePoint;

		// Token: 0x0400010D RID: 269
		private Image PreviewImage;
	}
}
