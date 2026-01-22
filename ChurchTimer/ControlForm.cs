namespace ChurchTimer;

public class ControlForm : Form
{
    private Label lblMinutes;
    private Label lblSeconds;
    private NumericUpDown numMinutes;
    private NumericUpDown numSeconds;
    private Button btnStart;
    private Button btnPause;
    private Button btnReset;
    private Label lblPreview;
    private ComboBox cboScreens;
    private Button btnShowDisplay;
    private GroupBox grpControls;
    private GroupBox grpDisplay;

    private System.Windows.Forms.Timer uiRefreshTimer;
    private TimerLogic logic;
    private DisplayForm? displayForm;

    public ControlForm()
    {
        InitializeComponent();
        InitializeLogic();
        LoadScreens();
    }

    private void InitializeLogic()
    {
        logic = new TimerLogic();
        logic.OnTimeChanged += Logic_OnTimeChanged;
        logic.OnStateChanged += Logic_OnStateChanged;

        uiRefreshTimer = new System.Windows.Forms.Timer();
        uiRefreshTimer.Interval = 1000;
        uiRefreshTimer.Tick += UiRefreshTimer_Tick;
        uiRefreshTimer.Start(); // Timer is always running to tick the logic
    }

    private void UiRefreshTimer_Tick(object? sender, EventArgs e)
    {
        // Drive the logic tick only if logic state is running
        // Actually, logic.Tick() should be called every second if running.
        // Better pattern: ControlForm owns the "Pulse".
        logic.Tick();
    }

    private void Logic_OnTimeChanged()
    {
        UpdateDisplay();
    }

    private void Logic_OnStateChanged()
    {
        UpdateButtons();
    }

    private void UpdateDisplay()
    {
        string timeStr = logic.GetFormattedTime();
        Color color = logic.CurrentTimeInSeconds > 0 ? Color.White : Color.Red;

        // Update local preview
        lblPreview.Text = timeStr;
        lblPreview.ForeColor = (logic.CurrentTimeInSeconds > 0) ? Color.Black : Color.Red;

        // Update external display if open
        if (displayForm != null && !displayForm.IsDisposed)
        {
            displayForm.UpdateTime(timeStr);
            displayForm.UpdateColor(color);
        }
    }

    private void UpdateButtons()
    {
        btnStart.Enabled = logic.State != TimerState.Running;
        btnPause.Enabled = logic.State == TimerState.Running;
        btnReset.Enabled = true; // Always allow reset
        
        // Disable inputs while running
        numMinutes.Enabled = logic.State == TimerState.Stopped;
        numSeconds.Enabled = logic.State == TimerState.Stopped;
    }

    private void LoadScreens()
    {
        cboScreens.Items.Clear();
        for (int i = 0; i < Screen.AllScreens.Length; i++)
        {
            Screen s = Screen.AllScreens[i];
            cboScreens.Items.Add($"Monitor {i + 1} ({s.Bounds.Width}x{s.Bounds.Height}) {(s.Primary ? "[Main]" : "")}");
        }
        if (cboScreens.Items.Count > 0) 
            cboScreens.SelectedIndex = cboScreens.Items.Count > 1 ? 1 : 0; // Default to secondary if exists
    }

    private void InitializeComponent()
    {
        this.Text = "ChurchTimer - Controle";
        this.Size = new Size(400, 350);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;

        grpControls = new GroupBox() { Text = "Timer Control", Location = new Point(10, 10), Size = new Size(360, 150) };
        this.Controls.Add(grpControls);

        lblMinutes = new Label() { Text = "Min:", Location = new Point(20, 30), AutoSize = true };
        numMinutes = new NumericUpDown() { Location = new Point(60, 28), Width = 60, Maximum = 999, Value = 10 }; // Default 10 min
        
        lblSeconds = new Label() { Text = "Seg:", Location = new Point(130, 30), AutoSize = true };
        numSeconds = new NumericUpDown() { Location = new Point(170, 28), Width = 60, Maximum = 59 };

        btnStart = new Button() { Text = "Iniciar", Location = new Point(20, 70), Width = 80, Height = 40, BackColor = Color.LightGreen };
        btnPause = new Button() { Text = "Pausar", Location = new Point(110, 70), Width = 80, Height = 40, BackColor = Color.LightYellow, Enabled = false };
        btnReset = new Button() { Text = "Resetar", Location = new Point(200, 70), Width = 80, Height = 40, BackColor = Color.LightCoral };

        lblPreview = new Label() { Text = "00:00", Location = new Point(240, 20), Font = new Font("Arial", 20, FontStyle.Bold), AutoSize = true };

        grpControls.Controls.AddRange(new Control[] { lblMinutes, numMinutes, lblSeconds, numSeconds, btnStart, btnPause, btnReset, lblPreview });

        grpDisplay = new GroupBox() { Text = "Display Remoto", Location = new Point(10, 170), Size = new Size(360, 100) };
        this.Controls.Add(grpDisplay);

        cboScreens = new ComboBox() { Location = new Point(20, 30), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
        btnShowDisplay = new Button() { Text = "Abrir Tela", Location = new Point(230, 29), Width = 100 };

        grpDisplay.Controls.Add(cboScreens);
        grpDisplay.Controls.Add(btnShowDisplay);

        // Events
        btnStart.Click += (s, e) => 
        {
            // If stopped, take value from inputs. If paused, resume.
            if (logic.State == TimerState.Stopped)
            {
                logic.SetTime((int)numMinutes.Value, (int)numSeconds.Value);
            }
            logic.Start();
        };

        btnPause.Click += (s, e) => logic.Pause();
        
        btnReset.Click += (s, e) => 
        {
            logic.SetTime((int)numMinutes.Value, (int)numSeconds.Value); // Reset to current inputs
            logic.Reset();
        };

        btnShowDisplay.Click += (s, e) => ToggleDisplay();
    }

    private void ToggleDisplay()
    {
        if (displayForm == null || displayForm.IsDisposed)
        {
            displayForm = new DisplayForm();
            
            // Screen positioning
            if (cboScreens.SelectedIndex >= 0 && cboScreens.SelectedIndex < Screen.AllScreens.Length)
            {
                Screen targetScreen = Screen.AllScreens[cboScreens.SelectedIndex];
                displayForm.StartPosition = FormStartPosition.Manual;
                displayForm.Location = targetScreen.Bounds.Location;
            }

            displayForm.Show();
            btnShowDisplay.Text = "Fechar Tela";
            UpdateDisplay(); // Force refresh
        }
        else
        {
             displayForm.Close();
             displayForm = null;
             btnShowDisplay.Text = "Abrir Tela";
        }
    }
}
