using System.Drawing;

namespace lab20
{
    public class Goal
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Size { get; set; } = 50;

        public Goal(int x, int y)
        {
            X = x;
            Y = y;
        }

        public Rectangle GetBounds() => new Rectangle(X, Y, Size, Size);

        public void Draw(Graphics g)
        {
            // Держак
            g.FillRectangle(Brushes.SaddleBrown, X + 5, Y, 5, Size + 10);

            // Прапор
            Point[] f = {
                new Point(X + 10, Y),
                new Point(X + Size, Y + 15),
                new Point(X + 10, Y + 30)
            };

            g.FillPolygon(Brushes.Gold, f);
            g.DrawPolygon(Pens.Black, f);
        }
    }
}