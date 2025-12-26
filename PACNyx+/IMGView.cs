using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using PACNyx;

namespace PACNyx_
{
	// Token: 0x02000011 RID: 17
	public class IMGView : UserControl, IDisposable, IFileView
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000127 RID: 295 RVA: 0x0000F46B File Offset: 0x0000D66B
		public MenuInfo[] ToolStripMenus
		{
			get
			{
				return this._ToolStripMenus;
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000F474 File Offset: 0x0000D674
		public IMGView(IMG img)
		{
			this._IMG = img;
			this.InitializeComponent();
			this._ToolStripMenus = new MenuInfo[1];
			this._ToolStripMenus[0] = new MenuInfo("Import/Export", this.TextureMenu);
			this.PictureBox.AllowDrop = true;
			this.SetupUI();
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0000F4E0 File Offset: 0x0000D6E0
		private void PictureBox_DragEnter(object sender, DragEventArgs e)
		{
			this.ValidDrag = false;
			if ((e.AllowedEffect & DragDropEffects.Copy) == DragDropEffects.Copy)
			{
				Array array = e.Data.GetData("FileName") as Array;
				if (array != null && array.Length == 1 && array.GetValue(0) is string)
				{
					string text = ((string[])array)[0];
					string text2 = Path.GetExtension(text);
					text2 = text2.ToLower();
					string a;
					if ((a = text2) != null && (a == ".jpg" || a == ".png" || a == ".bmp" || a == ".gif" || a == ".exif" || a == ".tiff"))
					{
						this.ThreadLoadingFilename = text;
						this.LoadImageThread = new Thread(new ThreadStart(this.LoadImage));
						this.LoadImageThread.Start();
						this.ValidDrag = true;
					}
				}
			}
			if (this.ValidDrag)
			{
				e.Effect = DragDropEffects.Copy;
				return;
			}
			e.Effect = DragDropEffects.None;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000F5EC File Offset: 0x0000D7EC
		private void PictureBox_DragDrop(object sender, DragEventArgs e)
		{
			if (this.ValidDrag)
			{
				while (this.LoadImageThread.IsAlive)
				{
					Application.DoEvents();
					Thread.Sleep(0);
				}
				this._IMG.Image = this.ThreadLoadedImage;
				this.ChangesSinceLastSave = true;
				this.SetupUI();
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000F63C File Offset: 0x0000D83C
		protected void LoadImage()
		{
			using (FileStream fileStream = new FileStream(this.ThreadLoadingFilename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			{
				this.ThreadLoadedImage = (Image.FromStream(fileStream) as Bitmap);
				fileStream.Close();
			}
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000F68C File Offset: 0x0000D88C
		private void SetupUI()
		{
			if (this._IMG != null)
			{
				this.WidthTextBox.Text = this._IMG.Image.Width.ToString();
				this.HeightTextBox.Text = this._IMG.Image.Height.ToString();
				this.PictureBox.Image = this._IMG.Image;
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000F700 File Offset: 0x0000D900
		private void ChangeTexture()
		{
			if (this._IMG != null && this.openFileDialog1.ShowDialog() == DialogResult.OK)
			{
				string fileName = this.openFileDialog1.FileName;
				string text = Path.GetExtension(fileName);
				text = text.ToLower();
				string a;
				if ((a = text) != null)
				{
					if (!(a == ".jpg") && !(a == ".png") && !(a == ".bmp") && !(a == ".gif") && !(a == ".exif") && !(a == ".tiff"))
					{
						return;
					}
					Bitmap image = null;
					using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
					{
						image = (Image.FromStream(fileStream) as Bitmap);
						fileStream.Close();
					}
					this._IMG.Image = image;
					this.ChangesSinceLastSave = true;
					this.SetupUI();
				}
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000F7F4 File Offset: 0x0000D9F4
		private void ExtractTexture()
		{
			if (!string.IsNullOrEmpty(this.SaveFilename))
			{
				this.extractToDialog.FileName = Path.GetFileNameWithoutExtension(this.SaveFilename);
			}
			if (this.extractToDialog.ShowDialog() == DialogResult.OK)
			{
				ImageFormat imageFormat = null;
				string text = Path.GetExtension(this.extractToDialog.FileName);
				text = text.ToLower();
				string a;
				if ((a = text) != null)
				{
					if (!(a == ".jpg"))
					{
						if (!(a == ".bmp"))
						{
							if (!(a == ".exif"))
							{
								if (!(a == ".gif"))
								{
									if (!(a == ".png"))
									{
										if (a == ".tiff")
										{
											imageFormat = ImageFormat.Tiff;
										}
									}
									else
									{
										imageFormat = ImageFormat.Png;
									}
								}
								else
								{
									imageFormat = ImageFormat.Gif;
								}
							}
							else
							{
								imageFormat = ImageFormat.Exif;
							}
						}
						else
						{
							imageFormat = ImageFormat.Bmp;
						}
					}
					else
					{
						imageFormat = ImageFormat.Jpeg;
					}
				}
				if (imageFormat != null)
				{
					this._IMG.Image.Save(this.extractToDialog.FileName, imageFormat);
				}
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000F8F1 File Offset: 0x0000DAF1
		private void changeIMGTextureToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.ChangeTexture();
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000F8F9 File Offset: 0x0000DAF9
		private void saveIMGTextureAsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.ExtractTexture();
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000F901 File Offset: 0x0000DB01
		private void changeToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.ChangeTexture();
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000F909 File Offset: 0x0000DB09
		private void extractToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.ExtractTexture();
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000133 RID: 307 RVA: 0x0000F911 File Offset: 0x0000DB11
		// (set) Token: 0x06000134 RID: 308 RVA: 0x0000F91C File Offset: 0x0000DB1C
		public bool ChangesSinceLastSave
		{
			get
			{
				return this._ChangesSinceLastSave;
			}
			private set
			{
				this._ChangesSinceLastSave = value;
				if (value)
				{
					TabPage tabPage = base.Tag as TabPage;
					if (!tabPage.Text.Substring(0, 1).Equals("*", StringComparison.CurrentCultureIgnoreCase))
					{
						tabPage.Text = "*" + tabPage.Text;
					}
				}
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000135 RID: 309 RVA: 0x0000F96F File Offset: 0x0000DB6F
		public string SaveFileDialogFilter
		{
			get
			{
				return IMGView.SaveIMGFilter;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000136 RID: 310 RVA: 0x0000F976 File Offset: 0x0000DB76
		// (set) Token: 0x06000137 RID: 311 RVA: 0x0000F97E File Offset: 0x0000DB7E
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

		// Token: 0x06000138 RID: 312 RVA: 0x0000F987 File Offset: 0x0000DB87
		public void Save()
		{
			this._IMG.Save(this._SaveFilename);
			this._ChangesSinceLastSave = false;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000F9A1 File Offset: 0x0000DBA1
		void IDisposable.Dispose()
		{
			if (this.ThreadLoadedImage != null)
			{
				this.ThreadLoadedImage.Dispose();
			}
			if (this._IMG != null)
			{
				this._IMG.Dispose();
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000F9C9 File Offset: 0x0000DBC9
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000F9E8 File Offset: 0x0000DBE8
		private void InitializeComponent()
		{
			this.components = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(IMGView));
			this.PictureBox = new PictureBox();
			this.contextMenuStrip1 = new ContextMenuStrip(this.components);
			this.changeToolStripMenuItem = new ToolStripMenuItem();
			this.saveTextureAsToolStripMenuItem = new ToolStripMenuItem();
			this.label1 = new Label();
			this.label2 = new Label();
			this.WidthTextBox = new TextBox();
			this.HeightTextBox = new TextBox();
			this.extractToDialog = new SaveFileDialog();
			this.openFileDialog1 = new OpenFileDialog();
			this.TextureMenu = new ContextMenuStrip(this.components);
			this.changeIMGTextureToolStripMenuItem = new ToolStripMenuItem();
			this.saveIMGTextureAsToolStripMenuItem = new ToolStripMenuItem();
			((ISupportInitialize)this.PictureBox).BeginInit();
			this.contextMenuStrip1.SuspendLayout();
			this.TextureMenu.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.PictureBox, "PictureBox");
			this.PictureBox.ContextMenuStrip = this.contextMenuStrip1;
			this.PictureBox.Name = "PictureBox";
			this.PictureBox.TabStop = false;
			this.PictureBox.DragDrop += this.PictureBox_DragDrop;
			this.PictureBox.DragEnter += this.PictureBox_DragEnter;
			this.contextMenuStrip1.Items.AddRange(new ToolStripItem[]
			{
				this.changeToolStripMenuItem,
				this.saveTextureAsToolStripMenuItem
			});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.RenderMode = ToolStripRenderMode.System;
			this.contextMenuStrip1.ShowImageMargin = false;
			componentResourceManager.ApplyResources(this.contextMenuStrip1, "contextMenuStrip1");
			this.changeToolStripMenuItem.Name = "changeToolStripMenuItem";
			componentResourceManager.ApplyResources(this.changeToolStripMenuItem, "changeToolStripMenuItem");
			this.changeToolStripMenuItem.Click += this.changeToolStripMenuItem_Click;
			this.saveTextureAsToolStripMenuItem.Name = "saveTextureAsToolStripMenuItem";
			componentResourceManager.ApplyResources(this.saveTextureAsToolStripMenuItem, "saveTextureAsToolStripMenuItem");
			this.saveTextureAsToolStripMenuItem.Click += this.extractToolStripMenuItem_Click;
			componentResourceManager.ApplyResources(this.label1, "label1");
			this.label1.Name = "label1";
			componentResourceManager.ApplyResources(this.label2, "label2");
			this.label2.Name = "label2";
			componentResourceManager.ApplyResources(this.WidthTextBox, "WidthTextBox");
			this.WidthTextBox.Name = "WidthTextBox";
			this.WidthTextBox.ReadOnly = true;
			componentResourceManager.ApplyResources(this.HeightTextBox, "HeightTextBox");
			this.HeightTextBox.Name = "HeightTextBox";
			this.HeightTextBox.ReadOnly = true;
			componentResourceManager.ApplyResources(this.extractToDialog, "extractToDialog");
			componentResourceManager.ApplyResources(this.openFileDialog1, "openFileDialog1");
			this.TextureMenu.Items.AddRange(new ToolStripItem[]
			{
				this.changeIMGTextureToolStripMenuItem,
				this.saveIMGTextureAsToolStripMenuItem
			});
			this.TextureMenu.Name = "TextureMenu";
			this.TextureMenu.RenderMode = ToolStripRenderMode.System;
			this.TextureMenu.ShowImageMargin = false;
			componentResourceManager.ApplyResources(this.TextureMenu, "TextureMenu");
			this.changeIMGTextureToolStripMenuItem.Name = "changeIMGTextureToolStripMenuItem";
			componentResourceManager.ApplyResources(this.changeIMGTextureToolStripMenuItem, "changeIMGTextureToolStripMenuItem");
			this.changeIMGTextureToolStripMenuItem.Click += this.changeIMGTextureToolStripMenuItem_Click;
			this.saveIMGTextureAsToolStripMenuItem.Name = "saveIMGTextureAsToolStripMenuItem";
			componentResourceManager.ApplyResources(this.saveIMGTextureAsToolStripMenuItem, "saveIMGTextureAsToolStripMenuItem");
			this.saveIMGTextureAsToolStripMenuItem.Click += this.saveIMGTextureAsToolStripMenuItem_Click;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.HeightTextBox);
			base.Controls.Add(this.WidthTextBox);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.PictureBox);
			base.Name = "IMGView";
			((ISupportInitialize)this.PictureBox).EndInit();
			this.contextMenuStrip1.ResumeLayout(false);
			this.TextureMenu.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000113 RID: 275
		private static string SaveIMGFilter = "IMG files|*.img";

		// Token: 0x04000114 RID: 276
		private bool _ChangesSinceLastSave;

		// Token: 0x04000115 RID: 277
		private string _SaveFilename = string.Empty;

		// Token: 0x04000116 RID: 278
		private MenuInfo[] _ToolStripMenus;

		// Token: 0x04000117 RID: 279
		private IMG _IMG;

		// Token: 0x04000118 RID: 280
		private bool ValidDrag;

		// Token: 0x04000119 RID: 281
		private string ThreadLoadingFilename = string.Empty;

		// Token: 0x0400011A RID: 282
		private Thread LoadImageThread;

		// Token: 0x0400011B RID: 283
		private Bitmap ThreadLoadedImage;

		// Token: 0x0400011C RID: 284
		private IContainer components;

		// Token: 0x0400011D RID: 285
		private Label label1;

		// Token: 0x0400011E RID: 286
		private Label label2;

		// Token: 0x0400011F RID: 287
		public PictureBox PictureBox;

		// Token: 0x04000120 RID: 288
		private TextBox WidthTextBox;

		// Token: 0x04000121 RID: 289
		private TextBox HeightTextBox;

		// Token: 0x04000122 RID: 290
		private SaveFileDialog extractToDialog;

		// Token: 0x04000123 RID: 291
		private ContextMenuStrip contextMenuStrip1;

		// Token: 0x04000124 RID: 292
		private ToolStripMenuItem changeToolStripMenuItem;

		// Token: 0x04000125 RID: 293
		private OpenFileDialog openFileDialog1;

		// Token: 0x04000126 RID: 294
		private ToolStripMenuItem saveTextureAsToolStripMenuItem;

		// Token: 0x04000127 RID: 295
		private ContextMenuStrip TextureMenu;

		// Token: 0x04000128 RID: 296
		private ToolStripMenuItem changeIMGTextureToolStripMenuItem;

		// Token: 0x04000129 RID: 297
		private ToolStripMenuItem saveIMGTextureAsToolStripMenuItem;
	}
}
