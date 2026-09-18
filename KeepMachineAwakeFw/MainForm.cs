using System.Runtime.InteropServices;

namespace KeepMachineAwakeFw;

public partial class MainForm : Form
{
    private readonly Settings _settings;
    private readonly AppState _appState;

    public MainForm(Settings settings)
    {
        InitializeComponent();
        _settings = settings;
        _appState = new();
    }

    private void TrayIconExit_Click(object sender, EventArgs e) => Close();

    private void MainForm_Load(object sender, EventArgs e)
    {
        Hide();
        _appState.SetActive(this, _settings.Active);
    }

    private class AppState
    {
        private readonly Dictionary<bool, Icon> _trayIcons = new()
        {
            [true] = new(Path.Combine("resources", "eyes-outlined-open.ico")),
            [false] = new(Path.Combine("resources", "eyes-outlined-closed.ico")),
        };

        private bool Active { get; set; }

        public void SetActive(MainForm mainForm, bool state)
        {
            Active = state;
            mainForm.TrayIcon.Icon = _trayIcons[Active];
            mainForm.TrayIconActive.Checked = Active;
            mainForm.TrayIcon.Text = $"Keep awake: {(Active ? "ON" : "OFF")}";
            var threadState = EXECUTION_STATE.ES_CONTINUOUS;
            if (Active)
            {
                threadState |= EXECUTION_STATE.ES_SYSTEM_REQUIRED | EXECUTION_STATE.ES_DISPLAY_REQUIRED;
            }
            SetThreadExecutionState(threadState);
        }

        public void Switch(MainForm mainForm) => SetActive(mainForm, !Active);

        [DllImport("KERNEL32.dll", ExactSpelling = true)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        private static extern EXECUTION_STATE SetThreadExecutionState(EXECUTION_STATE esFlags);

        [Flags]
        private enum EXECUTION_STATE : uint
        {
            ES_AWAYMODE_REQUIRED = 0x00000040,
            ES_CONTINUOUS = 0x80000000,
            ES_DISPLAY_REQUIRED = 0x00000002,
            ES_SYSTEM_REQUIRED = 0x00000001,
            ES_USER_PRESENT = 0x00000004,
        }
    }

    private void TrayIconActive_Click(object sender, EventArgs e) => _appState.Switch(this);

    private void TrayIcon_DoubleClick(object sender, EventArgs e)
    {
        var mouseEventArgs = (MouseEventArgs) e;
        if (mouseEventArgs.Button != MouseButtons.Left)
        {
            return;
        }
        _appState.Switch(this);
    }
}
