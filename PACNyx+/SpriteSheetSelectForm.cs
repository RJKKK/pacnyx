using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace PACNyx_
{
	// Token: 0x02000002 RID: 2
	public partial class SpriteSheetSelectForm : Form
	{
		// Token: 0x06000003 RID: 3 RVA: 0x00002298 File Offset: 0x00000498
		public SpriteSheetSelectForm(OrderedDictionary spriteSheets)
		{
			this._SpriteSheets = spriteSheets;
			this.InitializeComponent();
			foreach (object obj in spriteSheets)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this.SpriteSheetNameListBox.Items.Add(dictionaryEntry.Key as string);
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002334 File Offset: 0x00000534
		private void SpriteSheetNameListBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			Bitmap bitmap = this._SpriteSheets[this.SpriteSheetNameListBox.SelectedItem as string] as Bitmap;
			this.SelectedSpriteSheet = bitmap;
			this.PreviewPictureBox.Image = bitmap;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002375 File Offset: 0x00000575
		private void OK_Click(object sender, EventArgs e)
		{
			if (this.SpriteSheetNameListBox.SelectedIndex == -1)
			{
				MessageBox.Show(this.LocRM.GetString("SpriteSheetSelect_MustSelect"));
				return;
			}
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x04000007 RID: 7
		private ResourceManager LocRM = new ResourceManager("PACNyx_.UIStrings", typeof(MainForm).Assembly);

		// Token: 0x04000008 RID: 8
		private OrderedDictionary _SpriteSheets;

		// Token: 0x04000009 RID: 9
		public Bitmap SelectedSpriteSheet;
	}
}
