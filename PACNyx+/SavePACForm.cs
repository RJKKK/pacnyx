using System;
using System.ComponentModel;
using System.Windows.Forms;
using PACNyx;

namespace PACNyx_
{
	// Token: 0x02000010 RID: 16
	public partial class SavePACForm : Form
	{
		// Token: 0x06000123 RID: 291 RVA: 0x0000F3E4 File Offset: 0x0000D5E4
		public SavePACForm(PAC pacToSave, string fullPath)
		{
			this.InitializeComponent();
			this.PacToSave = pacToSave;
			this.FullPath = fullPath;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000F400 File Offset: 0x0000D600
		private void SavePACForm_Shown(object sender, EventArgs e)
		{
			this.label1.Refresh();
			this.PacToSave.Save(this.FullPath, new PAC.ReportProgressDel(this.ReportProgress), new PAC.SaveCompleteDel(this.SaveComplete));
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0000F436 File Offset: 0x0000D636
		public void ReportProgress(string text)
		{
			this.MessageLabel.Text = text;
			this.MessageLabel.Refresh();
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000F44F File Offset: 0x0000D64F
		private void SaveComplete(string errors)
		{
			if (!string.IsNullOrEmpty(errors))
			{
				MessageBox.Show(errors, "Error(s) during saving");
			}
			base.Close();
		}

		// Token: 0x04000111 RID: 273
		private PAC PacToSave;

		// Token: 0x04000112 RID: 274
		private string FullPath;
	}
}
