using System;
using System.Threading;
using System.Windows.Forms;

namespace KeepMachineAwakeFw;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        using var singleInstanceMutex = new Mutex(true, "67aebf76-44fd-430d-93cb-2aab0eed88e5", out var createdNew);
        if (!createdNew)
        {
            return;
        }
        try
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
        finally
        {
            singleInstanceMutex.ReleaseMutex();
        }
    }
}
