using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace PACNyx_
{
	// Token: 0x02000013 RID: 19
	internal static class Program
	{
		// Token: 0x0600014A RID: 330 RVA: 0x00010A62 File Offset: 0x0000EC62
		[STAThread]
		private static void Main()
		{
			Thread.CurrentThread.CurrentUICulture = CultureInfo.CurrentUICulture;
			Thread.CurrentThread.CurrentCulture = CultureInfo.CurrentCulture;
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new MainForm());
		}
	}
}
