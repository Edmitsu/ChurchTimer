namespace ChurchTimer;

public class DisplayForm : Form
{
    private Label lblTime;

    public DisplayForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.lblTime = new Label();
        this.SuspendLayout();
        // 
        // lblTime
        // 
        this.lblTime.Dock = DockStyle.Fill;
        this.lblTime.BackColor = Color.Black;
        this.lblTime.ForeColor = Color.White;
        this.lblTime.Font = new Font("Segoe UI", 200F, FontStyle.Bold, GraphicsUnit.Point); // Start big, resize later?
        this.lblTime.TextAlign = ContentAlignment.MiddleCenter;
        this.lblTime.Text = "00:00";
        this.lblTime.Name = "lblTime";
        // 
        // DisplayForm
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.Black;
        this.ClientSize = new Size(800, 450);
        this.Controls.Add(this.lblTime);
        this.FormBorderStyle = FormBorderStyle.None;
        this.WindowState = FormWindowState.Maximized;
        this.Name = "DisplayForm";
        this.Text = "ChurchTimer Display";
        this.ResumeLayout(false);
    }

    public void UpdateTime(string timeText)
    {
        if (lblTime.Text != timeText)
        {
            lblTime.Text = timeText;
        }
    }

    public void UpdateColor(Color color)
    {
        if (lblTime.ForeColor != color)
        {
            lblTime.ForeColor = color;
        }
    }
}
