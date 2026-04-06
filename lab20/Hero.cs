using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace lab20
{
    public class Hero
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Size { get; set; } = 40;
        public int Health { get; set; } = 100;
        public IHeroState State { get; set; }

        private DateTime lastDamageTime = DateTime.MinValue;
        public bool IsInvulnerable => (DateTime.Now - lastDamageTime).TotalMilliseconds < 800;

        public Hero(int x, int y) { X = x; Y = y; State = new NormalState(); }

        public void Move(int dx, int dy, Size mapSize)
        {
            if (State.Speed == 0) return;
            int nX = X + dx * State.Speed;
            int nY = Y + dy * State.Speed;
            if (nX >= 0 && nX <= mapSize.Width - Size) X = nX;
            if (nY >= 0 && nY <= mapSize.Height - Size) Y = nY;
        }

        public void TakeDamage(int damage)
        {
            if (IsInvulnerable || State is VictoryState || State is DefeatedState) return;
            Health -= damage;
            if (Health < 0) Health = 0;
            lastDamageTime = DateTime.Now;
            Update();
        }

        public void Update() => State.UpdateState(this);
        public Rectangle GetBounds() => new Rectangle(X, Y, Size, Size);

        public void Draw(Graphics g)
        {
            if (IsInvulnerable && DateTime.Now.Millisecond % 200 < 100) return;
            using (Brush b = new SolidBrush(State.Color))
            {
                g.FillEllipse(b, X, Y, Size, Size);
                g.DrawEllipse(Pens.Black, X, Y, Size, Size);
                g.FillEllipse(Brushes.White, X + 8, Y + 10, 10, 10);
                g.FillEllipse(Brushes.White, X + 22, Y + 10, 10, 10);
                g.FillEllipse(Brushes.Black, X + 11, Y + 13, 4, 4);
                g.FillEllipse(Brushes.Black, X + 25, Y + 13, 4, 4);
            }
        }
    }
}