using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PACNyx_
{
	// Token: 0x02000018 RID: 24
	public class RotatePartKnobWithButtons : UserControl
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00012C4B File Offset: 0x00010E4B
		// (set) Token: 0x0600017C RID: 380 RVA: 0x00012C58 File Offset: 0x00010E58
		public int Value
		{
			get
			{
				return this.RotationTrackBar.Value;
			}
			set
			{
				this.RotationTrackBar.Value = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00012C66 File Offset: 0x00010E66
		// (set) Token: 0x0600017E RID: 382 RVA: 0x00012C6E File Offset: 0x00010E6E
		public new bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
				base.Enabled = value;
				this.RotationTrackBar.Enabled = value;
				this.RotateLeftButton.Enabled = value;
				this.RotateRightButton.Enabled = value;
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600017F RID: 383 RVA: 0x00012C9B File Offset: 0x00010E9B
		// (remove) Token: 0x06000180 RID: 384 RVA: 0x00012CAE File Offset: 0x00010EAE
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public event EventHandler ValueChanged
		{
			add
			{
				base.Events.AddHandler(RotatePartKnobWithButtons.EVENT_VALUECHANGED, value);
			}
			remove
			{
				base.Events.RemoveHandler(RotatePartKnobWithButtons.EVENT_VALUECHANGED, value);
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00012CC4 File Offset: 0x00010EC4
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void OnValueChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[RotatePartKnobWithButtons.EVENT_VALUECHANGED] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00012CF2 File Offset: 0x00010EF2
		public RotatePartKnobWithButtons()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00012D00 File Offset: 0x00010F00
		private void RotatePartKnobWithButtons_Paint(object sender, PaintEventArgs e)
		{
			FontFamily family = new FontFamily("WingDings");
			Font font = new Font(family, 24.5f);
			string text = "é";
			SizeF sizeF = e.Graphics.MeasureString(text, font);
			Matrix matrix = new Matrix();
			matrix.Translate((float)(base.Width / 2) - sizeF.Width / 2f, (float)base.Height - sizeF.Height);
			matrix.Translate(sizeF.Width / 2f, sizeF.Height / 2f);
			matrix.Rotate((float)this.RotationTrackBar.Value);
			matrix.Translate(-sizeF.Width / 2f, -sizeF.Height / 2f);
			e.Graphics.Transform = matrix;
			e.Graphics.DrawString(text, font, Brushes.Black, new Point(0, 0));
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00012DEE File Offset: 0x00010FEE
		private void RotationTrackBar_ValueChanged(object sender, EventArgs e)
		{
			base.Invalidate();
			this.OnValueChanged(e);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00012DFD File Offset: 0x00010FFD
		private void RotateLeftButton_Click(object sender, EventArgs e)
		{
			this.RotationTrackBar.Value--;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00012E12 File Offset: 0x00011012
		private void RotateRightButton_Click(object sender, EventArgs e)
		{
			this.RotationTrackBar.Value++;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00012E27 File Offset: 0x00011027
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00012E48 File Offset: 0x00011048
		private void InitializeComponent()
		{
			this.RotateLeftButton = new Button();
			this.RotateRightButton = new Button();
			this.RotationTrackBar = new TrackBar();
			((ISupportInitialize)this.RotationTrackBar).BeginInit();
			base.SuspendLayout();
			this.RotateLeftButton.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.RotateLeftButton.FlatStyle = FlatStyle.Flat;
			this.RotateLeftButton.Font = new Font("Wingdings", 12.25f, FontStyle.Regular, GraphicsUnit.Point, 2);
			this.RotateLeftButton.Location = new Point(3, 31);
			this.RotateLeftButton.Name = "RotateLeftButton";
			this.RotateLeftButton.Size = new Size(28, 32);
			this.RotateLeftButton.TabIndex = 1;
			this.RotateLeftButton.Text = "É";
			this.RotateLeftButton.UseVisualStyleBackColor = true;
			this.RotateLeftButton.Click += this.RotateLeftButton_Click;
			this.RotateRightButton.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.RotateRightButton.FlatStyle = FlatStyle.Flat;
			this.RotateRightButton.Font = new Font("Wingdings", 12.25f, FontStyle.Regular, GraphicsUnit.Point, 2);
			this.RotateRightButton.Location = new Point(84, 31);
			this.RotateRightButton.Name = "RotateRightButton";
			this.RotateRightButton.Size = new Size(28, 32);
			this.RotateRightButton.TabIndex = 2;
			this.RotateRightButton.Text = "Ê";
			this.RotateRightButton.UseVisualStyleBackColor = true;
			this.RotateRightButton.Click += this.RotateRightButton_Click;
			this.RotationTrackBar.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.RotationTrackBar.AutoSize = false;
			this.RotationTrackBar.Location = new Point(3, 3);
			this.RotationTrackBar.Maximum = 360;
			this.RotationTrackBar.Minimum = -360;
			this.RotationTrackBar.Name = "RotationTrackBar";
			this.RotationTrackBar.Size = new Size(109, 27);
			this.RotationTrackBar.TabIndex = 0;
			this.RotationTrackBar.TickStyle = TickStyle.None;
			this.RotationTrackBar.ValueChanged += this.RotationTrackBar_ValueChanged;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.RotationTrackBar);
			base.Controls.Add(this.RotateRightButton);
			base.Controls.Add(this.RotateLeftButton);
			base.Name = "RotatePartKnobWithButtons";
			base.Size = new Size(115, 66);
			base.Paint += this.RotatePartKnobWithButtons_Paint;
			((ISupportInitialize)this.RotationTrackBar).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0400016D RID: 365
		private static readonly object EVENT_VALUECHANGED = new object();

		// Token: 0x0400016E RID: 366
		private IContainer components;

		// Token: 0x0400016F RID: 367
		private Button RotateLeftButton;

		// Token: 0x04000170 RID: 368
		private Button RotateRightButton;

		// Token: 0x04000171 RID: 369
		private TrackBar RotationTrackBar;
	}
}
