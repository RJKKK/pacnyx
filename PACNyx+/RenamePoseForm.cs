using System;
using System.ComponentModel;
using System.Resources;
using System.Windows.Forms;

namespace PACNyx_
{
	// Token: 0x0200000C RID: 12
	public partial class RenamePoseForm : Form
	{
		// Token: 0x060000DC RID: 220 RVA: 0x0000E1D6 File Offset: 0x0000C3D6
		public RenamePoseForm()
		{
			this.InitializeComponent();
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000E20E File Offset: 0x0000C40E
		private void RenamePoseForm_Shown(object sender, EventArgs e)
		{
			this.NameTextBox.Text = this.PoseName;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000E221 File Offset: 0x0000C421
		private void OK_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.NameTextBox.Text))
			{
				MessageBox.Show("You must type a new name, or cancel");
				return;
			}
			this.PoseName = this.NameTextBox.Text;
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000E259 File Offset: 0x0000C459
		private void Cancel_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x040000F0 RID: 240
		private ResourceManager LocRM = new ResourceManager("PACNyx_.UIStrings", typeof(MainForm).Assembly);

		// Token: 0x040000F1 RID: 241
		public string PoseName = string.Empty;
	}
}
