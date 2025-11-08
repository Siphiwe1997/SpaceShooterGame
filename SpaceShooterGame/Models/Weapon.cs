using SpaceShooterGame.Enums;

namespace SpaceShooterGame.Models
{
    public class Weapon
    {
        public WeaponType Type { get; set; }
        public float FireRate { get; set; } = 0.3f;
        public int Damage { get; set; } = 1;
        public float LastFired { get; set; }
        
        public List<Bullet> Fire(Player player, float currentTime)
        {
            if (currentTime - LastFired < FireRate) return new List<Bullet>();
            
            LastFired = currentTime;
            
            return Type switch
            {
                WeaponType.Triple => CreateTripleShot(player),
                WeaponType.Laser => CreateLaser(player),
                WeaponType.Spread => CreateSpreadShot(player),
                _ => CreateBasicShot(player)
            };
        }
        
        private List<Bullet> CreateBasicShot(Player player)
        {
            return new List<Bullet>
            {
                new()
                {
                    X = player.X + player.Width / 2 - 2.5f,
                    Y = player.Y - 10,
                    Width = 5,
                    Height = 15,
                    SpeedY = -10,
                    Damage = Damage
                }
            };
        }
        
        private List<Bullet> CreateTripleShot(Player player)
        {
            return new List<Bullet>
            {
                new() { X = player.X + player.Width / 2 - 2.5f, Y = player.Y - 10, Width = 5, Height = 15, SpeedY = -10, Damage = Damage },
                new() { X = player.X + player.Width / 4 - 2.5f, Y = player.Y - 10, Width = 5, Height = 15, SpeedY = -10, Damage = Damage },
                new() { X = player.X + player.Width * 3/4 - 2.5f, Y = player.Y - 10, Width = 5, Height = 15, SpeedY = -10, Damage = Damage }
            };
        }
        
        private List<Bullet> CreateSpreadShot(Player player)
        {
            return new List<Bullet>
            {
                new() { X = player.X + player.Width / 2 - 2.5f, Y = player.Y - 10, Width = 5, Height = 15, SpeedY = -9, SpeedX = 0, Damage = Damage },
                new() { X = player.X + player.Width / 2 - 2.5f, Y = player.Y - 10, Width = 5, Height = 15, SpeedY = -10, SpeedX = -1.5f, Damage = Damage },
                new() { X = player.X + player.Width / 2 - 2.5f, Y = player.Y - 10, Width = 5, Height = 15, SpeedY = -10, SpeedX = 1.5f, Damage = Damage }
            };
        }
        
        private List<Bullet> CreateLaser(Player player)
        {
            return new List<Bullet>
            {
                new()
                {
                    X = player.X + player.Width / 2 - 1.5f,
                    Y = player.Y - 20,
                    Width = 3,
                    Height = 25,
                    SpeedY = -15,
                    Damage = Damage * 2
                }
            };
        }
    }
}