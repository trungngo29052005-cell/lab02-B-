using System;
using System.Windows.Forms;

namespace Lab02_02
{
	internal static class Program
	{
		[STAThread]
		static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new frmQLSV());
		}
	}
}