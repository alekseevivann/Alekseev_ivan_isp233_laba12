using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ClickerGame
{
    public partial class Form1 : Form
    {
        private int clicks = 0;
        private int timeLeft = 10;
        private int level = 1;
        private int coins = 0;
        private int clickPower = 1;
        private bool gameActive = false;
        private List<int> upgradeCosts = new List<int> { 10, 25, 50, 100, 200 };
        private List<int> upgradePowers = new List<int> { 2, 5, 10, 20, 50 };

        public Form1()
        {
            InitializeComponent();
            SetupForm();
            LoadGame();
        }

        private void SetupForm()
        {
            this.Text = "Модернизированный Кликер";
            this.Size = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;

            
            Label titleLabel = new Label();
            titleLabel.Text = "⚡ МОДЕРНИЗИРОВАННЫЙ КЛИКЕР ⚡";
            titleLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.Gold;
            titleLabel.AutoSize = false;
            titleLabel.Size = new Size(450, 40);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.Location = new Point(25, 15);

            
            timerLabel = new Label();
            timerLabel.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            timerLabel.AutoSize = false;
            timerLabel.Size = new Size(150, 30);
            timerLabel.Location = new Point(175, 70);
            timerLabel.TextAlign = ContentAlignment.MiddleCenter;

            
            clicksLabel = new Label();
            clicksLabel.Text = "Нажатий: 0";
            clicksLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            clicksLabel.AutoSize = false;
            clicksLabel.Size = new Size(150, 30);
            clicksLabel.Location = new Point(175, 110);
            clicksLabel.TextAlign = ContentAlignment.MiddleCenter;

            
            levelLabel = new Label();
            levelLabel.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            levelLabel.AutoSize = false;
            levelLabel.Size = new Size(200, 25);
            levelLabel.Location = new Point(150, 150);
            levelLabel.TextAlign = ContentAlignment.MiddleCenter;

            
            coinsLabel = new Label();
            coinsLabel.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            coinsLabel.AutoSize = false;
            coinsLabel.Size = new Size(200, 25);
            coinsLabel.Location = new Point(150, 180);
            coinsLabel.TextAlign = ContentAlignment.MiddleCenter;

            
            powerLabel = new Label();
            powerLabel.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            powerLabel.AutoSize = false;
            powerLabel.Size = new Size(200, 25);
            powerLabel.Location = new Point(150, 210);
            powerLabel.TextAlign = ContentAlignment.MiddleCenter;

            
            clickButton = new Button();
            clickButton.Text = "🖱️ ЖМИ СЮДА! 🖱️";
            clickButton.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            clickButton.Size = new Size(300, 80);
            clickButton.Location = new Point(100, 250);
            clickButton.BackColor = Color.FromArgb(70, 130, 180);
            clickButton.ForeColor = Color.White;
            clickButton.FlatStyle = FlatStyle.Flat;
            clickButton.FlatAppearance.BorderSize = 0;
            clickButton.Click += ClickButton_Click;

            
            startButton = new Button();
            startButton.Text = "▶ СТАРТ";
            startButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            startButton.Size = new Size(120, 40);
            startButton.Location = new Point(190, 350);
            startButton.BackColor = Color.FromArgb(46, 204, 113);
            startButton.ForeColor = Color.White;
            startButton.FlatStyle = FlatStyle.Flat;
            startButton.FlatAppearance.BorderSize = 0;
            startButton.Click += StartButton_Click;

            
            resetButton = new Button();
            resetButton.Text = "🔄 Reset";
            resetButton.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            resetButton.Size = new Size(100, 35);
            resetButton.Location = new Point(200, 400);
            resetButton.BackColor = Color.FromArgb(231, 76, 60);
            resetButton.ForeColor = Color.White;
            resetButton.FlatStyle = FlatStyle.Flat;
            resetButton.FlatAppearance.BorderSize = 0;
            resetButton.Click += ResetButton_Click;

            
            upgradesPanel = new Panel();
            upgradesPanel.Size = new Size(450, 120);
            upgradesPanel.Location = new Point(25, 450);
            upgradesPanel.BackColor = Color.FromArgb(40, 40, 40);
            upgradesPanel.BorderStyle = BorderStyle.FixedSingle;

            Label upgradesTitle = new Label();
            upgradesTitle.Text = "⚙️ УЛУЧШЕНИЯ ⚙️";
            upgradesTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            upgradesTitle.ForeColor = Color.LightSkyBlue;
            upgradesTitle.AutoSize = false;
            upgradesTitle.Size = new Size(200, 25);
            upgradesTitle.Location = new Point(125, 5);
            upgradesTitle.TextAlign = ContentAlignment.MiddleCenter;

            upgradesPanel.Controls.Add(upgradesTitle);

            
            gameTimer = new Timer();
            gameTimer.Interval = 1000;
            gameTimer.Tick += GameTimer_Tick;

            
            timerAnimation = new Timer();
            timerAnimation.Interval = 500;
            timerAnimation.Tick += TimerAnimation_Tick;

            
            this.Controls.Add(titleLabel);
            this.Controls.Add(timerLabel);
            this.Controls.Add(clicksLabel);
            this.Controls.Add(levelLabel);
            this.Controls.Add(coinsLabel);
            this.Controls.Add(powerLabel);
            this.Controls.Add(clickButton);
            this.Controls.Add(startButton);
            this.Controls.Add(resetButton);
            this.Controls.Add(upgradesPanel);

            UpdateUI();
            CreateUpgradeButtons();
        }

        private void CreateUpgradeButtons()
        {
            int buttonWidth = 80;
            int buttonHeight = 60;
            int spacing = 10;
            int startX = 10;

            for (int i = 0; i < 5; i++)
            {
                Button upgradeButton = new Button();
                upgradeButton.Tag = i;
                upgradeButton.Text = $"💪 +{upgradePowers[i]}\n💰 {upgradeCosts[i]}";
                upgradeButton.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                upgradeButton.Size = new Size(buttonWidth, buttonHeight);
                upgradeButton.Location = new Point(startX + i * (buttonWidth + spacing), 35);
                upgradeButton.BackColor = Color.FromArgb(52, 152, 219);
                upgradeButton.ForeColor = Color.White;
                upgradeButton.FlatStyle = FlatStyle.Flat;
                upgradeButton.FlatAppearance.BorderSize = 0;
                upgradeButton.Click += UpgradeButton_Click;
                upgradesPanel.Controls.Add(upgradeButton);
            }
        }

        private void UpdateUI()
        {
            timerLabel.Text = $"⏰ Время: {timeLeft}";
            clicksLabel.Text = $"🎯 Нажатий: {clicks}";
            levelLabel.Text = $"📈 Уровень: {level}";
            coinsLabel.Text = $"💰 Монет: {coins}";
            powerLabel.Text = $"⚡ Сила клика: +{clickPower}";

            
            foreach (Control control in upgradesPanel.Controls)
            {
                if (control is Button button && button.Tag != null)
                {
                    int upgradeIndex = (int)button.Tag;
                    bool canAfford = coins >= upgradeCosts[upgradeIndex];
                    button.Enabled = canAfford;
                    button.BackColor = canAfford ?
                        Color.FromArgb(46, 204, 113) :
                        Color.FromArgb(149, 165, 166);
                    button.Text = $"💪 +{upgradePowers[upgradeIndex]}\n💰 {upgradeCosts[upgradeIndex]}";
                }
            }
        }

        private void ClickButton_Click(object sender, EventArgs e)
        {
            if (!gameActive) return;

            clicks += clickPower;
            coins += clickPower;

            
            clickButton.BackColor = Color.FromArgb(30, 144, 255);
            Task.Delay(100).ContinueWith(_ =>
            {
                this.Invoke(new Action(() =>
                {
                    clickButton.BackColor = Color.FromArgb(70, 130, 180);
                }));
            });

            
            int newLevel = clicks / 50 + 1;
            if (newLevel > level)
            {
                level = newLevel;
                ShowLevelUpMessage();
            }

            UpdateUI();
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            if (!gameActive)
            {
                gameActive = true;
                timeLeft = 10;
                startButton.Text = "⏸ ПАУЗА";
                startButton.BackColor = Color.FromArgb(241, 196, 15);
                clickButton.Enabled = true;
                gameTimer.Start();
                timerAnimation.Start();
                UpdateUI();
            }
            else
            {
                gameActive = false;
                startButton.Text = "▶ ПРОДОЛЖИТЬ";
                startButton.BackColor = Color.FromArgb(46, 204, 113);
                gameTimer.Stop();
                timerAnimation.Stop();
            }
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Сбросить весь прогресс?", "Сброс",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clicks = 0;
                coins = 0;
                clickPower = 1;
                level = 1;
                timeLeft = 10;
                gameActive = false;
                startButton.Text = "▶ СТАРТ";
                startButton.BackColor = Color.FromArgb(46, 204, 113);
                gameTimer.Stop();
                timerAnimation.Stop();
                UpdateUI();
                SaveGame();
            }
        }

        private void UpgradeButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            int upgradeIndex = (int)button.Tag;

            if (coins >= upgradeCosts[upgradeIndex])
            {
                coins -= upgradeCosts[upgradeIndex];
                clickPower += upgradePowers[upgradeIndex];

                
                upgradeCosts[upgradeIndex] = (int)(upgradeCosts[upgradeIndex] * 1.5);

                ShowUpgradeMessage(upgradePowers[upgradeIndex]);
                UpdateUI();
                SaveGame();
            }
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            timeLeft--;

            if (timeLeft <= 0)
            {
                gameActive = false;
                gameTimer.Stop();
                timerAnimation.Stop();
                startButton.Text = "▶ СТАРТ";
                startButton.BackColor = Color.FromArgb(46, 204, 113);
                clickButton.Enabled = false;

                MessageBox.Show($"Время вышло!\n\n" +
                    $"Итоговый счет: {clicks}\n" +
                    $"Заработано монет: {coins}\n" +
                    $"Достигнут уровень: {level}",
                    "Игра окончена",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            UpdateUI();
        }

        private void TimerAnimation_Tick(object sender, EventArgs e)
        {
            if (timeLeft <= 5)
            {
                timerLabel.ForeColor = timerLabel.ForeColor == Color.Red ?
                    Color.White : Color.Red;
            }
            else
            {
                timerLabel.ForeColor = Color.White;
            }
        }

        private void ShowLevelUpMessage()
        {
            var messageLabel = new Label();
            messageLabel.Text = $"🎉 УРОВЕНЬ {level}! 🎉";
            messageLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            messageLabel.ForeColor = Color.Gold;
            messageLabel.AutoSize = true;
            messageLabel.Location = new Point(150, 430);

            this.Controls.Add(messageLabel);
            messageLabel.BringToFront();

            Task.Delay(2000).ContinueWith(_ =>
            {
                this.Invoke(new Action(() =>
                {
                    this.Controls.Remove(messageLabel);
                }));
            });
        }

        private void ShowUpgradeMessage(int power)
        {
            var messageLabel = new Label();
            messageLabel.Text = $"⚡ +{power} к силе клика!";
            messageLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            messageLabel.ForeColor = Color.LightGreen;
            messageLabel.AutoSize = true;
            messageLabel.Location = new Point(180, 430);

            this.Controls.Add(messageLabel);
            messageLabel.BringToFront();

            Task.Delay(1500).ContinueWith(_ =>
            {
                this.Invoke(new Action(() =>
                {
                    this.Controls.Remove(messageLabel);
                }));
            });
        }

        private void SaveGame()
        {
            try
            {
                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "clicker_save.txt");
                string[] saveData =
                {
                    clicks.ToString(),
                    coins.ToString(),
                    clickPower.ToString(),
                    level.ToString(),
                    string.Join(",", upgradeCosts)
                };
                File.WriteAllLines(path, saveData);
            }
            catch { }
        }

        private void LoadGame()
        {
            try
            {
                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "clicker_save.txt");
                if (File.Exists(path))
                {
                    string[] saveData = File.ReadAllLines(path);
                    if (saveData.Length >= 4)
                    {
                        clicks = int.Parse(saveData[0]);
                        coins = int.Parse(saveData[1]);
                        clickPower = int.Parse(saveData[2]);
                        level = int.Parse(saveData[3]);

                        if (saveData.Length >= 5)
                        {
                            string[] costs = saveData[4].Split(',');
                            for (int i = 0; i < Math.Min(costs.Length, upgradeCosts.Count); i++)
                            {
                                upgradeCosts[i] = int.Parse(costs[i]);
                            }
                        }
                    }
                }
            }
            catch { }
        }

        
        private Label timerLabel;
        private Label clicksLabel;
        private Label levelLabel;
        private Label coinsLabel;
        private Label powerLabel;
        private Button clickButton;
        private Button startButton;
        private Button resetButton;
        private Panel upgradesPanel;
        private Timer gameTimer;
        private Timer timerAnimation;
    }
}
