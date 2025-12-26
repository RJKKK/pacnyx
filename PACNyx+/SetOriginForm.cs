using System;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;
using PACNyx;

namespace PACNyx_
{
	// Token: 0x0200001D RID: 29
	public partial class SetOriginForm : Form
	{
		// Token: 0x0600019C RID: 412 RVA: 0x000136D4 File Offset: 0x000118D4
		public SetOriginForm(DATBodyPart part)
		{
			this._Part = part;
			this._OriginalOrigin = this._Part.Origin;
			this.InitializeComponent();
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0001372C File Offset: 0x0001192C
		private void PartPictureBox_Paint(object sender, PaintEventArgs e)
		{
			Rectangle destRect = new Rectangle(0, 0, this._Part.SrcRect.Width, this._Part.SrcRect.Height);
			if ((this._Part.Flip & FlipFlags.Horizontal) == FlipFlags.Horizontal)
			{
				destRect = new Rectangle(destRect.X + destRect.Width, destRect.Y, -destRect.Width, destRect.Height);
			}
			if ((this._Part.Flip & FlipFlags.Vertical) == FlipFlags.Vertical)
			{
				destRect = new Rectangle(destRect.X, destRect.Y + destRect.Height, destRect.Width, -destRect.Height);
			}
			e.Graphics.DrawImage(this._Part.SpriteSheet, destRect, this._Part.SrcRect, GraphicsUnit.Pixel);
			e.Graphics.DrawLine(Pens.Cyan, new Point(this._Part.Origin.X, 0), new Point(this._Part.Origin.X, this.PartPictureBox.Height));
			e.Graphics.DrawLine(Pens.Cyan, new Point(0, this._Part.Origin.Y), new Point(this.PartPictureBox.Width, this._Part.Origin.Y));
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00013889 File Offset: 0x00011A89
		private void PartPictureBox_MouseMove(object sender, MouseEventArgs e)
		{
			if (!this._LockOrigin)
			{
				this._Part.Origin = e.Location;
				this.PartPictureBox.Invalidate();
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x000138AF File Offset: 0x00011AAF
		private void PartPictureBox_MouseClick(object sender, MouseEventArgs e)
		{
			this._LockOrigin = !this._LockOrigin;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x000138C0 File Offset: 0x00011AC0
		private void BodyPartNudgeLeftButton_Click(object sender, EventArgs e)
		{
			DATBodyPart part = this._Part;
			part.Origin.X = part.Origin.X - 1;
			this.PartPictureBox.Invalidate();
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x000138E5 File Offset: 0x00011AE5
		private void BodyPartNudgeRightButton_Click(object sender, EventArgs e)
		{
			DATBodyPart part = this._Part;
			part.Origin.X = part.Origin.X + 1;
			this.PartPictureBox.Invalidate();
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0001390A File Offset: 0x00011B0A
		private void BodyPartNudgeUpButton_Click(object sender, EventArgs e)
		{
			DATBodyPart part = this._Part;
			part.Origin.Y = part.Origin.Y - 1;
			this.PartPictureBox.Invalidate();
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0001392F File Offset: 0x00011B2F
		private void BodyPartNudgeDownButton_Click(object sender, EventArgs e)
		{
			DATBodyPart part = this._Part;
			part.Origin.Y = part.Origin.Y + 1;
			this.PartPictureBox.Invalidate();
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00013954 File Offset: 0x00011B54
		private void OK_Click(object sender, EventArgs e)
		{
			if (!this._LockOrigin)
			{
				MessageBox.Show(this.LocRM.GetString("SetOrigin_MustLock"));
				return;
			}
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0001397C File Offset: 0x00011B7C
		private void Cancel_Click(object sender, EventArgs e)
		{
			this._Part.Origin = this._OriginalOrigin;
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x04000185 RID: 389
		private ResourceManager LocRM = new ResourceManager("PACNyx_.UIStrings", typeof(MainForm).Assembly);

		// Token: 0x04000186 RID: 390
		private bool _LockOrigin = true;

		// Token: 0x04000187 RID: 391
		private Point _OriginalOrigin;

		// Token: 0x04000188 RID: 392
		private DATBodyPart _Part;
	}
}
