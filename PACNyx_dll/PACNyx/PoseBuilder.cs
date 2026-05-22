using System;

namespace PACNyx
{
	// Token: 0x02000008 RID: 8
	internal class PoseBuilder
	{
		// Token: 0x0600001B RID: 27 RVA: 0x00002A70 File Offset: 0x00000C70
		public PoseBuilder()
		{
			for (int i = 0; i < 40; i++)
			{
				this.Parts[i] = new BodyPartBuilder();
			}
		}

		// Token: 0x04000017 RID: 23
		public BodyPartBuilder[] Parts = new BodyPartBuilder[40];
	}
}
