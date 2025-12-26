using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Resources;
using System.Windows.Forms;
using PACNyx;

namespace PACNyx_
{
	// Token: 0x02000012 RID: 18
	public partial class CreatePACForm : Form
	{
		// Token: 0x0600013D RID: 317 RVA: 0x0000FE54 File Offset: 0x0000E054
		public CreatePACForm(string workingDirectory)
		{
			this.InitializeComponent();
			if (!string.IsNullOrEmpty(workingDirectory))
			{
				this.workingFolderTreeView.BeginUpdate();
				TreeNode treeNode = this.CreateTreeNodes(new DirectoryInfo(workingDirectory));
				if (treeNode != null)
				{
					foreach (object obj in treeNode.Nodes)
					{
						TreeNode node = (TreeNode)obj;
						this.workingFolderTreeView.Nodes.Add(node);
					}
				}
				this.workingFolderTreeView.EndUpdate();
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000FF14 File Offset: 0x0000E114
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
					if (treeNode2.Nodes.Count != 0)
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
				foreach (FileInfo fileInfo in files)
				{
					string a;
					if ((a = fileInfo.Extension.ToLower()) != null && a == ".pac")
					{
						TreeNode treeNode3 = this.CreatePACTreeNodes(fileInfo);
						if (treeNode3 != null)
						{
							treeNode.Nodes.Add(treeNode3);
						}
					}
					else
					{
						TreeNode treeNode4 = new TreeNode(fileInfo.Name);
						treeNode4.ToolTipText = fileInfo.Name;
						treeNode4.Tag = new PAC.FileEntry
						{
							Name = fileInfo.Name,
							Filename = fileInfo.FullName,
							Size = fileInfo.Length
						};
						treeNode.Nodes.Add(treeNode4);
					}
				}
			}
			return treeNode;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00010064 File Offset: 0x0000E264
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
					treeNode2.ToolTipText = fileEntry.Name;
					treeNode2.Tag = fileEntry;
					treeNode.Nodes.Add(treeNode2);
				}
			}
			return treeNode;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00010108 File Offset: 0x0000E308
		private void TryAddFileEntry(PAC.FileEntry fe)
		{
			if (fe.Name.Length >= 59)
			{
				string text = fe.Name.Substring(0, 55) + fe.Name.Substring(fe.Name.LastIndexOf('.'), 4);
				MessageBox.Show(string.Concat(new string[]
				{
					this.LocRM.GetString("CreatePACForm_NameTooLong1"),
					fe.Name,
					this.LocRM.GetString("CreatePACForm_NameTooLong2"),
					text,
					this.LocRM.GetString("CreatePACForm_NameTooLong3")
				}), this.LocRM.GetString("CreatePACForm_NameTooLongCaption"));
				fe.Name = text;
			}
			foreach (object obj in this.pacFileListView.Items)
			{
				ListViewItem listViewItem = (ListViewItem)obj;
				if (listViewItem.Text == fe.Name)
				{
					return;
				}
			}
			ListViewItem listViewItem2 = new ListViewItem(fe.Name);
			listViewItem2.ToolTipText = fe.Name;
			listViewItem2.Tag = fe;
			this.pacFileListView.Items.Add(listViewItem2);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0001025C File Offset: 0x0000E45C
		private void SingleFileButton_Click(object sender, EventArgs e)
		{
			if (this.openFileDialog1.ShowDialog() == DialogResult.OK)
			{
				FileInfo fileInfo = new FileInfo(this.openFileDialog1.FileName);
				string extension = Path.GetExtension(fileInfo.FullName);
				if (extension.ToLower() == ".pac")
				{
					PAC pac = PAC.Create(fileInfo.Name, false);
					using (List<PAC.FileEntry>.Enumerator enumerator = pac.Files.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							PAC.FileEntry fe = enumerator.Current;
							this.TryAddFileEntry(fe);
						}
						return;
					}
				}
				this.TryAddFileEntry(new PAC.FileEntry
				{
					Name = fileInfo.Name,
					Filename = fileInfo.FullName,
					Size = fileInfo.Length
				});
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00010334 File Offset: 0x0000E534
		private void SelectDirectoryButton_Click(object sender, EventArgs e)
		{
			if (this.folderBrowserDialog1.ShowDialog() == DialogResult.OK)
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(this.folderBrowserDialog1.SelectedPath);
				foreach (FileInfo fileInfo in directoryInfo.GetFiles())
				{
					this.TryAddFileEntry(new PAC.FileEntry
					{
						Name = fileInfo.Name,
						Filename = fileInfo.FullName,
						Size = fileInfo.Length
					});
				}
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000103B0 File Offset: 0x0000E5B0
		private void workingFolderTreeView_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
		{
			if (e.Node.Tag != null)
			{
				PAC.FileEntry fe = e.Node.Tag as PAC.FileEntry;
				this.TryAddFileEntry(fe);
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000103E4 File Offset: 0x0000E5E4
		private void AddSelectedFileButton_Click(object sender, EventArgs e)
		{
			TreeNode selectedNode = this.workingFolderTreeView.SelectedNode;
			if (selectedNode.Tag != null)
			{
				PAC.FileEntry fe = selectedNode.Tag as PAC.FileEntry;
				this.TryAddFileEntry(fe);
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00010418 File Offset: 0x0000E618
		private void pacFileListView_ItemActivate(object sender, EventArgs e)
		{
			ListViewItem[] array = new ListViewItem[this.pacFileListView.SelectedItems.Count];
			this.pacFileListView.SelectedItems.CopyTo(array, 0);
			foreach (ListViewItem item in array)
			{
				this.pacFileListView.Items.Remove(item);
			}
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00010472 File Offset: 0x0000E672
		private void RemoveAllSelectedFilesButton_Click(object sender, EventArgs e)
		{
			this.pacFileListView_ItemActivate(sender, e);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0001047C File Offset: 0x0000E67C
		private void OK_Button_Click(object sender, EventArgs e)
		{
			if (this.saveFileDialog1.ShowDialog() == DialogResult.OK)
			{
				PAC pac = PAC.Create(this.saveFileDialog1.FileName, true);
				foreach (object obj in this.pacFileListView.Items)
				{
					ListViewItem listViewItem = (ListViewItem)obj;
					PAC.FileEntry item = listViewItem.Tag as PAC.FileEntry;
					pac.Files.Add(item);
				}
				SavePACForm savePACForm = new SavePACForm(pac, this.saveFileDialog1.FileName);
				savePACForm.ShowDialog();
				base.DialogResult = DialogResult.OK;
			}
		}

		// Token: 0x0400012A RID: 298
		private ResourceManager LocRM = new ResourceManager("PACNyx_.UIStrings", typeof(MainForm).Assembly);
	}
}
