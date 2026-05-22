using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace PACNyx
{
	// Token: 0x02000002 RID: 2
	public class IMG : IDisposable
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static IMG Create()
		{
			return new IMG();
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public static IMG Create(PAC.FileEntry fileEntry)
		{
			if (fileEntry == null)
			{
				throw new ArgumentNullException("Null FileEntry");
			}
			IMG result;
			using (FileStream fileStream = new FileStream(fileEntry.Filename, FileMode.Open))
			{
				fileStream.Seek(fileEntry.StartPosition, SeekOrigin.Begin);
				result = IMG.Create(fileStream);
			}
			return result;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020B4 File Offset: 0x000002B4
		public static IMG Create(string filename)
		{
			if (string.IsNullOrEmpty(filename))
			{
				throw new ArgumentNullException("Null Filename");
			}
			IMG result;
			using (FileStream fileStream = new FileStream(filename, FileMode.Open))
			{
				result = IMG.Create(fileStream);
			}
			return result;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002100 File Offset: 0x00000300
		public static IMG Create(FileStream stream)
		{
			BinaryReader binaryReader = new BinaryReader(stream);
			byte[] array = binaryReader.ReadBytes(4);
			for (int i = 0; i < 4; i++)
			{
				if (array[i] != IMG.Signature[i])
				{
					throw new InvalidDataException("Invalid IMG Signature in " + stream.Name);
				}
			}
			byte[] array2 = binaryReader.ReadBytes(4);
			bool flag = false;
			foreach (byte[] array3 in IMG.Unknown1)
			{
				bool flag2 = true;
				for (int j = 0; j < 4; j++)
				{
					if (array2[j] != array3[j])
					{
						flag2 = false;
					}
				}
				if (flag2)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				throw new InvalidDataException("Invalid Unknown1 value in " + stream.Name);
			}
			int num = binaryReader.ReadInt32() * 2;
			int num2 = binaryReader.ReadInt32();
			int num3 = binaryReader.ReadInt32();
			int num4 = num2 * num3;
			int num5 = num4 * num;
			byte[] array4 = new byte[num5];
			array4 = binaryReader.ReadBytes(num5);
			binaryReader.Close();
			for (int k = 0; k < num5; k += 4)
			{
				byte[] array5 = array4;
				int num6 = k;
				array5[num6] ^= array4[k + 2];
				byte[] array6 = array4;
				int num7 = k + 2;
				array6[num7] ^= array4[k];
				byte[] array7 = array4;
				int num8 = k;
				array7[num8] ^= array4[k + 2];
			}
			Bitmap bitmap = new Bitmap(num2, num3, PixelFormat.Format32bppArgb);
			BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, num2, num3), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
			Marshal.Copy(array4, 0, bitmapData.Scan0, num5);
			bitmap.UnlockBits(bitmapData);
			return new IMG(bitmap);
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000022CC File Offset: 0x000004CC
		// (set) Token: 0x06000006 RID: 6 RVA: 0x000022D4 File Offset: 0x000004D4
		public Bitmap Image
		{
			get
			{
				return this._Image;
			}
			set
			{
				if (this._Image != null)
				{
					this._Image.Dispose();
				}
				this._Image = value;
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000022F0 File Offset: 0x000004F0
		private IMG(Bitmap bmp)
		{
			if (bmp != null)
			{
				this._Image = bmp;
				return;
			}
			this._Image = new Bitmap(64, 64);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002312 File Offset: 0x00000512
		private IMG()
		{
			this._Image = new Bitmap(64, 64);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000232C File Offset: 0x0000052C
		public void Save(string filename)
		{
			using (FileStream fileStream = new FileStream(filename, FileMode.Create))
			{
				BinaryWriter binaryWriter = new BinaryWriter(fileStream);
				binaryWriter.Write(IMG.Signature);
				foreach (byte value in IMG.Unknown1[0])
				{
					binaryWriter.Write(value);
				}
				binaryWriter.Write(2);
				binaryWriter.Write(this.Image.Width);
				binaryWriter.Write(this.Image.Height);
				int num = this.Image.Width * this.Image.Height * 4;
				byte[] array2 = new byte[num];
				BitmapData bitmapData = this.Image.LockBits(new Rectangle(0, 0, this.Image.Width, this.Image.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
				Marshal.Copy(bitmapData.Scan0, array2, 0, num);
				this.Image.UnlockBits(bitmapData);
				for (int j = 0; j < num; j += 4)
				{
					byte[] array3 = array2;
					int num2 = j;
					array3[num2] ^= array2[j + 2];
					byte[] array4 = array2;
					int num3 = j + 2;
					array4[num3] ^= array2[j];
					byte[] array5 = array2;
					int num4 = j;
					array5[num4] ^= array2[j + 2];
				}
				binaryWriter.Write(array2);
				binaryWriter.Close();
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000024B8 File Offset: 0x000006B8
		public void Dispose()
		{
			if (this._Image != null)
			{
				this._Image.Dispose();
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000024D0 File Offset: 0x000006D0
		// Note: this type is marked as 'beforefieldinit'.
		static IMG()
		{
			byte[] signature = new byte[4];
			IMG.Signature = signature;
			List<byte[]> list = new List<byte[]>();
			List<byte[]> list2 = list;
			byte[] array = new byte[4];
			array[0] = 7;
			list2.Add(array);
			List<byte[]> list3 = list;
			byte[] array2 = new byte[4];
			array2[0] = 6;
			list3.Add(array2);
			IMG.Unknown1 = list;
		}

		// Token: 0x04000001 RID: 1
		private static byte[] Signature;

		// Token: 0x04000002 RID: 2
		private static List<byte[]> Unknown1;

		// Token: 0x04000003 RID: 3
		private Bitmap _Image;
	}
}
