using Windows.Win32;
using Windows.Win32.System.Power;

namespace KeepMachineAwake;

public sealed partial class MainForm : Form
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
            [true] = Properties.Resources.eyes_open,
            [false] = Properties.Resources.eyes_closed,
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
            PInvoke.SetThreadExecutionState(threadState);
        }

        public void Switch(MainForm mainForm) => SetActive(mainForm, !Active);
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
