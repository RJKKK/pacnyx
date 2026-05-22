using System;

namespace PACNyx
{
	// Token: 0x02000009 RID: 9
	internal class BodyPartBuilder
	{
		// Token: 0x0600001C RID: 28 RVA: 0x00002AAC File Offset: 0x00000CAC
		public BodyPartBuilder()
		{
			for (int i = 0; i < 5; i++)
			{
				this.Unknown[i] = 0;
			}
		}

		// Token: 0x04000018 RID: 24
		public int XTranslation;

		// Token: 0x04000019 RID: 25
		public int YTranslation;

		// Token: 0x0400001A RID: 26
		public int XScalePop;

		// Token: 0x0400001B RID: 27
		public int YScalePop;

		// Token: 0x0400001C RID: 28
		public FlipFlags Flip;

		// Token: 0x0400001D RID: 29
		public int XScale = 1000;

		// Token: 0x0400001E RID: 30
		public int YScale = 1000;

		// Token: 0x0400001F RID: 31
		public int Rotation;

		// Token: 0x04000020 RID: 32
		public int Alpha = -1;

		// Token: 0x04000021 RID: 33
		public int HueABGR;

		// Token: 0x04000022 RID: 34
		public int ImageIndex;

		// Token: 0x04000023 RID: 35
		public int ImageXPosHalf;

		// Token: 0x04000024 RID: 36
		public int ImageYPosHalf;

		// Token: 0x04000025 RID: 37
		public int ImageWidthHalf;

		// Token: 0x04000026 RID: 38
		public int ImageHeightHalf;

		// Token: 0x04000027 RID: 39
		public int Layer;

		// Token: 0x04000028 RID: 40
		public int XOrigin;

		// Token: 0x04000029 RID: 41
		public int YOrigin;

		// Token: 0x0400002A RID: 42
		public int[] Unknown = new int[5];
	}
}
