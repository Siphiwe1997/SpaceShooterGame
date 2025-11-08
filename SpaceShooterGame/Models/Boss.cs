using System.Drawing;
using SpaceShooterGame.Enums;

namespace SpaceShooterGame.Models
{
    public class Boss : Enemy
    {
        public int Phase { get; set; } = 1;
        public float Health { get; set; } = 1000;
        public float MaxHealth { get; set; } = 1000;
        private float _shootTimer;
        private readonly List<Bullet> _bossBullets = new();

        public Boss()
        {
            Type = EnemyType.Boss;
            Width = 120;
            Height = 80;
            SpeedX = 1.5f;
            PointValue = 5000;
            Health = 1000;
            MaxHealth = 1000;
        }

        public override void Update()
        {
            base.Update();
            
            // Boss movement pattern
            Y += (float)Math.Sin(X * 0.05f) * 0.8f;
            
            // Shooting logic
            _shootTimer += 0.016f;
            if (_shootTimer >= 1.5f / Phase) // Faster shooting in higher phases
            {
                Shoot();
                _shootTimer = 0;
            }
            
            // Update boss bullets
            foreach (var bullet in _bossBullets.ToList())
            {
                bullet.Update();
            }
            _bossBullets.RemoveAll(b => !b.IsActive);
            
            // Phase transitions
            if (Health <= MaxHealth * 0.66f && Phase == 1)
            {
                Phase = 2;
                SpeedX *= 1.5f;
            }
            else if (Health <= MaxHealth * 0.33f && Phase == 2)
            {
                Phase = 3;
                SpeedX *= 1.2f;
            }
        }

        private void Shoot()
        {
            if (Phase == 1)
            {
                // Single shot
                _bossBullets.Add(new Bullet
                {
                    X = X + Width / 2 - 2.5f,
                    Y = Y + Height,
                    SpeedY = 4,
                    Damage = 2,
                    IsEnemyBullet = true
                });
            }
            else if (Phase == 2)
            {
                // Triple shot
                for (int i = -1; i <= 1; i++)
                {
                    _bossBullets.Add(new Bullet
                    {
                        X = X + Width / 2 - 2.5f + i * 20,
                        Y = Y + Height,
                        SpeedY = 4,
                        SpeedX = i * 0.5f,
                        Damage = 2,
                        IsEnemyBullet = true
                    });
                }
            }
            else // Phase 3
            {
                // Spread shot
                for (int i = -2; i <= 2; i++)
                {
                    _bossBullets.Add(new Bullet
                    {
                        X = X + Width / 2 - 2.5f,
                        Y = Y + Height,
                        SpeedY = 3,
                        SpeedX = i * 0.8f,
                        Damage = 1,
                        IsEnemyBullet = true
                    });
                }
            }
        }

        public override void Draw(Graphics g)
        {
            // Draw boss
            using var bossBrush = new SolidBrush(Color.DarkRed);
            g.FillRectangle(bossBrush, X, Y, Width, Height);
            using var bossPen = new Pen(Color.Red, 3);
            g.DrawRectangle(bossPen, X, Y, Width, Height);
            
            // Draw details
            using var detailBrush = new SolidBrush(Color.Yellow);
            g.FillRectangle(detailBrush, X + 10, Y + 10, Width - 20, 10);
            g.FillRectangle(detailBrush, X + 10, Y + Height - 20, Width - 20, 10);
            
            // Draw phase indicator
            string phaseText = $"PHASE {Phase}";
            using var phaseFont = new Font("Arial", 8, FontStyle.Bold);
            g.DrawString(phaseText, phaseFont, Brushes.White, X + Width / 2 - 20, Y + Height / 2 - 5);
            
            // Health bar
            var healthBarWidth = 100;
            var healthPercent = Health / MaxHealth;
            g.FillRectangle(Brushes.Red, X + Width/2 - healthBarWidth/2, Y - 20, healthBarWidth, 8);
            g.FillRectangle(Brushes.Green, X + Width/2 - healthBarWidth/2, Y - 20, healthBarWidth * healthPercent, 8);
            g.DrawRectangle(Pens.White, X + Width/2 - healthBarWidth/2, Y - 20, healthBarWidth, 8);
            
            // Draw boss bullets
            foreach (var bullet in _bossBullets)
            {
                bullet.Draw(g);
            }
        }

        public List<Bullet> GetBullets() => _bossBullets;
    }
}