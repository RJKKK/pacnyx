using System;
using System.Drawing;
using System.IO;

namespace PACNyx
{
	// Token: 0x0200000B RID: 11
	public class FOB
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002B1A File Offset: 0x00000D1A
		public static FOB Create()
		{
			return new FOB();
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002B24 File Offset: 0x00000D24
		public static FOB Create(PAC.FileEntry fileEntry)
		{
			if (fileEntry == null)
			{
				throw new ArgumentNullException("Null FileEntry");
			}
			FOB result;
			using (FileStream fileStream = new FileStream(fileEntry.Filename, FileMode.Open))
			{
				fileStream.Seek(fileEntry.StartPosition, SeekOrigin.Begin);
				result = FOB.Create(fileStream);
			}
			return result;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002B80 File Offset: 0x00000D80
		public static FOB Create(string filename)
		{
			if (string.IsNullOrEmpty(filename))
			{
				throw new ArgumentNullException("Null Filename");
			}
			FOB result;
			using (FileStream fileStream = new FileStream(filename, FileMode.Open))
			{
				result = FOB.Create(fileStream);
			}
			return result;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002BCC File Offset: 0x00000DCC
		public static FOB Create(FileStream stream)
		{
			BinaryReader binaryReader = new BinaryReader(stream);
			binaryReader.Close();
			return null;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002BE7 File Offset: 0x00000DE7
		private FOB(Bitmap bmp)
		{
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002BEF File Offset: 0x00000DEF
		private FOB()
		{
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002BF7 File Offset: 0x00000DF7
		public void Save(string filename)
		{
		}
	}
}
