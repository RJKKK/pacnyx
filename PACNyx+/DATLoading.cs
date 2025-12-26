using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using PACNyx;

namespace PACNyx_
{
	// Token: 0x02000017 RID: 23
	public partial class DATLoading : Form
	{
		// Token: 0x06000173 RID: 371 RVA: 0x000128F0 File Offset: 0x00010AF0
		public DATLoading(PAC.FileEntry fe)
		{
			this.Entry = fe;
			this.InitializeComponent();
			string str = string.Empty;
			if (Path.GetExtension(fe.Filename).ToLower() == ".pac")
			{
				str = "\\" + fe.Name;
			}
			this.LoadingLabel.Text = this.LocRM.GetString("LoadingDAT_Loading", CultureInfo.CurrentCulture) + fe.Filename + str;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00012990 File Offset: 0x00010B90
		private void DATLoading_Load(object sender, EventArgs e)
		{
			var kk = new ParameterizedThreadStart(this.LoadStart);
			Thread thread = new Thread(new ParameterizedThreadStart(this.LoadStart));
			thread.Start(this.Entry);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000129E4 File Offset: 0x00010BE4
		private void LoadStart(object p)
		{
			PAC.FileEntry fileEntry = p as PAC.FileEntry;
			this.LoadedFile = DAT.Create(fileEntry, new Action<float, string>(this.LoadProgress), new Action<bool, string[]>(this.LoadComplete));
			base.Invoke(new MethodInvoker(delegate()
			{
				if (this.successfulLoad)
				{
					base.DialogResult = DialogResult.OK;
					return;
				}
				base.DialogResult = DialogResult.Abort;
			}));
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00012A8C File Offset: 0x00010C8C
		private void LoadProgress(float percent, string updateText)
		{
			if (this.ProgressBar.IsHandleCreated && this.ProgressLabel.IsHandleCreated)
			{
				base.Invoke(new MethodInvoker(delegate()
				{
					this.ProgressBar.Value = (int)(percent / 100f * (float)this.ProgressBar.Maximum);
					this.ProgressLabel.Text = updateText;
				}));
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00012B30 File Offset: 0x00010D30
		private void LoadComplete(bool success, string[] messages)
		{
			if (!success)
			{
				if (this.ProgressLabel.IsHandleCreated)
				{
					base.Invoke(new MethodInvoker(delegate()
					{
						this.ProgressLabel.Text = this.LocRM.GetString("LoadingDAT_NoSuccess");
						this.successfulLoad = false;
					}));
				}
				if (messages.Length != 0)
				{
					StringBuilder stringBuilder = new StringBuilder(this.LocRM.GetString("LoadingDAT_WarningsErrors"));
					foreach (string value in messages)
					{
						stringBuilder.Append("\n");
						stringBuilder.Append(value);
					}
					MessageBox.Show(stringBuilder.ToString());
					return;
				}
			}
			else
			{
				if (messages.Length != 0)
				{
					StringBuilder stringBuilder2 = new StringBuilder(this.LocRM.GetString("LoadingDAT_Warnings"));
					foreach (string value2 in messages)
					{
						stringBuilder2.Append("\n");
						stringBuilder2.Append(value2);
					}
					MessageBox.Show(stringBuilder2.ToString());
				}
				if (this.ProgressLabel.IsHandleCreated)
				{
					base.Invoke(new MethodInvoker(delegate()
					{
						this.ProgressLabel.Text = this.LocRM.GetString("LoadingDAT_Success");
						this.successfulLoad = true;
					}));
				}
			}
		}

		// Token: 0x04000169 RID: 361
		private PAC.FileEntry Entry;

		// Token: 0x0400016A RID: 362
		private ResourceManager LocRM = new ResourceManager("PACNyx_.UIStrings", typeof(MainForm).Assembly);

		// Token: 0x0400016B RID: 363
		private bool successfulLoad;

		// Token: 0x0400016C RID: 364
		public DAT LoadedFile;
	}
}
