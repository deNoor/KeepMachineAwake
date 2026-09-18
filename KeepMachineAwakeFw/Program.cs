namespace KeepMachineAwakeFw;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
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
            Application.Run(new MainForm(Settings.Parse(args)));
        }
        finally
        {
            singleInstanceMutex.ReleaseMutex();
        }
    }
}

public record Settings
{
    private Settings()
    {
    }

    public bool Active { get; private set; }

    public static Settings Parse(ICollection<string> mainArgs)
    {
        mainArgs = mainArgs.ToHashSet(StringComparer.OrdinalIgnoreCase);
        return new() { Active = !mainArgs.Contains("--inactive"), };
    }
}
