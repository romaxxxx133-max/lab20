using System.Drawing;

namespace lab20
{
    public class Enemy
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Size { get; set; } = 40;
        public int Damage { get; set; } = 10;

        public Enemy(int x, int y)
        {
            X = x;
            Y = y;
        }

        public Rectangle GetBounds() => new Rectangle(X, Y, Size, Size);

        public void Draw(Graphics g)
        {
            // Тінь
            g.FillEllipse(new SolidBrush(Color.FromArgb(40, 0, 0, 0)), X + 5, Y + Size - 5, Size - 10, 10);

            // Шипи
            Point[] p = {
                new Point(X, Y + Size),
                new Point(X + Size / 2, Y),
                new Point(X + Size, Y + Size)
            };

            using (var br = new System.Drawing.Drawing2D.LinearGradientBrush(GetBounds(), Color.Red, Color.DarkRed, 45f))
                g.FillPolygon(br, p);

            g.DrawPolygon(new Pen(Color.Black, 2), p);
        }
    }
}