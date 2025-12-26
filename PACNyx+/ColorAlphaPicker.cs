using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace PACNyx_
{
	// Token: 0x02000006 RID: 6
	public partial class ColorAlphaPicker : Form
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000035D3 File Offset: 0x000017D3
		// (set) Token: 0x0600001E RID: 30 RVA: 0x000035DC File Offset: 0x000017DC
		public Color SelectedColor
		{
			get
			{
				return this._SelectedColor;
			}
			set
			{
				this._SelectedColor = value;
				ColorAlphaPicker.HSV hsv = ColorAlphaPicker.HSV.FromColor(this.SelectedColor);
				this._SelectedH = hsv.Hue;
				this._SelectedS = hsv.Saturation;
				this._SelectedV = hsv.Value;
				this._SelectedA = (int)value.A;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600001F RID: 31 RVA: 0x0000362D File Offset: 0x0000182D
		// (set) Token: 0x06000020 RID: 32 RVA: 0x00003638 File Offset: 0x00001838
		private int SelectedH
		{
			get
			{
				return this._SelectedH;
			}
			set
			{
				this._SelectedH = value;
				Color selectedColor = Color.FromArgb(this.SelectedA, new ColorAlphaPicker.HSV(this.SelectedH, this.SelectedS, this.SelectedV).ToColor());
				this._SelectedColor = selectedColor;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000021 RID: 33 RVA: 0x0000367B File Offset: 0x0000187B
		// (set) Token: 0x06000022 RID: 34 RVA: 0x00003684 File Offset: 0x00001884
		private int SelectedS
		{
			get
			{
				return this._SelectedS;
			}
			set
			{
				this._SelectedS = value;
				Color selectedColor = Color.FromArgb(this.SelectedA, new ColorAlphaPicker.HSV(this.SelectedH, this.SelectedS, this.SelectedV).ToColor());
				this._SelectedColor = selectedColor;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000023 RID: 35 RVA: 0x000036C7 File Offset: 0x000018C7
		// (set) Token: 0x06000024 RID: 36 RVA: 0x000036D0 File Offset: 0x000018D0
		private int SelectedV
		{
			get
			{
				return this._SelectedV;
			}
			set
			{
				this._SelectedV = value;
				Color selectedColor = Color.FromArgb(this.SelectedA, new ColorAlphaPicker.HSV(this.SelectedH, this.SelectedS, this.SelectedV).ToColor());
				this._SelectedColor = selectedColor;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00003713 File Offset: 0x00001913
		// (set) Token: 0x06000026 RID: 38 RVA: 0x0000371C File Offset: 0x0000191C
		private int SelectedA
		{
			get
			{
				return this._SelectedA;
			}
			set
			{
				this._SelectedA = value;
				Color selectedColor = Color.FromArgb(this.SelectedA, new ColorAlphaPicker.HSV(this.SelectedH, this.SelectedS, this.SelectedV).ToColor());
				this._SelectedColor = selectedColor;
			}
		}

		// Token: 0x17000006 RID: 6
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00003760 File Offset: 0x00001960
		private ColorAlphaPicker.HSV SelectedHSV
		{
			set
			{
				this._SelectedH = value.Hue;
				this._SelectedS = value.Saturation;
				this._SelectedV = value.Value;
				Color selectedColor = Color.FromArgb(this.SelectedA, value.ToColor());
				this._SelectedColor = selectedColor;
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000037AC File Offset: 0x000019AC
		public ColorAlphaPicker()
		{
			this.InitializeComponent();
			this.RScrollBar.Tag = this.RedValue;
			this.GScrollBar.Tag = this.GreenValue;
			this.BScrollBar.Tag = this.BlueValue;
			this.AScrollBar.Tag = this.AlphaValue;
			this.CalcColorField();
			using (LinearGradientBrush linearGradientBrush = new LinearGradientBrush(new Rectangle(0, 0, this.HuePictureBox.ClientRectangle.Width, this.HuePictureBox.ClientRectangle.Height), Color.Red, Color.Red, LinearGradientMode.Vertical))
			{
				linearGradientBrush.InterpolationColors = new ColorBlend(7)
				{
					Colors = this.GetHueColors(),
					Positions = this.GetHuePoints()
				};
				this.ColorBar = new Bitmap(this.HuePictureBox.ClientRectangle.Width, this.HuePictureBox.ClientRectangle.Height, PixelFormat.Format32bppArgb);
				using (Graphics graphics = Graphics.FromImage(this.ColorBar))
				{
					graphics.FillRectangle(linearGradientBrush, this.HuePictureBox.ClientRectangle);
				}
			}
			this.AlphaBG = new Bitmap(16, 16);
			using (SolidBrush solidBrush = new SolidBrush(Color.Gray))
			{
				using (Graphics graphics2 = Graphics.FromImage(this.AlphaBG))
				{
					graphics2.FillRectangle(solidBrush, new Rectangle(0, 0, 8, 8));
					graphics2.FillRectangle(solidBrush, new Rectangle(8, 8, 8, 8));
				}
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000039C8 File Offset: 0x00001BC8
		private Color[] GetFieldColors(ref Color centerColor)
		{
			ColorAlphaPicker.HSV other = new ColorAlphaPicker.HSV(this.SelectedH, this.SelectedS, this.SelectedV);
			ColorAlphaPicker.HSV hsv = new ColorAlphaPicker.HSV(other);
			ColorAlphaPicker.HSV hsv2 = new ColorAlphaPicker.HSV(other);
			ColorAlphaPicker.HSV hsv3 = new ColorAlphaPicker.HSV(other);
			ColorAlphaPicker.HSV hsv4 = new ColorAlphaPicker.HSV(other);
			ColorAlphaPicker.HSV hsv5 = new ColorAlphaPicker.HSV(other);
			hsv.Saturation = 0;
			hsv3.Saturation = 0;
			hsv2.Saturation = 255;
			hsv4.Saturation = 255;
			hsv3.Value = 0;
			hsv4.Value = 0;
			hsv.Value = 255;
			hsv2.Value = 255;
			hsv5.Saturation = 127;
			hsv5.Value = 127;
			centerColor = hsv5.ToColor();
			return new Color[]
			{
				hsv.ToColor(),
				hsv2.ToColor(),
				hsv4.ToColor(),
				hsv3.ToColor()
			};
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003AD8 File Offset: 0x00001CD8
		private Point[] GetFieldPoints()
		{
			return new Point[]
			{
				new Point(this.SVPictureBox.ClientRectangle.X, this.SVPictureBox.ClientRectangle.Y),
				new Point(this.SVPictureBox.ClientRectangle.X + this.SVPictureBox.ClientRectangle.Width, this.SVPictureBox.ClientRectangle.Y),
				new Point(this.SVPictureBox.ClientRectangle.X + this.SVPictureBox.Width, this.SVPictureBox.ClientRectangle.Y + this.SVPictureBox.Height),
				new Point(this.SVPictureBox.ClientRectangle.X, this.SVPictureBox.ClientRectangle.Y + this.SVPictureBox.Height)
			};
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003C0C File Offset: 0x00001E0C
		private Color[] GetHueColors()
		{
			return new Color[]
			{
				Color.Red,
				Color.Magenta,
				Color.Blue,
				Color.Cyan,
				Color.Lime,
				Color.Yellow,
				Color.Red
			};
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003CBC File Offset: 0x00001EBC
		private float[] GetHuePoints()
		{
			return new float[]
			{
				0f,
				0.167f,
				0.333f,
				0.5f,
				0.667f,
				0.833f,
				1f
			};
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003CDC File Offset: 0x00001EDC
		private void ColorAlphaPicker_Paint(object sender, PaintEventArgs e)
		{
			Point[] array = new Point[3];
			int num = this.SelectedH;
			if (this.HuePointerAtTop != null && !this.HuePointerAtTop.Value)
			{
				num = 255;
			}
			array[0] = new Point(this.HuePictureBox.Location.X + this.HuePictureBox.Width, (int)((double)((float)this.HuePictureBox.ClientRectangle.Y + (float)this.HuePictureBox.Location.Y) + (double)(255 - num) / 255.0 * (double)this.HuePictureBox.ClientRectangle.Height));
			array[1] = new Point(array[0].X + this.PointerWidth, array[0].Y + this.PointerHeight / 2);
			array[2] = new Point(array[0].X + this.PointerWidth, array[0].Y - this.PointerHeight / 2);
			e.Graphics.FillPolygon(Brushes.Black, array);
			Point[] array2 = new Point[3];
			int num2 = this.SelectedA;
			if (this.AlphaPointerAtTop != null && !this.AlphaPointerAtTop.Value)
			{
				num2 = 255;
			}
			array2[0] = new Point(this.AlphaPictureBox.Location.X, (int)((double)((float)this.AlphaPictureBox.ClientRectangle.Y + (float)this.AlphaPictureBox.Location.Y) + (double)(255 - num2) / 255.0 * (double)this.AlphaPictureBox.ClientRectangle.Height));
			array2[1] = new Point(array2[0].X - this.PointerWidth, array2[0].Y + this.PointerHeight / 2);
			array2[2] = new Point(array2[0].X - this.PointerWidth, array2[0].Y - this.PointerHeight / 2);
			e.Graphics.FillPolygon(Brushes.Black, array2);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003F50 File Offset: 0x00002150
		private void ColorFieldPictureBox_Paint(object sender, PaintEventArgs e)
		{
			e.Graphics.DrawImage(this.ColorField, this.SVPictureBox.ClientRectangle);
			e.Graphics.DrawRectangle(Pens.Black, (int)((double)((float)this.SelectedS) / 255.0 * (double)this.SVPictureBox.ClientRectangle.Width - (double)this.ColorSelectorSize), (int)((double)((float)(255 - this.SelectedV)) / 255.0 * (double)this.SVPictureBox.ClientRectangle.Height - (double)this.ColorSelectorSize), this.ColorSelectorSize * 2, this.ColorSelectorSize * 2);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003FFF File Offset: 0x000021FF
		private void HuePictureBox_Paint(object sender, PaintEventArgs e)
		{
			e.Graphics.DrawImage(this.ColorBar, this.HuePictureBox.ClientRectangle);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00004020 File Offset: 0x00002220
		private void AlphaPictureBox_Paint(object sender, PaintEventArgs e)
		{
			Color color = Color.FromArgb(255, this.SelectedColor);
			Color color2 = Color.FromArgb(0, this.SelectedColor);
			using (TextureBrush textureBrush = new TextureBrush(this.AlphaBG))
			{
				e.Graphics.FillRectangle(textureBrush, this.AlphaPictureBox.ClientRectangle);
			}
			using (LinearGradientBrush linearGradientBrush = new LinearGradientBrush(this.AlphaPictureBox.ClientRectangle, color, color2, 90f))
			{
				e.Graphics.FillRectangle(linearGradientBrush, this.AlphaPictureBox.ClientRectangle);
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000040D4 File Offset: 0x000022D4
		private void SelectedColorPictureBox_Paint(object sender, PaintEventArgs e)
		{
			using (TextureBrush textureBrush = new TextureBrush(this.AlphaBG))
			{
				e.Graphics.FillRectangle(textureBrush, this.SelectedColorPictureBox.ClientRectangle);
			}
			using (Brush brush = new SolidBrush(this.SelectedColor))
			{
				e.Graphics.FillRectangle(brush, this.SelectedColorPictureBox.ClientRectangle);
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000415C File Offset: 0x0000235C
		private void ColorFieldPictureBox_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				this.LMouseDown = true;
				this.ChangeType = ColorAlphaPicker.Change_Type.ColorWheel;
				this.CalcSelectedColorFromSVPoint(e.Location);
				this.SVPictureBox.Invalidate();
				this.AlphaPictureBox.Invalidate();
				this.SelectedColorPictureBox.Invalidate();
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000041B1 File Offset: 0x000023B1
		private void ColorFieldPictureBox_MouseUp(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				this.LMouseDown = false;
				this.ChangeType = ColorAlphaPicker.Change_Type.None;
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000041CE File Offset: 0x000023CE
		private void ColorFieldPictureBox_MouseLeave(object sender, EventArgs e)
		{
			this.LMouseDown = false;
			this.ChangeType = ColorAlphaPicker.Change_Type.None;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000041E0 File Offset: 0x000023E0
		private void ColorFieldPictureBox_MouseMove(object sender, MouseEventArgs e)
		{
			if (this.LMouseDown)
			{
				this.CalcSelectedColorFromSVPoint(e.Location);
				this.SVPictureBox.Invalidate();
				this.AlphaPictureBox.Invalidate();
				this.SelectedColorPictureBox.Invalidate();
				ColorAlphaPicker.RGB rgb = ColorAlphaPicker.RGB.FromHSV(new ColorAlphaPicker.HSV(this.SelectedH, this.SelectedS, this.SelectedV));
				this.RScrollBar.Value = rgb.Red;
				this.GScrollBar.Value = rgb.Green;
				this.BScrollBar.Value = rgb.Blue;
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00004274 File Offset: 0x00002474
		private void HuePictureBox_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				this.LMouseDown = true;
				this.ChangeType = ColorAlphaPicker.Change_Type.Hue;
				this.CalcSelectedColorFromHPoint(e.Location);
				base.Invalidate();
				this.AlphaPictureBox.Invalidate();
				this.SelectedColorPictureBox.Invalidate();
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000042C4 File Offset: 0x000024C4
		private void HuePictureBox_MouseUp(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				this.LMouseDown = false;
				this.ChangeType = ColorAlphaPicker.Change_Type.None;
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000042E1 File Offset: 0x000024E1
		private void HuePictureBox_MouseLeave(object sender, EventArgs e)
		{
			this.LMouseDown = false;
			this.ChangeType = ColorAlphaPicker.Change_Type.None;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000042F4 File Offset: 0x000024F4
		private void HuePictureBox_MouseMove(object sender, MouseEventArgs e)
		{
			if (this.LMouseDown)
			{
				this.CalcSelectedColorFromHPoint(e.Location);
				base.Invalidate();
				this.AlphaPictureBox.Invalidate();
				this.SelectedColorPictureBox.Invalidate();
				ColorAlphaPicker.RGB rgb = ColorAlphaPicker.RGB.FromHSV(new ColorAlphaPicker.HSV(this.SelectedH, this.SelectedS, this.SelectedV));
				this.RScrollBar.Value = rgb.Red;
				this.GScrollBar.Value = rgb.Green;
				this.BScrollBar.Value = rgb.Blue;
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00004381 File Offset: 0x00002581
		private void AlphaPictureBox_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				this.LMouseDown = true;
				this.ChangeType = ColorAlphaPicker.Change_Type.Hue;
				this.CalcSelectedColorFromAPoint(e.Location);
				base.Invalidate();
				this.SelectedColorPictureBox.Invalidate();
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000043BB File Offset: 0x000025BB
		private void AlphaPictureBox_MouseUp(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				this.LMouseDown = false;
				this.ChangeType = ColorAlphaPicker.Change_Type.None;
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000043D8 File Offset: 0x000025D8
		private void AlphaPictureBox_MouseLeave(object sender, EventArgs e)
		{
			this.LMouseDown = false;
			this.ChangeType = ColorAlphaPicker.Change_Type.None;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000043E8 File Offset: 0x000025E8
		private void AlphaPictureBox_MouseMove(object sender, MouseEventArgs e)
		{
			if (this.LMouseDown)
			{
				this.CalcSelectedColorFromAPoint(e.Location);
				base.Invalidate();
				this.SelectedColorPictureBox.Invalidate();
				this.AScrollBar.Value = this.SelectedA;
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00004420 File Offset: 0x00002620
		private void hScrollBar_ValueChanged(object sender, EventArgs e)
		{
			HScrollBar hscrollBar = sender as HScrollBar;
			(hscrollBar.Tag as Label).Text = hscrollBar.Value.ToString();
			if (this.ChangeType == ColorAlphaPicker.Change_Type.None)
			{
				this.ChangeType = ColorAlphaPicker.Change_Type.Scrollbars;
				this._SelectedColor = Color.FromArgb(this.AScrollBar.Value, this.RScrollBar.Value, this.GScrollBar.Value, this.BScrollBar.Value);
				ColorAlphaPicker.HSV hsv = ColorAlphaPicker.HSV.FromColor(this.SelectedColor);
				this._SelectedH = hsv.Hue;
				this._SelectedS = hsv.Saturation;
				this._SelectedV = hsv.Value;
				this._SelectedA = this.AScrollBar.Value;
				base.Invalidate();
				this.SVPictureBox.Invalidate();
				this.HuePictureBox.Invalidate();
				this.AlphaPictureBox.Invalidate();
				this.SelectedColorPictureBox.Invalidate();
				this.ChangeType = ColorAlphaPicker.Change_Type.None;
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00004516 File Offset: 0x00002716
		private void OK_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00004520 File Offset: 0x00002720
		private void CalcSelectedColorFromSVPoint(Point p)
		{
			if (p.X < 0)
			{
				p.X = 0;
			}
			if (p.X > this.SVPictureBox.ClientRectangle.Width)
			{
				p.X = this.SVPictureBox.ClientRectangle.Width;
			}
			if (p.Y < 0)
			{
				p.Y = 0;
			}
			if (p.Y > this.SVPictureBox.ClientRectangle.Height)
			{
				p.Y = this.SVPictureBox.ClientRectangle.Height;
			}
			ColorAlphaPicker.HSV selectedHSV = new ColorAlphaPicker.HSV(this.SelectedH, (int)((double)((float)p.X / (float)this.SVPictureBox.ClientRectangle.Width) * 255.0), (int)((double)((float)(this.SVPictureBox.ClientRectangle.Height - p.Y) / (float)this.SVPictureBox.ClientRectangle.Height) * 255.0));
			this.SelectedHSV = selectedHSV;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000463C File Offset: 0x0000283C
		private void CalcSelectedColorFromHPoint(Point p)
		{
			if (p.X < 0)
			{
				p.X = 0;
			}
			else if (p.X > this.HuePictureBox.ClientRectangle.Width)
			{
				p.X = this.HuePictureBox.ClientRectangle.Width;
			}
			if (p.Y <= 0)
			{
				this.HuePointerAtTop = new bool?(false);
				if (p.Y < 0)
				{
					p.Y = 0;
				}
			}
			else if (p.Y >= this.HuePictureBox.ClientRectangle.Height)
			{
				this.HuePointerAtTop = new bool?(true);
				if (p.Y > this.HuePictureBox.ClientRectangle.Height)
				{
					p.Y = this.HuePictureBox.ClientRectangle.Height;
				}
			}
			else
			{
				this.HuePointerAtTop = null;
			}
			ColorAlphaPicker.HSV selectedHSV = new ColorAlphaPicker.HSV((int)((double)((float)(this.HuePictureBox.ClientRectangle.Height - p.Y) / (float)this.HuePictureBox.ClientRectangle.Height) * 255.0), this.SelectedS, this.SelectedV);
			this.SelectedHSV = selectedHSV;
			this.CalcColorField();
			this.SVPictureBox.Invalidate();
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00004794 File Offset: 0x00002994
		private void CalcSelectedColorFromAPoint(Point p)
		{
			if (p.X < 0)
			{
				p.X = 0;
			}
			else if (p.X > this.AlphaPictureBox.ClientRectangle.Width)
			{
				p.X = this.AlphaPictureBox.ClientRectangle.Width;
			}
			if (p.Y <= 0)
			{
				this.AlphaPointerAtTop = new bool?(false);
				if (p.Y < 0)
				{
					p.Y = 0;
				}
			}
			else if (p.Y >= this.AlphaPictureBox.ClientRectangle.Height)
			{
				this.AlphaPointerAtTop = new bool?(true);
				if (p.Y > this.AlphaPictureBox.ClientRectangle.Height)
				{
					p.Y = this.AlphaPictureBox.ClientRectangle.Height;
				}
			}
			else
			{
				this.AlphaPointerAtTop = null;
			}
			this.SelectedA = (int)((double)((float)(this.AlphaPictureBox.ClientRectangle.Height - p.Y) / (float)this.AlphaPictureBox.ClientRectangle.Height) * 255.0);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000048C8 File Offset: 0x00002AC8
		private void CalcColorField()
		{
			using (PathGradientBrush pathGradientBrush = new PathGradientBrush(this.GetFieldPoints()))
			{
				pathGradientBrush.CenterPoint = new Point(this.SVPictureBox.ClientRectangle.X + this.SVPictureBox.ClientRectangle.Width / 2, this.SVPictureBox.ClientRectangle.Y + this.SVPictureBox.ClientRectangle.Height / 2);
				Color white = Color.White;
				pathGradientBrush.SurroundColors = this.GetFieldColors(ref white);
				pathGradientBrush.CenterColor = white;
				this.ColorField = new Bitmap(this.SVPictureBox.ClientRectangle.Width, this.SVPictureBox.ClientRectangle.Height);
				using (Graphics graphics = Graphics.FromImage(this.ColorField))
				{
					graphics.FillRectangle(pathGradientBrush, this.SVPictureBox.ClientRectangle);
				}
			}
		}

		// Token: 0x04000027 RID: 39
		private readonly int ColorSelectorSize = 3;

		// Token: 0x04000028 RID: 40
		private readonly int PointerHeight = 10;

		// Token: 0x04000029 RID: 41
		private readonly int PointerWidth = 7;

		// Token: 0x0400002A RID: 42
		private bool LMouseDown;

		// Token: 0x0400002B RID: 43
		private ColorAlphaPicker.Change_Type ChangeType = ColorAlphaPicker.Change_Type.None;

		// Token: 0x0400002C RID: 44
		public bool? HuePointerAtTop = null;

		// Token: 0x0400002D RID: 45
		public bool? AlphaPointerAtTop = null;

		// Token: 0x0400002E RID: 46
		private int _SelectedH;

		// Token: 0x0400002F RID: 47
		private int _SelectedS;

		// Token: 0x04000030 RID: 48
		private int _SelectedV;

		// Token: 0x04000031 RID: 49
		private int _SelectedA = 255;

		// Token: 0x04000032 RID: 50
		private Color _SelectedColor = Color.White;

		// Token: 0x04000033 RID: 51
		private Bitmap ColorField;

		// Token: 0x04000034 RID: 52
		private Bitmap ColorBar;

		// Token: 0x04000035 RID: 53
		private Bitmap AlphaBG;

		// Token: 0x02000007 RID: 7
		private class RGB
		{
			// Token: 0x06000046 RID: 70 RVA: 0x0000527F File Offset: 0x0000347F
			public static ColorAlphaPicker.RGB FromColor(Color clr)
			{
				return new ColorAlphaPicker.RGB((int)clr.R, (int)clr.G, (int)clr.B);
			}

			// Token: 0x06000047 RID: 71 RVA: 0x0000529B File Offset: 0x0000349B
			public static ColorAlphaPicker.RGB FromHSV(ColorAlphaPicker.HSV hsv)
			{
				return hsv.ToRGB();
			}

			// Token: 0x06000048 RID: 72 RVA: 0x000052A3 File Offset: 0x000034A3
			public RGB(int r, int g, int b)
			{
				this.Red = r;
				this.Green = g;
				this.Blue = b;
			}

			// Token: 0x06000049 RID: 73 RVA: 0x000052C0 File Offset: 0x000034C0
			public override string ToString()
			{
				return string.Format("({0},{1},{2})", this.Red, this.Green, this.Blue);
			}

			// Token: 0x0600004A RID: 74 RVA: 0x000052F0 File Offset: 0x000034F0
			public ColorAlphaPicker.HSV ToHSV()
			{
				double num = (double)this.Red / 255.0;
				double num2 = (double)this.Green / 255.0;
				double num3 = (double)this.Blue / 255.0;
				double num4 = Math.Min(Math.Min(num, num2), num3);
				double num5 = Math.Max(Math.Max(num, num2), num3);
				double num6 = num5;
				double num7 = num5 - num4;
				double num8;
				double num9;
				if (num5 == 0.0 || num7 == 0.0)
				{
					num8 = 0.0;
					num9 = 0.0;
				}
				else
				{
					num8 = num7 / num5;
					if (num == num5)
					{
						num9 = (num2 - num3) / num7;
					}
					else if (num2 == num5)
					{
						num9 = 2.0 + (num3 - num) / num7;
					}
					else
					{
						num9 = 4.0 + (num - num2) / num7;
					}
				}
				num9 *= 60.0;
				if (num9 < 0.0)
				{
					num9 += 360.0;
				}
				return new ColorAlphaPicker.HSV((int)(num9 / 360.0 * 255.0), (int)(num8 * 255.0), (int)(num6 * 255.0));
			}

			// Token: 0x0400004A RID: 74
			public int Red;

			// Token: 0x0400004B RID: 75
			public int Green;

			// Token: 0x0400004C RID: 76
			public int Blue;
		}

		// Token: 0x02000008 RID: 8
		private class HSV
		{
			// Token: 0x0600004B RID: 75 RVA: 0x0000542C File Offset: 0x0000362C
			public static ColorAlphaPicker.HSV FromColor(Color clr)
			{
				ColorAlphaPicker.RGB rgb = new ColorAlphaPicker.RGB((int)clr.R, (int)clr.G, (int)clr.B);
				return rgb.ToHSV();
			}

			// Token: 0x0600004C RID: 76 RVA: 0x0000545A File Offset: 0x0000365A
			public static ColorAlphaPicker.HSV FromRGB(ColorAlphaPicker.RGB rgb)
			{
				return rgb.ToHSV();
			}

			// Token: 0x0600004D RID: 77 RVA: 0x00005462 File Offset: 0x00003662
			public HSV(int h, int s, int v)
			{
				this.Hue = h;
				this.Saturation = s;
				this.Value = v;
			}

			// Token: 0x0600004E RID: 78 RVA: 0x0000547F File Offset: 0x0000367F
			public HSV(ColorAlphaPicker.HSV other)
			{
				this.Hue = other.Hue;
				this.Saturation = other.Saturation;
				this.Value = other.Value;
			}

			// Token: 0x0600004F RID: 79 RVA: 0x000054AB File Offset: 0x000036AB
			public override string ToString()
			{
				return string.Format("({0},{1},{2})", this.Hue, this.Saturation, this.Value);
			}

			// Token: 0x06000050 RID: 80 RVA: 0x000054D8 File Offset: 0x000036D8
			public ColorAlphaPicker.RGB ToRGB()
			{
				double num = 0.0;
				double num2 = 0.0;
				double num3 = 0.0;
				double num4 = (double)this.Hue / 255.0 * 360.0 % 360.0;
				double num5 = (double)this.Saturation / 255.0;
				double num6 = (double)this.Value / 255.0;
				if (num5 == 0.0)
				{
					num = num6;
					num2 = num6;
					num3 = num6;
				}
				else
				{
					double num7 = num4 / 60.0;
					int num8 = (int)Math.Floor(num7);
					double num9 = num7 - (double)num8;
					double num10 = num6 * (1.0 - num5);
					double num11 = num6 * (1.0 - num5 * num9);
					double num12 = num6 * (1.0 - num5 * (1.0 - num9));
					switch (num8)
					{
					case 0:
						num = num6;
						num2 = num12;
						num3 = num10;
						break;
					case 1:
						num = num11;
						num2 = num6;
						num3 = num10;
						break;
					case 2:
						num = num10;
						num2 = num6;
						num3 = num12;
						break;
					case 3:
						num = num10;
						num2 = num11;
						num3 = num6;
						break;
					case 4:
						num = num12;
						num2 = num10;
						num3 = num6;
						break;
					case 5:
						num = num6;
						num2 = num10;
						num3 = num11;
						break;
					}
				}
				return new ColorAlphaPicker.RGB((int)(num * 255.0), (int)(num2 * 255.0), (int)(num3 * 255.0));
			}

			// Token: 0x06000051 RID: 81 RVA: 0x0000565C File Offset: 0x0000385C
			public Color ToColor()
			{
				ColorAlphaPicker.RGB rgb = this.ToRGB();
				return Color.FromArgb(rgb.Red, rgb.Green, rgb.Blue);
			}

			// Token: 0x0400004D RID: 77
			public int Hue;

			// Token: 0x0400004E RID: 78
			public int Saturation;

			// Token: 0x0400004F RID: 79
			public int Value;
		}

		// Token: 0x02000009 RID: 9
		private enum Change_Type
		{
			// Token: 0x04000051 RID: 81
			ColorWheel,
			// Token: 0x04000052 RID: 82
			Hue,
			// Token: 0x04000053 RID: 83
			Scrollbars,
			// Token: 0x04000054 RID: 84
			None
		}
	}
}
