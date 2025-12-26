using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Threading;
using System.Windows.Forms;
using PACNyx;

namespace PACNyx_
{
	// Token: 0x02000015 RID: 21
	public partial class MainForm : Form
	{
		// Token: 0x0600014E RID: 334 RVA: 0x00010C94 File Offset: 0x0000EE94
		public MainForm()
		{
			this.ConfigExisted = this.ReadConfig();
			if (!string.IsNullOrEmpty(this.PreferredCulture))
			{
				Thread.CurrentThread.CurrentUICulture = new CultureInfo(this.PreferredCulture);
			}
			this.InitializeComponent();
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00010D10 File Offset: 0x0000EF10
		private void MainForm_Load(object sender, EventArgs e)
		{
			if (!this.ConfigExisted)
			{
				MessageBox.Show(this.LocRM.GetString("MainForm_Welcome"));
			}
			if (!string.IsNullOrEmpty(this.WorkingDir))
			{
				this.FolderLabel.Text = this.WorkingDir;
			}
			this.RefreshTreeView();
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00010D60 File Offset: 0x0000EF60
		private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			List<IFileView> list = new List<IFileView>();
			for (int i = 0; i < this.MainTabControl.TabPages.Count; i++)
			{
				IFileView viewByIndex = this.GetViewByIndex(i);
				if (viewByIndex.ChangesSinceLastSave)
				{
					list.Add(viewByIndex);
				}
			}
			if (list.Count != 0)
			{
				DialogResult dialogResult = MessageBox.Show(this.LocRM.GetString("MainForm_UnsavedFilesSaveNow"), this.LocRM.GetString("MainForm_UnsavedFilesSaveNowCaption"), MessageBoxButtons.YesNoCancel);
				DialogResult dialogResult2 = dialogResult;
				if (dialogResult2 != DialogResult.Cancel)
				{
					switch (dialogResult2)
					{
					case DialogResult.Yes:
						foreach (IFileView view in list)
						{
							this.SaveView(view);
						}
						break;
					}
				}
				else
				{
					e.Cancel = true;
				}
			}
			if (!e.Cancel)
			{
				this.WriteConfig();
			}
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00010E50 File Offset: 0x0000F050
		private bool SaveView(IFileView view)
		{
			if (view == null)
			{
				return false;
			}
			if (string.IsNullOrEmpty(view.SaveFilename))
			{
				this.saveFileDialog1.Filter = view.SaveFileDialogFilter;
				if (this.saveFileDialog1.ShowDialog() != DialogResult.OK)
				{
					return false;
				}
				view.SaveFilename = this.saveFileDialog1.FileName;
				TabPage tabPage = (view as Control).Tag as TabPage;
				tabPage.ToolTipText = this.saveFileDialog1.FileName;
				tabPage.Text = Path.GetFileName(this.saveFileDialog1.FileName);
			}
			else
			{
				((view as Control).Tag as TabPage).Text = Path.GetFileName(view.SaveFilename);
			}
			view.Save();
			this.RefreshTreeView();
			return true;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00010F08 File Offset: 0x0000F108
		private void OpenFile(PAC.FileEntry fileEntry)
		{
			string text = Path.GetExtension(fileEntry.Name);
			text = text.ToLower();
			string a;
			if ((a = text) != null)
			{
				if (a == ".img")
				{
					IMGView mainControl = new IMGView(IMG.Create(fileEntry));
					this.AddTab(fileEntry.Name, fileEntry.Filename, mainControl);
					return;
				}
				if (!(a == ".dat"))
				{
					if (!(a == ".fob"))
					{
						return;
					}
				}
				else
				{
					DATLoading datloading = new DATLoading(fileEntry);
					if (datloading.ShowDialog() == DialogResult.OK)
					{
						DATView mainControl2 = new DATView(datloading.LoadedFile);
						datloading.LoadedFile = null;
						this.AddTab(fileEntry.Name, fileEntry.Filename, mainControl2);
					}
				}
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00010FB4 File Offset: 0x0000F1B4
		private bool ReadConfig()
		{
			string text = Path.GetDirectoryName(Application.ExecutablePath) + "/config.pcf";
			FileInfo fileInfo = new FileInfo(text);
			if (!fileInfo.Exists)
			{
				return false;
			}
			using (StreamReader streamReader = new StreamReader(text))
			{
				MainForm.ConfigFileReadMode configFileReadMode = MainForm.ConfigFileReadMode.None;
				while (!streamReader.EndOfStream)
				{
					string text2 = streamReader.ReadLine().Trim();
					if (text2.Equals("[WorkingDir]", StringComparison.CurrentCultureIgnoreCase))
					{
						configFileReadMode = MainForm.ConfigFileReadMode.WorkingDir;
					}
					else if (text2.Equals("[Culture]", StringComparison.CurrentCultureIgnoreCase))
					{
						configFileReadMode = MainForm.ConfigFileReadMode.Culture;
					}
					else
					{
						switch (configFileReadMode)
						{
						case MainForm.ConfigFileReadMode.WorkingDir:
							this.WorkingDir = text2;
							break;
						case MainForm.ConfigFileReadMode.Culture:
							this.PreferredCulture = text2;
							break;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00011074 File Offset: 0x0000F274
		private void WriteConfig()
		{
			string path = Path.GetDirectoryName(Application.ExecutablePath) + "/config.pcf";
			using (StreamWriter streamWriter = new StreamWriter(path, false))
			{
				streamWriter.WriteLine("[WorkingDir]");
				streamWriter.WriteLine(this.FolderLabel.Text);
				if (!string.IsNullOrEmpty(this.PreferredCulture))
				{
					streamWriter.WriteLine("[Culture]");
					streamWriter.WriteLine(this.PreferredCulture);
				}
			}
		}

		// Token: 0x06000155 RID: 341 RVA: 0x000110FC File Offset: 0x0000F2FC
		private void SelectFolderButton_Click(object sender, EventArgs e)
		{
			if (this.FolderBrowser.ShowDialog() == DialogResult.OK)
			{
				if (this.FolderBrowser.SelectedPath.ToLower() == "c:\\" && MessageBox.Show(this.LocRM.GetString("MainForm_CDriveNotRecommended"), "Warning", MessageBoxButtons.YesNo) != DialogResult.Yes)
				{
					return;
				}
				this.FolderLabel.Text = this.FolderBrowser.SelectedPath;
				this.RefreshTreeView();
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0001116E File Offset: 0x0000F36E
		private void RefreshFolderButton_Click(object sender, EventArgs e)
		{
			this.RefreshTreeView();
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00011178 File Offset: 0x0000F378
		private void FileTreeView_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
		{
			if (e.Node.Tag != null)
			{
				PAC.FileEntry fileEntry = e.Node.Tag as PAC.FileEntry;
				this.OpenFile(fileEntry);
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x000111AC File Offset: 0x0000F3AC
		private void TreeContextMenu_Opening(object sender, CancelEventArgs e)
		{
			if (this.FileTreeView.SelectedNode != null && this.FileTreeView.SelectedNode.Tag != null)
			{
				PAC.FileEntry fileEntry = this.FileTreeView.SelectedNode.Tag as PAC.FileEntry;
				string a = Path.GetExtension(fileEntry.Filename).ToLower();
				string b = Path.GetExtension(fileEntry.Name).ToLower();
				if (a == ".pac" && a != b)
				{
					this.extractFileToolStripMenuItem.Enabled = true;
					return;
				}
			}
			this.extractFileToolStripMenuItem.Enabled = true;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00011240 File Offset: 0x0000F440
		private void extractFileToolStripMenuItem_Click(object sender, EventArgs e)
		{
			PAC.FileEntry fileEntry = this.FileTreeView.SelectedNode.Tag as PAC.FileEntry;
			this.saveFileDialog1.Filter = "All Files|*.*";
			this.saveFileDialog1.FileName = fileEntry.Name;
			if (this.saveFileDialog1.ShowDialog() == DialogResult.OK)
			{
				byte[] buffer = new byte[fileEntry.Size];
				using (FileStream fileStream = new FileStream(fileEntry.Filename, FileMode.Open, FileAccess.Read))
				{
					fileStream.Position = fileEntry.StartPosition;
					fileStream.Read(buffer, 0, (int)fileEntry.Size);
				}
				using (FileStream fileStream2 = new FileStream(this.saveFileDialog1.FileName, FileMode.Create, FileAccess.Write))
				{
					fileStream2.Write(buffer, 0, (int)fileEntry.Size);
				}
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00011320 File Offset: 0x0000F520
		private void MainTabControl_SelectedIndexChanged(object sender, EventArgs e)
		{
			List<ToolStripItem> list = new List<ToolStripItem>();
			foreach (object obj in this.MainMenu.Items)
			{
				ToolStripItem toolStripItem = (ToolStripItem)obj;
				if (!toolStripItem.Text.Equals("File", StringComparison.CurrentCultureIgnoreCase))
				{
					list.Add(toolStripItem);
				}
			}
			foreach (ToolStripItem value in list)
			{
				this.MainMenu.Items.Remove(value);
			}
			IFileView selectedView = this.GetSelectedView();
			if (selectedView != null)
			{
				foreach (MenuInfo menuInfo in selectedView.ToolStripMenus)
				{
					ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(menuInfo.Name);
					toolStripMenuItem.DropDown = menuInfo.MenuStrip;
					this.MainMenu.Items.Add(toolStripMenuItem);
				}
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00011444 File Offset: 0x0000F644
		private void MainTabControl_ControlAdded(object sender, ControlEventArgs e)
		{
			this.saveToolStripMenuItem.Enabled = true;
			this.saveAsToolStripMenuItem.Enabled = true;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0001145E File Offset: 0x0000F65E
		private void MainTabControl_ControlRemoved(object sender, ControlEventArgs e)
		{
			if (this.MainTabControl.Controls.Count == 0)
			{
				this.saveToolStripMenuItem.Enabled = false;
				this.saveAsToolStripMenuItem.Enabled = false;
			}
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0001148C File Offset: 0x0000F68C
		private void tabMenuStrip_Opening(object sender, CancelEventArgs e)
		{
			bool flag = false;
			for (int i = 0; i < this.MainTabControl.TabPages.Count; i++)
			{
				if (this.MainTabControl.GetTabRect(i).Contains(this.MainTabControl.PointToClient(Cursor.Position)))
				{
					this.TabMenuStripOpenedOn = this.MainTabControl.TabPages[i];
					flag = true;
				}
			}
			if (!flag)
			{
				e.Cancel = true;
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00011500 File Offset: 0x0000F700
		private void closeTabToolStripMenuItem_Click(object sender, EventArgs e)
		{
			IFileView fileView = this.TabMenuStripOpenedOn.Controls[0] as IFileView;
			if (fileView.ChangesSinceLastSave && MessageBox.Show(this.LocRM.GetString("MainForm_UnsavedChangesSaveNow"), this.LocRM.GetString("MainForm_UnsavedChangesSaveNowCaption"), MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				this.SaveView(fileView);
			}
			this.MainTabControl.TabPages.Remove(this.TabMenuStripOpenedOn);
			this.TabMenuStripOpenedOn = null;
			(fileView as IDisposable).Dispose();
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00011588 File Offset: 0x0000F788
		private void closeAllTabsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			List<IFileView> list = new List<IFileView>();
			foreach (object obj in this.MainTabControl.TabPages)
			{
				TabPage tabPage = (TabPage)obj;
				IFileView fileView = tabPage.Controls[0] as IFileView;
				if (fileView.ChangesSinceLastSave)
				{
					list.Add(fileView);
				}
			}
			if (list.Count != 0 && MessageBox.Show(this.LocRM.GetString("MainForm_UnsavedFilesSaveNow"), this.LocRM.GetString("MainForm_UnsavedFilesSaveNowCaption"), MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				foreach (IFileView view in list)
				{
					this.SaveView(view);
				}
			}
			foreach (object obj2 in this.MainTabControl.TabPages)
			{
				TabPage tabPage2 = (TabPage)obj2;
				((IDisposable)tabPage2.Controls[0]).Dispose();
			}
			this.MainTabControl.TabPages.Clear();
			this.TabMenuStripOpenedOn = null;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000116F4 File Offset: 0x0000F8F4
		private void RefreshTreeView()
		{
			this.FileTreeView.Nodes.Clear();
			if (!string.IsNullOrEmpty(this.FolderLabel.Text))
			{
				TreeNode treeNode = this.CreateTreeNodes(new DirectoryInfo(this.FolderLabel.Text));
				if (treeNode != null)
				{
					foreach (object obj in treeNode.Nodes)
					{
						TreeNode node = (TreeNode)obj;
						this.FileTreeView.Nodes.Add(node);
					}
				}
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00011794 File Offset: 0x0000F994
		private TreeNode CreateTreeNodes(DirectoryInfo dir)
		{
			TreeNode treeNode = null;
			DirectoryInfo[] directories = dir.GetDirectories();
			if (directories.Length != 0)
			{
				if (treeNode == null)
				{
					treeNode = new TreeNode(dir.Name);
				}
				foreach (DirectoryInfo dir2 in directories)
				{
					TreeNode treeNode2 = this.CreateTreeNodes(dir2);
					if (treeNode2 != null && treeNode2.Nodes.Count != 0)
					{
						treeNode.Nodes.Add(treeNode2);
					}
				}
			}
			FileInfo[] files = dir.GetFiles();
			if (files.Length != 0)
			{
				if (treeNode == null)
				{
					treeNode = new TreeNode(dir.Name);
				}
				FileInfo[] array2 = files;
				int j = 0;
				while (j < array2.Length)
				{
					FileInfo fileInfo = array2[j];
					string a;
					if ((a = fileInfo.Extension.ToLower()) == null)
					{
						goto IL_14A;
					}
					if (!(a == ".img") && !(a == ".dat"))
					{
						if (!(a == ".pac"))
						{
							goto IL_14A;
						}
						TreeNode treeNode3 = this.CreatePACTreeNodes(fileInfo);
						if (treeNode3 != null)
						{
							treeNode.Nodes.Add(treeNode3);
						}
					}
					else
					{
						TreeNode treeNode4 = new TreeNode(fileInfo.Name);
						treeNode4.Tag = new PAC.FileEntry
						{
							Name = fileInfo.Name,
							Filename = fileInfo.FullName,
							Size = fileInfo.Length
						};
						treeNode.Nodes.Add(treeNode4);
					}
					IL_1AC:
					j++;
					continue;
					IL_14A:
					TreeNode treeNode5 = new TreeNode(fileInfo.Name);
					treeNode5.Tag = new PAC.FileEntry
					{
						Name = fileInfo.Name,
						Filename = fileInfo.FullName,
						Size = fileInfo.Length
					};
					treeNode5.ForeColor = Color.Gray;
					treeNode.Nodes.Add(treeNode5);
					goto IL_1AC;
				}
			}
			return treeNode;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00011960 File Offset: 0x0000FB60
		private TreeNode CreatePACTreeNodes(FileInfo pacFileInfo)
		{
			TreeNode treeNode = null;
			PAC pac = PAC.Create(pacFileInfo.FullName, false);
			if (pac.Files.Count != 0)
			{
				treeNode = new TreeNode(pacFileInfo.Name);
				foreach (PAC.FileEntry fileEntry in pac.Files)
				{
					TreeNode treeNode2 = new TreeNode(fileEntry.Name);
					string text = Path.GetExtension(fileEntry.Name).ToLower();
					string a;
					if ((a = text) != null && (a == ".img" || a == ".dat"))
					{
						treeNode2.ForeColor = Color.Black;
					}
					else
					{
						treeNode2.ForeColor = Color.Gray;
					}
					treeNode2.Tag = fileEntry;
					treeNode.Nodes.Add(treeNode2);
				}
			}
			return treeNode;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00011A48 File Offset: 0x0000FC48
		private void AddTab(string name, string tooltip, Control mainControl)
		{
			mainControl.Dock = DockStyle.Fill;
			TabPage tabPage = new TabPage(name);
			tabPage.ToolTipText = tooltip;
			tabPage.Controls.Add(mainControl);
			mainControl.Tag = tabPage;
			this.MainTabControl.TabPages.Add(tabPage);
			if (this.MainTabControl.TabCount == 1)
			{
				this.MainTabControl_SelectedIndexChanged(this, EventArgs.Empty);
				return;
			}
			this.MainTabControl.SelectedTab = tabPage;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00011AB5 File Offset: 0x0000FCB5
		private IFileView GetSelectedView()
		{
			if (this.MainTabControl.SelectedIndex == -1)
			{
				return null;
			}
			return this.MainTabControl.SelectedTab.Controls[0] as IFileView;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00011AE2 File Offset: 0x0000FCE2
		private IFileView GetViewByIndex(int index)
		{
			if (index >= this.MainTabControl.TabPages.Count)
			{
				return null;
			}
			return this.MainTabControl.TabPages[index].Controls[0] as IFileView;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00011B1C File Offset: 0x0000FD1C
		private void NewIMGToolStripMenuItem_Click(object sender, EventArgs e)
		{
			IMGView mainControl = new IMGView(IMG.Create());
			this.AddTab("blank.img", "blank.img", mainControl);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00011B45 File Offset: 0x0000FD45
		private void NewDATToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MessageBox.Show(this.LocRM.GetString("MainForm_FeatureUnimplemented"));
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00011B60 File Offset: 0x0000FD60
		private void pACToolStripMenuItem_Click(object sender, EventArgs e)
		{
			CreatePACForm createPACForm = new CreatePACForm(this.FolderLabel.Text);
			createPACForm.ShowDialog();
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00011B88 File Offset: 0x0000FD88
		private void OpenToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.openFileDialog1.ShowDialog();
			this.OpenFile(new PAC.FileEntry
			{
				Name = Path.GetFileName(this.openFileDialog1.FileName),
				Filename = this.openFileDialog1.FileName
			});
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00011BD5 File Offset: 0x0000FDD5
		private void SaveToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.SaveView(this.GetSelectedView());
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00011BE4 File Offset: 0x0000FDE4
		private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			IFileView selectedView = this.GetSelectedView();
			this.saveFileDialog1.Filter = selectedView.SaveFileDialogFilter;
			if (!string.IsNullOrEmpty(selectedView.SaveFilename))
			{
				this.saveFileDialog1.FileName = selectedView.SaveFilename;
			}
			if (this.saveFileDialog1.ShowDialog() == DialogResult.OK)
			{
				selectedView.SaveFilename = this.saveFileDialog1.FileName;
				TabPage tabPage = (selectedView as Control).Tag as TabPage;
				tabPage.ToolTipText = this.saveFileDialog1.FileName;
				tabPage.Text = Path.GetFileName(this.saveFileDialog1.FileName);
				selectedView.Save();
			}
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00011C84 File Offset: 0x0000FE84
		private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00011C8C File Offset: 0x0000FE8C
		private void englishToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.PreferredCulture = "en-US";
			MessageBox.Show(this.LocRM.GetString("MainForm_RestartRequired"));
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00011CAF File Offset: 0x0000FEAF
		private void nihongoToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.PreferredCulture = "ja-JP";
			MessageBox.Show(this.LocRM.GetString("MainForm_RestartRequired"));
		}

		// Token: 0x0400013F RID: 319
		private bool ConfigExisted;

		// Token: 0x04000140 RID: 320
		private string PreferredCulture = string.Empty;

		// Token: 0x04000141 RID: 321
		private string WorkingDir = string.Empty;

		// Token: 0x04000142 RID: 322
		private ResourceManager LocRM = new ResourceManager("PACNyx_.UIStrings", typeof(MainForm).Assembly);

		// Token: 0x04000143 RID: 323
		private TabPage TabMenuStripOpenedOn;

		// Token: 0x02000016 RID: 22
		private enum ConfigFileReadMode
		{
			// Token: 0x04000162 RID: 354
			None,
			// Token: 0x04000163 RID: 355
			WorkingDir,
			// Token: 0x04000164 RID: 356
			Culture
		}
	}
}
