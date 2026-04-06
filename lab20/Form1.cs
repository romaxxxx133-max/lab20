using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace lab20
{
    public partial class Form1 : Form
    {
        Hero hero;
        List<Enemy> enemies;
        Goal goal;
        bool up, down, left, right;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            StartGame();
            gameTimer.Start();
        }

        private void StartGame()
        {
            hero = new Hero(60, 150); // Спавн нижче кнопок
            enemies = new List<Enemy> { new Enemy(400, 200), new Enemy(600, 350), new Enemy(800, 150), new Enemy(300, 450) };
            goal = new Goal(1000, 450);
            up = down = left = right = false;
            this.Focus();
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            int dx = 0, dy = 0;
            if (up) dy--; if (down) dy++; if (left) dx--; if (right) dx++;
            hero.Move(dx, dy, this.ClientSize);
            foreach (var en in enemies) if (hero.GetBounds().IntersectsWith(en.GetBounds())) hero.TakeDamage(10);
            if (hero.GetBounds().IntersectsWith(goal.GetBounds()) && hero.Health > 0) hero.State = new VictoryState();
            labelHP.Text = $"HP: {hero.Health}";
            labelState.Text = $"State: {hero.State.Name}";
            Invalidate();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Up) up = true; if (keyData == Keys.Down) down = true;
            if (keyData == Keys.Left) left = true; if (keyData == Keys.Right) right = true;
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up) up = false; if (e.KeyCode == Keys.Down) down = false;
            if (e.KeyCode == Keys.Left) left = false; if (e.KeyCode == Keys.Right) right = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.FromArgb(245, 245, 250));
            // Плашка під інтерфейс
            g.FillRectangle(new SolidBrush(Color.FromArgb(200, 255, 255, 255)), 0, 0, 180, 120);
            goal.Draw(g);
            foreach (var en in enemies) en.Draw(g);
            hero.Draw(g);
            if (hero.State.Name == "VICTORY" || hero.State.Name == "DEFEATED")
            {
                g.FillRectangle(new SolidBrush(Color.FromArgb(150, 0, 0, 0)), 0, 0, Width, Height);
                string m = hero.State.Name == "VICTORY" ? "YOU WIN!" : "GAME OVER";
                using (Font f = new Font("Arial", 50, FontStyle.Bold))
                    g.DrawString(m, f, hero.State.Name == "VICTORY" ? Brushes.Gold : Brushes.Red, 350, 250);
            }
        }

        private void buttonRestart_Click(object sender, EventArgs e) => StartGame();
    }
}