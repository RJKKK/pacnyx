using System;
using System.ComponentModel;
using System.Resources;
using System.Windows.Forms;

namespace PACNyx_
{
	// Token: 0x0200001B RID: 27
	public partial class AddPoseForm : Form
	{
		// Token: 0x06000190 RID: 400 RVA: 0x00013161 File Offset: 0x00011361
		public AddPoseForm()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0001319C File Offset: 0x0001139C
		private void OK_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.PoseNameTextBox.Text))
			{
				MessageBox.Show(this.LocRM.GetString("AddPoseForm_MustName"));
				return;
			}
			this.PoseName = this.PoseNameTextBox.Text;
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x000131EA File Offset: 0x000113EA
		private void Cancel_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x000131F3 File Offset: 0x000113F3
		private void CopyPoseCheckBox_CheckedChanged(object sender, EventArgs e)
		{
			this.CopyFromCurrentPose = this.CopyPoseCheckBox.Checked;
		}

		// Token: 0x04000175 RID: 373
		private ResourceManager LocRM = new ResourceManager("PACNyx_.UIStrings", typeof(MainForm).Assembly);

		// Token: 0x04000176 RID: 374
		public string PoseName = string.Empty;

		// Token: 0x04000177 RID: 375
		public bool CopyFromCurrentPose;
	}
}
