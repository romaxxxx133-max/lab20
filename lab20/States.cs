using System.Drawing;

namespace lab20
{
    public interface IHeroState
    {
        string Name { get; }
        int Speed { get; }
        Color Color { get; }
        void UpdateState(Hero hero);
    }

    public class NormalState : IHeroState
    {
        public string Name => "Normal"; public int Speed => 6; public Color Color => Color.LimeGreen;
        public void UpdateState(Hero hero)
        {
            if (hero.Health <= 0) hero.State = new DefeatedState();
            else if (hero.Health <= 30) hero.State = new WeakenedState();
            else if (hero.Health <= 70) hero.State = new WoundedState();
        }
    }

    public class WoundedState : IHeroState
    {
        public string Name => "Wounded"; public int Speed => 4; public Color Color => Color.Orange;
        public void UpdateState(Hero hero)
        {
            if (hero.Health <= 0) hero.State = new DefeatedState();
            else if (hero.Health > 70) hero.State = new NormalState();
            else if (hero.Health <= 30) hero.State = new WeakenedState();
        }
    }

    public class WeakenedState : IHeroState
    {
        public string Name => "Weakened"; public int Speed => 2; public Color Color => Color.Red;
        public void UpdateState(Hero hero)
        {
            if (hero.Health <= 0) hero.State = new DefeatedState();
            else if (hero.Health > 30) hero.State = new WoundedState();
        }
    }

    public class VictoryState : IHeroState
    {
        public string Name => "VICTORY"; public int Speed => 0; public Color Color => Color.Gold;
        public void UpdateState(Hero hero) { }
    }

    public class DefeatedState : IHeroState
    {
        public string Name => "DEFEATED"; public int Speed => 0; public Color Color => Color.DimGray;
        public void UpdateState(Hero hero) { }
    }
}