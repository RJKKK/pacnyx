using System;

namespace PACNyx
{
	// Token: 0x0200000D RID: 13
	internal class EffectImageDataBuilder
	{
		// Token: 0x0400002C RID: 44
		public string Name;

		// Token: 0x0400002D RID: 45
		public int StorageType;

		// Token: 0x0400002E RID: 46
		public int[] Unknown = new int[]
		{
			256,
			256,
			32,
			16,
			112,
			143,
			223
		};

		// Token: 0x0400002F RID: 47
		public int BlockStart;

		// Token: 0x04000030 RID: 48
		public short BlockCount;

		// Token: 0x04000031 RID: 49
		public short Unused;

		// Token: 0x04000032 RID: 50
		public long PixelsAddress;

		// Token: 0x04000033 RID: 51
		public byte[] Pixels;
	}
}
