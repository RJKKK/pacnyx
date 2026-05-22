using System;
using System.Drawing;

namespace PACNyx
{
	// Token: 0x0200000F RID: 15
	public class DATBodyPart
	{
		// Token: 0x0600002B RID: 43 RVA: 0x00002D48 File Offset: 0x00000F48
		public DATBodyPart Clone()
		{
			return new DATBodyPart
			{
				SpriteSheet = this.SpriteSheet,
				Flip = this.Flip,
				Layer = this.Layer,
				SrcRect = this.SrcRect,
				DestRect = this.DestRect,
				Origin = this.Origin,
				Rotation = this.Rotation,
				Color = this.Color,
				XScale = this.XScale,
				YScale = this.YScale
			};
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002DD4 File Offset: 0x00000FD4
		public void Reset()
		{
			this.SpriteSheet = DATBodyPart.DefaultSpriteSheet;
			this.Flip = DATBodyPart.DefaultFlip;
			this.Layer = DATBodyPart.DefaultLayer;
			this.SrcRect = DATBodyPart.DefaultRect;
			this.DestRect = DATBodyPart.DefaultRect;
			this.Origin = DATBodyPart.DefaultOrigin;
			this.Rotation = DATBodyPart.DefaultRotation;
			this.Color = DATBodyPart.DefaultColor;
			this.XScale = DATBodyPart.DefaultScale;
			this.YScale = DATBodyPart.DefaultScale;
		}

		// Token: 0x04000039 RID: 57
		private static readonly Bitmap DefaultSpriteSheet = null;

		// Token: 0x0400003A RID: 58
		private static readonly FlipFlags DefaultFlip = FlipFlags.None;

		// Token: 0x0400003B RID: 59
		private static readonly int DefaultLayer = 0;

		// Token: 0x0400003C RID: 60
		private static readonly Rectangle DefaultRect = Rectangle.Empty;

		// Token: 0x0400003D RID: 61
		private static readonly Point DefaultOrigin = Point.Empty;

		// Token: 0x0400003E RID: 62
		private static readonly float DefaultRotation = 0f;

		// Token: 0x0400003F RID: 63
		private static readonly Color DefaultColor = Color.Black;

		// Token: 0x04000040 RID: 64
		private static readonly float DefaultScale = 1f;

		// Token: 0x04000041 RID: 65
		public Bitmap SpriteSheet = DATBodyPart.DefaultSpriteSheet;

		// Token: 0x04000042 RID: 66
		public FlipFlags Flip = DATBodyPart.DefaultFlip;

		// Token: 0x04000043 RID: 67
		public int Layer = DATBodyPart.DefaultLayer;

		// Token: 0x04000044 RID: 68
		public Rectangle SrcRect = DATBodyPart.DefaultRect;

		// Token: 0x04000045 RID: 69
		public Rectangle DestRect = DATBodyPart.DefaultRect;

		// Token: 0x04000046 RID: 70
		public Point Origin = DATBodyPart.DefaultOrigin;

		// Token: 0x04000047 RID: 71
		public float Rotation = DATBodyPart.DefaultRotation;

		// Token: 0x04000048 RID: 72
		public Color Color = DATBodyPart.DefaultColor;

		// Token: 0x04000049 RID: 73
		public float XScale = DATBodyPart.DefaultScale;

		// Token: 0x0400004A RID: 74
		public float YScale = DATBodyPart.DefaultScale;
	}
}
