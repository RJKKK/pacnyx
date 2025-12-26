using System;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;
using PACNyx;

namespace PACNyx_
{
	// Token: 0x02000003 RID: 3
	public partial class SetEffectBasePointForm : Form
	{
		// Token: 0x06000008 RID: 8 RVA: 0x000027EC File Offset: 0x000009EC
		public SetEffectBasePointForm(DATEffect effect)
		{
			this._Effect = effect;
			this.InitializeComponent();
			this._OriginalBasePoint = this._Effect.BasePoint;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002844 File Offset: 0x00000A44
		private void PreviewPictureBox_Paint(object sender, PaintEventArgs e)
		{
			e.Graphics.DrawImage(this._Effect.Image, new Rectangle(0, 0, this._Effect.Image.Width, this._Effect.Image.Height), new Rectangle(0, 0, this._Effect.Image.Width, this._Effect.Image.Height), GraphicsUnit.Pixel);
			e.Graphics.DrawLine(Pens.Cyan, new Point(this._Effect.BasePoint.X, 0), new Point(this._Effect.BasePoint.X, this.PreviewPictureBox.Height));
			e.Graphics.DrawLine(Pens.Cyan, new Point(0, this._Effect.BasePoint.Y), new Point(this.PreviewPictureBox.Width, this._Effect.BasePoint.Y));
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000294E File Offset: 0x00000B4E
		private void PreviewPictureBox_MouseMove(object sender, MouseEventArgs e)
		{
			if (!this._LockBasePoint)
			{
				this._Effect.BasePoint = e.Location;
				this.PreviewPictureBox.Invalidate();
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002974 File Offset: 0x00000B74
		private void PreviewPictureBox_MouseClick(object sender, MouseEventArgs e)
		{
			this._LockBasePoint = !this._LockBasePoint;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002988 File Offset: 0x00000B88
		private void BasePointNudgeLeftButton_Click(object sender, EventArgs e)
		{
			this._Effect.BasePoint = new Point(this._Effect.BasePoint.X - 1, this._Effect.BasePoint.Y);
			this.PreviewPictureBox.Invalidate();
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000029D8 File Offset: 0x00000BD8
		private void BasePointNudgeRightButton_Click(object sender, EventArgs e)
		{
			this._Effect.BasePoint = new Point(this._Effect.BasePoint.X + 1, this._Effect.BasePoint.Y);
			this.PreviewPictureBox.Invalidate();
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002A28 File Offset: 0x00000C28
		private void BasePointNudgeUpButton_Click(object sender, EventArgs e)
		{
			this._Effect.BasePoint = new Point(this._Effect.BasePoint.X, this._Effect.BasePoint.Y - 1);
			this.PreviewPictureBox.Invalidate();
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002A78 File Offset: 0x00000C78
		private void BasePointNudgeDownButton_Click(object sender, EventArgs e)
		{
			this._Effect.BasePoint = new Point(this._Effect.BasePoint.X, this._Effect.BasePoint.Y + 1);
			this.PreviewPictureBox.Invalidate();
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002AC8 File Offset: 0x00000CC8
		private void OK_Click(object sender, EventArgs e)
		{
			if (!this._LockBasePoint)
			{
				MessageBox.Show(this.LocRM.GetString("SetBasePoint_MustLock"));
				return;
			}
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002AF0 File Offset: 0x00000CF0
		private void Cancel_Click(object sender, EventArgs e)
		{
			this._Effect.BasePoint = this._OriginalBasePoint;
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x04000014 RID: 20
		private ResourceManager LocRM = new ResourceManager("PACNyx_.UIStrings", typeof(MainForm).Assembly);

		// Token: 0x04000015 RID: 21
		private bool _LockBasePoint = true;

		// Token: 0x04000016 RID: 22
		private Point _OriginalBasePoint;

		// Token: 0x04000017 RID: 23
		private DATEffect _Effect;
	}
}
