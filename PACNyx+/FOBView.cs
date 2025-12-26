using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace PACNyx_
{
	// Token: 0x0200000D RID: 13
	public class FOBView : UserControl, IFileView
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x0000E450 File Offset: 0x0000C650
		public MenuInfo[] ToolStripMenus
		{
			get
			{
				return this._ToolStripMenus;
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000E458 File Offset: 0x0000C658
		public FOBView()
		{
			this.InitializeComponent();
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x0000E488 File Offset: 0x0000C688
		public bool ChangesSinceLastSave
		{
			get
			{
				return this._ChangesSinceLastSave;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x0000E490 File Offset: 0x0000C690
		public string SaveFileDialogFilter
		{
			get
			{
				return this._SaveFileDialogFilter;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x0000E498 File Offset: 0x0000C698
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x0000E4A0 File Offset: 0x0000C6A0
		public string SaveFilename
		{
			get
			{
				return this._SaveFilename;
			}
			set
			{
				this._SaveFilename = value;
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000E4A9 File Offset: 0x0000C6A9
		public void Save()
		{
			this._ChangesSinceLastSave = false;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000E4B2 File Offset: 0x0000C6B2
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000E4D4 File Offset: 0x0000C6D4
		private void InitializeComponent()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(FOBView));
			this.saveFileDialog1 = new SaveFileDialog();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
			base.AccessibleDescription = null;
			base.AccessibleName = null;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = AutoScaleMode.Font;
			this.BackgroundImage = null;
			this.Font = null;
			base.Name = "FOBView";
			base.ResumeLayout(false);
		}

		// Token: 0x040000F7 RID: 247
		private bool _ChangesSinceLastSave;

		// Token: 0x040000F8 RID: 248
		private string _SaveFileDialogFilter = "FOB Files|*.fob";

		// Token: 0x040000F9 RID: 249
		private string _SaveFilename = string.Empty;

		// Token: 0x040000FA RID: 250
		private MenuInfo[] _ToolStripMenus = new MenuInfo[0];

		// Token: 0x040000FB RID: 251
		private IContainer components;

		// Token: 0x040000FC RID: 252
		private SaveFileDialog saveFileDialog1;
	}
}
