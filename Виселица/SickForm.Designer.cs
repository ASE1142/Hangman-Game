namespace Виселица
{
    partial class SickForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SickForm));
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelRight = new System.Windows.Forms.Panel();
            this.panelStats = new System.Windows.Forms.Panel();
            this.lblWinStreak = new System.Windows.Forms.Label();
            this.lblLevelsCompleted = new System.Windows.Forms.Label();
            this.lblWinRate = new System.Windows.Forms.Label();
            this.lblGamesLost = new System.Windows.Forms.Label();
            this.lblGamesWon = new System.Windows.Forms.Label();
            this.lblGamesPlayed = new System.Windows.Forms.Label();
            this.lblStatsTitle = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnNextLevel = new System.Windows.Forms.Button();
            this.btnNewGame = new System.Windows.Forms.Button();
            this.panelGameInfo = new System.Windows.Forms.Panel();
            this.lblWrong = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.panelControls = new System.Windows.Forms.Panel();
            this.btnHint = new System.Windows.Forms.Button();
            this.btnGuess = new System.Windows.Forms.Button();
            this.txtLetter = new System.Windows.Forms.TextBox();
            this.lblLetterPrompt = new System.Windows.Forms.Label();
            this.panelWord = new System.Windows.Forms.Panel();
            this.lblWord = new System.Windows.Forms.Label();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.panelLevel = new System.Windows.Forms.Panel();
            this.lblLevel = new System.Windows.Forms.Label();
            this.panelHangman = new System.Windows.Forms.Panel();
            this.picHangman = new System.Windows.Forms.PictureBox();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelMain.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.panelStats.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.panelGameInfo.SuspendLayout();
            this.panelControls.SuspendLayout();
            this.panelWord.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.panelLevel.SuspendLayout();
            this.panelHangman.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHangman)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(30)))));
            this.panelMain.Controls.Add(this.panelRight);
            this.panelMain.Controls.Add(this.panelLeft);
            this.panelMain.Controls.Add(this.panelHeader);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1000, 650);
            this.panelMain.TabIndex = 0;
            // 
            // panelRight
            // 
            this.panelRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            this.panelRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelRight.Controls.Add(this.panelStats);
            this.panelRight.Controls.Add(this.panelButtons);
            this.panelRight.Controls.Add(this.panelGameInfo);
            this.panelRight.Controls.Add(this.panelControls);
            this.panelRight.Controls.Add(this.panelWord);
            this.panelRight.Location = new System.Drawing.Point(520, 90);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(460, 540);
            this.panelRight.TabIndex = 2;
            // 
            // panelStats
            // 
            this.panelStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(45)))));
            this.panelStats.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelStats.Controls.Add(this.lblWinStreak);
            this.panelStats.Controls.Add(this.lblLevelsCompleted);
            this.panelStats.Controls.Add(this.lblWinRate);
            this.panelStats.Controls.Add(this.lblGamesLost);
            this.panelStats.Controls.Add(this.lblGamesWon);
            this.panelStats.Controls.Add(this.lblGamesPlayed);
            this.panelStats.Controls.Add(this.lblStatsTitle);
            this.panelStats.Location = new System.Drawing.Point(20, 340);
            this.panelStats.Name = "panelStats";
            this.panelStats.Size = new System.Drawing.Size(420, 140);
            this.panelStats.TabIndex = 4;
            // 
            // lblWinStreak
            // 
            this.lblWinStreak.AutoSize = true;
            this.lblWinStreak.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblWinStreak.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(220)))), ((int)(((byte)(100)))));
            this.lblWinStreak.Location = new System.Drawing.Point(20, 110);
            this.lblWinStreak.Name = "lblWinStreak";
            this.lblWinStreak.Size = new System.Drawing.Size(70, 19);
            this.lblWinStreak.TabIndex = 6;
            this.lblWinStreak.Text = "Серия: 0";
            // 
            // lblLevelsCompleted
            // 
            this.lblLevelsCompleted.AutoSize = true;
            this.lblLevelsCompleted.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLevelsCompleted.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.lblLevelsCompleted.Location = new System.Drawing.Point(20, 85);
            this.lblLevelsCompleted.Name = "lblLevelsCompleted";
            this.lblLevelsCompleted.Size = new System.Drawing.Size(67, 17);
            this.lblLevelsCompleted.TabIndex = 5;
            this.lblLevelsCompleted.Text = "Уровни: 0";
            // 
            // lblWinRate
            // 
            this.lblWinRate.AutoSize = true;
            this.lblWinRate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblWinRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(180)))));
            this.lblWinRate.Location = new System.Drawing.Point(220, 60);
            this.lblWinRate.Name = "lblWinRate";
            this.lblWinRate.Size = new System.Drawing.Size(90, 19);
            this.lblWinRate.TabIndex = 4;
            this.lblWinRate.Text = "Процент: 0%";
            // 
            // lblGamesLost
            // 
            this.lblGamesLost.AutoSize = true;
            this.lblGamesLost.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGamesLost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.lblGamesLost.Location = new System.Drawing.Point(220, 35);
            this.lblGamesLost.Name = "lblGamesLost";
            this.lblGamesLost.Size = new System.Drawing.Size(85, 17);
            this.lblGamesLost.TabIndex = 3;
            this.lblGamesLost.Text = "Поражения: 0";
            // 
            // lblGamesWon
            // 
            this.lblGamesWon.AutoSize = true;
            this.lblGamesWon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGamesWon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(255)))), ((int)(((byte)(150)))));
            this.lblGamesWon.Location = new System.Drawing.Point(20, 60);
            this.lblGamesWon.Name = "lblGamesWon";
            this.lblGamesWon.Size = new System.Drawing.Size(65, 17);
            this.lblGamesWon.TabIndex = 2;
            this.lblGamesWon.Text = "Победы: 0";
            // 
            // lblGamesPlayed
            // 
            this.lblGamesPlayed.AutoSize = true;
            this.lblGamesPlayed.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGamesPlayed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.lblGamesPlayed.Location = new System.Drawing.Point(20, 35);
            this.lblGamesPlayed.Name = "lblGamesPlayed";
            this.lblGamesPlayed.Size = new System.Drawing.Size(52, 17);
            this.lblGamesPlayed.TabIndex = 1;
            this.lblGamesPlayed.Text = "Игры: 0";
            // 
            // lblStatsTitle
            // 
            this.lblStatsTitle.AutoSize = true;
            this.lblStatsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStatsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.lblStatsTitle.Location = new System.Drawing.Point(20, 5);
            this.lblStatsTitle.Name = "lblStatsTitle";
            this.lblStatsTitle.Size = new System.Drawing.Size(114, 21);
            this.lblStatsTitle.TabIndex = 0;
            this.lblStatsTitle.Text = "СТАТИСТИКА";
            // 
            // panelButtons
            // 
            this.panelButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(45)))));
            this.panelButtons.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelButtons.Controls.Add(this.btnNextLevel);
            this.panelButtons.Controls.Add(this.btnNewGame);
            this.panelButtons.Location = new System.Drawing.Point(20, 490);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(420, 50);
            this.panelButtons.TabIndex = 3;
            // 
            // btnNextLevel
            // 
            this.btnNextLevel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(180)))), ((int)(((byte)(100)))));
            this.btnNextLevel.FlatAppearance.BorderSize = 0;
            this.btnNextLevel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNextLevel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnNextLevel.ForeColor = System.Drawing.Color.White;
            this.btnNextLevel.Location = new System.Drawing.Point(220, 10);
            this.btnNextLevel.Name = "btnNextLevel";
            this.btnNextLevel.Size = new System.Drawing.Size(180, 30);
            this.btnNextLevel.TabIndex = 5;
            this.btnNextLevel.Text = "ДАЛЬШЕ →";
            this.btnNextLevel.UseVisualStyleBackColor = false;
            this.btnNextLevel.Visible = false;
            // 
            // btnNewGame
            // 
            this.btnNewGame.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.btnNewGame.FlatAppearance.BorderSize = 0;
            this.btnNewGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewGame.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnNewGame.ForeColor = System.Drawing.Color.White;
            this.btnNewGame.Location = new System.Drawing.Point(20, 10);
            this.btnNewGame.Name = "btnNewGame";
            this.btnNewGame.Size = new System.Drawing.Size(180, 30);
            this.btnNewGame.TabIndex = 4;
            this.btnNewGame.Text = "НОВАЯ ИГРА";
            this.btnNewGame.UseVisualStyleBackColor = false;
            this.btnNewGame.Visible = false;
            // 
            // panelGameInfo
            // 
            this.panelGameInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(45)))));
            this.panelGameInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelGameInfo.Controls.Add(this.lblWrong);
            this.panelGameInfo.Controls.Add(this.lblStatus);
            this.panelGameInfo.Location = new System.Drawing.Point(20, 260);
            this.panelGameInfo.Name = "panelGameInfo";
            this.panelGameInfo.Size = new System.Drawing.Size(420, 70);
            this.panelGameInfo.TabIndex = 2;
            // 
            // lblWrong
            // 
            this.lblWrong.AutoSize = true;
            this.lblWrong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblWrong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblWrong.Location = new System.Drawing.Point(20, 40);
            this.lblWrong.Name = "lblWrong";
            this.lblWrong.Size = new System.Drawing.Size(93, 19);
            this.lblWrong.TabIndex = 1;
            this.lblWrong.Text = "Ошибки (0/7):";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.lblStatus.Location = new System.Drawing.Point(20, 15);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(247, 20);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Уровень: 1 - Угадывайте буквы";
            // 
            // panelControls
            // 
            this.panelControls.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(45)))));
            this.panelControls.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelControls.Controls.Add(this.btnHint);
            this.panelControls.Controls.Add(this.btnGuess);
            this.panelControls.Controls.Add(this.txtLetter);
            this.panelControls.Controls.Add(this.lblLetterPrompt);
            this.panelControls.Location = new System.Drawing.Point(20, 120);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(420, 130);
            this.panelControls.TabIndex = 1;
            // 
            // btnHint
            // 
            this.btnHint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(160)))), ((int)(((byte)(60)))));
            this.btnHint.FlatAppearance.BorderSize = 0;
            this.btnHint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHint.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHint.ForeColor = System.Drawing.Color.White;
            this.btnHint.Location = new System.Drawing.Point(270, 70);
            this.btnHint.Name = "btnHint";
            this.btnHint.Size = new System.Drawing.Size(130, 40);
            this.btnHint.TabIndex = 3;
            this.btnHint.Text = "Подсказка (3)";
            this.btnHint.UseVisualStyleBackColor = false;
            // 
            // btnGuess
            // 
            this.btnGuess.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnGuess.FlatAppearance.BorderSize = 0;
            this.btnGuess.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuess.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnGuess.ForeColor = System.Drawing.Color.White;
            this.btnGuess.Location = new System.Drawing.Point(110, 70);
            this.btnGuess.Name = "btnGuess";
            this.btnGuess.Size = new System.Drawing.Size(140, 40);
            this.btnGuess.TabIndex = 2;
            this.btnGuess.Text = "УГАДАТЬ";
            this.btnGuess.UseVisualStyleBackColor = false;
            // 
            // txtLetter
            // 
            this.txtLetter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(60)))));
            this.txtLetter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLetter.Font = new System.Drawing.Font("Consolas", 24F, System.Drawing.FontStyle.Bold);
            this.txtLetter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.txtLetter.Location = new System.Drawing.Point(20, 70);
            this.txtLetter.MaxLength = 1;
            this.txtLetter.Name = "txtLetter";
            this.txtLetter.Size = new System.Drawing.Size(70, 45);
            this.txtLetter.TabIndex = 1;
            this.txtLetter.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblLetterPrompt
            // 
            this.lblLetterPrompt.AutoSize = true;
            this.lblLetterPrompt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblLetterPrompt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.lblLetterPrompt.Location = new System.Drawing.Point(20, 20);
            this.lblLetterPrompt.Name = "lblLetterPrompt";
            this.lblLetterPrompt.Size = new System.Drawing.Size(159, 21);
            this.lblLetterPrompt.TabIndex = 0;
            this.lblLetterPrompt.Text = "ВВЕДИТЕ БУКВУ:";
            // 
            // panelWord
            // 
            this.panelWord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(45)))));
            this.panelWord.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelWord.Controls.Add(this.lblWord);
            this.panelWord.Location = new System.Drawing.Point(20, 20);
            this.panelWord.Name = "panelWord";
            this.panelWord.Size = new System.Drawing.Size(420, 90);
            this.panelWord.TabIndex = 0;
            // 
            // lblWord
            // 
            this.lblWord.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWord.Font = new System.Drawing.Font("Consolas", 32F, System.Drawing.FontStyle.Bold);
            this.lblWord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblWord.Location = new System.Drawing.Point(0, 0);
            this.lblWord.Name = "lblWord";
            this.lblWord.Size = new System.Drawing.Size(418, 88);
            this.lblWord.TabIndex = 0;
            this.lblWord.Text = "_ _ _ _ _";
            this.lblWord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            this.panelLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelLeft.Controls.Add(this.panelLevel);
            this.panelLeft.Controls.Add(this.panelHangman);
            this.panelLeft.Location = new System.Drawing.Point(20, 90);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(480, 540);
            this.panelLeft.TabIndex = 1;
            // 
            // panelLevel
            // 
            this.panelLevel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(45)))));
            this.panelLevel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelLevel.Controls.Add(this.lblLevel);
            this.panelLevel.Location = new System.Drawing.Point(20, 440);
            this.panelLevel.Name = "panelLevel";
            this.panelLevel.Size = new System.Drawing.Size(440, 80);
            this.panelLevel.TabIndex = 1;
            // 
            // lblLevel
            // 
            this.lblLevel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLevel.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.lblLevel.Location = new System.Drawing.Point(0, 0);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(438, 78);
            this.lblLevel.TabIndex = 0;
            this.lblLevel.Text = "УРОВЕНЬ: 1";
            this.lblLevel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelHangman
            // 
            this.panelHangman.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(35)))));
            this.panelHangman.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelHangman.Controls.Add(this.picHangman);
            this.panelHangman.Location = new System.Drawing.Point(20, 20);
            this.panelHangman.Name = "panelHangman";
            this.panelHangman.Size = new System.Drawing.Size(440, 410);
            this.panelHangman.TabIndex = 0;
            // 
            // picHangman
            // 
            this.picHangman.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(35)))));
            this.picHangman.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picHangman.Location = new System.Drawing.Point(0, 0);
            this.picHangman.Name = "picHangman";
            this.picHangman.Size = new System.Drawing.Size(438, 408);
            this.picHangman.TabIndex = 0;
            this.picHangman.TabStop = false;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1000, 80);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 28F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1000, 80);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ИГРА ВИСЕЛИЦА";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // SickForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.panelMain);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.ForeColor = System.Drawing.Color.White;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1016, 689);
            this.Name = "SickForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ВИСЕЛИЦА";
            this.panelMain.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.panelStats.ResumeLayout(false);
            this.panelStats.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.panelGameInfo.ResumeLayout(false);
            this.panelGameInfo.PerformLayout();
            this.panelControls.ResumeLayout(false);
            this.panelControls.PerformLayout();
            this.panelWord.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.panelLevel.ResumeLayout(false);
            this.panelHangman.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picHangman)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Label lblWinStreak;
        private System.Windows.Forms.Label lblLevelsCompleted;
        private System.Windows.Forms.Label lblWinRate;
        private System.Windows.Forms.Label lblGamesLost;
        private System.Windows.Forms.Label lblGamesWon;
        private System.Windows.Forms.Label lblGamesPlayed;
        private System.Windows.Forms.Label lblStatsTitle;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnNextLevel;
        private System.Windows.Forms.Button btnNewGame;
        private System.Windows.Forms.Panel panelGameInfo;
        private System.Windows.Forms.Label lblWrong;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Button btnHint;
        private System.Windows.Forms.Button btnGuess;
        private System.Windows.Forms.TextBox txtLetter;
        private System.Windows.Forms.Label lblLetterPrompt;
        private System.Windows.Forms.Panel panelWord;
        private System.Windows.Forms.Label lblWord;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelLevel;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.Panel panelHangman;
        private System.Windows.Forms.PictureBox picHangman;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
    }
}