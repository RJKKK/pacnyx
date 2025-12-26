namespace PACNyx_
{
	// Token: 0x02000014 RID: 20
	public partial class LayerInputForm : global::System.Windows.Forms.Form
	{
		// Token: 0x0600014B RID: 331 RVA: 0x00010A97 File Offset: 0x0000EC97
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00010AB8 File Offset: 0x0000ECB8
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::PACNyx_.LayerInputForm));
			this.OK = new global::System.Windows.Forms.Button();
			this.Cancel = new global::System.Windows.Forms.Button();
			this.LayerNumberNumUpDown = new global::System.Windows.Forms.NumericUpDown();
			this.label1 = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.LayerNumberNumUpDown).BeginInit();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(this.OK, "OK");
			this.OK.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.OK.Name = "OK";
			this.OK.UseVisualStyleBackColor = true;
			componentResourceManager.ApplyResources(this.Cancel, "Cancel");
			this.Cancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.Cancel.Name = "Cancel";
			this.Cancel.UseVisualStyleBackColor = true;
			componentResourceManager.ApplyResources(this.LayerNumberNumUpDown, "LayerNumberNumUpDown");
			global::System.Windows.Forms.NumericUpDown layerNumberNumUpDown = this.LayerNumberNumUpDown;
			int[] array = new int[4];
			array[0] = 1000;
			layerNumberNumUpDown.Maximum = new decimal(array);
			this.LayerNumberNumUpDown.Name = "LayerNumberNumUpDown";
			componentResourceManager.ApplyResources(this.label1, "label1");
			this.label1.Name = "label1";
			base.AcceptButton = this.OK;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.Cancel;
			base.Controls.Add(this.label1);
			base.Controls.Add(this.LayerNumberNumUpDown);
			base.Controls.Add(this.Cancel);
			base.Controls.Add(this.OK);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "LayerInputForm";
			base.ShowInTaskbar = false;
			((global::System.ComponentModel.ISupportInitialize)this.LayerNumberNumUpDown).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400013A RID: 314
		private global::System.ComponentModel.IContainer components;

		// Token: 0x0400013B RID: 315
		private global::System.Windows.Forms.Button OK;

		// Token: 0x0400013C RID: 316
		private global::System.Windows.Forms.Button Cancel;

		// Token: 0x0400013D RID: 317
		public global::System.Windows.Forms.NumericUpDown LayerNumberNumUpDown;

		// Token: 0x0400013E RID: 318
		private global::System.Windows.Forms.Label label1;
	}
}
