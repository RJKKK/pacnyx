using System;
using System.Windows.Forms;

namespace PACNyx_
{
	// Token: 0x0200001A RID: 26
	public class MenuInfo
	{
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600018D RID: 397 RVA: 0x0001313B File Offset: 0x0001133B
		public string Name
		{
			get
			{
				return this._Name;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00013143 File Offset: 0x00011343
		public ContextMenuStrip MenuStrip
		{
			get
			{
				return this._MenuStrip;
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0001314B File Offset: 0x0001134B
		public MenuInfo(string name, ContextMenuStrip menuStrip)
		{
			this._Name = name;
			this._MenuStrip = menuStrip;
		}

		// Token: 0x04000173 RID: 371
		private string _Name;

		// Token: 0x04000174 RID: 372
		private ContextMenuStrip _MenuStrip;
	}
}
