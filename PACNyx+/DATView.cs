using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using PACNyx;
//using System.Text.Json;
//using static System.Net.Mime.MediaTypeNames;

namespace PACNyx_
{
	// Token: 0x0200000B RID: 11
	public class DATView : UserControl, IDisposable, IFileView
	{
		// Token: 0x06000058 RID: 88 RVA: 0x00005687 File Offset: 0x00003887
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000056A8 File Offset: 0x000038A8
		private void InitializeComponent()
		{
			this.components = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(DATView));
			this.splitContainer1 = new SplitContainer();
			this.DrawPoseBasePointCheckBox = new CheckBox();
			this.RemoveCurrentPoseButton = new Button();
			this.AddNewPoseButton = new Button();
			this.IncreasePoseIndexButton = new Button();
			this.DecreasePoseIndexButton = new Button();
			this.PoseIndexNumUpDown = new NumericUpDown();
			this.groupBox3 = new GroupBox();
			this.VerticalFlipCheckBox = new CheckBox();
			this.VerticalScaleNumUpDown = new NumericUpDown();
			this.HorizontalFlipCheckBox = new CheckBox();
			this.HorizontalScaleNumUpDown = new NumericUpDown();
			this.groupBox2 = new GroupBox();
			this.groupBox1 = new GroupBox();
			this.BodyPartNudgeDownButton = new Button();
			this.BodyPartNudgeUpButton = new Button();
			this.BodyPartNudgeRightButton = new Button();
			this.BodyPartNudgeLeftButton = new Button();
			this.PosePictureBox = new PictureBox();
			this.PoseNameListBox = new ListBox();
			this.PoseMenu = new ContextMenuStrip(this.components);
			this.addNewPoseToolStripMenuItem = new ToolStripMenuItem();
			this.removePoseToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripMenuItem2 = new ToolStripSeparator();
			this.renamePoseToolStripMenuItem = new ToolStripMenuItem();
			this.savePoseAsImageToolStripMenuItem = new ToolStripMenuItem();
			this.changeSelectedPoseBasePointToolStripMenuItem = new ToolStripMenuItem();
			this.groupBox6 = new GroupBox();
			this.NudgeSrcPartDownButton = new Button();
			this.NudgeSrcPartLeftButton = new Button();
			this.NudgeSrcPartUpButton = new Button();
			this.NudgeSrcPartRightButton = new Button();
			this.groupBox5 = new GroupBox();
			this.label2 = new Label();
			this.label1 = new Label();
			this.XScaleSrcPartNumUpDown = new NumericUpDown();
			this.YScaleSrcPartNumUpDown = new NumericUpDown();
			this.SpriteSheetPictureBox = new PictureBox();
			this.SpriteSheetNameListBox = new ListBox();
			this.SpriteSheetMenu = new ContextMenuStrip(this.components);
			this.addNewToolStripMenuItem = new ToolStripMenuItem();
			this.removeSelectedToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripMenuItem5 = new ToolStripSeparator();
			this.changeSelectedSpriteSheetToolStripMenuItem = new ToolStripMenuItem();
			this.saveSelectedSpriteSheetAsToolStripMenuItem = new ToolStripMenuItem();
			this.PartContextMenu = new ContextMenuStrip(this.components);
			this.changeSpriteSheetToolStripMenuItem1 = new ToolStripMenuItem();
			this.changeColorToolStripMenuItem = new ToolStripMenuItem();
			this.setOriginToolStripMenuItem = new ToolStripMenuItem();
			this.layerToolStripMenuItem1 = new ToolStripMenuItem();
			this.LayerDropDownMenu = new ContextMenuStrip(this.components);
			this.sendToFrontToolStripMenuItem = new ToolStripMenuItem();
			this.pushBackToolStripMenuItem = new ToolStripMenuItem();
			this.pullForwardToolStripMenuItem = new ToolStripMenuItem();
			this.sendToBackToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripMenuItem1 = new ToolStripSeparator();
			this.setToToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripMenuItem3 = new ToolStripSeparator();
			this.copyToolStripMenuItem = new ToolStripMenuItem();
			this.pasteToolStripMenuItem = new ToolStripMenuItem();
			this.tabControl1 = new TabControl();
			this.CharStructTabPage = new TabPage();
			this.EffectsTabPage = new TabPage();
			this.RemoveCurrentEffectButton = new Button();
			this.AddNewEffectButton = new Button();
			this.DrawEffectBlocksCheckBox = new CheckBox();
			this.DrawEffectBasePointCheckBox = new CheckBox();
			this.IncreaseEffectIndexButton = new Button();
			this.DecreaseEffectIndexButton = new Button();
			this.EffectIndexNumUpDown = new NumericUpDown();
			this.EffectPanel = new Panel();
			this.EffectPictureBox = new PictureBox();
			this.EffectNameListBox = new ListBox();
			this.EffectMenu = new ContextMenuStrip(this.components);
			this.addNewEffectToolStripMenuItem = new ToolStripMenuItem();
			this.removeSelectedEffectToolStripMenuItem = new ToolStripMenuItem();
			this.changeSelectedEffectToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripMenuItem6 = new ToolStripSeparator();
			this.renameSelectedEffectToolStripMenuItem = new ToolStripMenuItem();
			this.saveSelectedEffectAsToolStripMenuItem = new ToolStripMenuItem();
			this.StringsTabPage = new TabPage();
			this.StringsListBox = new ListBox();
			this.BodyPartMenu = new ContextMenuStrip(this.components);
			this.addNewBodyPartToolStripMenuItem = new ToolStripMenuItem();
			this.removeSelectedBodyPartToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripSeparator1 = new ToolStripSeparator();
			this.copyBodyPartToolStripMenuItem = new ToolStripMenuItem();
			this.pasteBodyPartToolStripMenuItem = new ToolStripMenuItem();
			this.openFileDialog1 = new OpenFileDialog();
			this.PoseScrollTimer = new System.Windows.Forms.Timer(this.components);
			this.feedbackTooltip = new ToolTip(this.components);
			this.saveFileDialog1 = new SaveFileDialog();
			this.EffectContextMenu = new ContextMenuStrip(this.components);
			this.changeEffectGraphicToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripMenuItem7 = new ToolStripSeparator();
			this.calculateEffectBlocksToolStripMenuItem = new ToolStripMenuItem();
			this.setSelectedEffectBasePointToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripMenuItem8 = new ToolStripSeparator();
			this.enableAllBlocksToolStripMenuItem = new ToolStripMenuItem();
			this.disableAllBlocksToolStripMenuItem = new ToolStripMenuItem();
			this.EffectScrollTimer = new System.Windows.Forms.Timer(this.components);
			this.rotatePartKnobWithButtons1 = new RotatePartKnobWithButtons();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((ISupportInitialize)this.PoseIndexNumUpDown).BeginInit();
			this.groupBox3.SuspendLayout();
			((ISupportInitialize)this.VerticalScaleNumUpDown).BeginInit();
			((ISupportInitialize)this.HorizontalScaleNumUpDown).BeginInit();
			this.groupBox2.SuspendLayout();
			this.groupBox1.SuspendLayout();
			((ISupportInitialize)this.PosePictureBox).BeginInit();
			this.PoseMenu.SuspendLayout();
			this.groupBox6.SuspendLayout();
			this.groupBox5.SuspendLayout();
			((ISupportInitialize)this.XScaleSrcPartNumUpDown).BeginInit();
			((ISupportInitialize)this.YScaleSrcPartNumUpDown).BeginInit();
			((ISupportInitialize)this.SpriteSheetPictureBox).BeginInit();
			this.SpriteSheetMenu.SuspendLayout();
			this.PartContextMenu.SuspendLayout();
			this.LayerDropDownMenu.SuspendLayout();
			this.tabControl1.SuspendLayout();
			this.CharStructTabPage.SuspendLayout();
			this.EffectsTabPage.SuspendLayout();
			((ISupportInitialize)this.EffectIndexNumUpDown).BeginInit();
			this.EffectPanel.SuspendLayout();
			((ISupportInitialize)this.EffectPictureBox).BeginInit();
			this.EffectMenu.SuspendLayout();
			this.StringsTabPage.SuspendLayout();
			this.BodyPartMenu.SuspendLayout();
			this.EffectContextMenu.SuspendLayout();
			base.SuspendLayout();
			this.splitContainer1.BorderStyle = BorderStyle.Fixed3D;
			componentResourceManager.ApplyResources(this.splitContainer1, "splitContainer1");
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Panel1.Controls.Add(this.DrawPoseBasePointCheckBox);
			this.splitContainer1.Panel1.Controls.Add(this.RemoveCurrentPoseButton);
			this.splitContainer1.Panel1.Controls.Add(this.AddNewPoseButton);
			this.splitContainer1.Panel1.Controls.Add(this.IncreasePoseIndexButton);
			this.splitContainer1.Panel1.Controls.Add(this.DecreasePoseIndexButton);
			this.splitContainer1.Panel1.Controls.Add(this.PoseIndexNumUpDown);
			this.splitContainer1.Panel1.Controls.Add(this.groupBox3);
			this.splitContainer1.Panel1.Controls.Add(this.groupBox2);
			this.splitContainer1.Panel1.Controls.Add(this.groupBox1);
			this.splitContainer1.Panel1.Controls.Add(this.PosePictureBox);
			this.splitContainer1.Panel1.Controls.Add(this.PoseNameListBox);
			this.splitContainer1.Panel2.Controls.Add(this.groupBox6);
			this.splitContainer1.Panel2.Controls.Add(this.groupBox5);
			this.splitContainer1.Panel2.Controls.Add(this.SpriteSheetPictureBox);
			this.splitContainer1.Panel2.Controls.Add(this.SpriteSheetNameListBox);
			this.splitContainer1.TabStop = false;
			componentResourceManager.ApplyResources(this.DrawPoseBasePointCheckBox, "DrawPoseBasePointCheckBox");
			this.DrawPoseBasePointCheckBox.Checked = true;
			this.DrawPoseBasePointCheckBox.CheckState = CheckState.Checked;
			this.DrawPoseBasePointCheckBox.Name = "DrawPoseBasePointCheckBox";
			this.DrawPoseBasePointCheckBox.UseVisualStyleBackColor = true;
			this.DrawPoseBasePointCheckBox.CheckedChanged += this.DrawPoseBasePointCheckBox_CheckedChanged;
			componentResourceManager.ApplyResources(this.RemoveCurrentPoseButton, "RemoveCurrentPoseButton");
			this.RemoveCurrentPoseButton.Name = "RemoveCurrentPoseButton";
			this.RemoveCurrentPoseButton.UseVisualStyleBackColor = true;
			this.RemoveCurrentPoseButton.Click += this.RemoveCurrentPoseButton_Click;
			componentResourceManager.ApplyResources(this.AddNewPoseButton, "AddNewPoseButton");
			this.AddNewPoseButton.Name = "AddNewPoseButton";
			this.AddNewPoseButton.UseVisualStyleBackColor = true;
			this.AddNewPoseButton.Click += this.AddNewPoseButton_Click;
			componentResourceManager.ApplyResources(this.IncreasePoseIndexButton, "IncreasePoseIndexButton");
			this.IncreasePoseIndexButton.Name = "IncreasePoseIndexButton";
			this.IncreasePoseIndexButton.UseVisualStyleBackColor = true;
			this.IncreasePoseIndexButton.Click += this.IncreasePoseIndexButton_Click;
			componentResourceManager.ApplyResources(this.DecreasePoseIndexButton, "DecreasePoseIndexButton");
			this.DecreasePoseIndexButton.Name = "DecreasePoseIndexButton";
			this.DecreasePoseIndexButton.UseVisualStyleBackColor = true;
			this.DecreasePoseIndexButton.Click += this.DecreasePoseIndexButton_Click;
			componentResourceManager.ApplyResources(this.PoseIndexNumUpDown, "PoseIndexNumUpDown");
			this.PoseIndexNumUpDown.Name = "PoseIndexNumUpDown";
			this.PoseIndexNumUpDown.ValueChanged += this.PoseIndexNumUpDown_ValueChanged;
			componentResourceManager.ApplyResources(this.groupBox3, "groupBox3");
			this.groupBox3.Controls.Add(this.VerticalFlipCheckBox);
			this.groupBox3.Controls.Add(this.VerticalScaleNumUpDown);
			this.groupBox3.Controls.Add(this.HorizontalFlipCheckBox);
			this.groupBox3.Controls.Add(this.HorizontalScaleNumUpDown);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.TabStop = false;
			componentResourceManager.ApplyResources(this.VerticalFlipCheckBox, "VerticalFlipCheckBox");
			this.VerticalFlipCheckBox.Name = "VerticalFlipCheckBox";
			this.VerticalFlipCheckBox.UseVisualStyleBackColor = true;
			this.VerticalFlipCheckBox.CheckedChanged += this.VerticalFlipCheckBox_CheckedChanged;
			componentResourceManager.ApplyResources(this.VerticalScaleNumUpDown, "VerticalScaleNumUpDown");
			NumericUpDown verticalScaleNumUpDown = this.VerticalScaleNumUpDown;
			int[] array = new int[4];
			array[0] = 1000;
			verticalScaleNumUpDown.Maximum = new decimal(array);
			NumericUpDown verticalScaleNumUpDown2 = this.VerticalScaleNumUpDown;
			int[] array2 = new int[4];
			array2[0] = 1;
			verticalScaleNumUpDown2.Minimum = new decimal(array2);
			this.VerticalScaleNumUpDown.Name = "VerticalScaleNumUpDown";
			NumericUpDown verticalScaleNumUpDown3 = this.VerticalScaleNumUpDown;
			int[] array3 = new int[4];
			array3[0] = 100;
			verticalScaleNumUpDown3.Value = new decimal(array3);
			this.VerticalScaleNumUpDown.ValueChanged += this.VerticalScaleNumUpDown_ValueChanged;
			componentResourceManager.ApplyResources(this.HorizontalFlipCheckBox, "HorizontalFlipCheckBox");
			this.HorizontalFlipCheckBox.Name = "HorizontalFlipCheckBox";
			this.HorizontalFlipCheckBox.UseVisualStyleBackColor = true;
			this.HorizontalFlipCheckBox.CheckedChanged += this.HorizontalFlipCheckBox_CheckedChanged;
			componentResourceManager.ApplyResources(this.HorizontalScaleNumUpDown, "HorizontalScaleNumUpDown");
			NumericUpDown horizontalScaleNumUpDown = this.HorizontalScaleNumUpDown;
			int[] array4 = new int[4];
			array4[0] = 1000;
			horizontalScaleNumUpDown.Maximum = new decimal(array4);
			NumericUpDown horizontalScaleNumUpDown2 = this.HorizontalScaleNumUpDown;
			int[] array5 = new int[4];
			array5[0] = 1;
			horizontalScaleNumUpDown2.Minimum = new decimal(array5);
			this.HorizontalScaleNumUpDown.Name = "HorizontalScaleNumUpDown";
			NumericUpDown horizontalScaleNumUpDown3 = this.HorizontalScaleNumUpDown;
			int[] array6 = new int[4];
			array6[0] = 100;
			horizontalScaleNumUpDown3.Value = new decimal(array6);
			this.HorizontalScaleNumUpDown.ValueChanged += this.HorizontalScaleNumUpDown_ValueChanged;
			componentResourceManager.ApplyResources(this.groupBox2, "groupBox2");
			this.groupBox2.Controls.Add(this.rotatePartKnobWithButtons1);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.TabStop = false;
			componentResourceManager.ApplyResources(this.groupBox1, "groupBox1");
			this.groupBox1.Controls.Add(this.BodyPartNudgeDownButton);
			this.groupBox1.Controls.Add(this.BodyPartNudgeUpButton);
			this.groupBox1.Controls.Add(this.BodyPartNudgeRightButton);
			this.groupBox1.Controls.Add(this.BodyPartNudgeLeftButton);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.TabStop = false;
			componentResourceManager.ApplyResources(this.BodyPartNudgeDownButton, "BodyPartNudgeDownButton");
			this.BodyPartNudgeDownButton.Name = "BodyPartNudgeDownButton";
			this.BodyPartNudgeDownButton.UseVisualStyleBackColor = true;
			this.BodyPartNudgeDownButton.Click += this.BodyPartNudgeDownButton_Click;
			componentResourceManager.ApplyResources(this.BodyPartNudgeUpButton, "BodyPartNudgeUpButton");
			this.BodyPartNudgeUpButton.Name = "BodyPartNudgeUpButton";
			this.BodyPartNudgeUpButton.UseVisualStyleBackColor = true;
			this.BodyPartNudgeUpButton.Click += this.BodyPartNudgeUpButton_Click;
			componentResourceManager.ApplyResources(this.BodyPartNudgeRightButton, "BodyPartNudgeRightButton");
			this.BodyPartNudgeRightButton.Name = "BodyPartNudgeRightButton";
			this.BodyPartNudgeRightButton.UseVisualStyleBackColor = true;
			this.BodyPartNudgeRightButton.Click += this.BodyPartNudgeRightButton_Click;
			componentResourceManager.ApplyResources(this.BodyPartNudgeLeftButton, "BodyPartNudgeLeftButton");
			this.BodyPartNudgeLeftButton.Name = "BodyPartNudgeLeftButton";
			this.BodyPartNudgeLeftButton.UseVisualStyleBackColor = true;
			this.BodyPartNudgeLeftButton.Click += this.BodyPartNudgeLeftButton_Click;
			componentResourceManager.ApplyResources(this.PosePictureBox, "PosePictureBox");
			this.PosePictureBox.Name = "PosePictureBox";
			this.PosePictureBox.TabStop = false;
			this.PosePictureBox.DoubleClick += this.PosePictureBox_DoubleClick;
			this.PosePictureBox.MouseLeave += this.PosePictureBox_MouseLeave;
			this.PosePictureBox.MouseMove += this.PosePictureBox_MouseMove;
			this.PosePictureBox.MouseDown += this.PosePictureBox_MouseDown;
			this.PosePictureBox.MouseHover += this.PosePictureBox_MouseHover;
			this.PosePictureBox.Paint += this.PosePictureBox_Paint;
			this.PosePictureBox.MouseUp += this.PosePictureBox_MouseUp;
			this.PosePictureBox.MouseEnter += this.PosePictureBox_MouseEnter;
			componentResourceManager.ApplyResources(this.PoseNameListBox, "PoseNameListBox");
			this.PoseNameListBox.ContextMenuStrip = this.PoseMenu;
			this.PoseNameListBox.FormattingEnabled = true;
			this.PoseNameListBox.Name = "PoseNameListBox";
			this.PoseNameListBox.MouseUp += this.PoseNameListBox_MouseUp;
			this.PoseNameListBox.SelectedIndexChanged += this.PoseNameListBox_SelectedIndexChanged;
			this.PoseNameListBox.MouseMove += this.PoseNameListBox_MouseMove;
			this.PoseNameListBox.MouseDown += this.PoseNameListBox_MouseDown;
			this.PoseMenu.Items.AddRange(new ToolStripItem[]
			{
				this.addNewPoseToolStripMenuItem,
				this.removePoseToolStripMenuItem,
				this.toolStripMenuItem2,
				this.renamePoseToolStripMenuItem,
				this.savePoseAsImageToolStripMenuItem,
				this.changeSelectedPoseBasePointToolStripMenuItem
			});
			this.PoseMenu.Name = "PosesContextMenu";
			this.PoseMenu.RenderMode = ToolStripRenderMode.System;
			this.PoseMenu.ShowImageMargin = false;
			componentResourceManager.ApplyResources(this.PoseMenu, "PoseMenu");
			this.PoseMenu.Opening += this.PoseMenu_Opening;
			this.addNewPoseToolStripMenuItem.Name = "addNewPoseToolStripMenuItem";
			componentResourceManager.ApplyResources(this.addNewPoseToolStripMenuItem, "addNewPoseToolStripMenuItem");
			this.addNewPoseToolStripMenuItem.Click += this.addNewPoseToolStripMenuItem_Click;
			this.removePoseToolStripMenuItem.Name = "removePoseToolStripMenuItem";
			componentResourceManager.ApplyResources(this.removePoseToolStripMenuItem, "removePoseToolStripMenuItem");
			this.removePoseToolStripMenuItem.Click += this.removePoseToolStripMenuItem_Click;
			this.toolStripMenuItem2.Name = "toolStripMenuItem2";
			componentResourceManager.ApplyResources(this.toolStripMenuItem2, "toolStripMenuItem2");
			this.renamePoseToolStripMenuItem.Name = "renamePoseToolStripMenuItem";
			componentResourceManager.ApplyResources(this.renamePoseToolStripMenuItem, "renamePoseToolStripMenuItem");
			this.renamePoseToolStripMenuItem.Click += this.renamePoseToolStripMenuItem_Click;
			this.savePoseAsImageToolStripMenuItem.Name = "savePoseAsImageToolStripMenuItem";
			componentResourceManager.ApplyResources(this.savePoseAsImageToolStripMenuItem, "savePoseAsImageToolStripMenuItem");
			this.savePoseAsImageToolStripMenuItem.Click += this.savePoseAsImageToolStripMenuItem_Click;
			this.changeSelectedPoseBasePointToolStripMenuItem.Name = "changeSelectedPoseBasePointToolStripMenuItem";
			componentResourceManager.ApplyResources(this.changeSelectedPoseBasePointToolStripMenuItem, "changeSelectedPoseBasePointToolStripMenuItem");
			this.changeSelectedPoseBasePointToolStripMenuItem.Click += this.setSelectedPoseBasePointToolStripMenuItem_Click;
			componentResourceManager.ApplyResources(this.groupBox6, "groupBox6");
			this.groupBox6.Controls.Add(this.NudgeSrcPartDownButton);
			this.groupBox6.Controls.Add(this.NudgeSrcPartLeftButton);
			this.groupBox6.Controls.Add(this.NudgeSrcPartUpButton);
			this.groupBox6.Controls.Add(this.NudgeSrcPartRightButton);
			this.groupBox6.Name = "groupBox6";
			this.groupBox6.TabStop = false;
			componentResourceManager.ApplyResources(this.NudgeSrcPartDownButton, "NudgeSrcPartDownButton");
			this.NudgeSrcPartDownButton.Name = "NudgeSrcPartDownButton";
			this.NudgeSrcPartDownButton.UseVisualStyleBackColor = true;
			this.NudgeSrcPartDownButton.Click += this.NudgeSrcPartDownButton_Click;
			componentResourceManager.ApplyResources(this.NudgeSrcPartLeftButton, "NudgeSrcPartLeftButton");
			this.NudgeSrcPartLeftButton.Name = "NudgeSrcPartLeftButton";
			this.NudgeSrcPartLeftButton.UseVisualStyleBackColor = true;
			this.NudgeSrcPartLeftButton.Click += this.NudgeSrcPartLeftButton_Click;
			componentResourceManager.ApplyResources(this.NudgeSrcPartUpButton, "NudgeSrcPartUpButton");
			this.NudgeSrcPartUpButton.Name = "NudgeSrcPartUpButton";
			this.NudgeSrcPartUpButton.UseVisualStyleBackColor = true;
			this.NudgeSrcPartUpButton.Click += this.NudgeSrcPartUpButton_Click;
			componentResourceManager.ApplyResources(this.NudgeSrcPartRightButton, "NudgeSrcPartRightButton");
			this.NudgeSrcPartRightButton.Name = "NudgeSrcPartRightButton";
			this.NudgeSrcPartRightButton.UseVisualStyleBackColor = true;
			this.NudgeSrcPartRightButton.Click += this.NudgeSrcPartRightButton_Click;
			componentResourceManager.ApplyResources(this.groupBox5, "groupBox5");
			this.groupBox5.Controls.Add(this.label2);
			this.groupBox5.Controls.Add(this.label1);
			this.groupBox5.Controls.Add(this.XScaleSrcPartNumUpDown);
			this.groupBox5.Controls.Add(this.YScaleSrcPartNumUpDown);
			this.groupBox5.Name = "groupBox5";
			this.groupBox5.TabStop = false;
			componentResourceManager.ApplyResources(this.label2, "label2");
			this.label2.Name = "label2";
			componentResourceManager.ApplyResources(this.label1, "label1");
			this.label1.Name = "label1";
			componentResourceManager.ApplyResources(this.XScaleSrcPartNumUpDown, "XScaleSrcPartNumUpDown");
			NumericUpDown xscaleSrcPartNumUpDown = this.XScaleSrcPartNumUpDown;
			int[] array7 = new int[4];
			array7[0] = 1000;
			xscaleSrcPartNumUpDown.Maximum = new decimal(array7);
			NumericUpDown xscaleSrcPartNumUpDown2 = this.XScaleSrcPartNumUpDown;
			int[] array8 = new int[4];
			array8[0] = 1;
			xscaleSrcPartNumUpDown2.Minimum = new decimal(array8);
			this.XScaleSrcPartNumUpDown.Name = "XScaleSrcPartNumUpDown";
			NumericUpDown xscaleSrcPartNumUpDown3 = this.XScaleSrcPartNumUpDown;
			int[] array9 = new int[4];
			array9[0] = 100;
			xscaleSrcPartNumUpDown3.Value = new decimal(array9);
			this.XScaleSrcPartNumUpDown.ValueChanged += this.XScaleSrcPartNumUpDown_ValueChanged;
			componentResourceManager.ApplyResources(this.YScaleSrcPartNumUpDown, "YScaleSrcPartNumUpDown");
			NumericUpDown yscaleSrcPartNumUpDown = this.YScaleSrcPartNumUpDown;
			int[] array10 = new int[4];
			array10[0] = 1000;
			yscaleSrcPartNumUpDown.Maximum = new decimal(array10);
			NumericUpDown yscaleSrcPartNumUpDown2 = this.YScaleSrcPartNumUpDown;
			int[] array11 = new int[4];
			array11[0] = 1;
			yscaleSrcPartNumUpDown2.Minimum = new decimal(array11);
			this.YScaleSrcPartNumUpDown.Name = "YScaleSrcPartNumUpDown";
			NumericUpDown yscaleSrcPartNumUpDown3 = this.YScaleSrcPartNumUpDown;
			int[] array12 = new int[4];
			array12[0] = 100;
			yscaleSrcPartNumUpDown3.Value = new decimal(array12);
			this.YScaleSrcPartNumUpDown.ValueChanged += this.YScaleSrcPartNumUpDown_ValueChanged;
			componentResourceManager.ApplyResources(this.SpriteSheetPictureBox, "SpriteSheetPictureBox");
			this.SpriteSheetPictureBox.Name = "SpriteSheetPictureBox";
			this.SpriteSheetPictureBox.TabStop = false;
			this.SpriteSheetPictureBox.DoubleClick += this.SpriteSheetPictureBox_DoubleClick;
			this.SpriteSheetPictureBox.MouseLeave += this.SpriteSheetPictureBox_MouseLeave;
			this.SpriteSheetPictureBox.MouseMove += this.SpriteSheetPictureBox_MouseMove;
			this.SpriteSheetPictureBox.DragDrop += this.SpriteSheetPictureBox_DragDrop;
			this.SpriteSheetPictureBox.MouseDown += this.SpriteSheetPictureBox_MouseDown;
			this.SpriteSheetPictureBox.MouseHover += this.SpriteSheetPictureBox_MouseHover;
			this.SpriteSheetPictureBox.Paint += this.SpriteSheetPictureBox_Paint;
			this.SpriteSheetPictureBox.MouseUp += this.SpriteSheetPictureBox_MouseUp;
			this.SpriteSheetPictureBox.DragEnter += this.Image_DragEnter;
			this.SpriteSheetPictureBox.MouseEnter += this.SpriteSheetPictureBox_MouseEnter;
			this.SpriteSheetNameListBox.AllowDrop = true;
			componentResourceManager.ApplyResources(this.SpriteSheetNameListBox, "SpriteSheetNameListBox");
			this.SpriteSheetNameListBox.ContextMenuStrip = this.SpriteSheetMenu;
			this.SpriteSheetNameListBox.FormattingEnabled = true;
			this.SpriteSheetNameListBox.Name = "SpriteSheetNameListBox";
			this.SpriteSheetNameListBox.SelectedIndexChanged += this.SpriteSheetNameListBox_SelectedIndexChanged;
			this.SpriteSheetNameListBox.DragDrop += this.SpriteSheetNameListBox_DragDrop;
			this.SpriteSheetNameListBox.MouseDown += this.SpriteSheetNameListBox_MouseDown;
			this.SpriteSheetNameListBox.DragEnter += this.Image_DragEnter;
			this.SpriteSheetMenu.Items.AddRange(new ToolStripItem[]
			{
				this.addNewToolStripMenuItem,
				this.removeSelectedToolStripMenuItem,
				this.toolStripMenuItem5,
				this.changeSelectedSpriteSheetToolStripMenuItem,
				this.saveSelectedSpriteSheetAsToolStripMenuItem
			});
			this.SpriteSheetMenu.Name = "SpriteSheetMenuStrip";
			this.SpriteSheetMenu.RenderMode = ToolStripRenderMode.System;
			this.SpriteSheetMenu.ShowImageMargin = false;
			componentResourceManager.ApplyResources(this.SpriteSheetMenu, "SpriteSheetMenu");
			this.SpriteSheetMenu.Opening += this.SpriteSheetMenu_Opening;
			this.addNewToolStripMenuItem.Name = "addNewToolStripMenuItem";
			componentResourceManager.ApplyResources(this.addNewToolStripMenuItem, "addNewToolStripMenuItem");
			this.addNewToolStripMenuItem.Click += this.addNewSpriteSheetToolStripMenuItem_Click;
			this.removeSelectedToolStripMenuItem.Name = "removeSelectedToolStripMenuItem";
			componentResourceManager.ApplyResources(this.removeSelectedToolStripMenuItem, "removeSelectedToolStripMenuItem");
			this.removeSelectedToolStripMenuItem.Click += this.removeSelectedSpriteSheetToolStripMenuItem_Click;
			this.toolStripMenuItem5.Name = "toolStripMenuItem5";
			componentResourceManager.ApplyResources(this.toolStripMenuItem5, "toolStripMenuItem5");
			this.changeSelectedSpriteSheetToolStripMenuItem.Name = "changeSelectedSpriteSheetToolStripMenuItem";
			componentResourceManager.ApplyResources(this.changeSelectedSpriteSheetToolStripMenuItem, "changeSelectedSpriteSheetToolStripMenuItem");
			this.changeSelectedSpriteSheetToolStripMenuItem.Click += this.changeSelectedSpriteSheetToolStripMenuItem_Click;
			this.saveSelectedSpriteSheetAsToolStripMenuItem.Name = "saveSelectedSpriteSheetAsToolStripMenuItem";
			componentResourceManager.ApplyResources(this.saveSelectedSpriteSheetAsToolStripMenuItem, "saveSelectedSpriteSheetAsToolStripMenuItem");
			this.saveSelectedSpriteSheetAsToolStripMenuItem.Click += this.saveSelectedSpriteSheetAsToolStripMenuItem_Click;
			this.PartContextMenu.Items.AddRange(new ToolStripItem[]
			{
				this.changeSpriteSheetToolStripMenuItem1,
				this.changeColorToolStripMenuItem,
				this.setOriginToolStripMenuItem,
				this.layerToolStripMenuItem1,
				this.toolStripMenuItem3,
				this.copyToolStripMenuItem,
				this.pasteToolStripMenuItem
			});
			this.PartContextMenu.Name = "PartMenuStrip";
			this.PartContextMenu.RenderMode = ToolStripRenderMode.System;
			this.PartContextMenu.ShowImageMargin = false;
			componentResourceManager.ApplyResources(this.PartContextMenu, "PartContextMenu");
			this.PartContextMenu.Opening += this.PartContextMenu_Opening;
			this.changeSpriteSheetToolStripMenuItem1.Name = "changeSpriteSheetToolStripMenuItem1";
			componentResourceManager.ApplyResources(this.changeSpriteSheetToolStripMenuItem1, "changeSpriteSheetToolStripMenuItem1");
			this.changeSpriteSheetToolStripMenuItem1.Click += this.changeSpriteSheetToolStripMenuItem_Click;
			this.changeColorToolStripMenuItem.Name = "changeColorToolStripMenuItem";
			componentResourceManager.ApplyResources(this.changeColorToolStripMenuItem, "changeColorToolStripMenuItem");
			this.changeColorToolStripMenuItem.Click += this.ChangeColorStripMenuItem_Click;
			this.setOriginToolStripMenuItem.Name = "setOriginToolStripMenuItem";
			componentResourceManager.ApplyResources(this.setOriginToolStripMenuItem, "setOriginToolStripMenuItem");
			this.setOriginToolStripMenuItem.Click += this.setOriginToolStripMenuItem_Click;
			this.layerToolStripMenuItem1.DropDown = this.LayerDropDownMenu;
			this.layerToolStripMenuItem1.Name = "layerToolStripMenuItem1";
			componentResourceManager.ApplyResources(this.layerToolStripMenuItem1, "layerToolStripMenuItem1");
			this.LayerDropDownMenu.Items.AddRange(new ToolStripItem[]
			{
				this.sendToFrontToolStripMenuItem,
				this.pushBackToolStripMenuItem,
				this.pullForwardToolStripMenuItem,
				this.sendToBackToolStripMenuItem,
				this.toolStripMenuItem1,
				this.setToToolStripMenuItem
			});
			this.LayerDropDownMenu.Name = "LayerContextMenuStrip";
			this.LayerDropDownMenu.OwnerItem = this.layerToolStripMenuItem1;
			this.LayerDropDownMenu.RenderMode = ToolStripRenderMode.System;
			this.LayerDropDownMenu.ShowImageMargin = false;
			componentResourceManager.ApplyResources(this.LayerDropDownMenu, "LayerDropDownMenu");
			this.LayerDropDownMenu.Closing += this.LayerContextMenuStrip_Closing;
			this.sendToFrontToolStripMenuItem.Name = "sendToFrontToolStripMenuItem";
			componentResourceManager.ApplyResources(this.sendToFrontToolStripMenuItem, "sendToFrontToolStripMenuItem");
			this.sendToFrontToolStripMenuItem.Click += this.sendToBackToolStripMenuItem_Click;
			this.pushBackToolStripMenuItem.Name = "pushBackToolStripMenuItem";
			componentResourceManager.ApplyResources(this.pushBackToolStripMenuItem, "pushBackToolStripMenuItem");
			this.pushBackToolStripMenuItem.MouseDown += this.LayerToolStripMenuItem_MouseDown;
			this.pushBackToolStripMenuItem.Click += this.pushBackToolStripMenuItem_Click;
			this.pullForwardToolStripMenuItem.Name = "pullForwardToolStripMenuItem";
			componentResourceManager.ApplyResources(this.pullForwardToolStripMenuItem, "pullForwardToolStripMenuItem");
			this.pullForwardToolStripMenuItem.MouseDown += this.LayerToolStripMenuItem_MouseDown;
			this.pullForwardToolStripMenuItem.Click += this.pullForwardToolStripMenuItem_Click;
			this.sendToBackToolStripMenuItem.Name = "sendToBackToolStripMenuItem";
			componentResourceManager.ApplyResources(this.sendToBackToolStripMenuItem, "sendToBackToolStripMenuItem");
			this.sendToBackToolStripMenuItem.Click += this.sendToFrontToolStripMenuItem_Click;
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			componentResourceManager.ApplyResources(this.toolStripMenuItem1, "toolStripMenuItem1");
			this.setToToolStripMenuItem.Name = "setToToolStripMenuItem";
			componentResourceManager.ApplyResources(this.setToToolStripMenuItem, "setToToolStripMenuItem");
			this.setToToolStripMenuItem.Click += this.setToToolStripMenuItem_Click;
			this.toolStripMenuItem3.Name = "toolStripMenuItem3";
			componentResourceManager.ApplyResources(this.toolStripMenuItem3, "toolStripMenuItem3");
			this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
			componentResourceManager.ApplyResources(this.copyToolStripMenuItem, "copyToolStripMenuItem");
			this.copyToolStripMenuItem.Click += this.copyBodyPartToolStripMenuItem_Click;
			this.pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
			componentResourceManager.ApplyResources(this.pasteToolStripMenuItem, "pasteToolStripMenuItem");
			this.pasteToolStripMenuItem.Click += this.pasteBodyPartToolStripMenuItem_Click;
			componentResourceManager.ApplyResources(this.tabControl1, "tabControl1");
			this.tabControl1.Controls.Add(this.CharStructTabPage);
			this.tabControl1.Controls.Add(this.EffectsTabPage);
			this.tabControl1.Controls.Add(this.StringsTabPage);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.CharStructTabPage.Controls.Add(this.splitContainer1);
			componentResourceManager.ApplyResources(this.CharStructTabPage, "CharStructTabPage");
			this.CharStructTabPage.Name = "CharStructTabPage";
			this.CharStructTabPage.UseVisualStyleBackColor = true;
			this.EffectsTabPage.Controls.Add(this.RemoveCurrentEffectButton);
			this.EffectsTabPage.Controls.Add(this.AddNewEffectButton);
			this.EffectsTabPage.Controls.Add(this.DrawEffectBlocksCheckBox);
			this.EffectsTabPage.Controls.Add(this.DrawEffectBasePointCheckBox);
			this.EffectsTabPage.Controls.Add(this.IncreaseEffectIndexButton);
			this.EffectsTabPage.Controls.Add(this.DecreaseEffectIndexButton);
			this.EffectsTabPage.Controls.Add(this.EffectIndexNumUpDown);
			this.EffectsTabPage.Controls.Add(this.EffectPanel);
			this.EffectsTabPage.Controls.Add(this.EffectNameListBox);
			componentResourceManager.ApplyResources(this.EffectsTabPage, "EffectsTabPage");
			this.EffectsTabPage.Name = "EffectsTabPage";
			this.EffectsTabPage.UseVisualStyleBackColor = true;
			componentResourceManager.ApplyResources(this.RemoveCurrentEffectButton, "RemoveCurrentEffectButton");
			this.RemoveCurrentEffectButton.Name = "RemoveCurrentEffectButton";
			this.RemoveCurrentEffectButton.UseVisualStyleBackColor = true;
			this.RemoveCurrentEffectButton.Click += this.RemoveCurrentEffectButton_Click;
			componentResourceManager.ApplyResources(this.AddNewEffectButton, "AddNewEffectButton");
			this.AddNewEffectButton.Name = "AddNewEffectButton";
			this.AddNewEffectButton.UseVisualStyleBackColor = true;
			this.AddNewEffectButton.Click += this.AddNewEffectButton_Click;
			componentResourceManager.ApplyResources(this.DrawEffectBlocksCheckBox, "DrawEffectBlocksCheckBox");
			this.DrawEffectBlocksCheckBox.Checked = true;
			this.DrawEffectBlocksCheckBox.CheckState = CheckState.Checked;
			this.DrawEffectBlocksCheckBox.Name = "DrawEffectBlocksCheckBox";
			this.DrawEffectBlocksCheckBox.UseVisualStyleBackColor = true;
			this.DrawEffectBlocksCheckBox.CheckedChanged += this.DrawBlocksCheckBox_CheckedChanged;
			componentResourceManager.ApplyResources(this.DrawEffectBasePointCheckBox, "DrawEffectBasePointCheckBox");
			this.DrawEffectBasePointCheckBox.Checked = true;
			this.DrawEffectBasePointCheckBox.CheckState = CheckState.Checked;
			this.DrawEffectBasePointCheckBox.Name = "DrawEffectBasePointCheckBox";
			this.DrawEffectBasePointCheckBox.UseVisualStyleBackColor = true;
			this.DrawEffectBasePointCheckBox.CheckedChanged += this.DrawBasePointCheckBox_CheckedChanged;
			componentResourceManager.ApplyResources(this.IncreaseEffectIndexButton, "IncreaseEffectIndexButton");
			this.IncreaseEffectIndexButton.Name = "IncreaseEffectIndexButton";
			this.IncreaseEffectIndexButton.UseVisualStyleBackColor = true;
			this.IncreaseEffectIndexButton.Click += this.IncreaseEffectIndexButton_Click;
			componentResourceManager.ApplyResources(this.DecreaseEffectIndexButton, "DecreaseEffectIndexButton");
			this.DecreaseEffectIndexButton.Name = "DecreaseEffectIndexButton";
			this.DecreaseEffectIndexButton.UseVisualStyleBackColor = true;
			this.DecreaseEffectIndexButton.Click += this.DecreaseEffectIndexButton_Click;
			componentResourceManager.ApplyResources(this.EffectIndexNumUpDown, "EffectIndexNumUpDown");
			this.EffectIndexNumUpDown.Name = "EffectIndexNumUpDown";
			this.EffectIndexNumUpDown.ValueChanged += this.EffectIndexNumUpDown_ValueChanged;
			componentResourceManager.ApplyResources(this.EffectPanel, "EffectPanel");
			this.EffectPanel.Controls.Add(this.EffectPictureBox);
			this.EffectPanel.Name = "EffectPanel";
			this.EffectPictureBox.BackColor = Color.Black;
			componentResourceManager.ApplyResources(this.EffectPictureBox, "EffectPictureBox");
			this.EffectPictureBox.Name = "EffectPictureBox";
			this.EffectPictureBox.TabStop = false;
			this.EffectPictureBox.DoubleClick += this.EffectPictureBox_DoubleClick;
			this.EffectPictureBox.MouseLeave += this.EffectPictureBox_MouseLeave;
			this.EffectPictureBox.MouseMove += this.EffectPictureBox_MouseMove;
			this.EffectPictureBox.DragDrop += this.EffectPictureBox_DragDrop;
			this.EffectPictureBox.MouseDown += this.EffectPictureBox_MouseDown;
			this.EffectPictureBox.MouseHover += this.EffectPictureBox_MouseHover;
			this.EffectPictureBox.Paint += this.EffectPictureBox_Paint;
			this.EffectPictureBox.MouseUp += this.EffectPictureBox_MouseUp;
			this.EffectPictureBox.DragEnter += this.Image_DragEnter;
			this.EffectPictureBox.MouseEnter += this.EffectPictureBox_MouseEnter;
			this.EffectNameListBox.AllowDrop = true;
			componentResourceManager.ApplyResources(this.EffectNameListBox, "EffectNameListBox");
			this.EffectNameListBox.ContextMenuStrip = this.EffectMenu;
			this.EffectNameListBox.FormattingEnabled = true;
			this.EffectNameListBox.Name = "EffectNameListBox";
			this.EffectNameListBox.MouseUp += this.EffectNameListBox_MouseUp;
			this.EffectNameListBox.SelectedIndexChanged += this.EffectNameListBox_SelectedIndexChanged;
			this.EffectNameListBox.DragDrop += this.EffectNameListBox_DragDrop;
			this.EffectNameListBox.MouseMove += this.EffectNameListBox_MouseMove;
			this.EffectNameListBox.MouseDown += this.EffectNameListBox_MouseDown;
			this.EffectNameListBox.DragEnter += this.Image_DragEnter;
			this.EffectMenu.Items.AddRange(new ToolStripItem[]
			{
				this.addNewEffectToolStripMenuItem,
				this.removeSelectedEffectToolStripMenuItem,
				this.changeSelectedEffectToolStripMenuItem,
				this.toolStripMenuItem6,
				this.renameSelectedEffectToolStripMenuItem,
				this.saveSelectedEffectAsToolStripMenuItem
			});
			this.EffectMenu.Name = "EffectMenu";
			this.EffectMenu.RenderMode = ToolStripRenderMode.System;
			this.EffectMenu.ShowImageMargin = false;
			componentResourceManager.ApplyResources(this.EffectMenu, "EffectMenu");
			this.EffectMenu.Opening += this.EffectMenu_Opening;
			this.addNewEffectToolStripMenuItem.Name = "addNewEffectToolStripMenuItem";
			componentResourceManager.ApplyResources(this.addNewEffectToolStripMenuItem, "addNewEffectToolStripMenuItem");
			this.addNewEffectToolStripMenuItem.Click += this.addNewEffectToolStripMenuItem_Click;
			this.removeSelectedEffectToolStripMenuItem.Name = "removeSelectedEffectToolStripMenuItem";
			componentResourceManager.ApplyResources(this.removeSelectedEffectToolStripMenuItem, "removeSelectedEffectToolStripMenuItem");
			this.removeSelectedEffectToolStripMenuItem.Click += this.removeSelectedEffectToolStripMenuItem_Click;
			this.changeSelectedEffectToolStripMenuItem.Name = "changeSelectedEffectToolStripMenuItem";
			componentResourceManager.ApplyResources(this.changeSelectedEffectToolStripMenuItem, "changeSelectedEffectToolStripMenuItem");
			this.changeSelectedEffectToolStripMenuItem.Click += this.changeSelectedEffectToolStripMenuItem_Click;
			this.toolStripMenuItem6.Name = "toolStripMenuItem6";
			componentResourceManager.ApplyResources(this.toolStripMenuItem6, "toolStripMenuItem6");
			this.renameSelectedEffectToolStripMenuItem.Name = "renameSelectedEffectToolStripMenuItem";
			componentResourceManager.ApplyResources(this.renameSelectedEffectToolStripMenuItem, "renameSelectedEffectToolStripMenuItem");
			this.renameSelectedEffectToolStripMenuItem.Click += this.renameSelectedEffectToolStripMenuItem_Click;
			this.saveSelectedEffectAsToolStripMenuItem.Name = "saveSelectedEffectAsToolStripMenuItem";
			componentResourceManager.ApplyResources(this.saveSelectedEffectAsToolStripMenuItem, "saveSelectedEffectAsToolStripMenuItem");
			this.saveSelectedEffectAsToolStripMenuItem.Click += this.saveSelectedEffectAsToolStripMenuItem_Click;
			this.StringsTabPage.Controls.Add(this.StringsListBox);
			componentResourceManager.ApplyResources(this.StringsTabPage, "StringsTabPage");
			this.StringsTabPage.Name = "StringsTabPage";
			this.StringsTabPage.UseVisualStyleBackColor = true;
			componentResourceManager.ApplyResources(this.StringsListBox, "StringsListBox");
			this.StringsListBox.FormattingEnabled = true;
			this.StringsListBox.Name = "StringsListBox";
			this.BodyPartMenu.Items.AddRange(new ToolStripItem[]
			{
				this.addNewBodyPartToolStripMenuItem,
				this.removeSelectedBodyPartToolStripMenuItem,
				this.toolStripSeparator1,
				this.copyBodyPartToolStripMenuItem,
				this.pasteBodyPartToolStripMenuItem
			});
			this.BodyPartMenu.Name = "PartsMenuStrip";
			this.BodyPartMenu.RenderMode = ToolStripRenderMode.System;
			this.BodyPartMenu.ShowImageMargin = false;
			componentResourceManager.ApplyResources(this.BodyPartMenu, "BodyPartMenu");
			this.BodyPartMenu.Opening += this.PartsMenuStrip_Opening;
			this.addNewBodyPartToolStripMenuItem.Name = "addNewBodyPartToolStripMenuItem";
			componentResourceManager.ApplyResources(this.addNewBodyPartToolStripMenuItem, "addNewBodyPartToolStripMenuItem");
			this.addNewBodyPartToolStripMenuItem.Click += this.addNewBodyPartToolStripMenuItem_Click;
			this.removeSelectedBodyPartToolStripMenuItem.Name = "removeSelectedBodyPartToolStripMenuItem";
			componentResourceManager.ApplyResources(this.removeSelectedBodyPartToolStripMenuItem, "removeSelectedBodyPartToolStripMenuItem");
			this.removeSelectedBodyPartToolStripMenuItem.Click += this.removeSelectedBodyPartToolStripMenuItem_Click;
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			componentResourceManager.ApplyResources(this.toolStripSeparator1, "toolStripSeparator1");
			this.copyBodyPartToolStripMenuItem.Name = "copyBodyPartToolStripMenuItem";
			componentResourceManager.ApplyResources(this.copyBodyPartToolStripMenuItem, "copyBodyPartToolStripMenuItem");
			this.copyBodyPartToolStripMenuItem.Click += this.copyBodyPartToolStripMenuItem_Click;
			this.pasteBodyPartToolStripMenuItem.Name = "pasteBodyPartToolStripMenuItem";
			componentResourceManager.ApplyResources(this.pasteBodyPartToolStripMenuItem, "pasteBodyPartToolStripMenuItem");
			this.pasteBodyPartToolStripMenuItem.Click += this.pasteBodyPartToolStripMenuItem_Click;
			this.PoseScrollTimer.Interval = 50;
			this.PoseScrollTimer.Tick += this.PoseScrollTimer_Tick;
			componentResourceManager.ApplyResources(this.saveFileDialog1, "saveFileDialog1");
			this.EffectContextMenu.Items.AddRange(new ToolStripItem[]
			{
				this.changeEffectGraphicToolStripMenuItem,
				this.toolStripMenuItem7,
				this.calculateEffectBlocksToolStripMenuItem,
				this.setSelectedEffectBasePointToolStripMenuItem,
				this.toolStripMenuItem8,
				this.enableAllBlocksToolStripMenuItem,
				this.disableAllBlocksToolStripMenuItem
			});
			this.EffectContextMenu.Name = "EffectContextMenu";
			this.EffectContextMenu.RenderMode = ToolStripRenderMode.System;
			this.EffectContextMenu.ShowImageMargin = false;
			componentResourceManager.ApplyResources(this.EffectContextMenu, "EffectContextMenu");
			this.EffectContextMenu.Opening += this.EffectContextMenu_Opening;
			this.changeEffectGraphicToolStripMenuItem.Name = "changeEffectGraphicToolStripMenuItem";
			componentResourceManager.ApplyResources(this.changeEffectGraphicToolStripMenuItem, "changeEffectGraphicToolStripMenuItem");
			this.changeEffectGraphicToolStripMenuItem.Click += this.changeEffectGraphicToolStripMenuItem_Click;
			this.toolStripMenuItem7.Name = "toolStripMenuItem7";
			componentResourceManager.ApplyResources(this.toolStripMenuItem7, "toolStripMenuItem7");
			this.calculateEffectBlocksToolStripMenuItem.Name = "calculateEffectBlocksToolStripMenuItem";
			componentResourceManager.ApplyResources(this.calculateEffectBlocksToolStripMenuItem, "calculateEffectBlocksToolStripMenuItem");
			this.calculateEffectBlocksToolStripMenuItem.Click += this.calculateEffectBlocksToolStripMenuItem_Click;
			this.setSelectedEffectBasePointToolStripMenuItem.Name = "setSelectedEffectBasePointToolStripMenuItem";
			componentResourceManager.ApplyResources(this.setSelectedEffectBasePointToolStripMenuItem, "setSelectedEffectBasePointToolStripMenuItem");
			this.setSelectedEffectBasePointToolStripMenuItem.Click += this.setSelectedEffectBasePointToolStripMenuItem_Click;
			this.toolStripMenuItem8.Name = "toolStripMenuItem8";
			componentResourceManager.ApplyResources(this.toolStripMenuItem8, "toolStripMenuItem8");
			this.enableAllBlocksToolStripMenuItem.Name = "enableAllBlocksToolStripMenuItem";
			componentResourceManager.ApplyResources(this.enableAllBlocksToolStripMenuItem, "enableAllBlocksToolStripMenuItem");
			this.enableAllBlocksToolStripMenuItem.Click += this.enableAllBlocksToolStripMenuItem_Click;
			this.disableAllBlocksToolStripMenuItem.Name = "disableAllBlocksToolStripMenuItem";
			componentResourceManager.ApplyResources(this.disableAllBlocksToolStripMenuItem, "disableAllBlocksToolStripMenuItem");
			this.disableAllBlocksToolStripMenuItem.Click += this.disableAllBlocksToolStripMenuItem_Click;
			this.EffectScrollTimer.Interval = 50;
			this.EffectScrollTimer.Tick += this.EffectScrollTimer_Tick;
			componentResourceManager.ApplyResources(this.rotatePartKnobWithButtons1, "rotatePartKnobWithButtons1");
			this.rotatePartKnobWithButtons1.Name = "rotatePartKnobWithButtons1";
			this.rotatePartKnobWithButtons1.Value = 0;
			this.rotatePartKnobWithButtons1.ValueChanged += this.rotatePartKnobWithButtons1_ValueChanged;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.tabControl1);
			base.Name = "DATView";
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.PerformLayout();
			this.splitContainer1.Panel2.ResumeLayout(false);
			this.splitContainer1.ResumeLayout(false);
			((ISupportInitialize)this.PoseIndexNumUpDown).EndInit();
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			((ISupportInitialize)this.VerticalScaleNumUpDown).EndInit();
			((ISupportInitialize)this.HorizontalScaleNumUpDown).EndInit();
			this.groupBox2.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			((ISupportInitialize)this.PosePictureBox).EndInit();
			this.PoseMenu.ResumeLayout(false);
			this.groupBox6.ResumeLayout(false);
			this.groupBox5.ResumeLayout(false);
			this.groupBox5.PerformLayout();
			((ISupportInitialize)this.XScaleSrcPartNumUpDown).EndInit();
			((ISupportInitialize)this.YScaleSrcPartNumUpDown).EndInit();
			((ISupportInitialize)this.SpriteSheetPictureBox).EndInit();
			this.SpriteSheetMenu.ResumeLayout(false);
			this.PartContextMenu.ResumeLayout(false);
			this.LayerDropDownMenu.ResumeLayout(false);
			this.tabControl1.ResumeLayout(false);
			this.CharStructTabPage.ResumeLayout(false);
			this.EffectsTabPage.ResumeLayout(false);
			this.EffectsTabPage.PerformLayout();
			((ISupportInitialize)this.EffectIndexNumUpDown).EndInit();
			this.EffectPanel.ResumeLayout(false);
			((ISupportInitialize)this.EffectPictureBox).EndInit();
			this.EffectMenu.ResumeLayout(false);
			this.StringsTabPage.ResumeLayout(false);
			this.BodyPartMenu.ResumeLayout(false);
			this.EffectContextMenu.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600005A RID: 90 RVA: 0x000080E6 File Offset: 0x000062E6
		public MenuInfo[] ToolStripMenus
		{
			get
			{
				return this._ToolStripMenus;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600005B RID: 91 RVA: 0x000080EE File Offset: 0x000062EE
		// (set) Token: 0x0600005C RID: 92 RVA: 0x000080F8 File Offset: 0x000062F8
		private DATBodyPart SelectedPart
		{
			get
			{
				return this._SelectedPart;
			}
			set
			{
				if (value != null)
				{
					this._SelectedPart = null;
					this.rotatePartKnobWithButtons1.Value = (int)Math.Floor((double)value.Rotation);
					this.BodyPartNudgeLeftButton.Enabled = true;
					this.BodyPartNudgeRightButton.Enabled = true;
					this.BodyPartNudgeUpButton.Enabled = true;
					this.BodyPartNudgeDownButton.Enabled = true;
					this.rotatePartKnobWithButtons1.Value = (int)value.Rotation;
					this.rotatePartKnobWithButtons1.Enabled = true;
					this.HorizontalFlipCheckBox.Checked = ((value.Flip & FlipFlags.Horizontal) == FlipFlags.Horizontal);
					this.HorizontalFlipCheckBox.Enabled = true;
					this.HorizontalScaleNumUpDown.Value = (int)((double)value.XScale * 100.0);
					this.HorizontalScaleNumUpDown.Enabled = true;
					this.VerticalFlipCheckBox.Checked = ((value.Flip & FlipFlags.Vertical) == FlipFlags.Vertical);
					this.VerticalFlipCheckBox.Enabled = true;
					this.VerticalScaleNumUpDown.Value = (int)((double)value.YScale * 100.0);
					this.VerticalScaleNumUpDown.Enabled = true;
					this.NudgeSrcPartLeftButton.Enabled = true;
					this.NudgeSrcPartRightButton.Enabled = true;
					this.NudgeSrcPartUpButton.Enabled = true;
					this.NudgeSrcPartDownButton.Enabled = true;
					this.XScaleSrcPartNumUpDown.Value = value.SrcRect.Width;
					this.XScaleSrcPartNumUpDown.Enabled = true;
					this.YScaleSrcPartNumUpDown.Value = value.SrcRect.Height;
					this.YScaleSrcPartNumUpDown.Enabled = true;
				}
				else
				{
					this._SelectedPart = null;
					this.rotatePartKnobWithButtons1.Value = 0;
					this.BodyPartNudgeLeftButton.Enabled = false;
					this.BodyPartNudgeRightButton.Enabled = false;
					this.BodyPartNudgeUpButton.Enabled = false;
					this.BodyPartNudgeDownButton.Enabled = false;
					this.rotatePartKnobWithButtons1.Value = 0;
					this.rotatePartKnobWithButtons1.Enabled = false;
					this.HorizontalFlipCheckBox.Checked = false;
					this.HorizontalFlipCheckBox.Enabled = false;
					this.HorizontalScaleNumUpDown.Value = 100m;
					this.HorizontalScaleNumUpDown.Enabled = false;
					this.VerticalFlipCheckBox.Checked = false;
					this.VerticalFlipCheckBox.Enabled = false;
					this.VerticalScaleNumUpDown.Value = 100m;
					this.VerticalScaleNumUpDown.Enabled = false;
					this.NudgeSrcPartLeftButton.Enabled = false;
					this.NudgeSrcPartRightButton.Enabled = false;
					this.NudgeSrcPartUpButton.Enabled = false;
					this.NudgeSrcPartDownButton.Enabled = false;
					this.XScaleSrcPartNumUpDown.Value = 1m;
					this.XScaleSrcPartNumUpDown.Enabled = false;
					this.YScaleSrcPartNumUpDown.Value = 1m;
					this.YScaleSrcPartNumUpDown.Enabled = false;
				}
				this._SelectedPart = value;
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000083DC File Offset: 0x000065DC
		public DATView(DAT dat)
		{
			this._DAT = dat;
			this.InitializeComponent();
			this._ToolStripMenus = new MenuInfo[4];
			this._ToolStripMenus[0] = new MenuInfo("Sprite Sheets", this.SpriteSheetMenu);
			this._ToolStripMenus[1] = new MenuInfo("Poses", this.PoseMenu);
			this._ToolStripMenus[2] = new MenuInfo("Body Parts", this.BodyPartMenu);
			this._ToolStripMenus[3] = new MenuInfo("Effects", this.EffectMenu);
			this.SpriteSheetPictureBox.AllowDrop = true;
			this.EffectPictureBox.AllowDrop = true;
			this.splitContainer1.Panel1.MouseWheel += this.Panel1_MouseWheel;
			this.splitContainer1.Panel2.MouseWheel += this.Panel2_MouseWheel;
			this.EffectPanel.MouseWheel += this.EffectPanel_MouseWheel;
			this.SetupUI();
			ExportEffectBMP(this._DAT);
			ExportDatPoses(this._DAT);

			if (this.SpriteSheetNameListBox.Items.Count != 0)
			{
				this.SpriteSheetNameListBox.SelectedIndex = 0;
			}
			if (this.PoseNameListBox.Items.Count != 0)
			{
				this.PoseNameListBox.SelectedIndex = 0;
			}
			if (this.EffectNameListBox.Items.Count != 0)
			{
				this.EffectNameListBox.SelectedIndex = 0;
			}
			if (this.StringsListBox.Items.Count != 0)
			{
				this.StringsListBox.SelectedIndex = 0;
			}
			this.SpriteSheetPictureBox.Invalidate();
			this.CachedPoseValid = false;
			this.PosePictureBox.Invalidate();
			this.CachedEffectValid = false;
			this.EffectPictureBox.Invalidate();
		}

		public int FindImgIndex(System.Drawing.Bitmap img)
		{
			var list = this._DAT.SpriteSheets;
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] == img)
				{
					return i;
				}
			}
			return -1;
		}
		public Bitmap DrawEffect_1(DATEffect effect, Color surfaceColor, int xOffset, int yOffset, float zoom)
		{
			var orginImg = effect.Image;
			Matrix matrix = new Matrix();
			matrix.Translate(xOffset, yOffset);
			matrix.Scale(zoom, zoom);
			matrix.Translate(-effect.BasePoint.X, -effect.BasePoint.Y);
			var destImg = new Bitmap(500,500);
			using (Graphics graphics = Graphics.FromImage(destImg))
			{
				graphics.Transform = matrix;
				Bitmap bitmap = new Bitmap(effect.Image.Width, effect.Image.Height);
                graphics.DrawImage(effect.Image, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
                using (Graphics.FromImage(bitmap))
				{
                    for (int y = 0; y < destImg.Height; y++)
                    {
                        for (int x = 0; x < destImg.Width; x++)
                        {
                            // 获取当前像素颜色
                            Color pixelColor = destImg.GetPixel(x, y);

                            // 如果是黑色 (R=0, G=0, B=0)，将其设为透明
                            if (pixelColor.R == 0 && pixelColor.G == 0 && pixelColor.B == 0)
                            {
                                Color transparentColor = Color.FromArgb(0, pixelColor.R, pixelColor.G, pixelColor.B);
                                destImg.SetPixel(x, y, transparentColor);
                            }
                        }
                    }
                }
				
			}
			return destImg;
			// ;

		}

		public string getBlocksEnabled (DATEffect effect)
		{
			var xLen = effect.BlockCountX;
			var yLen = effect.BlockCountY;
            var result = new int[xLen, yLen];
			var strArr = new string[xLen];
			for(int x = 0; x < xLen; x++)
			{
				var arr = new string[yLen];
				for(int y = 0; y < yLen; y++)
				{
					result[x, y] = effect.IsBlockEnabled(x,y)?1:0;
					arr[y] = result[x, y].ToString();
				}
				var text = "["+string.Join(",", arr) +"]";
				strArr[x] = text;
			}
			return "["+string.Join(",",strArr) +"]";
			//Jsonser
			
			
        }

        public Bitmap DrawEffect(DATEffect effect, Color surfaceColor, int xOffset, int yOffset, float zoom)
		{
			//Graphics graphics = new Bitmap(effect.Bounds.Width, effect.Bounds.Height);
			var orginImg = effect.Image;
			
			var destImg = new Bitmap(500, 500);
			// var layout = new Bitmap(effect.Bounds.Width, effect.Bounds.Height);
			using (Graphics graphics = Graphics.FromImage(destImg))
			{
				//graphics.Dispose
				//Matrix matrix = new Matrix();
				//matrix.Translate(xOffset, yOffset);
				//matrix.Scale(zoom, zoom);
				//matrix.Translate(-effect.BasePoint.X, -effect.BasePoint.Y);
				//graphics.Transform = matrix;
				//Rectangle targetRect = graphics.rect;
				graphics.DrawImage(orginImg, new Rectangle(-effect.BasePoint.X, -effect.BasePoint.Y, orginImg.Width, orginImg.Height));
				for (int y = 0; y < destImg.Height; y++)
				{
					for (int x = 0; x < destImg.Width; x++)
					{
						// 获取当前像素颜色
						Color pixelColor = destImg.GetPixel(x, y);

						// 如果是黑色 (R=0, G=0, B=0)，将其设为透明
						if (pixelColor.R == 0 && pixelColor.G == 0 && pixelColor.B == 0)
						{
							Color transparentColor = Color.FromArgb(0, pixelColor.R, pixelColor.G, pixelColor.B);
							destImg.SetPixel(x, y, transparentColor);
						}
					}
				}
				return destImg;
			}
			//Graphics graphics = Graphics.FromImage(effect);

		}

		public void ExportEffectBMP(DAT dat)
		{
			var list = dat.Effects;
			var dir = "./effects";
			var header = string.Join("\t", new[]{
				"name" ,"position_x","position_y","block"
			});
			string filePath = dir + "/" + "output.csv";
			StringBuilder csvContent = new StringBuilder();
			csvContent.AppendLine(header);
			if (!Directory.Exists(dir))
			{
				Directory.CreateDirectory(dir);
			}
			foreach (System.Collections.DictionaryEntry item in list)
			{
				if (!item.Key.ToString().Contains(".BMP"))
				{
					continue;
				}

				if (item.Value == null)
				{
					break;
				}
				var effect = item.Value as DATEffect;
				var position_x = effect.BasePoint.X;
				var position_y = effect.BasePoint.Y;
				var name = item.Key.ToString().Replace("\0", "").Replace(".BMP", ".PNG");
				var line = string.Join("\t", new string[] {
						name,position_x.ToString(),position_y.ToString(),getBlocksEnabled(effect)
					});
				csvContent.AppendLine(line);
				var img = this.DrawEffect_1(effect, this.BackColor, position_x, position_y, 1f);
				img.Save(dir + '/' + name, ImageFormat.Png);
				//pic.Save()

			}
			using (StreamWriter writer = new StreamWriter(filePath))
			{
				writer.Write(csvContent.ToString());
			}
		}

		public void ExportDatPoses(DAT dat)
		{
			var list = dat.Poses;
			int poseId = -1;
			var header = string.Join("\t", new[]{
				"poseId" ,"layerId","imageOrder","DestRect.X","DestRect.Y","DestRect.Width",
				"DestRect.Height","SrcRect.X","SrcRect.Y","SrcRect.Width","SrcRect.Height","z-index",
				"Rotation","Origin.X","Origin.Y" ,"XScale","YScale","name"
			});
			string filePath = "output.csv";
			StringBuilder csvContent = new StringBuilder();
			csvContent.AppendLine(header);

			var preName = "";
			//List<string> result = new List<string>();
			foreach (System.Collections.DictionaryEntry item in list)
			{
				if (item.Value == null)
				{
					continue;
				}
				var _item = item.Value as DATPose;
				var _name = item.Key.ToString().Replace("\r", "").Replace("\0", "");
				var name = preName;
				if (!_name.StartsWith("PATTERN"))
				{
					name = _name;
					preName = name;
				}

				poseId += 1;
				int layerId = 0;
				foreach (var val in _item.BodyParts)
				{
					var _imageOrder = this.FindImgIndex(val.SpriteSheet);

					if (val.SrcRect.Width == 0)
					{
						break;
					}
					layerId += 1;
					var imageOrder = this.FindImgIndex(val.SpriteSheet).ToString();
					var DestRectX = val.DestRect.X.ToString();
					var DestRectY = val.DestRect.Y.ToString();
					var DestRectWidth = val.DestRect.Width.ToString();
					var DestRectHeight = val.DestRect.Height.ToString();
					var SrcRectX = val.SrcRect.X.ToString();
					var SrcRectY = val.SrcRect.Y.ToString();
					var SrcRectWidth = val.SrcRect.Width.ToString();
					var SrcRectHeight = val.SrcRect.Height.ToString();
					var zIndex = val.Layer.ToString();
					var Rotation = val.Rotation.ToString();
					var OriginX = val.Origin.X.ToString();
					var OriginY = val.Origin.Y.ToString();
					var XScale = val.XScale.ToString();
					var YScale = val.YScale.ToString();
					var line = string.Join("\t", new string[] {
						poseId.ToString(),layerId.ToString(),imageOrder,DestRectX,DestRectY,DestRectWidth,DestRectHeight,
						SrcRectX, SrcRectY,SrcRectWidth, SrcRectHeight,zIndex,Rotation, OriginX, OriginY,XScale,YScale,name
					});
					csvContent.AppendLine(line);

					//if( val.)
				}

				//_item.BodyParts[0].
			}
			using (StreamWriter writer = new StreamWriter(filePath))
			{
				writer.Write(csvContent.ToString());
			}

			Console.WriteLine("CSV文件已成功创建！");
		}
		// Token: 0x0600005E RID: 94 RVA: 0x00008655 File Offset: 0x00006855
		private void LoadImage()
		{
			if (this.ThreadLoadedImage != null)
			{
				this.ThreadLoadedImage.Dispose();
			}
			this.ThreadLoadedImage = new Bitmap(this.ThreadLoadingFilename);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000867C File Offset: 0x0000687C
		private void SetupUI()
		{
			this.SpriteSheetNameListBox.BeginUpdate();
			foreach (object obj in this._DAT.SpriteSheets)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this.SpriteSheetNameListBox.Items.Add(dictionaryEntry.Key);
			}
			this.SpriteSheetNameListBox.EndUpdate();
			if (this._DAT.Poses.Count != 0)
			{
				this.PoseNameListBox.BeginUpdate();
				foreach (object obj2 in this._DAT.Poses)
				{
					DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
					if (dictionaryEntry2.Value != null)
					{
						this.PoseNameListBox.Items.Add(dictionaryEntry2.Key);
					}
				}
				this.PoseNameListBox.EndUpdate();
				this.PoseIndexNumUpDown.Minimum = 0m;
				this.PoseIndexNumUpDown.Maximum = this._DAT.Poses.Count - 1;
			}
			else
			{
				this.PoseIndexNumUpDown.Minimum = -1m;
				this.PoseIndexNumUpDown.Maximum = -1m;
			}
			if (this._DAT.Effects.Count != 0)
			{
				this.EffectNameListBox.BeginUpdate();
				foreach (object obj3 in this._DAT.Effects)
				{
					DictionaryEntry dictionaryEntry3 = (DictionaryEntry)obj3;
					if (dictionaryEntry3.Value != null)
					{
						this.EffectNameListBox.Items.Add(dictionaryEntry3.Key);
					}
				}
				this.EffectNameListBox.EndUpdate();
				this.EffectIndexNumUpDown.Minimum = 0m;
				this.EffectIndexNumUpDown.Maximum = this._DAT.Effects.Count - 1;
			}
			else
			{
				this.EffectIndexNumUpDown.Minimum = -1m;
				this.EffectIndexNumUpDown.Maximum = -1m;
			}
			this.StringsListBox.BeginUpdate();
			foreach (string item in this._DAT.Strings)
			{
				this.StringsListBox.Items.Add(item);
			}
			this.StringsListBox.EndUpdate();
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00008954 File Offset: 0x00006B54
		private void PoseMenu_Opening(object sender, CancelEventArgs e)
		{
			if (this.tabControl1.SelectedTab == this.CharStructTabPage)
			{
				if (this._DAT != null)
				{
					this.addNewPoseToolStripMenuItem.Enabled = true;
					if (this.PoseNameListBox.SelectedIndex != -1)
					{
						this.removePoseToolStripMenuItem.Enabled = true;
						this.renamePoseToolStripMenuItem.Enabled = true;
						this.savePoseAsImageToolStripMenuItem.Enabled = true;
						this.changeSelectedPoseBasePointToolStripMenuItem.Enabled = true;
						return;
					}
					this.removePoseToolStripMenuItem.Enabled = false;
					this.renamePoseToolStripMenuItem.Enabled = false;
					this.savePoseAsImageToolStripMenuItem.Enabled = false;
					this.changeSelectedPoseBasePointToolStripMenuItem.Enabled = false;
					return;
				}
			}
			else
			{
				this.addNewPoseToolStripMenuItem.Enabled = false;
				this.removePoseToolStripMenuItem.Enabled = false;
				this.renamePoseToolStripMenuItem.Enabled = false;
				this.savePoseAsImageToolStripMenuItem.Enabled = false;
				this.changeSelectedPoseBasePointToolStripMenuItem.Enabled = false;
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00008A3A File Offset: 0x00006C3A
		private void addNewPoseToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.AddNewPose();
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00008A42 File Offset: 0x00006C42
		private void removePoseToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.RemoveCurrentPose();
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00008A4C File Offset: 0x00006C4C
		private void renamePoseToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.PoseNameListBox.SelectedIndex != -1)
			{
				RenamePoseForm renamePoseForm = new RenamePoseForm();
				renamePoseForm.PoseName = (this.PoseNameListBox.SelectedItem as string);
				if (renamePoseForm.ShowDialog() == DialogResult.OK)
				{
					int selectedIndex = this.PoseNameListBox.SelectedIndex;
					DATPose value = this._DAT.Poses[selectedIndex] as DATPose;
					this._DAT.Poses.RemoveAt(selectedIndex);
					this._DAT.Poses.Insert(selectedIndex, renamePoseForm.PoseName, value);
					this.PoseNameListBox.Items.RemoveAt(selectedIndex);
					this.PoseNameListBox.Items.Insert(selectedIndex, renamePoseForm.PoseName);
					this.PoseNameListBox.SelectedIndex = selectedIndex;
					this.ChangesSinceLastSave = true;
				}
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00008B24 File Offset: 0x00006D24
		private void savePoseAsImageToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.PoseNameListBox.SelectedIndex != -1)
			{
				this.saveFileDialog1.FileName = (this.PoseNameListBox.SelectedItem as string);
				this.saveFileDialog1.Filter = DATView.SaveImageFilter;
				if (this.saveFileDialog1.ShowDialog() == DialogResult.OK)
				{
					ImageFormat imageFormat = null;
					string text = Path.GetExtension(this.saveFileDialog1.FileName);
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
						this.CachedPose.Save(this.saveFileDialog1.FileName, imageFormat);
					}
				}
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00008C40 File Offset: 0x00006E40
		private void setSelectedPoseBasePointToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.PoseNameListBox.SelectedIndex != -1)
			{
				DATPose datpose = this._DAT.Poses[this.PoseNameListBox.SelectedItem as string] as DATPose;
				SetPoseBasePointForm setPoseBasePointForm = new SetPoseBasePointForm(this.CachedPose);
				setPoseBasePointForm.SelectedBasePoint = this.CurrentPoseOffset;
				if (setPoseBasePointForm.ShowDialog() == DialogResult.OK)
				{
					Point point = new Point(this.CurrentPoseOffset.X - setPoseBasePointForm.SelectedBasePoint.X, this.CurrentPoseOffset.Y - setPoseBasePointForm.SelectedBasePoint.Y);
					foreach (DATBodyPart datbodyPart in datpose.BodyParts)
					{
						datbodyPart.DestRect = new Rectangle(datbodyPart.DestRect.X + point.X, datbodyPart.DestRect.Y + point.Y, datbodyPart.DestRect.Width, datbodyPart.DestRect.Height);
					}
					this.CachedPoseValid = false;
					this.PosePictureBox.Invalidate();
					this.ChangesSinceLastSave = true;
				}
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00008D74 File Offset: 0x00006F74
		private void PartContextMenu_Opening(object sender, CancelEventArgs e)
		{
			if (this.CopiedBodyPart == null)
			{
				this.pasteToolStripMenuItem.Enabled = false;
			}
			else
			{
				this.pasteToolStripMenuItem.Enabled = true;
			}
			if (this.SelectedPart == null)
			{
				this.changeSpriteSheetToolStripMenuItem1.Enabled = false;
				this.changeColorToolStripMenuItem.Enabled = false;
				this.setOriginToolStripMenuItem.Enabled = false;
				this.layerToolStripMenuItem1.Enabled = false;
				this.copyToolStripMenuItem.Enabled = false;
				return;
			}
			this.changeSpriteSheetToolStripMenuItem1.Enabled = true;
			this.changeColorToolStripMenuItem.Enabled = true;
			this.setOriginToolStripMenuItem.Enabled = true;
			this.layerToolStripMenuItem1.Enabled = true;
			this.copyToolStripMenuItem.Enabled = true;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00008E24 File Offset: 0x00007024
		private void PartsMenuStrip_Opening(object sender, CancelEventArgs e)
		{
			if (this.tabControl1.SelectedTab == this.CharStructTabPage)
			{
				if (this._DAT != null)
				{
					this.addNewBodyPartToolStripMenuItem.Enabled = true;
					if (this.CopiedBodyPart == null)
					{
						this.pasteBodyPartToolStripMenuItem.Enabled = false;
					}
					else
					{
						this.pasteBodyPartToolStripMenuItem.Enabled = true;
					}
					if (this.SelectedPart == null)
					{
						this.removeSelectedBodyPartToolStripMenuItem.Enabled = false;
						this.copyBodyPartToolStripMenuItem.Enabled = false;
						return;
					}
					this.removeSelectedBodyPartToolStripMenuItem.Enabled = true;
					this.copyBodyPartToolStripMenuItem.Enabled = true;
					return;
				}
			}
			else
			{
				this.addNewBodyPartToolStripMenuItem.Enabled = false;
				this.pasteBodyPartToolStripMenuItem.Enabled = false;
				this.removeSelectedBodyPartToolStripMenuItem.Enabled = false;
				this.copyBodyPartToolStripMenuItem.Enabled = false;
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00008EE8 File Offset: 0x000070E8
		private void addNewBodyPartToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null)
			{
				if (this.SpriteSheetNameListBox.Items.Count == 0)
				{
					MessageBox.Show(this.LocRM.GetString("DATView_NeedSpriteSheetForNewBodyPart"));
					return;
				}
				DATPose datpose = this._DAT.Poses[this.PoseNameListBox.SelectedItem as string] as DATPose;
				int emptyIndex = datpose.GetEmptyIndex();
				if (emptyIndex == -1)
				{
					MessageBox.Show(this.LocRM.GetString("DATView_Max40BodyParts"));
					return;
				}
				NewBodyPartForm newBodyPartForm = new NewBodyPartForm(this._DAT.SpriteSheets);
				if (newBodyPartForm.ShowDialog() == DialogResult.OK)
				{
					int num = 0;
					if (this.SelectedPart != null)
					{
						num = Math.Max(this.SelectedPart.Layer - 1, 0);
					}
					bool flag = false;
					foreach (DATBodyPart datbodyPart in datpose.BodyParts)
					{
						if (datbodyPart.Layer == num)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						foreach (DATBodyPart datbodyPart2 in datpose.BodyParts)
						{
							datbodyPart2.Layer = Math.Min(datbodyPart2.Layer + 1, 1000);
						}
					}
					datpose.BodyParts[emptyIndex] = newBodyPartForm.BodyPart;
					this.SelectedPart = newBodyPartForm.BodyPart;
					this.SelectedPart.Layer = num;
					this.CachedPoseValid = false;
					this.PosePictureBox.Invalidate();
					this.ChangesSinceLastSave = true;
				}
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000905F File Offset: 0x0000725F
		private void copyBodyPartToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				this.CopiedBodyPart = this.SelectedPart.Clone();
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000907C File Offset: 0x0000727C
		private void pasteBodyPartToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this.CopiedBodyPart != null)
			{
				if (this.SelectedPart != null)
				{
					this.SelectedPart.SpriteSheet = this.CopiedBodyPart.SpriteSheet;
					this.SelectedPart.Flip = this.CopiedBodyPart.Flip;
					this.SelectedPart.Layer = this.CopiedBodyPart.Layer;
					this.SelectedPart.SrcRect = this.CopiedBodyPart.SrcRect;
					this.SelectedPart.DestRect = this.CopiedBodyPart.DestRect;
					this.SelectedPart.Origin = this.CopiedBodyPart.Origin;
					this.SelectedPart.Rotation = this.CopiedBodyPart.Rotation;
					this.SelectedPart.Color = this.CopiedBodyPart.Color;
					this.SelectedPart.XScale = this.CopiedBodyPart.XScale;
					this.SelectedPart.YScale = this.CopiedBodyPart.YScale;
					this.CachedPoseValid = false;
					this.PosePictureBox.Invalidate();
					this.SpriteSheetPictureBox.Invalidate();
					this.ChangesSinceLastSave = true;
					return;
				}
				if (this._DAT != null)
				{
					DATPose datpose = this._DAT.Poses[this.PoseNameListBox.SelectedItem as string] as DATPose;
					int emptyIndex = datpose.GetEmptyIndex();
					if (emptyIndex == -1)
					{
						MessageBox.Show(this.LocRM.GetString("DATView_Max40BodyParts"));
						return;
					}
					DATBodyPart datbodyPart = this.CopiedBodyPart.Clone();
					datpose.BodyParts[emptyIndex] = datbodyPart;
					this.SelectedPart = datbodyPart;
					this.CachedPoseValid = false;
					this.PosePictureBox.Invalidate();
					this.SpriteSheetPictureBox.Invalidate();
					this.ChangesSinceLastSave = true;
				}
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00009233 File Offset: 0x00007433
		private void removeSelectedBodyPartToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				this.SelectedPart.Reset();
				this.ChangesSinceLastSave = true;
			}
			this.SelectedPart = null;
			this.CachedPoseValid = false;
			this.PosePictureBox.Invalidate();
			this.SpriteSheetPictureBox.Invalidate();
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00009274 File Offset: 0x00007474
		private void ChangeColorStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				ColorAlphaPicker colorAlphaPicker = new ColorAlphaPicker();
				colorAlphaPicker.SelectedColor = this.SelectedPart.Color;
				if (colorAlphaPicker.ShowDialog() == DialogResult.OK)
				{
					this.SelectedPart.Color = colorAlphaPicker.SelectedColor;
					this.CachedPoseValid = false;
					this.PosePictureBox.Invalidate();
					this.ChangesSinceLastSave = true;
				}
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000092D4 File Offset: 0x000074D4
		private void setOriginToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				SetOriginForm setOriginForm = new SetOriginForm(this.SelectedPart);
				if (setOriginForm.ShowDialog() == DialogResult.OK)
				{
					this.CachedPoseValid = false;
					this.PosePictureBox.Invalidate();
					this.ChangesSinceLastSave = true;
				}
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00009318 File Offset: 0x00007518
		private void changeSpriteSheetToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.SelectedPart != null)
			{
				SpriteSheetSelectForm spriteSheetSelectForm = new SpriteSheetSelectForm(this._DAT.SpriteSheets);
				if (spriteSheetSelectForm.ShowDialog() == DialogResult.OK)
				{
					this.SelectedPart.SpriteSheet = spriteSheetSelectForm.SelectedSpriteSheet;
					this.SelectedPart = null;
					this.CachedPoseValid = false;
					this.PosePictureBox.Invalidate();
					this.SpriteSheetPictureBox.Invalidate();
					this.ChangesSinceLastSave = true;
				}
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000938B File Offset: 0x0000758B
		private void LayerContextMenuStrip_Closing(object sender, ToolStripDropDownClosingEventArgs e)
		{
			if (this.LayerMenuItemPressed)
			{
				this.LayerMenuItemPressed = false;
				e.Cancel = true;
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000093A3 File Offset: 0x000075A3
		private void LayerToolStripMenuItem_MouseDown(object sender, MouseEventArgs e)
		{
			this.LayerMenuItemPressed = true;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000093AC File Offset: 0x000075AC
		private void sendToBackToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.SelectedPart != null)
			{
				DATPose datpose = this._DAT.Poses[this.PoseNameListBox.SelectedItem as string] as DATPose;
				foreach (DATBodyPart datbodyPart in datpose.BodyParts)
				{
					if (datbodyPart.Layer > 0)
					{
						datbodyPart.Layer--;
					}
				}
				this.SelectedPart.Layer = 1000;
				this.CachedPoseValid = false;
				this.PosePictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000944C File Offset: 0x0000764C
		private void pushBackToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.SelectedPart != null)
			{
				DATPose datpose = this._DAT.Poses[this.PoseNameListBox.SelectedItem as string] as DATPose;
				DATBodyPart datbodyPart = null;
				foreach (DATBodyPart datbodyPart2 in datpose.BodyParts)
				{
					if (datbodyPart2.Layer > this.SelectedPart.Layer)
					{
						if (datbodyPart == null)
						{
							datbodyPart = datbodyPart2;
						}
						else if (datbodyPart.Layer > datbodyPart2.Layer)
						{
							datbodyPart = datbodyPart2;
						}
					}
				}
				if (datbodyPart != null)
				{
					int layer = datbodyPart.Layer;
					datbodyPart.Layer = this.SelectedPart.Layer;
					this.SelectedPart.Layer = layer;
					this.CachedPoseValid = false;
					this.PosePictureBox.Invalidate();
					this.ChangesSinceLastSave = true;
				}
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00009524 File Offset: 0x00007724
		private void pullForwardToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.SelectedPart != null)
			{
				DATPose datpose = this._DAT.Poses[this.PoseNameListBox.SelectedItem as string] as DATPose;
				DATBodyPart datbodyPart = null;
				foreach (DATBodyPart datbodyPart2 in datpose.BodyParts)
				{
					if (datbodyPart2.Layer < this.SelectedPart.Layer)
					{
						if (datbodyPart == null)
						{
							datbodyPart = datbodyPart2;
						}
						else if (datbodyPart.Layer < datbodyPart2.Layer)
						{
							datbodyPart = datbodyPart2;
						}
					}
				}
				if (datbodyPart != null)
				{
					int layer = datbodyPart.Layer;
					datbodyPart.Layer = this.SelectedPart.Layer;
					this.SelectedPart.Layer = layer;
					this.CachedPoseValid = false;
					this.PosePictureBox.Invalidate();
					this.ChangesSinceLastSave = true;
				}
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000095FC File Offset: 0x000077FC
		private void sendToFrontToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.SelectedPart != null)
			{
				DATPose datpose = this._DAT.Poses[this.PoseNameListBox.SelectedItem as string] as DATPose;
				foreach (DATBodyPart datbodyPart in datpose.BodyParts)
				{
					if (datbodyPart.Layer < 1000)
					{
						datbodyPart.Layer++;
					}
				}
				this.SelectedPart.Layer = 0;
				this.CachedPoseValid = false;
				this.PosePictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000969C File Offset: 0x0000789C
		private void setToToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.SelectedPart != null)
			{
				LayerInputForm layerInputForm = new LayerInputForm();
				layerInputForm.LayerNumberNumUpDown.Value = this.SelectedPart.Layer;
				if (layerInputForm.ShowDialog() == DialogResult.OK)
				{
					this.SelectedPart.Layer = (int)layerInputForm.LayerNumberNumUpDown.Value;
					this.CachedPoseValid = false;
					this.PosePictureBox.Invalidate();
					this.ChangesSinceLastSave = true;
				}
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00009718 File Offset: 0x00007918
		private void SpriteSheetMenu_Opening(object sender, CancelEventArgs e)
		{
			if (this.tabControl1.SelectedTab == this.CharStructTabPage)
			{
				if (this._DAT != null)
				{
					this.addNewToolStripMenuItem.Enabled = true;
					if (this.SpriteSheetNameListBox.SelectedIndex != -1)
					{
						this.removeSelectedToolStripMenuItem.Enabled = true;
						this.changeSelectedSpriteSheetToolStripMenuItem.Enabled = true;
						this.saveSelectedSpriteSheetAsToolStripMenuItem.Enabled = true;
						return;
					}
					this.removeSelectedToolStripMenuItem.Enabled = false;
					this.changeSelectedSpriteSheetToolStripMenuItem.Enabled = false;
					this.saveSelectedSpriteSheetAsToolStripMenuItem.Enabled = false;
					return;
				}
			}
			else
			{
				this.addNewToolStripMenuItem.Enabled = false;
				this.removeSelectedToolStripMenuItem.Enabled = false;
				this.changeSelectedSpriteSheetToolStripMenuItem.Enabled = false;
				this.saveSelectedSpriteSheetAsToolStripMenuItem.Enabled = false;
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000097D8 File Offset: 0x000079D8
		private void addNewSpriteSheetToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null)
			{
				this.openFileDialog1.Filter = DATView.OpenImageFilter;
				if (this.openFileDialog1.ShowDialog() == DialogResult.OK)
				{
					string text = Path.GetExtension(this.openFileDialog1.FileName);
					text = text.ToLower();
					string a;
					if ((a = text) != null)
					{
						if (!(a == ".jpg") && !(a == ".png") && !(a == ".bmp") && !(a == ".gif") && !(a == ".exif") && !(a == ".tiff"))
						{
							return;
						}
						string fileName = Path.GetFileName(this.openFileDialog1.FileName);
						Bitmap bitmap = new Bitmap(this.openFileDialog1.FileName);
						if (bitmap.Width != bitmap.Height)
						{
							MessageBox.Show(this.LocRM.GetString("DATView_SpriteSheetWidthHeightMustBeEqual"));
							return;
						}
						this._DAT.SpriteSheets.Add(fileName, bitmap);
						this.SpriteSheetNameListBox.Items.Add(fileName);
						this.ChangesSinceLastSave = true;
					}
				}
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000098F4 File Offset: 0x00007AF4
		private void removeSelectedSpriteSheetToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.SpriteSheetNameListBox.SelectedIndex != -1)
			{
				string text = this.SpriteSheetNameListBox.SelectedItem as string;
				Bitmap bitmap = this._DAT.SpriteSheets[text] as Bitmap;
				List<DATPose> list = new List<DATPose>();
				List<DATBodyPart> list2 = new List<DATBodyPart>();
				foreach (object obj in this._DAT.Poses)
				{
					DATPose datpose = ((DictionaryEntry)obj).Value as DATPose;
					bool flag = false;
					foreach (DATBodyPart datbodyPart in datpose.BodyParts)
					{
						if (datbodyPart.SpriteSheet == bitmap && datbodyPart.SrcRect != Rectangle.Empty)
						{
							list2.Add(datbodyPart);
							flag = true;
						}
					}
					if (flag)
					{
						list.Add(datpose);
					}
				}
				if (list2.Count != 0)
				{
					switch (MessageBox.Show(string.Concat(new string[]
					{
						this.LocRM.GetString("DATView_SpriteSheetInUse1"),
						list2.Count.ToString(),
						this.LocRM.GetString("DATView_SpriteSheetInUse2"),
						list.Count.ToString(),
						this.LocRM.GetString("DATView_SpriteSheetInUse3")
					}), this.LocRM.GetString("DATView_SpriteSheetInUseCaption"), MessageBoxButtons.YesNo))
					{
						case DialogResult.Yes:
							foreach (DATBodyPart datbodyPart2 in list2)
							{
								datbodyPart2.Reset();
							}
							this.CachedPoseValid = false;
							this.PosePictureBox.Invalidate();
							break;
						case DialogResult.No:
							return;
					}
				}
				this._DAT.SpriteSheets.Remove(text);
				bitmap.Dispose();
				this.SpriteSheetNameListBox.Items.Remove(text);
				if (this.SpriteSheetNameListBox.Items.Count != 0)
				{
					this.SpriteSheetNameListBox.SelectedIndex = 0;
				}
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00009B58 File Offset: 0x00007D58
		private void changeSelectedSpriteSheetToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.SpriteSheetNameListBox.SelectedIndex != -1)
			{
				this.openFileDialog1.Filter = DATView.OpenImageFilter;
				if (this.openFileDialog1.ShowDialog() == DialogResult.OK)
				{
					string text = Path.GetExtension(this.openFileDialog1.FileName);
					text = text.ToLower();
					string a;
					if ((a = text) != null)
					{
						if (!(a == ".jpg") && !(a == ".png") && !(a == ".bmp") && !(a == ".gif") && !(a == ".exif") && !(a == ".tiff"))
						{
							return;
						}
						string fileName = Path.GetFileName(this.openFileDialog1.FileName);
						Bitmap bitmap = new Bitmap(fileName);
						if (bitmap.Width != bitmap.Height)
						{
							MessageBox.Show(this.LocRM.GetString("DATView_WidthHeightMustBeEqual"));
							return;
						}
						string key = this.SpriteSheetNameListBox.SelectedItem as string;
						Bitmap bitmap2 = this._DAT.SpriteSheets[key] as Bitmap;
						this._DAT.SpriteSheets[key] = bitmap;
						foreach (object obj in this._DAT.Poses)
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
							if (dictionaryEntry.Value != null)
							{
								foreach (DATBodyPart datbodyPart in (dictionaryEntry.Value as DATPose).BodyParts)
								{
									if (datbodyPart.SpriteSheet == bitmap2)
									{
										datbodyPart.SpriteSheet = bitmap;
									}
									if (datbodyPart.SrcRect.X > bitmap.Width)
									{
										datbodyPart.SrcRect.X = bitmap.Width - 2;
									}
									if (datbodyPart.SrcRect.Y > bitmap.Height)
									{
										datbodyPart.SrcRect.Y = bitmap.Height - 2;
									}
									if (datbodyPart.SrcRect.Right > bitmap.Width)
									{
										datbodyPart.SrcRect.Width = bitmap.Width - datbodyPart.SrcRect.X - 1;
									}
									if (datbodyPart.SrcRect.Bottom > bitmap.Height)
									{
										datbodyPart.SrcRect.Height = bitmap.Height - datbodyPart.SrcRect.Y - 1;
									}
								}
							}
						}
						bitmap2.Dispose();
						this.CachedPoseValid = false;
						this.PosePictureBox.Invalidate();
						this.SpriteSheetPictureBox.Invalidate();
						this.ChangesSinceLastSave = true;
					}
				}
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00009E2C File Offset: 0x0000802C
		private void saveSelectedSpriteSheetAsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.SpriteSheetNameListBox.SelectedIndex != -1)
			{
				string text = this.SpriteSheetNameListBox.SelectedItem as string;
				StringBuilder stringBuilder = new StringBuilder();
				int num = 0;
				while (num < text.Length && text[num] != '\0')
				{
					stringBuilder.Append(text[num]);
					num++;
				}
				this.saveFileDialog1.FileName = Path.GetFileNameWithoutExtension(stringBuilder.ToString());
				this.saveFileDialog1.Filter = DATView.SaveImageFilter;
				if (this.saveFileDialog1.ShowDialog() == DialogResult.OK)
				{
					ImageFormat imageFormat = null;
					string text2 = Path.GetExtension(this.saveFileDialog1.FileName);
					text2 = text2.ToLower();
					string a;
					if ((a = text2) != null)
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
						Bitmap bitmap = this._DAT.SpriteSheets[this.SpriteSheetNameListBox.SelectedItem as string] as Bitmap;
						bitmap.Save(this.saveFileDialog1.FileName, imageFormat);
					}
				}
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00009FB4 File Offset: 0x000081B4
		private void Image_DragEnter(object sender, DragEventArgs e)
		{
			this.ValidDrag = false;
			if (e.Data.GetDataPresent(DataFormats.FileDrop) && (e.AllowedEffect & DragDropEffects.Copy) == DragDropEffects.Copy)
			{
				Array array = e.Data.GetData(DataFormats.FileDrop) as Array;
				if (array.Length == 1)
				{
					string text = array.GetValue(0) as string;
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

		// Token: 0x0600007C RID: 124 RVA: 0x0000A0C4 File Offset: 0x000082C4
		private string GetUniqueNameFromListBox(string fileName, ListBox listBox)
		{
			int num = 0;
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
			string extension = Path.GetExtension(fileName);
			string str = fileNameWithoutExtension;
			bool flag = false;
			while (!flag)
			{
				bool flag2 = true;
				for (int i = 0; i < listBox.Items.Count; i++)
				{
					string b = listBox.Items[i] as string;
					if (str + extension == b)
					{
						str = fileNameWithoutExtension + "_" + num.ToString();
						num++;
						flag2 = false;
						break;
					}
				}
				if (flag2)
				{
					flag = true;
				}
			}
			return str + extension;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000A158 File Offset: 0x00008358
		private void AddNewPose()
		{
			if (this._DAT != null)
			{
				if (this.PoseNameListBox.Items.Count == DAT.MaxPoses)
				{
					MessageBox.Show(this.LocRM.GetString("DATView_Max1000Poses"));
					return;
				}
				AddPoseForm addPoseForm = new AddPoseForm();
				if (addPoseForm.ShowDialog() == DialogResult.OK)
				{
					DATPose value;
					if (addPoseForm.CopyFromCurrentPose)
					{
						DATPose other = this._DAT.Poses[this.PoseNameListBox.SelectedItem as string] as DATPose;
						value = new DATPose(other);
					}
					else
					{
						DATBodyPart[] array = new DATBodyPart[DAT.MaxBodyParts];
						for (int i = 0; i < DAT.MaxBodyParts; i++)
						{
							array[i] = new DATBodyPart();
						}
						value = new DATPose(array);
					}
					int num = this.PoseNameListBox.SelectedIndex;
					if (num == -1)
					{
						num = 0;
					}
					this._DAT.Poses.Insert(num, addPoseForm.PoseName, value);
					this.PoseNameListBox.Items.Insert(num, addPoseForm.PoseName);
					if (this.PoseIndexNumUpDown.Minimum == -1m)
					{
						this.PoseIndexNumUpDown.Maximum = 0m;
						this.PoseNameListBox.SelectedIndex = num;
						this.PoseIndexNumUpDown.Minimum = 0m;
					}
					else
					{
						NumericUpDown poseIndexNumUpDown = this.PoseIndexNumUpDown;
						poseIndexNumUpDown.Maximum = ++poseIndexNumUpDown.Maximum;
						this.PoseNameListBox.SelectedIndex = num;
					}
					this.ChangesSinceLastSave = true;
				}
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000A2D4 File Offset: 0x000084D4
		private void RemoveCurrentPose()
		{
			if (this._DAT != null && this.PoseNameListBox.SelectedIndex != -1)
			{
				int selectedIndex = this.PoseNameListBox.SelectedIndex;
				if (selectedIndex != -1)
				{
					this._DAT.Poses.RemoveAt(selectedIndex);
					this.PoseNameListBox.Items.RemoveAt(selectedIndex);
					if (this.PoseNameListBox.Items.Count != 0)
					{
						this.PoseNameListBox.SelectedIndex = Math.Max(selectedIndex - 1, 0);
						NumericUpDown poseIndexNumUpDown = this.PoseIndexNumUpDown;
						poseIndexNumUpDown.Maximum = --poseIndexNumUpDown.Maximum;
					}
					else
					{
						this.PoseIndexNumUpDown.Minimum = -1m;
						this.PoseIndexNumUpDown.Maximum = -1m;
					}
					this.ChangesSinceLastSave = true;
				}
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000A39C File Offset: 0x0000859C
		private void PoseNameListBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.SelectedPart = null;
			this.CachedPoseValid = false;
			if (!this.UpdatingPoseControls)
			{
				if (this.PoseNameListBox.SelectedIndex == -1)
				{
					return;
				}
				this.UpdatingPoseControls = true;
				this.PoseIndexNumUpDown.Value = this.PoseNameListBox.SelectedIndex;
				this.UpdatingPoseControls = false;
			}
			this.PosePictureBox.Invalidate();
			this.SpriteSheetPictureBox.Invalidate();
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000A410 File Offset: 0x00008610
		private void PoseNameListBox_MouseDown(object sender, MouseEventArgs e)
		{
			MouseButtons button = e.Button;
			if (button == MouseButtons.Left)
			{
				this.DraggingIndex = this.PoseNameListBox.IndexFromPoint(e.Location);
				this.ListBoxDragStart = e.Location;
				return;
			}
			if (button != MouseButtons.Right)
			{
				return;
			}
			int num = this.PoseNameListBox.IndexFromPoint(e.Location);
			if (num != -1)
			{
				this.PoseNameListBox.SelectedIndex = num;
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000A47C File Offset: 0x0000867C
		private void PoseNameListBox_MouseMove(object sender, MouseEventArgs e)
		{
			MouseButtons button = e.Button;
			if (button != MouseButtons.Left)
			{
				return;
			}
			if (this.DraggingIndex != -1)
			{
				Point point = new Point(e.Location.X - this.ListBoxDragStart.X, e.Location.Y - this.ListBoxDragStart.Y);
				if (point.X * point.X + point.Y * point.Y > 5)
				{
					this.DroppingIndex = this.PoseNameListBox.IndexFromPoint(e.Location);
					if (this.DroppingIndex == -1)
					{
						bool flag = false;
						if (this.PoseNameListBox.ClientRectangle.Y > e.Location.Y)
						{
							flag = true;
							this.ListScrollUp = new bool?(true);
						}
						else if (this.PoseNameListBox.ClientRectangle.Bottom < e.Location.Y)
						{
							flag = true;
							this.ListScrollUp = new bool?(false);
						}
						else
						{
							this.ListScrollUp = null;
						}
						if (flag && !this.PoseScrollTimer.Enabled)
						{
							this.PoseScrollTimer.Start();
							return;
						}
					}
					else
					{
						if (this.PoseScrollTimer.Enabled)
						{
							this.PoseScrollTimer.Stop();
						}
						this.ListScrollUp = null;
					}
				}
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000A5E4 File Offset: 0x000087E4
		private void PoseNameListBox_MouseUp(object sender, MouseEventArgs e)
		{
			MouseButtons button = e.Button;
			if (button != MouseButtons.Left)
			{
				return;
			}
			if (this.PoseScrollTimer.Enabled)
			{
				this.PoseScrollTimer.Stop();
			}
			if (this.DraggingIndex != -1 && this.PoseNameListBox.ClientRectangle.Contains(e.Location))
			{
				Point point = new Point(e.Location.X - this.ListBoxDragStart.X, e.Location.Y - this.ListBoxDragStart.Y);
				if (point.X * point.X + point.Y * point.Y > 5 && this._DAT != null)
				{
					int num;
					if (this.DroppingIndex == -1)
					{
						num = this.PoseNameListBox.Items.Count - 2;
					}
					else if (this.DraggingIndex < this.DroppingIndex)
					{
						num = this.DroppingIndex - 1;
					}
					else
					{
						num = this.DroppingIndex;
					}
					string text = this.PoseNameListBox.Items[this.DraggingIndex] as string;
					this.PoseNameListBox.Items.RemoveAt(this.DraggingIndex);
					this.PoseNameListBox.Items.Insert(num, text);
					DATPose value = this._DAT.Poses[text] as DATPose;
					this._DAT.Poses.RemoveAt(this.DraggingIndex);
					this._DAT.Poses.Insert(num, text, value);
					this.PoseNameListBox.SelectedIndex = num;
				}
				this.DraggingIndex = -1;
				this.DroppingIndex = -1;
				this.CachedPoseValid = false;
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000A798 File Offset: 0x00008998
		private void PoseScrollTimer_Tick(object sender, EventArgs e)
		{
			if (this.PoseNameListBox.SelectedIndex == 0 || this.PoseNameListBox.SelectedIndex == this.PoseNameListBox.Items.Count - 1)
			{
				return;
			}
			if (this.ListScrollUp != null)
			{
				if (this.ListScrollUp.Value)
				{
					this.PoseNameListBox.SelectedIndex--;
					this.CachedPoseValid = true;
					return;
				}
				this.PoseNameListBox.SelectedIndex++;
				this.CachedPoseValid = true;
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000A824 File Offset: 0x00008A24
		private void DecreasePoseIndexButton_Click(object sender, EventArgs e)
		{
			if (this._DAT != null)
			{
				int selectedIndex = this.PoseNameListBox.SelectedIndex;
				if (selectedIndex == 0 || selectedIndex == -1)
				{
					return;
				}
				string text = this.PoseNameListBox.SelectedItem as string;
				DATPose value = this._DAT.Poses[text] as DATPose;
				this._DAT.Poses.RemoveAt(selectedIndex);
				this._DAT.Poses.Insert(selectedIndex - 1, text, value);
				this.UpdatingPoseControls = true;
				this.PoseNameListBox.Items.RemoveAt(selectedIndex);
				this.PoseNameListBox.Items.Insert(selectedIndex - 1, text);
				this.PoseNameListBox.SelectedIndex = selectedIndex - 1;
				this.PoseIndexNumUpDown.Value = selectedIndex - 1;
				this.UpdatingPoseControls = false;
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000A8FC File Offset: 0x00008AFC
		private void IncreasePoseIndexButton_Click(object sender, EventArgs e)
		{
			if (this._DAT != null)
			{
				int selectedIndex = this.PoseNameListBox.SelectedIndex;
				if (selectedIndex == this.PoseNameListBox.Items.Count - 1 || selectedIndex == -1)
				{
					return;
				}
				string text = this.PoseNameListBox.SelectedItem as string;
				DATPose value = this._DAT.Poses[text] as DATPose;
				this._DAT.Poses.RemoveAt(selectedIndex);
				this._DAT.Poses.Insert(selectedIndex + 1, text, value);
				this.UpdatingPoseControls = true;
				this.PoseNameListBox.Items.RemoveAt(selectedIndex);
				this.PoseNameListBox.Items.Insert(selectedIndex + 1, text);
				this.PoseNameListBox.SelectedIndex = selectedIndex + 1;
				this.PoseIndexNumUpDown.Value = selectedIndex + 1;
				this.UpdatingPoseControls = false;
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000A9E4 File Offset: 0x00008BE4
		private void PoseIndexNumUpDown_ValueChanged(object sender, EventArgs e)
		{
			if (this.PoseIndexNumUpDown.Value == -1m)
			{
				return;
			}
			if (!this.UpdatingPoseControls && this._DAT != null)
			{
				int selectedIndex = this.PoseNameListBox.SelectedIndex;
				int num = (int)this.PoseIndexNumUpDown.Value;
				string text = this.PoseNameListBox.SelectedItem as string;
				DATPose value = this._DAT.Poses[text] as DATPose;
				this._DAT.Poses.RemoveAt(selectedIndex);
				this._DAT.Poses.Insert(num, text, value);
				this.UpdatingPoseControls = true;
				this.PoseNameListBox.Items.RemoveAt(selectedIndex);
				this.PoseNameListBox.Items.Insert(num, text);
				this.PoseNameListBox.SelectedIndex = num;
				this.UpdatingPoseControls = false;
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000AACD File Offset: 0x00008CCD
		private void AddNewPoseButton_Click(object sender, EventArgs e)
		{
			this.AddNewPose();
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000AAD5 File Offset: 0x00008CD5
		private void RemoveCurrentPoseButton_Click(object sender, EventArgs e)
		{
			this.RemoveCurrentPose();
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000AAE0 File Offset: 0x00008CE0
		private void PosePictureBox_Paint(object sender, PaintEventArgs e)
		{
			if (this._DAT != null && this.PoseNameListBox.SelectedIndex != -1)
			{
				if (!this.CachedPoseValid)
				{
					string text = this.PoseNameListBox.SelectedItem as string;
					Dictionary<DATBodyPart, DAT.DrawingInfo> dictionary = new Dictionary<DATBodyPart, DAT.DrawingInfo>(DAT.MaxBodyParts);
					float num = float.MaxValue;
					float num2 = float.MinValue;
					float num3 = float.MaxValue;
					float num4 = float.MinValue;
					for (int i = 0; i < DAT.MaxBodyParts; i++)
					{
						DATBodyPart datbodyPart = (this._DAT.Poses[text] as DATPose).BodyParts[i];
						if (!(datbodyPart.SrcRect == Rectangle.Empty))
						{
							DAT.DrawingInfo drawingInfo = DAT.CreateDrawingInfoForBodyPart(datbodyPart, 0, 0, 1f);
							dictionary.Add(datbodyPart, drawingInfo);
							Point[] array = new Point[]
							{
								new Point(0, 0),
								new Point(datbodyPart.DestRect.Width, 0),
								new Point(0, datbodyPart.DestRect.Height),
								new Point(datbodyPart.DestRect.Width, datbodyPart.DestRect.Height)
							};
							drawingInfo.TransformMatrix.TransformPoints(array);
							for (int j = 0; j < 4; j++)
							{
								num = Math.Min((float)array[j].X, num);
								num2 = Math.Max((float)array[j].X, num2);
								num3 = Math.Min((float)array[j].Y, num3);
								num4 = Math.Max((float)array[j].Y, num4);
							}
						}
					}
					RectangleF left = new RectangleF(num, num3, num2 - num, num4 - num3);
					if (left == new RectangleF(3.4028235E+38f, 3.4028235E+38f, float.NegativeInfinity, float.NegativeInfinity))
					{
						left = new RectangleF(0f, 0f, 1f, 1f);
					}
					this.CurrentPoseOffset = new Point((int)(-(int)left.Left), (int)(-(int)left.Top));
					using (Matrix matrix = new Matrix())
					{
						matrix.Translate((float)this.CurrentPoseOffset.X, (float)this.CurrentPoseOffset.Y);
						foreach (DAT.DrawingInfo drawingInfo2 in dictionary.Values)
						{
							drawingInfo2.TransformMatrix.Multiply(matrix, MatrixOrder.Append);
						}
					}
					if (this.CachedPose != null)
					{
						this.CachedPose.Dispose();
					}
					this.CachedPose = new Bitmap(Math.Max((int)left.Width, 1), Math.Max((int)left.Height, 1));
					using (Graphics graphics = Graphics.FromImage(this.CachedPose))
					{
						this._DAT.DrawPose(text, graphics, 0, 0, 1f, dictionary);
					}
					this.CachedPoseValid = true;
				}
				Matrix matrix2 = new Matrix();
				matrix2.Translate((float)this.PoseViewOffset.X, (float)this.PoseViewOffset.Y);
				matrix2.Scale(this.PoseViewZoom, this.PoseViewZoom);
				matrix2.Translate((float)(-(float)this.CurrentPoseOffset.X), (float)(-(float)this.CurrentPoseOffset.Y));
				e.Graphics.Transform = matrix2;
				e.Graphics.DrawImage(this.CachedPose, new Rectangle(0, 0, this.CachedPose.Width, this.CachedPose.Height));
				Bitmap bitmap = new Bitmap(this.CachedPose.Width + 10, this.CachedPose.Height + 10);
				using (Graphics graphics2 = Graphics.FromImage(bitmap))
				{
					if (this.HiliteParts.Count != 0)
					{
						Pen pen = new Pen(DATView.HiliteColor);
						foreach (DATBodyPart datbodyPart2 in this.HiliteParts)
						{
							DAT.DrawingInfo drawingInfo3 = DAT.CreateDrawingInfoForBodyPart(datbodyPart2, 0, 0, 1f);
							using (Matrix matrix3 = new Matrix())
							{
								matrix3.Translate((float)(this.CurrentPoseOffset.X + 5), (float)(this.CurrentPoseOffset.Y + 5));
								drawingInfo3.TransformMatrix.Multiply(matrix3, MatrixOrder.Append);
							}
							graphics2.Transform = drawingInfo3.TransformMatrix;
							graphics2.DrawRectangle(pen, new Rectangle(0, 0, datbodyPart2.DestRect.Width, datbodyPart2.DestRect.Height));
						}
					}
					if (this.SelectedPart != null)
					{
						Pen pen2 = new Pen(DATView.SelectColor);
						Rectangle rect = new Rectangle(0, 0, this.SelectedPart.DestRect.Width, this.SelectedPart.DestRect.Height);
						DAT.DrawingInfo drawingInfo4 = DAT.CreateDrawingInfoForBodyPart(this.SelectedPart, 0, 0, 1f);
						using (Matrix matrix4 = new Matrix())
						{
							matrix4.Translate((float)(this.CurrentPoseOffset.X + 5), (float)(this.CurrentPoseOffset.Y + 5));
							drawingInfo4.TransformMatrix.Multiply(matrix4, MatrixOrder.Append);
						}
						graphics2.Transform = drawingInfo4.TransformMatrix;
						graphics2.DrawRectangle(pen2, rect);
						rect.Inflate(2, 2);
						graphics2.DrawRectangle(pen2, rect);
					}
				}
				e.Graphics.DrawImage(bitmap, new Rectangle(-5, -5, bitmap.Width, bitmap.Height));
				if (this.DrawPoseBasePoint)
				{
					e.Graphics.ResetTransform();
					e.Graphics.DrawLine(Pens.DarkCyan, new Point(this.PoseViewOffset.X, 0), new Point(this.PoseViewOffset.X, this.PosePictureBox.Height));
					e.Graphics.DrawLine(Pens.DarkCyan, new Point(0, this.PoseViewOffset.Y), new Point(this.PosePictureBox.Width, this.PoseViewOffset.Y));
				}
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000B1DC File Offset: 0x000093DC
		private void PosePictureBox_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				this._RMouseIsDown = true;
				this._PanLastMousePos = e.Location;
				return;
			}
			if (e.Button == MouseButtons.Left)
			{
				this._LMouseIsDown = true;
				this._MovePartLastMousePos = e.Location;
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000B22C File Offset: 0x0000942C
		private void PosePictureBox_MouseMove(object sender, MouseEventArgs e)
		{
			if (this._RMouseIsDown)
			{
				this.PoseViewOffset = new Point(this.PoseViewOffset.X + e.Location.X - this._PanLastMousePos.X, this.PoseViewOffset.Y + e.Location.Y - this._PanLastMousePos.Y);
				if (this._PanLastMousePos != e.Location)
				{
					this._RMouseMoved = true;
				}
				this._PanLastMousePos = e.Location;
				this.PosePictureBox.Invalidate();
				return;
			}
			if (this._LMouseIsDown && this.SelectedPart != null)
			{
				this.SelectedPart.DestRect = new Rectangle((int)((float)this.SelectedPart.DestRect.X + (float)(e.Location.X - this._MovePartLastMousePos.X) / this.PoseViewZoom), (int)((float)this.SelectedPart.DestRect.Y + (float)(e.Location.Y - this._MovePartLastMousePos.Y) / this.PoseViewZoom), this.SelectedPart.DestRect.Width, this.SelectedPart.DestRect.Height);
				this._MovePartLastMousePos = e.Location;
				this.CachedPoseValid = false;
				this.PosePictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000B3A4 File Offset: 0x000095A4
		private void PosePictureBox_MouseUp(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				this._RMouseIsDown = false;
				if (!this._RMouseMoved)
				{
					this.PartContextMenu.Show(this.PosePictureBox.PointToScreen(e.Location));
				}
				this._RMouseMoved = false;
			}
			if (e.Button == MouseButtons.Left)
			{
				this._LMouseIsDown = false;
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000B404 File Offset: 0x00009604
		private void PosePictureBox_MouseLeave(object sender, EventArgs e)
		{
			this._RMouseIsDown = false;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000B40D File Offset: 0x0000960D
		private void PosePictureBox_MouseEnter(object sender, EventArgs e)
		{
			this.splitContainer1.Panel1.Focus();
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000B420 File Offset: 0x00009620
		private void PosePictureBox_MouseHover(object sender, EventArgs e)
		{
			this.splitContainer1.Panel1.Focus();
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000B434 File Offset: 0x00009634
		private void Panel1_MouseWheel(object sender, MouseEventArgs e)
		{
			float num = (float)e.Delta / (float)Math.Abs(e.Delta) * DATView.ZoomSpeed;
			this.PoseViewZoom += num;
			if (this.PoseViewZoom < 0.5f)
			{
				this.PoseViewZoom = 0.5f;
			}
			if (this.PoseViewZoom > 4f)
			{
				this.PoseViewZoom = 4f;
			}
			this.PosePictureBox.Invalidate();
			this.feedbackTooltip.ToolTipTitle = this.LocRM.GetString("DATView_Zoom");
			this.feedbackTooltip.Show(this.PoseViewZoom.ToString("0.0"), this.PosePictureBox, this.PosePictureBox.PointToClient(this.splitContainer1.Panel1.PointToScreen(e.Location)), 1000);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000B507 File Offset: 0x00009707
		private void PosePictureBox_DoubleClick(object sender, EventArgs e)
		{
			this.PoseViewOffset = DATView.DefaultPoseViewOffset;
			this.PosePictureBox.Invalidate();
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000B51F File Offset: 0x0000971F
		private void DrawPoseBasePointCheckBox_CheckedChanged(object sender, EventArgs e)
		{
			this.DrawPoseBasePoint = this.DrawPoseBasePointCheckBox.Checked;
			this.PosePictureBox.Invalidate();
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000B53D File Offset: 0x0000973D
		private void BodyPartNudgeLeftButton_Click(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				DATBodyPart selectedPart = this.SelectedPart;
				selectedPart.DestRect.X = selectedPart.DestRect.X - 1;
				this.ChangesSinceLastSave = true;
			}
			this.CachedPoseValid = false;
			this.PosePictureBox.Invalidate();
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000B578 File Offset: 0x00009778
		private void BodyPartNudgeRightButton_Click(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				DATBodyPart selectedPart = this.SelectedPart;
				selectedPart.DestRect.X = selectedPart.DestRect.X + 1;
				this.ChangesSinceLastSave = true;
			}
			this.CachedPoseValid = false;
			this.PosePictureBox.Invalidate();
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000B5B3 File Offset: 0x000097B3
		private void BodyPartNudgeUpButton_Click(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				DATBodyPart selectedPart = this.SelectedPart;
				selectedPart.DestRect.Y = selectedPart.DestRect.Y - 1;
				this.ChangesSinceLastSave = true;
			}
			this.CachedPoseValid = false;
			this.PosePictureBox.Invalidate();
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000B5EE File Offset: 0x000097EE
		private void BodyPartNudgeDownButton_Click(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				DATBodyPart selectedPart = this.SelectedPart;
				selectedPart.DestRect.Y = selectedPart.DestRect.Y + 1;
				this.ChangesSinceLastSave = true;
			}
			this.CachedPoseValid = false;
			this.PosePictureBox.Invalidate();
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000B629 File Offset: 0x00009829
		private void rotatePartKnobWithButtons1_ValueChanged(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				this.SelectedPart.Rotation = (float)this.rotatePartKnobWithButtons1.Value;
				this.CachedPoseValid = false;
				this.PosePictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000B664 File Offset: 0x00009864
		private void HorizontalFlipCheckBox_CheckedChanged(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				if (this.HorizontalFlipCheckBox.Checked)
				{
					this.SelectedPart.Flip |= FlipFlags.Horizontal;
				}
				else
				{
					this.SelectedPart.Flip &= (FlipFlags)(-2);
				}
				this.CachedPoseValid = false;
				this.PosePictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000B6C8 File Offset: 0x000098C8
		private void VerticalFlipCheckBox_CheckedChanged(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				if (this.VerticalFlipCheckBox.Checked)
				{
					this.SelectedPart.Flip |= FlipFlags.Vertical;
				}
				else
				{
					this.SelectedPart.Flip &= (FlipFlags)(-3);
				}
				this.CachedPoseValid = false;
				this.PosePictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000B72C File Offset: 0x0000992C
		private void HorizontalScaleNumUpDown_ValueChanged(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				this.SelectedPart.XScale = (float)this.HorizontalScaleNumUpDown.Value / 100f;
				this.CachedPoseValid = false;
				this.PosePictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000B77C File Offset: 0x0000997C
		private void VerticalScaleNumUpDown_ValueChanged(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				this.SelectedPart.YScale = (float)this.VerticalScaleNumUpDown.Value / 100f;
				this.CachedPoseValid = false;
				this.PosePictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000B7CC File Offset: 0x000099CC
		private void SpriteSheetNameListBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				this.PosePictureBox.Invalidate();
			}
			this.SelectedPart = null;
			this.SpriteSheetPictureBox.Invalidate();
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000B7F4 File Offset: 0x000099F4
		private void SpriteSheetNameListBox_DragDrop(object sender, DragEventArgs e)
		{
			if (this._DAT != null && this.ValidDrag)
			{
				while (this.LoadImageThread.IsAlive)
				{
					Application.DoEvents();
					Thread.Sleep(0);
				}
				this.LoadImageThread = null;
				string uniqueNameFromListBox = this.GetUniqueNameFromListBox(Path.GetFileName(this.ThreadLoadingFilename), this.SpriteSheetNameListBox);
				Bitmap threadLoadedImage = this.ThreadLoadedImage;
				if (threadLoadedImage.Width != threadLoadedImage.Height)
				{
					MessageBox.Show(this.LocRM.GetString("SpriteSheetWidthHeightMustBeEqual"));
					return;
				}
				this._DAT.SpriteSheets.Add(uniqueNameFromListBox, threadLoadedImage);
				this.SpriteSheetNameListBox.Items.Add(uniqueNameFromListBox);
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000B8A8 File Offset: 0x00009AA8
		private void SpriteSheetPictureBox_Paint(object sender, PaintEventArgs e)
		{
			if (this._DAT != null && this.SpriteSheetNameListBox.SelectedIndex != -1)
			{
				string text = this.SpriteSheetNameListBox.SelectedItem as string;
				Image image = this._DAT.SpriteSheets[text] as Image;
				this._DAT.DrawSpriteSheet(text, e.Graphics, this.SpriteSheetViewOffset.X, this.SpriteSheetViewOffset.Y, this.SpriteSheetViewZoom);
				if (this.PoseNameListBox.SelectedIndex != -1)
				{
					Pen pen = new Pen(DATView.BoxColor);
					DATPose datpose = this._DAT.Poses[this.PoseNameListBox.SelectedItem as string] as DATPose;
					foreach (DATBodyPart datbodyPart in datpose.BodyParts)
					{
						if (datbodyPart.SrcRect != Rectangle.Empty && datbodyPart.SpriteSheet == image)
						{
							e.Graphics.DrawRectangle(pen, datbodyPart.SrcRect);
						}
					}
					if (this.SelectedPart != null)
					{
						Pen pen2 = new Pen(DATView.SelectColor);
						Rectangle srcRect = this.SelectedPart.SrcRect;
						e.Graphics.DrawRectangle(pen2, srcRect);
						srcRect.Inflate(2, 2);
						e.Graphics.DrawRectangle(pen2, srcRect);
					}
					Pen pen3 = new Pen(DATView.HiliteColor);
					foreach (DATBodyPart datbodyPart2 in this.HiliteParts)
					{
						if (datbodyPart2 != null && datbodyPart2.SpriteSheet == image)
						{
							e.Graphics.DrawRectangle(pen3, datbodyPart2.SrcRect);
						}
					}
				}
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000BA74 File Offset: 0x00009C74
		private void SpriteSheetPictureBox_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				this._RMouseIsDown = true;
				this._PanLastMousePos = e.Location;
				return;
			}
			if (e.Button == MouseButtons.Left)
			{
				this._LMouseIsDown = true;
				this._MovePartLastMousePos = e.Location;
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000BAC4 File Offset: 0x00009CC4
		private void SpriteSheetPictureBox_MouseMove(object sender, MouseEventArgs e)
		{
			if (this._RMouseIsDown)
			{
				this.SpriteSheetViewOffset = new Point(this.SpriteSheetViewOffset.X + e.Location.X - this._PanLastMousePos.X, this.SpriteSheetViewOffset.Y + e.Location.Y - this._PanLastMousePos.Y);
				if (this._PanLastMousePos != e.Location)
				{
					this._RMouseMoved = true;
				}
				this._PanLastMousePos = e.Location;
				this.SpriteSheetPictureBox.Invalidate();
				return;
			}
			if (this._LMouseIsDown)
			{
				this._LMouseMoved = true;
				if (this.SelectedPart != null)
				{
					this.SelectedPart.SrcRect = new Rectangle(this.SelectedPart.SrcRect.X + e.Location.X - this._MovePartLastMousePos.X, this.SelectedPart.SrcRect.Y + e.Location.Y - this._MovePartLastMousePos.Y, this.SelectedPart.SrcRect.Width, this.SelectedPart.SrcRect.Height);
					this._MovePartLastMousePos = e.Location;
					this.SpriteSheetPictureBox.Invalidate();
					this.ChangesSinceLastSave = true;
					return;
				}
			}
			else if (this._DAT != null && this.PoseNameListBox.SelectedIndex != -1)
			{
				Image image = this._DAT.SpriteSheets[this.SpriteSheetNameListBox.SelectedItem as string] as Image;
				DATPose datpose = this._DAT.Poses[this.PoseNameListBox.SelectedItem as string] as DATPose;
				bool count = this.HiliteParts.Count != 0;
				this.HiliteParts.Clear();
				bool flag = false;
				foreach (DATBodyPart datbodyPart in datpose.BodyParts)
				{
					Rectangle rectangle = new Rectangle((int)((float)datbodyPart.SrcRect.X * this.SpriteSheetViewZoom) + this.SpriteSheetViewOffset.X, (int)((float)datbodyPart.SrcRect.Y * this.SpriteSheetViewZoom) + this.SpriteSheetViewOffset.Y, (int)((float)datbodyPart.SrcRect.Width * this.SpriteSheetViewZoom), (int)((float)datbodyPart.SrcRect.Height * this.SpriteSheetViewZoom));
					if (rectangle.Contains(e.Location) && datbodyPart.SpriteSheet == image)
					{
						flag = true;
						this.HiliteParts.Add(datbodyPart);
						this.SpriteSheetPictureBox.Invalidate();
						this.PosePictureBox.Invalidate();
					}
				}
				if (!flag && count)
				{
					this.HiliteParts.Clear();
					this.SpriteSheetPictureBox.Invalidate();
					this.PosePictureBox.Invalidate();
				}
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000BDB4 File Offset: 0x00009FB4
		private void SpriteSheetPictureBox_MouseUp(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				this._RMouseIsDown = false;
				if (!this._RMouseMoved)
				{
					this.PartContextMenu.Show(this.SpriteSheetPictureBox.PointToScreen(e.Location));
				}
				this._RMouseMoved = false;
				return;
			}
			if (e.Button == MouseButtons.Left)
			{
				this._LMouseIsDown = false;
				if (this._LMouseMoved)
				{
					this.CachedPoseValid = false;
					this.PosePictureBox.Invalidate();
				}
				this._LMouseMoved = false;
				if (this._DAT != null && this.SpriteSheetNameListBox.SelectedIndex != -1)
				{
					if (this.HiliteParts.Count != 0)
					{
						object obj = this._DAT.SpriteSheets[this.SpriteSheetNameListBox.SelectedItem as string];
						if (this.SelectedPart == null || !this.HiliteParts.Contains(this.SelectedPart))
						{
							this.SelectedPart = this.HiliteParts[0];
						}
						else
						{
							this.SelectedPart = this.HiliteParts[(this.HiliteParts.IndexOf(this.SelectedPart) + 1) % this.HiliteParts.Count];
						}
					}
					else
					{
						this.SelectedPart = null;
					}
					this.PosePictureBox.Invalidate();
					this.SpriteSheetPictureBox.Invalidate();
					return;
				}
				this.SelectedPart = null;
				this.SpriteSheetPictureBox.Invalidate();
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000BF17 File Offset: 0x0000A117
		private void SpriteSheetPictureBox_MouseLeave(object sender, EventArgs e)
		{
			this._LMouseIsDown = false;
			this._RMouseIsDown = false;
			this.HiliteParts.Clear();
			this.SpriteSheetPictureBox.Invalidate();
			this.PosePictureBox.Invalidate();
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000BF48 File Offset: 0x0000A148
		private void SpriteSheetPictureBox_MouseEnter(object sender, EventArgs e)
		{
			this.splitContainer1.Panel2.Focus();
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000BF5B File Offset: 0x0000A15B
		private void SpriteSheetPictureBox_MouseHover(object sender, EventArgs e)
		{
			this.splitContainer1.Panel2.Focus();
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000BF70 File Offset: 0x0000A170
		private void Panel2_MouseWheel(object sender, MouseEventArgs e)
		{
			float num = (float)e.Delta / (float)Math.Abs(e.Delta);
			float num2 = num * DATView.ZoomSpeed;
			this.SpriteSheetViewZoom += num2;
			if (this.SpriteSheetViewZoom < 0.5f)
			{
				this.SpriteSheetViewZoom = 0.5f;
			}
			if (this.SpriteSheetViewZoom > 4f)
			{
				this.SpriteSheetViewZoom = 4f;
			}
			this.SpriteSheetPictureBox.Invalidate();
			this.feedbackTooltip.ToolTipTitle = this.LocRM.GetString("DATView_Zoom");
			this.feedbackTooltip.Show(this.SpriteSheetViewZoom.ToString("0.0"), this.SpriteSheetPictureBox, this.SpriteSheetPictureBox.PointToClient(this.splitContainer1.Panel2.PointToScreen(e.Location)), 1000);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000C045 File Offset: 0x0000A245
		private void SpriteSheetPictureBox_DoubleClick(object sender, EventArgs e)
		{
			this.SpriteSheetViewOffset = DATView.DefaultSpriteSheetViewOffset;
			this.SpriteSheetPictureBox.Invalidate();
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000C060 File Offset: 0x0000A260
		private void SpriteSheetPictureBox_DragDrop(object sender, DragEventArgs e)
		{
			if (this._DAT != null && this.ValidDrag && this.SpriteSheetNameListBox.SelectedIndex != -1)
			{
				while (this.LoadImageThread.IsAlive)
				{
					Application.DoEvents();
					Thread.Sleep(0);
				}
				Bitmap threadLoadedImage = this.ThreadLoadedImage;
				if (threadLoadedImage.Width != threadLoadedImage.Height)
				{
					MessageBox.Show(this.LocRM.GetString("SpriteSheetWidthHeightMustBeEqual"));
					return;
				}
				string key = this.SpriteSheetNameListBox.SelectedItem as string;
				Bitmap bitmap = this._DAT.SpriteSheets[key] as Bitmap;
				this._DAT.SpriteSheets[key] = threadLoadedImage;
				foreach (object obj in this._DAT.Poses)
				{
					foreach (DATBodyPart datbodyPart in (((DictionaryEntry)obj).Value as DATPose).BodyParts)
					{
						if (datbodyPart.SpriteSheet == bitmap)
						{
							datbodyPart.SpriteSheet = threadLoadedImage;
						}
					}
				}
				this.CachedPoseValid = false;
				this.PosePictureBox.Invalidate();
				this.SpriteSheetPictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000C1C8 File Offset: 0x0000A3C8
		private void NudgeSrcPartLeftButton_Click(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				DATBodyPart selectedPart = this.SelectedPart;
				selectedPart.SrcRect.X = selectedPart.SrcRect.X - 1;
				this.CachedPoseValid = false;
				this.PosePictureBox.Invalidate();
				this.SpriteSheetPictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000C21C File Offset: 0x0000A41C
		private void NudgeSrcPartRightButton_Click(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				DATBodyPart selectedPart = this.SelectedPart;
				selectedPart.SrcRect.X = selectedPart.SrcRect.X + 1;
				this.CachedPoseValid = false;
				this.PosePictureBox.Invalidate();
				this.SpriteSheetPictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000C270 File Offset: 0x0000A470
		private void NudgeSrcPartUpButton_Click(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				DATBodyPart selectedPart = this.SelectedPart;
				selectedPart.SrcRect.Y = selectedPart.SrcRect.Y - 1;
				this.CachedPoseValid = false;
				this.PosePictureBox.Invalidate();
				this.SpriteSheetPictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000C2C4 File Offset: 0x0000A4C4
		private void NudgeSrcPartDownButton_Click(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				DATBodyPart selectedPart = this.SelectedPart;
				selectedPart.SrcRect.Y = selectedPart.SrcRect.Y + 1;
				this.CachedPoseValid = false;
				this.PosePictureBox.Invalidate();
				this.SpriteSheetPictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000C318 File Offset: 0x0000A518
		private void XScaleSrcPartNumUpDown_ValueChanged(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				this.SelectedPart.SrcRect.Width = (int)this.XScaleSrcPartNumUpDown.Value;
				this.SelectedPart.DestRect.Width = (int)this.XScaleSrcPartNumUpDown.Value;
				this.CachedPoseValid = false;
				this.PosePictureBox.Invalidate();
				this.SpriteSheetPictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000C394 File Offset: 0x0000A594
		private void YScaleSrcPartNumUpDown_ValueChanged(object sender, EventArgs e)
		{
			if (this.SelectedPart != null)
			{
				this.SelectedPart.SrcRect.Height = (int)this.YScaleSrcPartNumUpDown.Value;
				this.SelectedPart.DestRect.Height = (int)this.YScaleSrcPartNumUpDown.Value;
				this.CachedPoseValid = false;
				this.PosePictureBox.Invalidate();
				this.SpriteSheetPictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000C410 File Offset: 0x0000A610
		private void EffectMenu_Opening(object sender, CancelEventArgs e)
		{
			if (this.tabControl1.SelectedTab == this.EffectsTabPage)
			{
				if (this._DAT != null)
				{
					this.addNewEffectToolStripMenuItem.Enabled = true;
					if (this.EffectNameListBox.SelectedIndex != -1)
					{
						this.removeSelectedEffectToolStripMenuItem.Enabled = true;
						this.changeSelectedEffectToolStripMenuItem.Enabled = true;
						this.renameSelectedEffectToolStripMenuItem.Enabled = true;
						this.saveSelectedEffectAsToolStripMenuItem.Enabled = true;
						return;
					}
					this.removeSelectedEffectToolStripMenuItem.Enabled = false;
					this.changeSelectedEffectToolStripMenuItem.Enabled = false;
					this.renameSelectedEffectToolStripMenuItem.Enabled = false;
					this.saveSelectedEffectAsToolStripMenuItem.Enabled = false;
					return;
				}
			}
			else
			{
				this.addNewEffectToolStripMenuItem.Enabled = false;
				this.removeSelectedEffectToolStripMenuItem.Enabled = false;
				this.changeSelectedEffectToolStripMenuItem.Enabled = false;
				this.renameSelectedEffectToolStripMenuItem.Enabled = false;
				this.saveSelectedEffectAsToolStripMenuItem.Enabled = false;
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000C4F8 File Offset: 0x0000A6F8
		private void EffectContextMenu_Opening(object sender, CancelEventArgs e)
		{
			if (this._DAT != null && this.EffectNameListBox.SelectedIndex != -1)
			{
				this.changeEffectGraphicToolStripMenuItem.Enabled = true;
				this.calculateEffectBlocksToolStripMenuItem.Enabled = true;
				this.setSelectedEffectBasePointToolStripMenuItem.Enabled = true;
				this.enableAllBlocksToolStripMenuItem.Enabled = true;
				this.disableAllBlocksToolStripMenuItem.Enabled = true;
				return;
			}
			this.changeEffectGraphicToolStripMenuItem.Enabled = false;
			this.calculateEffectBlocksToolStripMenuItem.Enabled = false;
			this.setSelectedEffectBasePointToolStripMenuItem.Enabled = false;
			this.enableAllBlocksToolStripMenuItem.Enabled = false;
			this.disableAllBlocksToolStripMenuItem.Enabled = false;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000C594 File Offset: 0x0000A794
		private void addNewEffectToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.AddNewEffect();
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000C59C File Offset: 0x0000A79C
		private void removeSelectedEffectToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.RemoveCurrentEffect();
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000C5A4 File Offset: 0x0000A7A4
		private void changeSelectedEffectToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.EffectNameListBox.SelectedIndex != -1)
			{
				this.openFileDialog1.Filter = DATView.OpenImageFilter;
				if (this.openFileDialog1.ShowDialog() == DialogResult.OK)
				{
					string text = Path.GetExtension(this.openFileDialog1.FileName);
					text = text.ToLower();
					string a;
					if ((a = text) != null)
					{
						if (!(a == ".jpg") && !(a == ".png") && !(a == ".bmp") && !(a == ".gif") && !(a == ".exif") && !(a == ".tiff"))
						{
							return;
						}
						string fileName = Path.GetFileName(this.openFileDialog1.FileName);
						Bitmap image = new Bitmap(fileName);
						string key = this.EffectNameListBox.SelectedItem as string;
						DATEffect dateffect = this._DAT.Effects[key] as DATEffect;
						Bitmap image2 = dateffect.Image;
						dateffect.Image = image;
						image2.Dispose();
						this.CachedEffectValid = false;
						this.EffectPictureBox.Invalidate();
						this.ChangesSinceLastSave = true;
					}
				}
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000C6D8 File Offset: 0x0000A8D8
		private void renameSelectedEffectToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.EffectNameListBox.SelectedIndex != -1)
			{
				RenameEffectForm renameEffectForm = new RenameEffectForm();
				renameEffectForm.EffectName = (this.EffectNameListBox.SelectedItem as string);
				if (renameEffectForm.ShowDialog() == DialogResult.OK)
				{
					int selectedIndex = this.EffectNameListBox.SelectedIndex;
					DATEffect value = this._DAT.Effects[selectedIndex] as DATEffect;
					this._DAT.Effects.RemoveAt(selectedIndex);
					this._DAT.Effects.Insert(selectedIndex, renameEffectForm.EffectName, value);
					this.EffectNameListBox.Items.RemoveAt(selectedIndex);
					this.EffectNameListBox.Items.Insert(selectedIndex, renameEffectForm.EffectName);
					this.EffectNameListBox.SelectedIndex = selectedIndex;
					this.ChangesSinceLastSave = true;
				}
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000C7B0 File Offset: 0x0000A9B0
		private void saveSelectedEffectAsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.EffectNameListBox.SelectedIndex != -1)
			{
				string text = this.EffectNameListBox.SelectedItem as string;
				StringBuilder stringBuilder = new StringBuilder();
				int num = 0;
				while (num < text.Length && text[num] != '\0')
				{
					stringBuilder.Append(text[num]);
					num++;
				}
				this.saveFileDialog1.FileName = Path.GetFileNameWithoutExtension(stringBuilder.ToString());
				this.saveFileDialog1.Filter = DATView.SaveImageFilter;
				if (this.saveFileDialog1.ShowDialog() == DialogResult.OK)
				{
					ImageFormat imageFormat = null;
					string text2 = Path.GetExtension(this.saveFileDialog1.FileName);
					text2 = text2.ToLower();
					string a;
					if ((a = text2) != null)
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
						Bitmap image = (this._DAT.Effects[this.EffectNameListBox.SelectedItem as string] as DATEffect).Image;
						image.Save(this.saveFileDialog1.FileName, imageFormat);
					}
				}
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000C93C File Offset: 0x0000AB3C
		private void setSelectedEffectBasePointToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.EffectNameListBox.SelectedIndex != -1)
			{
				DATEffect effect = this._DAT.Effects[this.EffectNameListBox.SelectedItem as string] as DATEffect;
				SetEffectBasePointForm setEffectBasePointForm = new SetEffectBasePointForm(effect);
				if (setEffectBasePointForm.ShowDialog() == DialogResult.OK)
				{
					this.EffectPictureBox.Invalidate();
					this.ChangesSinceLastSave = true;
				}
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000C9A8 File Offset: 0x0000ABA8
		private void enableAllBlocksToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.EffectNameListBox.SelectedIndex != -1)
			{
				DATEffect dateffect = this._DAT.Effects[this.EffectNameListBox.SelectedItem as string] as DATEffect;
				for (int i = 0; i < dateffect.BlockCountY; i++)
				{
					for (int j = 0; j < dateffect.BlockCountX; j++)
					{
						dateffect.SetBlockEnabled(j, i, true);
					}
				}
				this.EffectPictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000CA30 File Offset: 0x0000AC30
		private void disableAllBlocksToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.EffectNameListBox.SelectedIndex != -1)
			{
				DATEffect dateffect = this._DAT.Effects[this.EffectNameListBox.SelectedItem as string] as DATEffect;
				for (int i = 0; i < dateffect.BlockCountY; i++)
				{
					for (int j = 0; j < dateffect.BlockCountX; j++)
					{
						dateffect.SetBlockEnabled(j, i, false);
					}
				}
				this.EffectPictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000CAB8 File Offset: 0x0000ACB8
		private void AddNewEffect()
		{
			if (this._DAT != null)
			{
				if (this.EffectNameListBox.Items.Count == DAT.MaxEffects)
				{
					MessageBox.Show(this.LocRM.GetString("DATView_Max3000Effects"));
					return;
				}
				this.openFileDialog1.Filter = DATView.OpenImageFilter;
				if (this.openFileDialog1.ShowDialog() == DialogResult.OK)
				{
					string text = Path.GetExtension(this.openFileDialog1.FileName);
					text = text.ToLower();
					string a;
					if ((a = text) != null)
					{
						if (!(a == ".jpg") && !(a == ".png") && !(a == ".bmp") && !(a == ".gif") && !(a == ".exif") && !(a == ".tiff"))
						{
							return;
						}
						string fileName = Path.GetFileName(this.openFileDialog1.FileName);
						Bitmap image = new Bitmap(this.openFileDialog1.FileName);
						DATEffect dateffect = new DATEffect();
						dateffect.Image = image;
						dateffect.CalculateEnabledBlocks();
						this._DAT.Effects.Add(fileName, dateffect);
						this.EffectNameListBox.Items.Add(fileName);
						if (this.EffectIndexNumUpDown.Minimum == -1m)
						{
							this.EffectIndexNumUpDown.Maximum = 0m;
							this.EffectNameListBox.SelectedIndex = this.EffectNameListBox.Items.Count - 1;
							this.EffectIndexNumUpDown.Minimum = 0m;
						}
						else
						{
							NumericUpDown effectIndexNumUpDown = this.EffectIndexNumUpDown;
							effectIndexNumUpDown.Maximum = ++effectIndexNumUpDown.Maximum;
							this.EffectNameListBox.SelectedIndex = this.EffectNameListBox.Items.Count - 1;
						}
						this.ChangesSinceLastSave = true;
					}
				}
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000CC84 File Offset: 0x0000AE84
		private void RemoveCurrentEffect()
		{
			if (this._DAT != null && this.EffectNameListBox.SelectedIndex != -1)
			{
				string text = this.EffectNameListBox.SelectedItem as string;
				DATEffect dateffect = this._DAT.Effects[text] as DATEffect;
				this._DAT.Effects.Remove(text);
				dateffect.Image.Dispose();
				this.EffectNameListBox.Items.Remove(text);
				if (this.EffectNameListBox.Items.Count != 0)
				{
					this.EffectNameListBox.SelectedIndex = 0;
					NumericUpDown effectIndexNumUpDown = this.EffectIndexNumUpDown;
					effectIndexNumUpDown.Maximum = --effectIndexNumUpDown.Maximum;
				}
				else
				{
					this.EffectIndexNumUpDown.Minimum = -1m;
					this.EffectIndexNumUpDown.Maximum = -1m;
				}
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000CD64 File Offset: 0x0000AF64
		private void EffectNameListBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this.UpdatingEffectControls)
			{
				if (this.EffectNameListBox.SelectedIndex == -1)
				{
					return;
				}
				this.UpdatingEffectControls = true;
				this.EffectIndexNumUpDown.Value = this.EffectNameListBox.SelectedIndex;
				this.UpdatingEffectControls = false;
			}
			this.CachedEffectValid = false;
			this.EffectPictureBox.Invalidate();
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000CDC4 File Offset: 0x0000AFC4
		private void EffectNameListBox_MouseDown(object sender, MouseEventArgs e)
		{
			MouseButtons button = e.Button;
			if (button == MouseButtons.Left)
			{
				this.DraggingIndex = this.EffectNameListBox.IndexFromPoint(e.Location);
				this.ListBoxDragStart = e.Location;
				return;
			}
			if (button != MouseButtons.Right)
			{
				return;
			}
			int num = this.EffectNameListBox.IndexFromPoint(e.Location);
			if (num != -1)
			{
				this.EffectNameListBox.SelectedIndex = num;
			}
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000CE30 File Offset: 0x0000B030
		private void EffectNameListBox_MouseMove(object sender, MouseEventArgs e)
		{
			MouseButtons button = e.Button;
			if (button != MouseButtons.Left)
			{
				return;
			}
			if (this.DraggingIndex != -1)
			{
				Point point = new Point(e.Location.X - this.ListBoxDragStart.X, e.Location.Y - this.ListBoxDragStart.Y);
				if (point.X * point.X + point.Y * point.Y > 5)
				{
					this.DroppingIndex = this.EffectNameListBox.IndexFromPoint(e.Location);
					if (this.DroppingIndex == -1)
					{
						bool flag = false;
						if (this.EffectNameListBox.ClientRectangle.Y > e.Location.Y)
						{
							flag = true;
							this.ListScrollUp = new bool?(true);
						}
						else if (this.EffectNameListBox.ClientRectangle.Bottom < e.Location.Y)
						{
							flag = true;
							this.ListScrollUp = new bool?(false);
						}
						else
						{
							this.ListScrollUp = null;
						}
						if (flag && !this.PoseScrollTimer.Enabled)
						{
							this.PoseScrollTimer.Start();
							return;
						}
					}
					else
					{
						if (this.PoseScrollTimer.Enabled)
						{
							this.PoseScrollTimer.Stop();
						}
						this.ListScrollUp = null;
					}
				}
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000CF98 File Offset: 0x0000B198
		private void EffectNameListBox_MouseUp(object sender, MouseEventArgs e)
		{
			MouseButtons button = e.Button;
			if (button != MouseButtons.Left)
			{
				return;
			}
			if (this.PoseScrollTimer.Enabled)
			{
				this.PoseScrollTimer.Stop();
			}
			if (this.DraggingIndex != -1 && this.EffectNameListBox.ClientRectangle.Contains(e.Location))
			{
				Point point = new Point(e.Location.X - this.ListBoxDragStart.X, e.Location.Y - this.ListBoxDragStart.Y);
				if (point.X * point.X + point.Y * point.Y > 5 && this._DAT != null)
				{
					int num;
					if (this.DroppingIndex == -1)
					{
						num = this.EffectNameListBox.Items.Count - 2;
					}
					else if (this.DraggingIndex < this.DroppingIndex)
					{
						num = this.DroppingIndex - 1;
					}
					else
					{
						num = this.DroppingIndex;
					}
					string text = this.EffectNameListBox.Items[this.DraggingIndex] as string;
					this.EffectNameListBox.Items.RemoveAt(this.DraggingIndex);
					this.EffectNameListBox.Items.Insert(num, text);
					DATEffect value = this._DAT.Effects[text] as DATEffect;
					this._DAT.Effects.RemoveAt(this.DraggingIndex);
					this._DAT.Effects.Insert(num, text, value);
					this.EffectNameListBox.SelectedIndex = num;
				}
				this.DraggingIndex = -1;
				this.DroppingIndex = -1;
				this.CachedEffectValid = false;
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000D14C File Offset: 0x0000B34C
		private void EffectScrollTimer_Tick(object sender, EventArgs e)
		{
			if (this.EffectNameListBox.SelectedIndex == 0 || this.EffectNameListBox.SelectedIndex == this.EffectNameListBox.Items.Count - 1)
			{
				return;
			}
			if (this.ListScrollUp != null)
			{
				if (this.ListScrollUp.Value)
				{
					this.EffectNameListBox.SelectedIndex--;
					this.CachedEffectValid = true;
					return;
				}
				this.EffectNameListBox.SelectedIndex++;
				this.CachedEffectValid = true;
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000D1D8 File Offset: 0x0000B3D8
		private void EffectNameListBox_DragDrop(object sender, DragEventArgs e)
		{
			if (this._DAT != null && this.ValidDrag)
			{
				while (this.LoadImageThread.IsAlive)
				{
					Application.DoEvents();
					Thread.Sleep(0);
				}
				this.LoadImageThread = null;
				string uniqueNameFromListBox = this.GetUniqueNameFromListBox(Path.GetFileName(this.ThreadLoadingFilename), this.EffectNameListBox);
				Bitmap threadLoadedImage = this.ThreadLoadedImage;
				DATEffect dateffect = new DATEffect();
				dateffect.Image = threadLoadedImage;
				dateffect.CalculateEnabledBlocks();
				this._DAT.Effects.Add(uniqueNameFromListBox, dateffect);
				this.EffectNameListBox.Items.Add(uniqueNameFromListBox);
				NumericUpDown effectIndexNumUpDown = this.EffectIndexNumUpDown;
				effectIndexNumUpDown.Maximum = ++effectIndexNumUpDown.Maximum;
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000D290 File Offset: 0x0000B490
		private void DecreaseEffectIndexButton_Click(object sender, EventArgs e)
		{
			if (this._DAT != null)
			{
				int selectedIndex = this.EffectNameListBox.SelectedIndex;
				if (selectedIndex == 0 || selectedIndex == -1)
				{
					return;
				}
				string text = this.EffectNameListBox.SelectedItem as string;
				DATEffect value = this._DAT.Effects[text] as DATEffect;
				this._DAT.Effects.RemoveAt(selectedIndex);
				this._DAT.Effects.Insert(selectedIndex - 1, text, value);
				this.UpdatingEffectControls = true;
				this.EffectNameListBox.Items.RemoveAt(selectedIndex);
				this.EffectNameListBox.Items.Insert(selectedIndex - 1, text);
				this.EffectNameListBox.SelectedIndex = selectedIndex - 1;
				this.EffectIndexNumUpDown.Value = selectedIndex - 1;
				this.UpdatingEffectControls = false;
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000D368 File Offset: 0x0000B568
		private void IncreaseEffectIndexButton_Click(object sender, EventArgs e)
		{
			if (this._DAT != null)
			{
				int selectedIndex = this.EffectNameListBox.SelectedIndex;
				if (selectedIndex == this.EffectNameListBox.Items.Count - 1 || selectedIndex == -1)
				{
					return;
				}
				string text = this.EffectNameListBox.SelectedItem as string;
				DATEffect value = this._DAT.Effects[text] as DATEffect;
				this._DAT.Effects.RemoveAt(selectedIndex);
				this._DAT.Effects.Insert(selectedIndex + 1, text, value);
				this.UpdatingEffectControls = true;
				this.EffectNameListBox.Items.RemoveAt(selectedIndex);
				this.EffectNameListBox.Items.Insert(selectedIndex + 1, text);
				this.EffectNameListBox.SelectedIndex = selectedIndex + 1;
				this.EffectIndexNumUpDown.Value = selectedIndex + 1;
				this.UpdatingEffectControls = false;
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000D450 File Offset: 0x0000B650
		private void EffectIndexNumUpDown_ValueChanged(object sender, EventArgs e)
		{
			if (this.EffectIndexNumUpDown.Value == -1m)
			{
				return;
			}
			if (!this.UpdatingEffectControls && this._DAT != null)
			{
				int selectedIndex = this.EffectNameListBox.SelectedIndex;
				int num = (int)this.EffectIndexNumUpDown.Value;
				string text = this.EffectNameListBox.SelectedItem as string;
				DATEffect value = this._DAT.Effects[text] as DATEffect;
				this._DAT.Effects.RemoveAt(selectedIndex);
				this._DAT.Effects.Insert(num, text, value);
				this.UpdatingEffectControls = true;
				this.EffectNameListBox.Items.RemoveAt(selectedIndex);
				this.EffectNameListBox.Items.Insert(num, text);
				this.EffectNameListBox.SelectedIndex = num;
				this.UpdatingEffectControls = false;
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000D539 File Offset: 0x0000B739
		private void AddNewEffectButton_Click(object sender, EventArgs e)
		{
			this.AddNewEffect();
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000D541 File Offset: 0x0000B741
		private void RemoveCurrentEffectButton_Click(object sender, EventArgs e)
		{
			this.RemoveCurrentEffect();
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000D54C File Offset: 0x0000B74C
		private void changeEffectGraphicToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.EffectNameListBox.SelectedIndex != -1)
			{
				this.openFileDialog1.Filter = DATView.OpenImageFilter;
				if (this.openFileDialog1.ShowDialog() == DialogResult.OK)
				{
					DATEffect dateffect = this._DAT.Effects[this.EffectNameListBox.SelectedItem as string] as DATEffect;
					Bitmap image = new Bitmap(this.openFileDialog1.FileName);
					dateffect.Image = image;
					this.CachedEffectValid = false;
					this.EffectPictureBox.Invalidate();
					this.ChangesSinceLastSave = true;
				}
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000D5E8 File Offset: 0x0000B7E8
		private void calculateEffectBlocksToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (this._DAT != null && this.EffectNameListBox.SelectedIndex != -1)
			{
				DATEffect dateffect = this._DAT.Effects[this.EffectNameListBox.SelectedItem as string] as DATEffect;
				dateffect.CalculateEnabledBlocks();
				this.EffectPictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000D64C File Offset: 0x0000B84C
		private void EffectPictureBox_Paint(object sender, PaintEventArgs e)
		{
			if (this._DAT != null && this.EffectNameListBox.SelectedIndex != -1)
			{
				string text = this.EffectNameListBox.SelectedItem as string;
				DATEffect dateffect = this._DAT.Effects[text] as DATEffect;
				//dateffect.CalculateEnabledBlocks
				if (!this.CachedEffectValid)
				{
					if (this.CachedEffect != null)
					{
						this.CachedEffect.Dispose();
					}
					this.CachedEffect = new Bitmap(dateffect.Bounds.Width, dateffect.Bounds.Height);
					using (Graphics graphics = Graphics.FromImage(this.CachedEffect))
					{
						this._DAT.DrawEffect(text, graphics, this.EffectPictureBox.BackColor, dateffect.BasePoint.X, dateffect.BasePoint.Y, 1f);
					}
					this.CachedEffectValid = true;
				}
				Matrix matrix = new Matrix();
				matrix.Translate((float)this.EffectViewOffset.X, (float)this.EffectViewOffset.Y);
				matrix.Scale(this.EffectViewZoom, this.EffectViewZoom);
				matrix.Translate((float)(-(float)dateffect.BasePoint.X), (float)(-(float)dateffect.BasePoint.Y));
				e.Graphics.Transform = matrix;
				e.Graphics.DrawImage(this.CachedEffect, new Rectangle(0, 0, this.CachedEffect.Width, this.CachedEffect.Height));
				if (this.DrawEffectBlocks)
				{
					matrix.Invert();
					Point point = new Point(-1, -1);
					Point[] array = new Point[]
					{
						this.EffectPictureBox.PointToClient(Cursor.Position)
					};
					matrix.TransformPoints(array);
					if (array[0].X > 0 && array[0].X < dateffect.Image.Width && array[0].Y > 0 && array[0].Y < dateffect.Image.Height)
					{
						point.X = array[0].X / 16;
						point.Y = array[0].Y / 16;
					}
					Brush brush = new SolidBrush(DATView.EffectBlockColor);
					for (int i = 0; i < dateffect.BlockCountY; i++)
					{
						for (int j = 0; j < dateffect.BlockCountX; j++)
						{
							if (dateffect.IsBlockEnabled(j, i))
							{
								e.Graphics.FillRectangle(brush, new Rectangle(j * 16, i * 16, 16, 16));
							}
							if (point.X == j && point.Y == i)
							{
								e.Graphics.DrawRectangle(new Pen(DATView.EffectCursorBlockColor), new Rectangle(j * 16, i * 16, 16, 16));
							}
						}
					}
				}
				if (this.DrawEffectBasePoint)
				{
					e.Graphics.ResetTransform();
					e.Graphics.DrawLine(Pens.Cyan, new Point(this.EffectViewOffset.X, 0), new Point(this.EffectViewOffset.X, this.EffectPictureBox.Height));
					e.Graphics.DrawLine(Pens.Cyan, new Point(0, this.EffectViewOffset.Y), new Point(this.EffectPictureBox.Width, this.EffectViewOffset.Y));
				}
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000D9E8 File Offset: 0x0000BBE8
		private void EffectPictureBox_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				this._RMouseIsDown = true;
				this._PanLastMousePos = e.Location;
				return;
			}
			if (e.Button == MouseButtons.Left)
			{
				this._LMouseIsDown = true;
				if (this._DAT != null && this.EffectNameListBox.SelectedIndex != -1)
				{
					string key = this.EffectNameListBox.SelectedItem as string;
					DATEffect dateffect = this._DAT.Effects[key] as DATEffect;
					Matrix matrix = new Matrix();
					matrix.Translate((float)this.EffectViewOffset.X, (float)this.EffectViewOffset.Y);
					matrix.Scale(this.EffectViewZoom, this.EffectViewZoom);
					matrix.Translate((float)(-(float)dateffect.BasePoint.X), (float)(-(float)dateffect.BasePoint.Y));
					matrix.Invert();
					Point[] array = new Point[]
					{
						e.Location
					};
					matrix.TransformPoints(array);
					if (array[0].X > 0 && array[0].X < dateffect.Image.Width && array[0].Y > 0 && array[0].Y < dateffect.Image.Height)
					{
						int x = array[0].X / 16;
						int y = array[0].Y / 16;
						this.Enabling = !dateffect.IsBlockEnabled(x, y);
						dateffect.SetBlockEnabled(x, y, this.Enabling);
						this.EffectPictureBox.Invalidate();
						this.ChangesSinceLastSave = true;
					}
				}
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000DBA4 File Offset: 0x0000BDA4
		private void EffectPictureBox_MouseMove(object sender, MouseEventArgs e)
		{
			if (this._RMouseIsDown)
			{
				this.EffectViewOffset = new Point(this.EffectViewOffset.X + e.Location.X - this._PanLastMousePos.X, this.EffectViewOffset.Y + e.Location.Y - this._PanLastMousePos.Y);
				if (this._PanLastMousePos != e.Location)
				{
					this._RMouseMoved = true;
				}
				this._PanLastMousePos = e.Location;
				this.EffectPictureBox.Invalidate();
				return;
			}
			if (this._LMouseIsDown)
			{
				if (this._DAT != null && this.EffectNameListBox.SelectedIndex != -1)
				{
					string key = this.EffectNameListBox.SelectedItem as string;
					DATEffect dateffect = this._DAT.Effects[key] as DATEffect;
					Matrix matrix = new Matrix();
					matrix.Translate((float)this.EffectViewOffset.X, (float)this.EffectViewOffset.Y);
					matrix.Scale(this.EffectViewZoom, this.EffectViewZoom);
					matrix.Translate((float)(-(float)dateffect.BasePoint.X), (float)(-(float)dateffect.BasePoint.Y));
					matrix.Invert();
					Point[] array = new Point[]
					{
						e.Location
					};
					matrix.TransformPoints(array);
					if (array[0].X > 0 && array[0].X < dateffect.Image.Width && array[0].Y > 0 && array[0].Y < dateffect.Image.Height)
					{
						int x = array[0].X / 16;
						int y = array[0].Y / 16;
						dateffect.SetBlockEnabled(x, y, this.Enabling);
						this.EffectPictureBox.Invalidate();
						this.ChangesSinceLastSave = true;
						return;
					}
				}
			}
			else
			{
				this.EffectPictureBox.Invalidate();
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000DDC4 File Offset: 0x0000BFC4
		private void EffectPictureBox_MouseUp(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				this._RMouseIsDown = false;
				if (!this._RMouseMoved)
				{
					this.EffectContextMenu.Show(this.EffectPictureBox.PointToScreen(e.Location));
				}
				this._RMouseMoved = false;
			}
			if (e.Button == MouseButtons.Left)
			{
				this._LMouseIsDown = false;
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000DE24 File Offset: 0x0000C024
		private void EffectPictureBox_MouseLeave(object sender, EventArgs e)
		{
			this._RMouseIsDown = false;
			this._LMouseIsDown = false;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000DE34 File Offset: 0x0000C034
		private void EffectPictureBox_MouseEnter(object sender, EventArgs e)
		{
			this.EffectPanel.Focus();
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000DE42 File Offset: 0x0000C042
		private void EffectPictureBox_MouseHover(object sender, EventArgs e)
		{
			this.EffectPanel.Focus();
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000DE50 File Offset: 0x0000C050
		private void EffectPanel_MouseWheel(object sender, MouseEventArgs e)
		{
			float num = (float)e.Delta / (float)Math.Abs(e.Delta) * DATView.ZoomSpeed;
			this.EffectViewZoom += num;
			if (this.EffectViewZoom < 0.5f)
			{
				this.EffectViewZoom = 0.5f;
			}
			if (this.EffectViewZoom > 4f)
			{
				this.EffectViewZoom = 4f;
			}
			this.EffectPictureBox.Invalidate();
			this.feedbackTooltip.ToolTipTitle = this.LocRM.GetString("DATView_Zoom");
			this.feedbackTooltip.Show(this.EffectViewZoom.ToString("0.0"), this.EffectPictureBox, e.Location, 1000);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000DF08 File Offset: 0x0000C108
		private void EffectPictureBox_DoubleClick(object sender, EventArgs e)
		{
			this.EffectViewOffset = DATView.DefaultEffectViewOffset;
			this.EffectPictureBox.Invalidate();
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000DF20 File Offset: 0x0000C120
		private void EffectPictureBox_DragDrop(object sender, DragEventArgs e)
		{
			if (this._DAT != null && this.ValidDrag && this.EffectNameListBox.SelectedIndex != -1)
			{
				while (this.LoadImageThread.IsAlive)
				{
					Application.DoEvents();
					Thread.Sleep(0);
				}
				Bitmap threadLoadedImage = this.ThreadLoadedImage;
				DATEffect dateffect = this._DAT.Effects[this.EffectNameListBox.SelectedItem as string] as DATEffect;
				dateffect.Image = threadLoadedImage;
				this.CachedEffectValid = false;
				this.EffectPictureBox.Invalidate();
				this.ChangesSinceLastSave = true;
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000DFB2 File Offset: 0x0000C1B2
		private void DrawBasePointCheckBox_CheckedChanged(object sender, EventArgs e)
		{
			this.DrawEffectBasePoint = this.DrawEffectBasePointCheckBox.Checked;
			this.EffectPictureBox.Invalidate();
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000DFD0 File Offset: 0x0000C1D0
		private void DrawBlocksCheckBox_CheckedChanged(object sender, EventArgs e)
		{
			this.DrawEffectBlocks = this.DrawEffectBlocksCheckBox.Checked;
			this.EffectPictureBox.Invalidate();
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x0000DFEE File Offset: 0x0000C1EE
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x0000DFF8 File Offset: 0x0000C1F8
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

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x0000E04B File Offset: 0x0000C24B
		public string SaveFileDialogFilter
		{
			get
			{
				return this._SaveFileDialogFilter;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x0000E053 File Offset: 0x0000C253
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x0000E05B File Offset: 0x0000C25B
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

		// Token: 0x060000D8 RID: 216 RVA: 0x0000E064 File Offset: 0x0000C264
		public void Save()
		{
			this._DAT.Save(this._SaveFilename);
			this._ChangesSinceLastSave = false;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000E080 File Offset: 0x0000C280
		void IDisposable.Dispose()
		{
			if (this.ThreadLoadedImage != null)
			{
				this.ThreadLoadedImage.Dispose();
				this.ThreadLoadedImage = null;
			}
			if (this.CachedPose != null)
			{
				this.CachedPose.Dispose();
				this.CachedPose = null;
			}
			if (this.CachedEffect != null)
			{
				this.CachedEffect.Dispose();
				this.CachedEffect = null;
			}
			if (this._DAT != null)
			{
				this._DAT.Dispose();
				this._DAT = null;
			}
			GC.Collect();
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000E0FC File Offset: 0x0000C2FC
		private void SpriteSheetNameListBox_MouseDown(object sender, MouseEventArgs e)
		{
			MouseButtons button = e.Button;
			if (button != MouseButtons.Right)
			{
				return;
			}
			int num = this.SpriteSheetNameListBox.IndexFromPoint(e.Location);
			if (num != -1)
			{
				this.SpriteSheetNameListBox.SelectedIndex = num;
			}
		}

		// Token: 0x04000055 RID: 85
		private IContainer components;

		// Token: 0x04000056 RID: 86
		private TabControl tabControl1;

		// Token: 0x04000057 RID: 87
		private TabPage CharStructTabPage;

		// Token: 0x04000058 RID: 88
		private TabPage EffectsTabPage;

		// Token: 0x04000059 RID: 89
		public PictureBox PosePictureBox;

		// Token: 0x0400005A RID: 90
		public ListBox PoseNameListBox;

		// Token: 0x0400005B RID: 91
		public PictureBox EffectPictureBox;

		// Token: 0x0400005C RID: 92
		public ListBox EffectNameListBox;

		// Token: 0x0400005D RID: 93
		private TabPage StringsTabPage;

		// Token: 0x0400005E RID: 94
		private ListBox StringsListBox;

		// Token: 0x0400005F RID: 95
		private SplitContainer splitContainer1;

		// Token: 0x04000060 RID: 96
		private PictureBox SpriteSheetPictureBox;

		// Token: 0x04000061 RID: 97
		public ListBox SpriteSheetNameListBox;

		// Token: 0x04000062 RID: 98
		private Panel EffectPanel;

		// Token: 0x04000063 RID: 99
		private GroupBox groupBox1;

		// Token: 0x04000064 RID: 100
		private Button BodyPartNudgeDownButton;

		// Token: 0x04000065 RID: 101
		private Button BodyPartNudgeUpButton;

		// Token: 0x04000066 RID: 102
		private Button BodyPartNudgeRightButton;

		// Token: 0x04000067 RID: 103
		private Button BodyPartNudgeLeftButton;

		// Token: 0x04000068 RID: 104
		private GroupBox groupBox2;

		// Token: 0x04000069 RID: 105
		private RotatePartKnobWithButtons rotatePartKnobWithButtons1;

		// Token: 0x0400006A RID: 106
		private GroupBox groupBox3;

		// Token: 0x0400006B RID: 107
		private CheckBox HorizontalFlipCheckBox;

		// Token: 0x0400006C RID: 108
		private NumericUpDown HorizontalScaleNumUpDown;

		// Token: 0x0400006D RID: 109
		private CheckBox VerticalFlipCheckBox;

		// Token: 0x0400006E RID: 110
		private NumericUpDown VerticalScaleNumUpDown;

		// Token: 0x0400006F RID: 111
		private GroupBox groupBox6;

		// Token: 0x04000070 RID: 112
		private GroupBox groupBox5;

		// Token: 0x04000071 RID: 113
		private ContextMenuStrip BodyPartMenu;

		// Token: 0x04000072 RID: 114
		private ToolStripMenuItem addNewBodyPartToolStripMenuItem;

		// Token: 0x04000073 RID: 115
		private ToolStripMenuItem removeSelectedBodyPartToolStripMenuItem;

		// Token: 0x04000074 RID: 116
		private ToolStripSeparator toolStripSeparator1;

		// Token: 0x04000075 RID: 117
		private ContextMenuStrip SpriteSheetMenu;

		// Token: 0x04000076 RID: 118
		private ToolStripMenuItem addNewToolStripMenuItem;

		// Token: 0x04000077 RID: 119
		private ToolStripMenuItem removeSelectedToolStripMenuItem;

		// Token: 0x04000078 RID: 120
		private OpenFileDialog openFileDialog1;

		// Token: 0x04000079 RID: 121
		private Button NudgeSrcPartDownButton;

		// Token: 0x0400007A RID: 122
		private Button NudgeSrcPartLeftButton;

		// Token: 0x0400007B RID: 123
		private Button NudgeSrcPartUpButton;

		// Token: 0x0400007C RID: 124
		private Button NudgeSrcPartRightButton;

		// Token: 0x0400007D RID: 125
		private Label label2;

		// Token: 0x0400007E RID: 126
		private Label label1;

		// Token: 0x0400007F RID: 127
		private NumericUpDown XScaleSrcPartNumUpDown;

		// Token: 0x04000080 RID: 128
		private NumericUpDown YScaleSrcPartNumUpDown;

		// Token: 0x04000081 RID: 129
		private ContextMenuStrip LayerDropDownMenu;

		// Token: 0x04000082 RID: 130
		private ToolStripMenuItem pushBackToolStripMenuItem;

		// Token: 0x04000083 RID: 131
		private ToolStripMenuItem pullForwardToolStripMenuItem;

		// Token: 0x04000084 RID: 132
		private ToolStripMenuItem setToToolStripMenuItem;

		// Token: 0x04000085 RID: 133
		private ContextMenuStrip PartContextMenu;

		// Token: 0x04000086 RID: 134
		private ToolStripMenuItem changeColorToolStripMenuItem;

		// Token: 0x04000087 RID: 135
		private ToolStripMenuItem layerToolStripMenuItem1;

		// Token: 0x04000088 RID: 136
		private ToolStripMenuItem sendToBackToolStripMenuItem;

		// Token: 0x04000089 RID: 137
		private ToolStripMenuItem sendToFrontToolStripMenuItem;

		// Token: 0x0400008A RID: 138
		private ToolStripSeparator toolStripMenuItem1;

		// Token: 0x0400008B RID: 139
		private ToolStripMenuItem setOriginToolStripMenuItem;

		// Token: 0x0400008C RID: 140
		private System.Windows.Forms.Timer PoseScrollTimer;

		// Token: 0x0400008D RID: 141
		private ContextMenuStrip PoseMenu;

		// Token: 0x0400008E RID: 142
		private ToolStripMenuItem addNewPoseToolStripMenuItem;

		// Token: 0x0400008F RID: 143
		private ToolStripMenuItem removePoseToolStripMenuItem;

		// Token: 0x04000090 RID: 144
		private ToolStripMenuItem renamePoseToolStripMenuItem;

		// Token: 0x04000091 RID: 145
		private ToolStripSeparator toolStripMenuItem2;

		// Token: 0x04000092 RID: 146
		private ToolStripMenuItem changeSelectedSpriteSheetToolStripMenuItem;

		// Token: 0x04000093 RID: 147
		private ToolTip feedbackTooltip;

		// Token: 0x04000094 RID: 148
		private ToolStripMenuItem saveSelectedSpriteSheetAsToolStripMenuItem;

		// Token: 0x04000095 RID: 149
		private SaveFileDialog saveFileDialog1;

		// Token: 0x04000096 RID: 150
		private ToolStripMenuItem savePoseAsImageToolStripMenuItem;

		// Token: 0x04000097 RID: 151
		private ToolStripSeparator toolStripMenuItem3;

		// Token: 0x04000098 RID: 152
		private ToolStripMenuItem copyToolStripMenuItem;

		// Token: 0x04000099 RID: 153
		private ToolStripMenuItem pasteToolStripMenuItem;

		// Token: 0x0400009A RID: 154
		private ToolStripMenuItem copyBodyPartToolStripMenuItem;

		// Token: 0x0400009B RID: 155
		private ToolStripMenuItem pasteBodyPartToolStripMenuItem;

		// Token: 0x0400009C RID: 156
		private ContextMenuStrip EffectContextMenu;

		// Token: 0x0400009D RID: 157
		private ToolStripMenuItem changeEffectGraphicToolStripMenuItem;

		// Token: 0x0400009E RID: 158
		private ToolStripMenuItem calculateEffectBlocksToolStripMenuItem;

		// Token: 0x0400009F RID: 159
		private ToolStripMenuItem changeSpriteSheetToolStripMenuItem1;

		// Token: 0x040000A0 RID: 160
		private System.Windows.Forms.Timer EffectScrollTimer;

		// Token: 0x040000A1 RID: 161
		private NumericUpDown PoseIndexNumUpDown;

		// Token: 0x040000A2 RID: 162
		private Button DecreasePoseIndexButton;

		// Token: 0x040000A3 RID: 163
		private Button IncreasePoseIndexButton;

		// Token: 0x040000A4 RID: 164
		private Button IncreaseEffectIndexButton;

		// Token: 0x040000A5 RID: 165
		private Button DecreaseEffectIndexButton;

		// Token: 0x040000A6 RID: 166
		private NumericUpDown EffectIndexNumUpDown;

		// Token: 0x040000A7 RID: 167
		private ToolStripSeparator toolStripMenuItem5;

		// Token: 0x040000A8 RID: 168
		private ContextMenuStrip EffectMenu;

		// Token: 0x040000A9 RID: 169
		private ToolStripMenuItem addNewEffectToolStripMenuItem;

		// Token: 0x040000AA RID: 170
		private ToolStripMenuItem removeSelectedEffectToolStripMenuItem;

		// Token: 0x040000AB RID: 171
		private ToolStripMenuItem changeSelectedEffectToolStripMenuItem;

		// Token: 0x040000AC RID: 172
		private ToolStripSeparator toolStripMenuItem6;

		// Token: 0x040000AD RID: 173
		private ToolStripMenuItem renameSelectedEffectToolStripMenuItem;

		// Token: 0x040000AE RID: 174
		private ToolStripMenuItem saveSelectedEffectAsToolStripMenuItem;

		// Token: 0x040000AF RID: 175
		private ToolStripSeparator toolStripMenuItem7;

		// Token: 0x040000B0 RID: 176
		private ToolStripMenuItem setSelectedEffectBasePointToolStripMenuItem;

		// Token: 0x040000B1 RID: 177
		private CheckBox DrawEffectBasePointCheckBox;

		// Token: 0x040000B2 RID: 178
		private CheckBox DrawEffectBlocksCheckBox;

		// Token: 0x040000B3 RID: 179
		private CheckBox DrawPoseBasePointCheckBox;

		// Token: 0x040000B4 RID: 180
		private ToolStripSeparator toolStripMenuItem8;

		// Token: 0x040000B5 RID: 181
		private ToolStripMenuItem enableAllBlocksToolStripMenuItem;

		// Token: 0x040000B6 RID: 182
		private ToolStripMenuItem disableAllBlocksToolStripMenuItem;

		// Token: 0x040000B7 RID: 183
		private ToolStripMenuItem changeSelectedPoseBasePointToolStripMenuItem;

		// Token: 0x040000B8 RID: 184
		private Button RemoveCurrentPoseButton;

		// Token: 0x040000B9 RID: 185
		private Button AddNewPoseButton;

		// Token: 0x040000BA RID: 186
		private Button RemoveCurrentEffectButton;

		// Token: 0x040000BB RID: 187
		private Button AddNewEffectButton;

		// Token: 0x040000BC RID: 188
		private static readonly string OpenImageFilter = "Image Files|*.jpg;*.png;*.bmp;*.gif;*.exif;*.tiff";

		// Token: 0x040000BD RID: 189
		private static readonly string SaveImageFilter = "PNG files|*.png|GIF files|*.gif|Bitmap files|*.bmp|Jpeg files|*.jpg|EXIF files|*.exif|TIFF files|*.tiff";

		// Token: 0x040000BE RID: 190
		private static readonly Point DefaultPoseViewOffset = new Point(200, 200);

		// Token: 0x040000BF RID: 191
		private static readonly Point DefaultSpriteSheetViewOffset = Point.Empty;

		// Token: 0x040000C0 RID: 192
		private static readonly Point DefaultEffectViewOffset = new Point(100, 100);

		// Token: 0x040000C1 RID: 193
		private static readonly float ZoomSpeed = 0.1f;

		// Token: 0x040000C2 RID: 194
		private static readonly Color BoxColor = Color.MediumAquamarine;

		// Token: 0x040000C3 RID: 195
		private static readonly Color HiliteColor = Color.Blue;

		// Token: 0x040000C4 RID: 196
		private static readonly Color SelectColor = Color.Crimson;

		// Token: 0x040000C5 RID: 197
		private static readonly Color EffectBlockColor = Color.FromArgb(50, Color.Lime);

		// Token: 0x040000C6 RID: 198
		private static readonly Color EffectCursorBlockColor = Color.FromArgb(200, Color.Lime);

		// Token: 0x040000C7 RID: 199
		private ResourceManager LocRM = new ResourceManager("PACNyx_.UIStrings", typeof(MainForm).Assembly);

		// Token: 0x040000C8 RID: 200
		private bool _ChangesSinceLastSave;

		// Token: 0x040000C9 RID: 201
		public string _SaveFileDialogFilter = "DAT Files|*.dat";

		// Token: 0x040000CA RID: 202
		private string _SaveFilename = string.Empty;

		// Token: 0x040000CB RID: 203
		private MenuInfo[] _ToolStripMenus;

		// Token: 0x040000CC RID: 204
		private DAT _DAT;

		// Token: 0x040000CD RID: 205
		private DATBodyPart _SelectedPart;

		// Token: 0x040000CE RID: 206
		private bool _LMouseIsDown;

		// Token: 0x040000CF RID: 207
		private bool _RMouseIsDown;

		// Token: 0x040000D0 RID: 208
		private bool _LMouseMoved;

		// Token: 0x040000D1 RID: 209
		private bool _RMouseMoved;

		// Token: 0x040000D2 RID: 210
		private Point _MovePartLastMousePos;

		// Token: 0x040000D3 RID: 211
		private Point _PanLastMousePos;

		// Token: 0x040000D4 RID: 212
		private bool ValidDrag;

		// Token: 0x040000D5 RID: 213
		private string ThreadLoadingFilename = string.Empty;

		// Token: 0x040000D6 RID: 214
		private Thread LoadImageThread;

		// Token: 0x040000D7 RID: 215
		private Bitmap ThreadLoadedImage;

		// Token: 0x040000D8 RID: 216
		private int DraggingIndex = -1;

		// Token: 0x040000D9 RID: 217
		private int DroppingIndex = -1;

		// Token: 0x040000DA RID: 218
		private Point ListBoxDragStart = Point.Empty;

		// Token: 0x040000DB RID: 219
		private bool? ListScrollUp = null;

		// Token: 0x040000DC RID: 220
		private Point SpriteSheetViewOffset = DATView.DefaultSpriteSheetViewOffset;

		// Token: 0x040000DD RID: 221
		private float SpriteSheetViewZoom = 1f;

		// Token: 0x040000DE RID: 222
		private List<DATBodyPart> HiliteParts = new List<DATBodyPart>();

		// Token: 0x040000DF RID: 223
		private bool DrawPoseBasePoint = true;

		// Token: 0x040000E0 RID: 224
		private Point PoseViewOffset = DATView.DefaultPoseViewOffset;

		// Token: 0x040000E1 RID: 225
		private float PoseViewZoom = 1f;

		// Token: 0x040000E2 RID: 226
		private Point CurrentPoseOffset = Point.Empty;

		// Token: 0x040000E3 RID: 227
		private bool CachedPoseValid;

		// Token: 0x040000E4 RID: 228
		private Image CachedPose;

		// Token: 0x040000E5 RID: 229
		private bool LayerMenuItemPressed;

		// Token: 0x040000E6 RID: 230
		private DATBodyPart CopiedBodyPart;

		// Token: 0x040000E7 RID: 231
		private bool UpdatingPoseControls;

		// Token: 0x040000E8 RID: 232
		private bool DrawEffectBasePoint = true;

		// Token: 0x040000E9 RID: 233
		private bool DrawEffectBlocks = true;

		// Token: 0x040000EA RID: 234
		private Point EffectViewOffset = DATView.DefaultEffectViewOffset;

		// Token: 0x040000EB RID: 235
		private float EffectViewZoom = 1f;

		// Token: 0x040000EC RID: 236
		private bool Enabling = true;

		// Token: 0x040000ED RID: 237
		private bool CachedEffectValid;

		// Token: 0x040000EE RID: 238
		private Image CachedEffect;

		// Token: 0x040000EF RID: 239
		private bool UpdatingEffectControls;
	}
}
