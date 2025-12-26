using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace PACNyx_.Properties
{
	// Token: 0x0200001E RID: 30
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resources
	{
		// Token: 0x060001A8 RID: 424 RVA: 0x00013DD9 File Offset: 0x00011FD9
		internal Resources()
		{
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00013DE4 File Offset: 0x00011FE4
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (Resources.resourceMan == null)
				{
					ResourceManager resourceManager = new ResourceManager("PACNyx_.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00013E1D File Offset: 0x0001201D
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00013E24 File Offset: 0x00012024
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		// Token: 0x04000193 RID: 403
		private static ResourceManager resourceMan;

		// Token: 0x04000194 RID: 404
		private static CultureInfo resourceCulture;
	}
}
