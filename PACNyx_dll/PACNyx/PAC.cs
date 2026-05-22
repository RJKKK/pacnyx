using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace PACNyx
{
	// Token: 0x02000003 RID: 3
	public class PAC
	{
		// Token: 0x0600000C RID: 12 RVA: 0x0000251C File Offset: 0x0000071C
		public static PAC Create(string filename, bool createNew)
		{
			if (!createNew)
			{
				using (FileStream fileStream = new FileStream(filename, FileMode.Open))
				{
					BinaryReader binaryReader = new BinaryReader(fileStream);
					byte[] array = binaryReader.ReadBytes(4);
					for (int i = 0; i < 4; i++)
					{
						if (array[i] != PAC.Signature[i])
						{
							throw new InvalidDataException("Invalid PAC Signature in file");
						}
					}
					int num = (int)((long)binaryReader.ReadInt32() ^ (long)((ulong)PAC.HeaderSizeKey));
					List<PAC.FileEntry> list = new List<PAC.FileEntry>();
					for (int j = 0; j < num; j++)
					{
						StringBuilder stringBuilder = new StringBuilder();
						int k;
						for (k = 0; k < PAC.HeaderEntryNameSize; k++)
						{
							int num2 = j * k * PAC.HeaderEntryKey1 + PAC.HeaderEntryKey2;
							char c = (char)(binaryReader.ReadByte() ^ (byte)(num2 & 255));
							if (c == '\0')
							{
								break;
							}
							stringBuilder.Append(c);
						}
						binaryReader.BaseStream.Seek((long)(PAC.HeaderEntryNameSize - k - 1), SeekOrigin.Current);
						ulong startPosition = (ulong)((long)binaryReader.ReadInt32());
						ulong size = (ulong)((long)((int)((long)binaryReader.ReadInt32() ^ (long)((ulong)PAC.HeaderSizeKey))));
						list.Add(new PAC.FileEntry
						{
							Name = stringBuilder.ToString(),
							Filename = filename,
							StartPosition = (long)startPosition,
							Size = (long)size
						});
					}
					return new PAC(list);
				}
			}
			return new PAC(new List<PAC.FileEntry>());
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002690 File Offset: 0x00000890
		public List<PAC.FileEntry> Files
		{
			get
			{
				return this._Files;
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002698 File Offset: 0x00000898
		protected PAC(List<PAC.FileEntry> files)
		{
			this._Files = files;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000026A8 File Offset: 0x000008A8
		public void Save(string fullPath, PAC.ReportProgressDel progressDel, PAC.SaveCompleteDel completeDel)
		{
			List<string> list = new List<string>();
			if (progressDel != null)
			{
				progressDel("Creating Stream");
			}
			using (FileStream fileStream = new FileStream(fullPath, FileMode.Create))
			{
				BinaryWriter binaryWriter = new BinaryWriter(fileStream);
				if (progressDel != null)
				{
					progressDel("Writing Header");
				}
				binaryWriter.Write(PAC.Signature);
				binaryWriter.Write((int)((long)this.Files.Count ^ (long)((ulong)PAC.HeaderSizeKey)));
				int num = 0;
				for (int i = 0; i < this.Files.Count; i++)
				{
					string name = this.Files[i].Name;
					char[] array = new char[PAC.HeaderEntryNameSize];
					name.CopyTo(0, array, 0, Math.Min(PAC.HeaderEntryNameSize - 1, name.Length));
					array[PAC.HeaderEntryNameSize - 1] = '\0';
					for (int j = 0; j < PAC.HeaderEntryNameSize; j++)
					{
						int num2 = i * j * PAC.HeaderEntryKey1 + PAC.HeaderEntryKey2;
						if (j < array.Length)
						{
							binaryWriter.Write((byte)(array[j] ^ (char)((byte)(num2 & 255))));
						}
					}
					binaryWriter.Write(8 + PAC.HeaderEntrySize * this.Files.Count + num);
					num += (int)this.Files[i].Size;
					binaryWriter.Write((int)(this.Files[i].Size ^ (long)((ulong)PAC.HeaderSizeKey)));
				}
				foreach (PAC.FileEntry fileEntry in this.Files)
				{
					if (progressDel != null)
					{
						progressDel("Writing file " + this.Files.IndexOf(fileEntry).ToString() + " of " + this.Files.Count.ToString());
					}
					FileStream fileStream2 = null;
					try
					{
						fileStream2 = new FileStream(fileEntry.Filename, FileMode.Open);
					}
					catch
					{
						string text = "Error opening file " + fileEntry.Filename + ". Check that the file is not in use and try again";
						MessageBox.Show(text, "Error opening file");
						list.Add(text);
						break;
					}
					BinaryReader binaryReader = new BinaryReader(fileStream2);
					fileStream2.Seek(fileEntry.StartPosition, SeekOrigin.Begin);
					byte[] buffer = new byte[fileEntry.Size];
					binaryReader.Read(buffer, 0, (int)fileEntry.Size);
					binaryReader.Close();
					binaryWriter.Write(buffer);
				}
				binaryWriter.Close();
			}
			if (list.Count != 0)
			{
				FileInfo fileInfo = new FileInfo(fullPath);
				if (fileInfo.Exists)
				{
					fileInfo.Delete();
				}
				if (completeDel != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (string str in list)
					{
						stringBuilder.Append(str + "\n");
					}
					completeDel(stringBuilder.ToString());
					return;
				}
			}
			else if (completeDel != null)
			{
				completeDel("");
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002A10 File Offset: 0x00000C10
		// Note: this type is marked as 'beforefieldinit'.
		static PAC()
		{
			byte[] array = new byte[4];
			array[0] = 1;
			PAC.Signature = array;
			PAC.HeaderSizeKey = 3823065516U;
			PAC.HeaderEntrySize = 68;
			PAC.HeaderEntryNameSize = 60;
			PAC.HeaderEntryKey1 = 3;
			PAC.HeaderEntryKey2 = 61;
		}

		// Token: 0x04000004 RID: 4
		private static readonly byte[] Signature;

		// Token: 0x04000005 RID: 5
		private static readonly uint HeaderSizeKey;

		// Token: 0x04000006 RID: 6
		private static readonly int HeaderEntrySize;

		// Token: 0x04000007 RID: 7
		private static readonly int HeaderEntryNameSize;

		// Token: 0x04000008 RID: 8
		private static readonly int HeaderEntryKey1;

		// Token: 0x04000009 RID: 9
		private static readonly int HeaderEntryKey2;

		// Token: 0x0400000A RID: 10
		private List<PAC.FileEntry> _Files;

		// Token: 0x02000004 RID: 4
		public class FileEntry
		{
			// Token: 0x0400000B RID: 11
			public string Name;

			// Token: 0x0400000C RID: 12
			public string Filename;

			// Token: 0x0400000D RID: 13
			public long StartPosition;

			// Token: 0x0400000E RID: 14
			public long Size;
		}

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x06000013 RID: 19
		public delegate void ReportProgressDel(string reportText);

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x06000017 RID: 23
		public delegate void SaveCompleteDel(string errorText);
	}
}
