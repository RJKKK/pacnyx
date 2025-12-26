using System;

namespace PACNyx_
{
	// Token: 0x0200000A RID: 10
	internal interface IFileView
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000052 RID: 82
		MenuInfo[] ToolStripMenus { get; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000053 RID: 83
		bool ChangesSinceLastSave { get; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000054 RID: 84
		string SaveFileDialogFilter { get; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000055 RID: 85
		// (set) Token: 0x06000056 RID: 86
		string SaveFilename { get; set; }

		// Token: 0x06000057 RID: 87
		void Save();
	}
}
