using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Виселица
{
    public partial class SickForm : Form
    {
        private List<string> words = new List<string>();
        private string secretWord = "";
        private char[] guessedWord;
        private List<char> wrongLetters = new List<char>();
        private int level = 1;
        private int hintsLeft = 0;
        private int errors = 0;
        private Random random = new Random();

        private int totalGames = 0;
        private int gamesWon = 0;
        private int gamesLost = 0;
        private int totalLevelsCompleted = 0;
        private int longestWinStreak = 0;
        private int currentWinStreak = 0;

        public SickForm()
        {
            InitializeComponent();
            LoadStatistics();
            ConnectEventHandlers();
            LoadWords();
            StartNewLevel();
        }

        private void LoadStatistics()
        {
            try
            {
                if (File.Exists("statistics.txt"))
                {
                    string[] lines = File.ReadAllLines("statistics.txt");
                    if (lines.Length >= 6)
                    {
                        totalGames = int.Parse(lines[0]);
                        gamesWon = int.Parse(lines[1]);
                        gamesLost = int.Parse(lines[2]);
                        totalLevelsCompleted = int.Parse(lines[3]);
                        longestWinStreak = int.Parse(lines[4]);
                        currentWinStreak = int.Parse(lines[5]);
                    }
                }
            }
            catch
            {
                ResetStatistics();
            }
            UpdateStatsDisplay();
        }

        private void SaveStatistics()
        {
            try
            {
                File.WriteAllLines("statistics.txt", new string[]
                {
                    totalGames.ToString(),
                    gamesWon.ToString(),
                    gamesLost.ToString(),
                    totalLevelsCompleted.ToString(),
                    longestWinStreak.ToString(),
                    currentWinStreak.ToString()
                });
            }
            catch { }
        }

        private void ResetStatistics()
        {
            totalGames = 0;
            gamesWon = 0;
            gamesLost = 0;
            totalLevelsCompleted = 0;
            longestWinStreak = 0;
            currentWinStreak = 0;
            SaveStatistics();
            UpdateStatsDisplay();
        }

        private void UpdateStatsDisplay()
        {
            double winRate = totalGames > 0 ? Math.Round((double)gamesWon / totalGames * 100, 1) : 0;

            lblGamesPlayed.Text = $"Игры: {totalGames}";
            lblGamesWon.Text = $"Победы: {gamesWon}";
            lblGamesLost.Text = $"Поражения: {gamesLost}";
            lblWinRate.Text = $"Процент: {winRate}%";
            lblLevelsCompleted.Text = $"Уровни: {totalLevelsCompleted}";
            lblWinStreak.Text = $"Серия: {currentWinStreak}";

            lblWinStreak.ForeColor = currentWinStreak >= 3 ? Color.FromArgb(255, 255, 100) :
                                   currentWinStreak >= 1 ? Color.FromArgb(255, 200, 100) :
                                   Color.FromArgb(200, 200, 200);
        }

        private void AddWinStatistics()
        {
            totalGames++;
            gamesWon++;
            totalLevelsCompleted++;
            currentWinStreak++;
            if (currentWinStreak > longestWinStreak) longestWinStreak = currentWinStreak;
            SaveStatistics();
            UpdateStatsDisplay();
        }

        private void AddLossStatistics()
        {
            totalGames++;
            gamesLost++;
            currentWinStreak = 0;
            SaveStatistics();
            UpdateStatsDisplay();
        }

        private void ConnectEventHandlers()
        {
            btnGuess.Click += BtnGuess_Click;
            btnNewGame.Click += BtnNewGame_Click;
            btnHint.Click += BtnHint_Click;
            btnNextLevel.Click += BtnNextLevel_Click;
            txtLetter.KeyPress += TxtLetter_KeyPress;
            txtLetter.TextChanged += TxtLetter_TextChanged;
            FormClosing += SickForm_FormClosing;
        }

        private void SickForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveStatistics();
        }

        private void LoadWords()
        {
            try
            {
                words = File.ReadAllLines("words.txt")
                    .Where(w => !string.IsNullOrWhiteSpace(w))
                    .Select(w => w.Trim().ToUpper())
                    .ToList();

                if (words.Count == 0)
                    words = new List<string> { "КОМПЬЮТЕР", "ПРОГРАММА", "ВИСЕЛИЦА" };
            }
            catch
            {
                words = new List<string> { "КОМПЬЮТЕР", "ПРОГРАММА", "ВИСЕЛИЦА" };
            }
        }

        private void StartNewLevel()
        {
            wrongLetters.Clear();
            errors = 0;

            secretWord = GetWordForLevel(level);
            guessedWord = new string('_', secretWord.Length).ToCharArray();

            SetDifficulty();
            UpdateDisplay();
            txtLetter.Focus();
        }

        private void SetDifficulty()
        {
            hintsLeft = level switch
            {
                1 => 3,
                2 => 2,
                3 => 1,
                _ => 0
            };
        }

        private string GetWordForLevel(int currentLevel)
        {
            List<string> filteredWords = currentLevel switch
            {
                1 => words.Where(w => w.Length >= 3 && w.Length <= 4).ToList(),
                2 => words.Where(w => w.Length >= 5 && w.Length <= 6).ToList(),
                3 => words.Where(w => w.Length >= 7 && w.Length <= 8).ToList(),
                4 => words.Where(w => w.Length >= 9 && w.Length <= 11).ToList(),
                5 => words.Where(w => w.Length >= 12).ToList(),
                _ => words
            };

            return filteredWords.Count > 0
                ? filteredWords[random.Next(filteredWords.Count)]
                : words[random.Next(words.Count)];
        }

        private void UpdateDisplay()
        {
            lblWord.Text = string.Join(" ", guessedWord);
            lblWrong.Text = $"Ошибки ({errors}/7): {string.Join(" ", wrongLetters)}";
            lblLevel.Text = $"УРОВЕНЬ: {level}";
            lblLevel.ForeColor = GetLevelColor();
            btnHint.Text = $"Подсказка ({hintsLeft})";
            btnHint.Enabled = hintsLeft > 0;

            bool gameWon = !guessedWord.Contains('_');
            bool gameLost = errors >= 7;

            if (gameWon) HandleWin();
            else if (gameLost) HandleLoss();
            else HandleNormalState();

            DrawHangman();
        }

        private Color GetLevelColor()
        {
            return level switch
            {
                1 => Color.FromArgb(150, 255, 150),
                2 => Color.FromArgb(150, 200, 255),
                3 => Color.FromArgb(255, 220, 100),
                4 => Color.FromArgb(255, 150, 150),
                _ => Color.FromArgb(255, 100, 100)
            };
        }

        private void HandleWin()
        {
            lblStatus.Text = $"🎉 Уровень {level} пройден!";
            lblStatus.ForeColor = Color.FromArgb(150, 255, 150);
            AddWinStatistics();

            // ПОБЕДА: показываем обе кнопки
            btnNewGame.Visible = true;
            btnNextLevel.Visible = true;

            btnNextLevel.Enabled = level < 5;
            btnNextLevel.Text = level < 5 ? "ДАЛЬШЕ →" : "ВСЕ УРОВНИ!";

            txtLetter.Enabled = false;
            btnGuess.Enabled = false;
            btnHint.Enabled = false;
        }

        private void HandleLoss()
        {
            lblStatus.Text = $"💀 Поражение! Слово: {secretWord}";
            lblStatus.ForeColor = Color.FromArgb(255, 150, 150);
            AddLossStatistics();

            // ПОРАЖЕНИЕ: показываем только "Новую игру"
            btnNewGame.Visible = true;
            btnNewGame.Text = "НОВАЯ ИГРА 💀";
            btnNewGame.BackColor = Color.FromArgb(200, 70, 70);

            btnNextLevel.Visible = false;

            txtLetter.Enabled = false;
            btnGuess.Enabled = false;
            btnHint.Enabled = false;
        }

        private void HandleNormalState()
        {
            lblStatus.Text = $"Уровень: {level} - Угадывайте буквы. Слово: {secretWord.Length} букв";
            lblStatus.ForeColor = Color.FromArgb(180, 200, 255);

            // НОРМАЛЬНОЕ СОСТОЯНИЕ: скрываем обе кнопки
            btnNewGame.Visible = false;
            btnNextLevel.Visible = false;

            // Восстанавливаем стандартный вид кнопки "Новая игра"
            btnNewGame.Text = "НОВАЯ ИГРА";
            btnNewGame.BackColor = Color.FromArgb(200, 70, 70);

            txtLetter.Enabled = true;
            btnGuess.Enabled = true;
            btnHint.Enabled = hintsLeft > 0;
        }

        private void DrawHangman()
        {
            if (picHangman.Width <= 0 || picHangman.Height <= 0)
                return;

            Bitmap bmp = new Bitmap(picHangman.Width, picHangman.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(25, 25, 35));
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                using (Pen gallowsPen = new Pen(Color.FromArgb(120, 90, 50), 6))
                {
                    int centerX = picHangman.Width / 2;
                    int baseY = picHangman.Height - 80;
                    int topY = 60;

                    // Виселица
                    g.DrawLine(gallowsPen, centerX - 70, baseY, centerX + 70, baseY);
                    g.DrawLine(gallowsPen, centerX, baseY, centerX, topY);
                    g.DrawLine(gallowsPen, centerX, topY, centerX + 90, topY);
                    g.DrawLine(gallowsPen, centerX + 90, topY, centerX + 90, topY + 30);
                }

                using (Pen bodyPen = new Pen(Color.FromArgb(240, 80, 80), 5))
                {
                    int centerX = picHangman.Width / 2;
                    int topY = 60;
                    int headX = centerX + 90;
                    int headY = topY + 30;

                    // Человечек
                    if (errors >= 1) g.DrawEllipse(bodyPen, headX - 20, headY, 40, 40);
                    if (errors >= 2) g.DrawLine(bodyPen, headX, headY + 40, headX, headY + 100);
                    if (errors >= 3) g.DrawLine(bodyPen, headX, headY + 50, headX - 30, headY + 80);
                    if (errors >= 4) g.DrawLine(bodyPen, headX, headY + 50, headX + 30, headY + 80);
                    if (errors >= 5) g.DrawLine(bodyPen, headX, headY + 100, headX - 25, headY + 140);
                    if (errors >= 6) g.DrawLine(bodyPen, headX, headY + 100, headX + 25, headY + 140);

                    if (errors >= 7)
                    {
                        using (Pen facePen = new Pen(Color.White, 2))
                        {
                            // Глаза
                            g.DrawLine(facePen, headX - 10, headY + 15, headX - 5, headY + 20);
                            g.DrawLine(facePen, headX - 5, headY + 15, headX - 10, headY + 20);
                            g.DrawLine(facePen, headX + 10, headY + 15, headX + 5, headY + 20);
                            g.DrawLine(facePen, headX + 5, headY + 15, headX + 10, headY + 20);
                            // Рот
                            g.DrawLine(facePen, headX - 10, headY + 35, headX + 10, headY + 35);
                        }
                    }
                }
            }

            if (picHangman.Image != null)
                picHangman.Image.Dispose();

            picHangman.Image = bmp;
        }

        private void CheckLetter(char letter)
        {
            letter = char.ToUpper(letter);

            if (letter < 'А' || letter > 'Я')
            {
                MessageBox.Show("Введите русскую букву!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (wrongLetters.Contains(letter) || guessedWord.Contains(letter))
            {
                MessageBox.Show($"Буква '{letter}' уже была!", "Повтор", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool found = false;
            for (int i = 0; i < secretWord.Length; i++)
            {
                if (secretWord[i] == letter)
                {
                    guessedWord[i] = letter;
                    found = true;
                }
            }

            if (!found)
            {
                wrongLetters.Add(letter);
                errors++;
            }

            UpdateDisplay();
            txtLetter.Clear();
            txtLetter.Focus();
        }

        private void UseHint()
        {
            if (hintsLeft <= 0)
            {
                MessageBox.Show("Подсказки закончились!", "Подсказка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var hiddenPositions = Enumerable.Range(0, guessedWord.Length)
                .Where(i => guessedWord[i] == '_')
                .ToList();

            if (hiddenPositions.Count == 0)
            {
                MessageBox.Show("Все буквы уже угаданы!", "Подсказка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int pos = hiddenPositions[random.Next(hiddenPositions.Count)];
            guessedWord[pos] = secretWord[pos];
            hintsLeft--;

            UpdateDisplay();
            MessageBox.Show($"Подсказка: буква '{secretWord[pos]}'", "Подсказка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void NextLevel()
        {
            if (level < 5)
            {
                level++;
                StartNewLevel();
            }
            else
            {
                MessageBox.Show("🎊 Вы прошли все 5 уровней! Поздравляем!", "Победа!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnNextLevel.Enabled = false;
            }
        }

        private void BtnGuess_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtLetter.Text))
                CheckLetter(txtLetter.Text[0]);
        }

        private void BtnNewGame_Click(object sender, EventArgs e)
        {
            level = 1;
            StartNewLevel();
        }

        private void BtnHint_Click(object sender, EventArgs e)
        {
            UseHint();
        }

        private void BtnNextLevel_Click(object sender, EventArgs e)
        {
            if (level < 5)
            {
                level++;
                StartNewLevel();
            }
            else
            {
                MessageBox.Show("🎊 Вы прошли все 5 уровней! Поздравляем!", "Победа!",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnNextLevel.Enabled = false;
            }
        }

        private void TxtLetter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter && !string.IsNullOrEmpty(txtLetter.Text))
            {
                CheckLetter(txtLetter.Text[0]);
                e.Handled = true;
            }
        }

        private void TxtLetter_TextChanged(object sender, EventArgs e)
        {
            if (txtLetter.Text.Length > 1)
                txtLetter.Text = txtLetter.Text[0].ToString();
        }

    }
}