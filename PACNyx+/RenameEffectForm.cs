using System;
using System.ComponentModel;
using System.Resources;
using System.Windows.Forms;

namespace PACNyx_
{
	// Token: 0x0200001C RID: 28
	public partial class RenameEffectForm : Form
	{
		// Token: 0x06000196 RID: 406 RVA: 0x00013442 File Offset: 0x00011642
		public RenameEffectForm()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0001347A File Offset: 0x0001167A
		private void RenamePoseForm_Shown(object sender, EventArgs e)
		{
			this.NameTextBox.Text = this.EffectName;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00013490 File Offset: 0x00011690
		private void OK_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.NameTextBox.Text))
			{
				MessageBox.Show(this.LocRM.GetString("RenameEffect_NeedName"));
				return;
			}
			this.EffectName = this.NameTextBox.Text;
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x000134DE File Offset: 0x000116DE
		private void Cancel_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x0400017E RID: 382
		private ResourceManager LocRM = new ResourceManager("PACNyx_.UIStrings", typeof(MainForm).Assembly);

		// Token: 0x0400017F RID: 383
		public string EffectName = string.Empty;
	}
}
