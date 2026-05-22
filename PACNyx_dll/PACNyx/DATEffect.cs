using System;
using System.Drawing;

namespace PACNyx
{
	// Token: 0x02000010 RID: 16
	public class DATEffect
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002EA1 File Offset: 0x000010A1
		public int BlockCountX
		{
			get
			{
				return this._BlocksEnabled.GetLength(1);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002EAF File Offset: 0x000010AF
		public int BlockCountY
		{
			get
			{
				return this._BlocksEnabled.GetLength(0);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002EBD File Offset: 0x000010BD
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00002EC5 File Offset: 0x000010C5
		public Bitmap Image
		{
			get
			{
				return this._Image;
			}
			set
			{
				this._Image = value;
				this._BlocksEnabled = new bool[this._Image.Height / 16, this._Image.Width / 16];
				this.BasePoint = this.BasePoint;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002F04 File Offset: 0x00001104
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00002F34 File Offset: 0x00001134
		public Point BasePoint
		{
			get
			{
				return new Point(-this.Bounds.Left, -this.Bounds.Top);
			}
			set
			{
				this._Bounds = new Rectangle(-value.X, -value.Y, this._Image.Width, this._Image.Height);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002F67 File Offset: 0x00001167
		public Rectangle Bounds
		{
			get
			{
				return this._Bounds;
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002F6F File Offset: 0x0000116F
		public bool IsBlockEnabled(int x, int y)
		{
			return this._BlocksEnabled[y, x];
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002F7E File Offset: 0x0000117E
		public void SetBlockEnabled(int x, int y, bool enabled)
		{
			this._BlocksEnabled[y, x] = enabled;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002F8E File Offset: 0x0000118E
		public void CalculateEnabledBlocks()
		{
			this.CalculateEnabledBlocks(this._Image);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002F9C File Offset: 0x0000119C
		private void CalculateEnabledBlocks(Bitmap image)
		{
			int num = image.Width / 16;
			int num2 = image.Height / 16;
			this._BlocksEnabled = new bool[num2, num];
			for (int i = 0; i < num2; i++)
			{
				for (int j = 0; j < num; j++)
				{
					this._BlocksEnabled[i, j] = !this.IsBlockEmpty(j, i);
				}
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002FFC File Offset: 0x000011FC
		private bool IsBlockEmpty(int blockXPos, int blockYPos)
		{
			bool result = true;
			int num = blockXPos * 16;
			int num2 = blockYPos * 16;
			for (int i = num2; i < num2 + 16; i++)
			{
				bool flag = true;
				for (int j = num; j < num + 16; j++)
				{
					if (this._Image.GetPixel(j, i) != DATEffect.EmptyColor)
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					result = false;
					break;
				}
			}
			return result;
		}

		// Token: 0x0400004B RID: 75
		private static Color EmptyColor = Color.FromArgb(0, 0, 0, 0);

		// Token: 0x0400004C RID: 76
		private Bitmap _Image;

		// Token: 0x0400004D RID: 77
		private bool[,] _BlocksEnabled;

		// Token: 0x0400004E RID: 78
		private Rectangle _Bounds;
	}
}
