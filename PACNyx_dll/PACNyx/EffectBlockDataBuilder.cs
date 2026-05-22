using System;

namespace PACNyx
{
	// Token: 0x02000007 RID: 7
	internal class EffectBlockDataBuilder
	{
		// Token: 0x0400000F RID: 15
		public int DestXPos;

		// Token: 0x04000010 RID: 16
		public int DestYPos;

		// Token: 0x04000011 RID: 17
		public int Width;

		// Token: 0x04000012 RID: 18
		public int Height;

		// Token: 0x04000013 RID: 19
		public short SourceXPos;

		// Token: 0x04000014 RID: 20
		public short SourceYPos;

		// Token: 0x04000015 RID: 21
		public short TextureID;

		// Token: 0x04000016 RID: 22
		public byte[] Unused = new byte[2];
	}
}
