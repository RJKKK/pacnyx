using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;
using PACNyx;

namespace PACNyx_
{
	// Token: 0x02000004 RID: 4
	public partial class NewBodyPartForm : Form
	{
		// Token: 0x06000014 RID: 20 RVA: 0x00002DF8 File Offset: 0x00000FF8
		public NewBodyPartForm(OrderedDictionary spriteSheets)
		{
			this.InitializeComponent();
			this._SpriteSheets = spriteSheets;
			this.BodyPart = new DATBodyPart();
			this.BodyPart.SrcRect.Width = 64;
			this.BodyPart.SrcRect.Height = 64;
			foreach (object obj in spriteSheets)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this.SpriteSheetComboBox.Items.Add(dictionaryEntry.Key as string);
			}
			this.SpriteSheetComboBox.SelectedIndex = 0;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002ED0 File Offset: 0x000010D0
		private void SpriteSheetComboBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.BodyPart != null)
			{
				Bitmap bitmap = this._SpriteSheets[this.SpriteSheetComboBox.SelectedItem as string] as Bitmap;
				this.BodyPart.SpriteSheet = bitmap;
				this.SpriteSheetPictureBox.Image = bitmap;
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002F20 File Offset: 0x00001120
		private void SpriteSheetPictureBox_Paint(object sender, PaintEventArgs e)
		{
			if (this.BodyPart != null)
			{
				switch (this._CurrentState)
				{
				case NewBodyPartForm.State.Position:
				{
					Point point = this.TranslateZoomInvMousePosition(new Point(this.BodyPart.SrcRect.X, this.BodyPart.SrcRect.Y));
					e.Graphics.DrawLine(Pens.Cyan, new Point(point.X, 0), new Point(point.X, this.SpriteSheetPictureBox.Height));
					e.Graphics.DrawLine(Pens.Cyan, new Point(0, point.Y), new Point(this.SpriteSheetPictureBox.Width, point.Y));
					return;
				}
				case NewBodyPartForm.State.Scale:
				case NewBodyPartForm.State.None:
				{
					Point point2 = this.TranslateZoomInvMousePosition(new Point(this.BodyPart.SrcRect.X, this.BodyPart.SrcRect.Y));
					Point point3 = this.TranslateZoomInvMousePosition(new Point(this.BodyPart.SrcRect.Right, this.BodyPart.SrcRect.Bottom));
					e.Graphics.DrawRectangle(Pens.Cyan, new Rectangle(point2.X, point2.Y, point3.X - point2.X, point3.Y - point2.Y));
					break;
				}
				default:
					return;
				}
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003080 File Offset: 0x00001280
		private void SpriteSheetPictureBox_MouseMove(object sender, MouseEventArgs e)
		{
			switch (this._CurrentState)
			{
			case NewBodyPartForm.State.Position:
				if (this.BodyPart != null)
				{
					Point point = this.TranslateZoomMousePosition(e.Location);
					this.BodyPart.SrcRect.X = point.X;
					this.BodyPart.SrcRect.Y = point.Y;
				}
				this.SpriteSheetPictureBox.Invalidate();
				return;
			case NewBodyPartForm.State.Scale:
				if (this.BodyPart != null)
				{
					Point point2 = this.TranslateZoomMousePosition(e.Location);
					this.BodyPart.SrcRect.Width = point2.X - this.BodyPart.SrcRect.X;
					this.BodyPart.DestRect.Width = this.BodyPart.SrcRect.Width;
					this.BodyPart.Origin.X = this.BodyPart.SrcRect.Width / 2;
					this.BodyPart.SrcRect.Height = point2.Y - this.BodyPart.SrcRect.Y;
					this.BodyPart.DestRect.Height = this.BodyPart.SrcRect.Height;
					this.BodyPart.Origin.Y = this.BodyPart.SrcRect.Height / 2;
				}
				this.SpriteSheetPictureBox.Invalidate();
				return;
			default:
				return;
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000031EC File Offset: 0x000013EC
		private void SpriteSheetPictureBox_MouseClick(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				switch (this._CurrentState)
				{
				case NewBodyPartForm.State.Position:
					this._CurrentState = NewBodyPartForm.State.Scale;
					this.InstructionLabel.Text = this.LocRM.GetString("NewBodyPart_ClickBottomRight");
					return;
				case NewBodyPartForm.State.Scale:
					this._CurrentState = NewBodyPartForm.State.None;
					this.InstructionLabel.Text = this.LocRM.GetString("NewBodyPart_Complete");
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003261 File Offset: 0x00001461
		private void OKButton_Click(object sender, EventArgs e)
		{
			if (this._CurrentState == NewBodyPartForm.State.None)
			{
				base.DialogResult = DialogResult.OK;
				return;
			}
			MessageBox.Show(this.LocRM.GetString("NewBodyPart_NeedRect"));
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000328A File Offset: 0x0000148A
		private void CancelButton_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00003294 File Offset: 0x00001494
		private Point TranslateZoomMousePosition(Point coordinates)
		{
			if (this.SpriteSheetPictureBox.Image == null)
			{
				return coordinates;
			}
			if (this.SpriteSheetPictureBox.Width == 0 || this.SpriteSheetPictureBox.Height == 0 || this.SpriteSheetPictureBox.Image.Width == 0 || this.SpriteSheetPictureBox.Image.Height == 0)
			{
				return coordinates;
			}
			float num = (float)this.SpriteSheetPictureBox.Image.Width / (float)this.SpriteSheetPictureBox.Image.Height;
			float num2 = (float)this.SpriteSheetPictureBox.Width / (float)this.SpriteSheetPictureBox.Height;
			float num3 = (float)coordinates.X;
			float num4 = (float)coordinates.Y;
			if (num > num2)
			{
				float num5 = (float)this.SpriteSheetPictureBox.Image.Width / (float)this.SpriteSheetPictureBox.Width;
				num3 *= num5;
				float num6 = (float)this.SpriteSheetPictureBox.Width / (float)this.SpriteSheetPictureBox.Image.Width;
				float num7 = num6 * (float)this.SpriteSheetPictureBox.Image.Height;
				float num8 = (float)this.SpriteSheetPictureBox.Height - num7;
				num8 /= 2f;
				num4 -= num8;
				num4 /= num6;
			}
			else
			{
				float num9 = (float)this.SpriteSheetPictureBox.Image.Height / (float)this.SpriteSheetPictureBox.Height;
				num4 *= num9;
				float num10 = (float)this.SpriteSheetPictureBox.Height / (float)this.SpriteSheetPictureBox.Image.Height;
				float num11 = num10 * (float)this.SpriteSheetPictureBox.Image.Width;
				float num12 = (float)this.SpriteSheetPictureBox.Width - num11;
				num12 /= 2f;
				num3 -= num12;
				num3 /= num10;
			}
			return new Point((int)num3, (int)num4);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00003458 File Offset: 0x00001658
		private Point TranslateZoomInvMousePosition(Point coordinates)
		{
			if (this.SpriteSheetPictureBox.Image == null)
			{
				return coordinates;
			}
			if (this.SpriteSheetPictureBox.Width == 0 || this.SpriteSheetPictureBox.Height == 0 || this.SpriteSheetPictureBox.Image.Width == 0 || this.SpriteSheetPictureBox.Image.Height == 0)
			{
				return coordinates;
			}
			float num = (float)this.SpriteSheetPictureBox.Image.Width / (float)this.SpriteSheetPictureBox.Image.Height;
			float num2 = (float)this.SpriteSheetPictureBox.Width / (float)this.SpriteSheetPictureBox.Height;
			float num3 = (float)coordinates.X;
			float num4 = (float)coordinates.Y;
			if (num > num2)
			{
				float num5 = (float)this.SpriteSheetPictureBox.Width / (float)this.SpriteSheetPictureBox.Image.Width;
				num3 *= num5;
				float num6 = num5 * (float)this.SpriteSheetPictureBox.Image.Height;
				float num7 = (float)this.SpriteSheetPictureBox.Height - num6;
				num7 /= 2f;
				num4 *= num5;
				num4 += num7;
			}
			else
			{
				float num8 = (float)this.SpriteSheetPictureBox.Height / (float)this.SpriteSheetPictureBox.Image.Height;
				num4 *= num8;
				float num9 = num8 * (float)this.SpriteSheetPictureBox.Image.Width;
				float num10 = (float)this.SpriteSheetPictureBox.Width - num9;
				num10 /= 2f;
				num3 *= num8;
				num3 += num10;
			}
			return new Point((int)num3, (int)num4);
		}

		// Token: 0x0400001F RID: 31
		private ResourceManager LocRM = new ResourceManager("PACNyx_.UIStrings", typeof(MainForm).Assembly);

		// Token: 0x04000020 RID: 32
		private NewBodyPartForm.State _CurrentState;

		// Token: 0x04000021 RID: 33
		private OrderedDictionary _SpriteSheets;

		// Token: 0x04000022 RID: 34
		public DATBodyPart BodyPart;

		// Token: 0x02000005 RID: 5
		private enum State
		{
			// Token: 0x04000024 RID: 36
			Position,
			// Token: 0x04000025 RID: 37
			Scale,
			// Token: 0x04000026 RID: 38
			None
		}
	}
}
