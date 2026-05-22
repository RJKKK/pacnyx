using System;
using System.Drawing;

namespace PACNyx
{
	// Token: 0x0200000C RID: 12
	public class DATPose
	{
		// Token: 0x06000026 RID: 38 RVA: 0x00002BF9 File Offset: 0x00000DF9
		public DATPose(DATBodyPart[] parts)
		{
			this.BodyParts = parts;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002C08 File Offset: 0x00000E08
		public DATPose(DATPose other)
		{
			this.BodyParts = new DATBodyPart[40];
			for (int i = 0; i < 40; i++)
			{
				this.BodyParts[i] = other.BodyParts[i].Clone();
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002C4C File Offset: 0x00000E4C
		public int GetEmptyIndex()
		{
			int result = -1;
			for (int i = 0; i < 40; i++)
			{
				if (this.BodyParts[i].SrcRect == Rectangle.Empty)
				{
					result = i;
					break;
				}
			}
			return result;
		}

		// Token: 0x0400002B RID: 43
		public DATBodyPart[] BodyParts;
	}
}
