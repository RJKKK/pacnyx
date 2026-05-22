using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace PACNyx
{
	// Token: 0x02000011 RID: 17
	internal class DATBuilder
	{
		// Token: 0x0600003C RID: 60 RVA: 0x000030AC File Offset: 0x000012AC
		public DATBuilder()
		{
			byte[] array = new byte[28];
			array[20] = 1;
			array[24] = 5;
			this.Unknown20 = array;
			this.CharImageOffsets = new int[50];
			this.CharImageFilenames = new string[50];
			this.CharImageResolutions = new int[50];
			this.Unknown = new byte[8196];
			this.CharImageDatas = new List<byte[]>();
			this.BMPCutterSig = new byte[]
			{
				66,
				77,
				80,
				32,
				67,
				117,
				116,
				116,
				101,
				114,
				51,
				0,
				0,
				0,
				0,
				0,
				1,
				0,
				0,
				0
			};
			this.BMPCutterInfo = new List<byte[]>(8);
			int[] array2 = new int[2];
			array2[0] = 15;
			this.Unknown120 = array2;
			byte[] array3 = new byte[36];
			array3[0] = 139;
			array3[4] = 16;
			this.Unknown23 = array3;
			this.EffectOffsets = new int[DAT.MaxEffects];
			this.EffectImageDatas = new Dictionary<string, EffectImageDataBuilder>();
			this.Blocks = new List<EffectBlockDataBuilder>();
			this.Strings = new List<string>();
			base..ctor();
		}

		// Token: 0x0600003D RID: 61 RVA: 0x0000324C File Offset: 0x0000144C
		public DATBuilder(DAT dat)
		{
			byte[] array = new byte[28];
			array[20] = 1;
			array[24] = 5;
			this.Unknown20 = array;
			this.CharImageOffsets = new int[50];
			this.CharImageFilenames = new string[50];
			this.CharImageResolutions = new int[50];
			this.Unknown = new byte[8196];
			this.CharImageDatas = new List<byte[]>();
			this.BMPCutterSig = new byte[]
			{
				66,
				77,
				80,
				32,
				67,
				117,
				116,
				116,
				101,
				114,
				51,
				0,
				0,
				0,
				0,
				0,
				1,
				0,
				0,
				0
			};
			this.BMPCutterInfo = new List<byte[]>(8);
			int[] array2 = new int[2];
			array2[0] = 15;
			this.Unknown120 = array2;
			byte[] array3 = new byte[36];
			array3[0] = 139;
			array3[4] = 16;
			this.Unknown23 = array3;
			this.EffectOffsets = new int[DAT.MaxEffects];
			this.EffectImageDatas = new Dictionary<string, EffectImageDataBuilder>();
			this.Blocks = new List<EffectBlockDataBuilder>();
			this.Strings = new List<string>();
			base..ctor();
			DAT.UnknownTemp unknownTempValues = dat.GetUnknownTempValues();
			this.Unknown3 = unknownTempValues.Unknown3;
			this.Unknown4 = unknownTempValues.Unknown4;
			this.Unknown5 = unknownTempValues.Unknown5;
			this.Unknown6 = unknownTempValues.Unknown6;
			this.Unknown7 = unknownTempValues.Unknown7;
			this.Unknown8 = unknownTempValues.Unknown8;
			this.Unknown9 = unknownTempValues.Unknown9;
			this.Unknown10 = unknownTempValues.Unknown10;
			this.Unknown11 = unknownTempValues.Unknown11;
			this.Unknown12 = unknownTempValues.Unknown12;
			this.Unknown13 = unknownTempValues.Unknown13;
			this.Parts = new List<int[]>(8);
			for (int i = 0; i < 8; i++)
			{
				this.PartSizes[i] = unknownTempValues.Parts[i].Length * 4;
				this.Parts.Add(new int[unknownTempValues.Parts[i].Length]);
				unknownTempValues.Parts[i].CopyTo(this.Parts[i], 0);
			}
			this.Unknown14 = unknownTempValues.Unknown14;
			this.Unknown15 = unknownTempValues.Unknown15;
			this.Unknown16 = unknownTempValues.Unknown16;
			if (dat.SpriteSheets.Count != 0 && dat.Poses.Count != 0)
			{
				this.CharStructExists = true;
				this.Unknown17 = new byte[unknownTempValues.Unknown17.Length];
				unknownTempValues.Unknown17.CopyTo(this.Unknown17, 0);
				int num = 0;
				int num2 = 0;
				foreach (object obj in dat.Poses)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					string item = dictionaryEntry.Key as string;
					DATPose datpose = dictionaryEntry.Value as DATPose;
					if (datpose == null)
					{
						this.PoseOffsets[num] = 0;
						this.PoseNames.Insert(num, item);
						num++;
					}
					else
					{
						this.PoseOffsets[num] = 36028 + num2 * 3680;
						this.PoseNames.Insert(num, item);
						PoseBuilder poseBuilder = new PoseBuilder();
						for (int j = 0; j < DAT.MaxBodyParts; j++)
						{
							poseBuilder.Parts[j].XTranslation = datpose.BodyParts[j].DestRect.X;
							poseBuilder.Parts[j].YTranslation = datpose.BodyParts[j].DestRect.Y;
							poseBuilder.Parts[j].XScalePop = datpose.BodyParts[j].DestRect.Width;
							poseBuilder.Parts[j].YScalePop = datpose.BodyParts[j].DestRect.Height;
							poseBuilder.Parts[j].Flip = datpose.BodyParts[j].Flip;
							poseBuilder.Parts[j].XScale = (int)(datpose.BodyParts[j].XScale * 1000f);
							poseBuilder.Parts[j].YScale = (int)(datpose.BodyParts[j].YScale * 1000f);
							poseBuilder.Parts[j].Rotation = (int)((double)datpose.BodyParts[j].Rotation / 360.0 * 10000.0);
							if (datpose.BodyParts[j].Color.A != 255)
							{
								poseBuilder.Parts[j].Alpha = (int)(byte.MaxValue & datpose.BodyParts[j].Color.A);
							}
							poseBuilder.Parts[j].HueABGR = ((int)datpose.BodyParts[j].Color.B << 16 | (int)datpose.BodyParts[j].Color.G << 8 | (int)datpose.BodyParts[j].Color.R);
							int imageIndex = -1;
							int num3 = 0;
							foreach (object obj2 in dat.SpriteSheets)
							{
								if (((DictionaryEntry)obj2).Value as Bitmap == datpose.BodyParts[j].SpriteSheet)
								{
									imageIndex = num3;
									break;
								}
								num3++;
							}
							poseBuilder.Parts[j].ImageIndex = imageIndex;
							float num4 = (float)datpose.BodyParts[j].SpriteSheet.Width / 256f;
							float num5 = (float)datpose.BodyParts[j].SpriteSheet.Height / 256f;
							poseBuilder.Parts[j].ImageXPosHalf = (int)((float)datpose.BodyParts[j].SrcRect.X / num4);
							poseBuilder.Parts[j].ImageYPosHalf = (int)((float)datpose.BodyParts[j].SrcRect.Y / num5);
							poseBuilder.Parts[j].ImageWidthHalf = (int)((float)datpose.BodyParts[j].SrcRect.Width / num4);
							poseBuilder.Parts[j].ImageHeightHalf = (int)((float)datpose.BodyParts[j].SrcRect.Height / num5);
							poseBuilder.Parts[j].Layer = datpose.BodyParts[j].Layer;
							poseBuilder.Parts[j].XOrigin = datpose.BodyParts[j].Origin.X;
							poseBuilder.Parts[j].YOrigin = datpose.BodyParts[j].Origin.Y;
							for (int k = 0; k < 5; k++)
							{
								poseBuilder.Parts[j].Unknown[k] = unknownTempValues.PartUnknowns[num][j, k];
							}
						}
						this.Poses.Add(num.ToString(), poseBuilder);
						num++;
						num2++;
					}
				}
				this.CharImageDataOffset = 36028 + num2 * 3680;
				this.Unknown20 = new byte[unknownTempValues.Unknown20.Length];
				unknownTempValues.Unknown20.CopyTo(this.Unknown20, 0);
				int num6 = 11824;
				for (int l = 0; l < 50; l++)
				{
					if (l < dat.SpriteSheets.Count)
					{
						Bitmap bitmap = dat.SpriteSheets[l] as Bitmap;
						string text = string.Empty;
						foreach (object obj3 in dat.SpriteSheets)
						{
							DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj3;
							if (dictionaryEntry2.Value as Bitmap == bitmap)
							{
								text = (dictionaryEntry2.Key as string);
								break;
							}
						}
						this.CharImageOffsets[l] = num6;
						num6 += bitmap.Width * bitmap.Height * 4;
						this.CharImageFilenames[l] = text;
						this.CharImageResolutions[l] = bitmap.Width;
						int num7 = bitmap.Width * bitmap.Height * 4;
						this.CharImageDatas.Insert(l, new byte[num7]);
						BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
						Marshal.Copy(bitmapData.Scan0, this.CharImageDatas[l], 0, num7);
						bitmap.UnlockBits(bitmapData);
					}
					else
					{
						this.CharImageOffsets[l] = 0;
						StringBuilder stringBuilder = new StringBuilder();
						for (int m = 0; m < 64; m++)
						{
							stringBuilder.Append('\0');
						}
						this.CharImageFilenames[l] = stringBuilder.ToString();
						this.CharImageResolutions[l] = 0;
					}
				}
				this.Unknown = new byte[unknownTempValues.Unknown.Length];
				unknownTempValues.Unknown.CopyTo(this.Unknown, 0);
			}
			if (dat.Effects.Count != 0)
			{
				this.EffectsExists = true;
				this.BMPCutterSig = new byte[DATBuilder.BMPCutterSignature.Length];
				DATBuilder.BMPCutterSignature.CopyTo(this.BMPCutterSig, 0);
				for (int n = 0; n < 8; n++)
				{
					this.BMPCutterInfo.Insert(n, new byte[unknownTempValues.BMPCutterInfo[n].Length]);
					unknownTempValues.BMPCutterInfo[n].CopyTo(this.BMPCutterInfo[n], 0);
				}
				this.Unknown120 = new int[unknownTempValues.Unknown120.Length];
				unknownTempValues.Unknown120.CopyTo(this.Unknown120, 0);
				this.Unknown23 = new byte[unknownTempValues.Unknown23.Length];
				unknownTempValues.Unknown23.CopyTo(this.Unknown23, 0);
				this.EffectOffsets = new int[DAT.MaxEffects];
				this.Unknown21 = unknownTempValues.Unknown21;
				int num8 = 0;
				int num9 = 0;
				int num10 = 20272;
				foreach (object obj4 in dat.Effects)
				{
					DictionaryEntry dictionaryEntry3 = (DictionaryEntry)obj4;
					string name = dictionaryEntry3.Key as string;
					DATEffect dateffect = dictionaryEntry3.Value as DATEffect;
					if (dateffect == null)
					{
						this.EffectOffsets[num8] = -1;
						num8++;
					}
					else
					{
						List<DATBuilder.ParsedEffectBlock> list = this.CalculateBlocks(dateffect);
						this.EffectOffsets[num8] = num10;
						EffectImageDataBuilder effectImageDataBuilder = new EffectImageDataBuilder();
						effectImageDataBuilder.Name = name;
						effectImageDataBuilder.StorageType = 1;
						effectImageDataBuilder.Unknown = new int[unknownTempValues.EffectImageDataUnknown[num8].Length];
						unknownTempValues.EffectImageDataUnknown[num8].CopyTo(effectImageDataBuilder.Unknown, 0);
						effectImageDataBuilder.BlockStart = num9;
						effectImageDataBuilder.BlockCount = Convert.ToInt16(list.Count);
						int num11 = 0;
						foreach (DATBuilder.ParsedEffectBlock parsedEffectBlock in list)
						{
							num11 += parsedEffectBlock.DestRect.Width * parsedEffectBlock.DestRect.Height;
						}
						effectImageDataBuilder.Pixels = new byte[num11 * 4];
						int num12 = 0;
						foreach (DATBuilder.ParsedEffectBlock parsedEffectBlock2 in list)
						{
							EffectBlockDataBuilder effectBlockDataBuilder = new EffectBlockDataBuilder();
							effectBlockDataBuilder.DestXPos = dateffect.Bounds.X + parsedEffectBlock2.DestRect.X * 16;
							effectBlockDataBuilder.DestYPos = dateffect.Bounds.Y + parsedEffectBlock2.DestRect.Y * 16;
							effectBlockDataBuilder.Width = parsedEffectBlock2.DestRect.Width;
							effectBlockDataBuilder.Height = parsedEffectBlock2.DestRect.Height;
							effectBlockDataBuilder.SourceXPos = (short)parsedEffectBlock2.SrcPoint.X;
							effectBlockDataBuilder.SourceYPos = (short)parsedEffectBlock2.SrcPoint.Y;
							effectBlockDataBuilder.TextureID = (short)parsedEffectBlock2.ImgIndex;
							this.Blocks.Add(effectBlockDataBuilder);
							int num13 = parsedEffectBlock2.DestRect.Width * parsedEffectBlock2.DestRect.Height;
							int num14 = parsedEffectBlock2.DestRect.Width * 4;
							int num15 = num13 * 4;
							BitmapData bitmapData2 = dateffect.Image.LockBits(new Rectangle(parsedEffectBlock2.DestRect.X * 16, parsedEffectBlock2.DestRect.Y * 16, parsedEffectBlock2.DestRect.Width, parsedEffectBlock2.DestRect.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
							int stride = bitmapData2.Stride;
							int height = bitmapData2.Height;
							for (int num16 = 0; num16 < bitmapData2.Height; num16++)
							{
								for (int num17 = 0; num17 < num14; num17++)
								{
									effectImageDataBuilder.Pixels[num12 + num16 * num14 + num17] = Marshal.ReadByte(bitmapData2.Scan0, num16 * bitmapData2.Stride + num17);
								}
							}
							dateffect.Image.UnlockBits(bitmapData2);
							num12 += num15;
						}
						num10 += 72 + num12;
						num9 += (int)effectImageDataBuilder.BlockCount;
						this.EffectImageDatas.Add(num8.ToString(), effectImageDataBuilder);
						num8++;
					}
				}
				this.BlockCount = num9;
				this.BlocksOffset = num10;
				this.OffsetToAfterBlocks = num10 + this.BlockCount * 24;
			}
			if (dat.Strings.Count != 0)
			{
				this.StringsExists = true;
				this.Strings = dat.Strings;
			}
			this.Unknown2 = unknownTempValues.Unknown2;
			this.DivisionsOffset = 64;
			this.DivisionsSize = 88;
			foreach (int num19 in this.PartSizes)
			{
				this.DivisionsSize += num19;
			}
			this.CharStructOffset = this.DivisionsOffset + this.DivisionsSize;
			if (this.CharStructExists)
			{
				this.CharStructSize = 47852;
				this.CharStructSize += this.Poses.Count * 3680;
				for (int num20 = 0; num20 < 50; num20++)
				{
					if (num20 < dat.SpriteSheets.Count)
					{
						int num21 = this.CharImageResolutions[num20];
						this.CharStructSize += num21 * num21 * 4;
					}
				}
			}
			else
			{
				this.CharStructSize = 0;
			}
			this.EffectsOffset = this.CharStructOffset + this.CharStructSize;
			if (this.EffectsExists)
			{
				this.EffectsSize = 20272;
				foreach (KeyValuePair<string, EffectImageDataBuilder> keyValuePair in this.EffectImageDatas)
				{
					this.EffectsSize += 72;
					this.EffectsSize += keyValuePair.Value.Pixels.Length;
				}
				this.EffectsSize += this.Blocks.Count * 24;
			}
			else
			{
				this.EffectsSize = 0;
			}
			this.StringsOffset = this.EffectsOffset + this.EffectsSize;
			this.StringsSize = this.Strings.Count * 64;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000042C0 File Offset: 0x000024C0
		private List<DATBuilder.ParsedEffectBlock> CalculateBlocks(DATEffect effect)
		{
			List<DATBuilder.ParsedEffectBlock> list = new List<DATBuilder.ParsedEffectBlock>();
			bool flag = false;
			Point? point = null;
			int num = 0;
			for (int i = 0; i < effect.BlockCountY; i++)
			{
				for (int j = 0; j < effect.BlockCountX; j++)
				{
					if (effect.IsBlockEnabled(j, i))
					{
						if (point == null)
						{
							point = new Point?(new Point(j, i));
						}
						if (point.Value.Y != i || flag)
						{
							list.Add(new DATBuilder.ParsedEffectBlock
							{
								DestRect = new Rectangle(point.Value, new Size(num, 16)),
								SrcPoint = this.AtlasBlockStart,
								ImgIndex = this.CurrentAtlasIndex
							});
							point = new Point?(new Point(j, i));
							num = 0;
							this.AtlasBlockStart = new Point(this.RunningAtlasWidth, this.RunningAtlasHeight);
							flag = false;
						}
						num += 16;
						this.RunningAtlasWidth += 16;
						if (this.RunningAtlasWidth == 256)
						{
							this.RunningAtlasWidth = 0;
							this.RunningAtlasHeight += 16;
							if (this.RunningAtlasHeight == 256)
							{
								this.RunningAtlasHeight = 0;
								this.CurrentAtlasIndex++;
							}
							flag = true;
						}
					}
					else if (point != null)
					{
						list.Add(new DATBuilder.ParsedEffectBlock
						{
							DestRect = new Rectangle(point.Value, new Size(num, 16)),
							SrcPoint = this.AtlasBlockStart,
							ImgIndex = this.CurrentAtlasIndex
						});
						point = null;
						num = 0;
						this.AtlasBlockStart = new Point(this.RunningAtlasWidth, this.RunningAtlasHeight);
						flag = false;
					}
				}
			}
			if (point != null)
			{
				list.Add(new DATBuilder.ParsedEffectBlock
				{
					DestRect = new Rectangle(point.Value, new Size(num, 16)),
					SrcPoint = this.AtlasBlockStart,
					ImgIndex = this.CurrentAtlasIndex
				});
				this.AtlasBlockStart = new Point(this.RunningAtlasWidth, this.RunningAtlasHeight);
			}
			return list;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000044F8 File Offset: 0x000026F8
		public void Write(BinaryWriter writer)
		{
			writer.Write(DATBuilder.Signature);
			writer.Write(this.Unknown2);
			writer.Write(this.DivisionsOffset);
			writer.Write(this.DivisionsSize);
			writer.Write(this.CharStructOffset);
			writer.Write(this.CharStructSize);
			writer.Write(this.EffectsOffset);
			writer.Write(this.EffectsSize);
			writer.Write(this.StringsOffset);
			writer.Write(this.StringsSize);
			writer.Write(this.Unknown3);
			writer.Write(this.Unknown4);
			writer.Write(this.Unknown5);
			writer.Write(this.Unknown6);
			writer.Write(this.Unknown7);
			writer.Write(this.Unknown8);
			writer.Write(this.Unknown9);
			writer.Write(this.Unknown10);
			writer.Write(this.Unknown11);
			writer.Write(this.Unknown12);
			writer.Write(this.Unknown13);
			foreach (int value in this.PartSizes)
			{
				writer.Write(value);
			}
			writer.Write(this.Unknown14);
			writer.Write(this.Unknown15);
			writer.Write(this.Unknown16);
			for (int j = 0; j < 8; j++)
			{
				for (int k = 0; k < this.PartSizes[j] / 4; k++)
				{
					writer.Write(this.Parts[j][k]);
				}
			}
			if (this.CharStructExists)
			{
				writer.Write(this.Unknown17);
				for (int l = 0; l < DAT.MaxPoses; l++)
				{
					writer.Write(this.PoseOffsets[l]);
				}
				for (int m = 0; m < DAT.MaxPoses; m++)
				{
					if (m < this.PoseNames.Count)
					{
						byte[] array = new byte[33];
						Encoding.GetEncoding(932).GetBytes(this.PoseNames[m], 0, Math.Min(this.PoseNames[m].Length, 32), array, 0);
						writer.Write(array, 0, 32);
					}
					else
					{
						string text = "PATTERN" + m.ToString();
						byte[] array2 = new byte[33];
						Encoding.GetEncoding(932).GetBytes(text, 0, Math.Min(text.Length, 32), array2, 0);
						writer.Write(array2, 0, 32);
					}
				}
				writer.Write(this.CharImageDataOffset);
				foreach (KeyValuePair<string, PoseBuilder> keyValuePair in this.Poses)
				{
					foreach (BodyPartBuilder bodyPartBuilder in keyValuePair.Value.Parts)
					{
						writer.Write(bodyPartBuilder.XTranslation);
						writer.Write(bodyPartBuilder.YTranslation);
						writer.Write(bodyPartBuilder.XScalePop);
						writer.Write(bodyPartBuilder.YScalePop);
						writer.Write(Convert.ToInt32(bodyPartBuilder.Flip));
						writer.Write(bodyPartBuilder.XScale);
						writer.Write(bodyPartBuilder.YScale);
						writer.Write(bodyPartBuilder.Rotation);
						writer.Write(bodyPartBuilder.Alpha);
						writer.Write(bodyPartBuilder.HueABGR);
						writer.Write(bodyPartBuilder.ImageIndex);
						writer.Write(bodyPartBuilder.ImageXPosHalf);
						writer.Write(bodyPartBuilder.ImageYPosHalf);
						writer.Write(bodyPartBuilder.ImageWidthHalf);
						writer.Write(bodyPartBuilder.ImageHeightHalf);
						writer.Write(bodyPartBuilder.Layer);
						writer.Write(bodyPartBuilder.XOrigin);
						writer.Write(bodyPartBuilder.YOrigin);
						for (int num = 0; num < 5; num++)
						{
							writer.Write(bodyPartBuilder.Unknown[num]);
						}
					}
				}
				writer.Write(this.Unknown20);
				for (int num2 = 0; num2 < 50; num2++)
				{
					writer.Write(this.CharImageOffsets[num2]);
				}
				for (int num3 = 0; num3 < 50; num3++)
				{
					byte[] array3 = new byte[65];
					Encoding.ASCII.GetBytes(this.CharImageFilenames[num3], 0, Math.Min(this.CharImageFilenames[num3].Length, 64), array3, 0);
					writer.Write(array3, 0, 64);
				}
				for (int num4 = 0; num4 < 50; num4++)
				{
					writer.Write(this.CharImageResolutions[num4]);
				}
				writer.Write(this.Unknown);
				foreach (byte[] buffer in this.CharImageDatas)
				{
					writer.Write(buffer);
				}
			}
			if (this.EffectsExists)
			{
				writer.Write(this.BMPCutterSig);
				foreach (byte[] buffer2 in this.BMPCutterInfo)
				{
					writer.Write(buffer2);
				}
				foreach (int value2 in this.Unknown120)
				{
					writer.Write(value2);
				}
				writer.Write(this.BlockCount);
				writer.Write(this.Unknown23);
				for (int num6 = 0; num6 < DAT.MaxEffects; num6++)
				{
					if (this.EffectImageDatas.ContainsKey(num6.ToString()))
					{
						writer.Write(this.EffectOffsets[num6]);
					}
					else
					{
						writer.Write(-1);
					}
				}
				writer.Write(this.BlocksOffset);
				writer.Write(this.Unknown21);
				writer.Write(this.OffsetToAfterBlocks);
				foreach (KeyValuePair<string, EffectImageDataBuilder> keyValuePair2 in this.EffectImageDatas)
				{
					byte[] array4 = new byte[33];
					Encoding.ASCII.GetBytes(keyValuePair2.Value.Name, 0, Math.Min(keyValuePair2.Value.Name.Length, 32), array4, 0);
					writer.Write(array4, 0, 32);
					writer.Write(keyValuePair2.Value.StorageType);
					for (int num7 = 0; num7 < 7; num7++)
					{
						writer.Write(keyValuePair2.Value.Unknown[num7]);
					}
					writer.Write(keyValuePair2.Value.BlockStart);
					writer.Write(keyValuePair2.Value.BlockCount);
					writer.Write(keyValuePair2.Value.Unused);
					writer.Write(keyValuePair2.Value.Pixels);
				}
				foreach (EffectBlockDataBuilder effectBlockDataBuilder in this.Blocks)
				{
					writer.Write(effectBlockDataBuilder.DestXPos);
					writer.Write(effectBlockDataBuilder.DestYPos);
					writer.Write(effectBlockDataBuilder.Width);
					writer.Write(effectBlockDataBuilder.Height);
					writer.Write(effectBlockDataBuilder.SourceXPos);
					writer.Write(effectBlockDataBuilder.SourceYPos);
					writer.Write(effectBlockDataBuilder.TextureID);
					writer.Write(effectBlockDataBuilder.Unused);
				}
			}
			if (this.StringsExists)
			{
				foreach (string text2 in this.Strings)
				{
					byte[] array5 = new byte[65];
					Encoding.GetEncoding(932).GetBytes(text2, 0, Math.Min(text2.Length, 64), array5, 0);
					writer.Write(array5, 0, 64);
				}
			}
		}

		// Token: 0x0400004F RID: 79
		public static readonly byte[] Signature = new byte[]
		{
			72,
			65,
			78,
			50,
			82,
			66,
			79,
			32,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			2,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			1,
			0,
			0,
			0
		};

		// Token: 0x04000050 RID: 80
		public static readonly byte[] BMPCutterSignature = new byte[]
		{
			66,
			77,
			80,
			32,
			67,
			117,
			116,
			116,
			101,
			114,
			51,
			0,
			0,
			0,
			0,
			0,
			1,
			0,
			0,
			0
		};

		// Token: 0x04000051 RID: 81
		private int RunningAtlasWidth;

		// Token: 0x04000052 RID: 82
		private int RunningAtlasHeight;

		// Token: 0x04000053 RID: 83
		private int CurrentAtlasIndex;

		// Token: 0x04000054 RID: 84
		private Point AtlasBlockStart = Point.Empty;

		// Token: 0x04000055 RID: 85
		public int Unknown2;

		// Token: 0x04000056 RID: 86
		public int DivisionsOffset = 64;

		// Token: 0x04000057 RID: 87
		public int DivisionsSize;

		// Token: 0x04000058 RID: 88
		public int CharStructOffset;

		// Token: 0x04000059 RID: 89
		public int CharStructSize;

		// Token: 0x0400005A RID: 90
		public int EffectsOffset;

		// Token: 0x0400005B RID: 91
		public int EffectsSize;

		// Token: 0x0400005C RID: 92
		public int StringsOffset;

		// Token: 0x0400005D RID: 93
		public int StringsSize;

		// Token: 0x0400005E RID: 94
		public int Unknown3;

		// Token: 0x0400005F RID: 95
		public int Unknown4 = 3;

		// Token: 0x04000060 RID: 96
		public int Unknown5;

		// Token: 0x04000061 RID: 97
		public int Unknown6 = 1;

		// Token: 0x04000062 RID: 98
		public int Unknown7;

		// Token: 0x04000063 RID: 99
		public int Unknown8;

		// Token: 0x04000064 RID: 100
		public int Unknown9;

		// Token: 0x04000065 RID: 101
		public int Unknown10;

		// Token: 0x04000066 RID: 102
		public int Unknown11;

		// Token: 0x04000067 RID: 103
		public int Unknown12;

		// Token: 0x04000068 RID: 104
		public int Unknown13;

		// Token: 0x04000069 RID: 105
		public int[] PartSizes = new int[8];

		// Token: 0x0400006A RID: 106
		public int Unknown14;

		// Token: 0x0400006B RID: 107
		public int Unknown15;

		// Token: 0x0400006C RID: 108
		public int Unknown16;

		// Token: 0x0400006D RID: 109
		public List<int[]> Parts = new List<int[]>(8);

		// Token: 0x0400006E RID: 110
		private bool CharStructExists;

		// Token: 0x0400006F RID: 111
		public byte[] Unknown17 = new byte[]
		{
			3,
			0,
			0,
			0,
			103,
			69,
			35,
			1,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0
		};

		// Token: 0x04000070 RID: 112
		public int[] PoseOffsets = new int[DAT.MaxPoses];

		// Token: 0x04000071 RID: 113
		public List<string> PoseNames = new List<string>(DAT.MaxPoses);

		// Token: 0x04000072 RID: 114
		public int CharImageDataOffset;

		// Token: 0x04000073 RID: 115
		public Dictionary<string, PoseBuilder> Poses = new Dictionary<string, PoseBuilder>();

		// Token: 0x04000074 RID: 116
		public byte[] Unknown20;

		// Token: 0x04000075 RID: 117
		public int[] CharImageOffsets;

		// Token: 0x04000076 RID: 118
		public string[] CharImageFilenames;

		// Token: 0x04000077 RID: 119
		public int[] CharImageResolutions;

		// Token: 0x04000078 RID: 120
		public byte[] Unknown;

		// Token: 0x04000079 RID: 121
		public List<byte[]> CharImageDatas;

		// Token: 0x0400007A RID: 122
		private bool EffectsExists;

		// Token: 0x0400007B RID: 123
		public byte[] BMPCutterSig;

		// Token: 0x0400007C RID: 124
		public List<byte[]> BMPCutterInfo;

		// Token: 0x0400007D RID: 125
		public int[] Unknown120;

		// Token: 0x0400007E RID: 126
		public int BlockCount;

		// Token: 0x0400007F RID: 127
		public byte[] Unknown23;

		// Token: 0x04000080 RID: 128
		public int[] EffectOffsets;

		// Token: 0x04000081 RID: 129
		public int BlocksOffset;

		// Token: 0x04000082 RID: 130
		public int Unknown21;

		// Token: 0x04000083 RID: 131
		public int OffsetToAfterBlocks;

		// Token: 0x04000084 RID: 132
		public Dictionary<string, EffectImageDataBuilder> EffectImageDatas;

		// Token: 0x04000085 RID: 133
		public List<EffectBlockDataBuilder> Blocks;

		// Token: 0x04000086 RID: 134
		private bool StringsExists;

		// Token: 0x04000087 RID: 135
		public List<string> Strings;

		// Token: 0x02000012 RID: 18
		private class ParsedEffectBlock
		{
			// Token: 0x04000088 RID: 136
			public Rectangle DestRect;

			// Token: 0x04000089 RID: 137
			public Point SrcPoint;

			// Token: 0x0400008A RID: 138
			public int ImgIndex;
		}
	}
}
