using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartGymManagementSystem
{
    public partial class SplashScreenForm : Form
    {
        private Timer timer;
        private int progress = 0;
        private Label lblPercentage;

        public SplashScreenForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(10, 10, 10);
            this.Size = new Size(800, 500);
            this.ShowInTaskbar = false;
            this.TopMost = true;

            CreateUI();
            StartLoading();
        }

        private void CreateUI()
        {
            // Main Panel
            Panel mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = Color.FromArgb(10, 10, 10);

            // Logo/Icon
            Label lblIcon = new Label();
            lblIcon.Text = "🏋️";
            lblIcon.Font = new Font("Segoe UI", 80F);
            lblIcon.ForeColor = Color.FromArgb(220, 50, 50);
            lblIcon.Location = new Point(350, 100);
            lblIcon.Size = new Size(100, 100);
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;
            mainPanel.Controls.Add(lblIcon);

            // Main Title
            Label lblTitle = new Label();
            lblTitle.Text = "SMART GYM";
            lblTitle.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 220);
            lblTitle.Size = new Size(800, 60);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            mainPanel.Controls.Add(lblTitle);

            // Subtitle
            Label lblSubtitle = new Label();
            lblSubtitle.Text = "Management System";
            lblSubtitle.Font = new Font("Segoe UI", 14F);
            lblSubtitle.ForeColor = Color.FromArgb(150, 150, 150);
            lblSubtitle.Location = new Point(0, 280);
            lblSubtitle.Size = new Size(800, 30);
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            mainPanel.Controls.Add(lblSubtitle);

            // Progress Bar Container
            Panel progressContainer = new Panel();
            progressContainer.BackColor = Color.FromArgb(30, 30, 30);
            progressContainer.Size = new Size(400, 2);
            progressContainer.Location = new Point(200, 350);
            mainPanel.Controls.Add(progressContainer);

            // Progress Fill
            progressFill = new Panel();
            progressFill.BackColor = Color.FromArgb(220, 50, 50);
            progressFill.Size = new Size(0, 2);
            progressFill.Location = new Point(0, 0);
            progressContainer.Controls.Add(progressFill);

            // Percentage
            lblPercentage = new Label();
            lblPercentage.Text = "0%";
            lblPercentage.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPercentage.ForeColor = Color.FromArgb(220, 50, 50);
            lblPercentage.Location = new Point(0, 370);
            lblPercentage.Size = new Size(800, 30);
            lblPercentage.TextAlign = ContentAlignment.MiddleCenter;
            mainPanel.Controls.Add(lblPercentage);

            // Loading Message
            lblMessage = new Label();
            lblMessage.Text = "Loading...";
            lblMessage.Font = new Font("Segoe UI", 9F);
            lblMessage.ForeColor = Color.FromArgb(100, 100, 100);
            lblMessage.Location = new Point(0, 410);
            lblMessage.Size = new Size(800, 20);
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            mainPanel.Controls.Add(lblMessage);

            // Version
            Label lblVersion = new Label();
            lblVersion.Text = "Version 2.0";
            lblVersion.Font = new Font("Segoe UI", 8F);
            lblVersion.ForeColor = Color.FromArgb(60, 60, 60);
            lblVersion.Location = new Point(0, 460);
            lblVersion.Size = new Size(800, 20);
            lblVersion.TextAlign = ContentAlignment.MiddleCenter;
            mainPanel.Controls.Add(lblVersion);

            this.Controls.Add(mainPanel);
        }

        private Panel progressFill;
        private Label lblMessage;

        private void StartLoading()
        {
            string[] messages = {
                "Loading modules...",
                "Connecting to database...",
                "Setting up dashboard...",
                "Almost ready...",
                "Starting application..."
            };

            timer = new Timer();
            timer.Interval = 30;
            int msgIndex = 0;

            timer.Tick += (s, e) => {
                progress += 1;
                if (progress <= 100)
                {
                    int width = (int)((progress / 100.0) * 400);
                    progressFill.Width = width;
                    lblPercentage.Text = $"{progress}%";

                    int newIndex = progress / 20;
                    if (newIndex < messages.Length && newIndex != msgIndex)
                    {
                        msgIndex = newIndex;
                        lblMessage.Text = messages[msgIndex];
                    }
                }
                else
                {
                    timer.Stop();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            };
            timer.Start();
        }
    }
}