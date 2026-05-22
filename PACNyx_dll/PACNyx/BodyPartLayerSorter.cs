using System;
using System.Collections.Generic;

namespace PACNyx
{
	// Token: 0x0200000A RID: 10
	internal class BodyPartLayerSorter : IComparer<DATBodyPart>
	{
		// Token: 0x0600001D RID: 29 RVA: 0x00002AFD File Offset: 0x00000CFD
		public int Compare(DATBodyPart x, DATBodyPart y)
		{
			return x.Layer.CompareTo(y.Layer) * -1;
		}
	}
}
