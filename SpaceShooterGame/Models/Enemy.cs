using SpaceShooterGame.Enums;
using System.Drawing;

namespace SpaceShooterGame.Models
{
    public class Enemy : GameObject
    {
        public EnemyType Type { get; set; }
        public int PointValue { get; set; } = 100;
        private readonly Image _enemyImage;
        private float _animationTimer;
        private float _shootCooldown;

        public Enemy(EnemyType type = EnemyType.Basic)
        {
            Type = type;
            
            // Set properties based on type
            switch (type)
            {
                case EnemyType.Fast:
                    Width = 35;
                    Height = 35;
                    SpeedX = 3.0f;
                    PointValue = 150;
                    Health = 1;
                    break;
                case EnemyType.Tank:
                    Width = 60;
                    Height = 60;
                    SpeedX = 0.7f;
                    PointValue = 200;
                    Health = 3;
                    Damage = 2;
                    break;
                case EnemyType.Shooter:
                    Width = 40;
                    Height = 40;
                    SpeedX = 1.8f;
                    PointValue = 250;
                    Health = 2;
                    CanShoot = true;
                    break;
                case EnemyType.Basic:
                default:
                    Width = 40;
                    Height = 40;
                    SpeedX = 1.5f;
                    PointValue = 100;
                    Health = 1;
                    break;
            }
            
            _enemyImage = CreateEnemyImage();
        }

        private Bitmap CreateEnemyImage()
        {
            var bitmap = new Bitmap((int)Width, (int)Height);
            using var g = Graphics.FromImage(bitmap);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            
            // Different colors based on type
            Brush enemyColor = Type switch
            {
                EnemyType.Fast => Brushes.Orange,
                EnemyType.Tank => Brushes.Purple,
                EnemyType.Shooter => Brushes.Blue,
                _ => Brushes.Red
            };
            
            // Draw alien ship
            g.FillEllipse(enemyColor, 5, 5, Width - 10, Height - 10);
            g.DrawEllipse(Pens.White, 5, 5, Width - 10, Height - 10);
            
            // Eyes
            g.FillEllipse(Brushes.White, 10, 15, 8, 8);
            g.FillEllipse(Brushes.White, Width - 18, 15, 8, 8);
            g.FillEllipse(Brushes.Black, 12, 17, 4, 4);
            g.FillEllipse(Brushes.Black, Width - 16, 17, 4, 4);
            
            // Special markings based on type
            if (Type == EnemyType.Shooter)
            {
                g.FillRectangle(Brushes.Yellow, Width / 2 - 3, Height - 8, 6, 3);
            }
            else if (Type == EnemyType.Tank)
            {
                g.FillRectangle(Brushes.Gray, 5, 5, Width - 10, 3);
                g.FillRectangle(Brushes.Gray, 5, Height - 8, Width - 10, 3);
            }
            
            return bitmap;
        }

        public override void Update()
        {
            base.Update();
            _animationTimer += 0.1f;
            
            // Smart movement based on type
            switch (Type)
            {
                case EnemyType.Fast:
                    Y += (float)Math.Sin(_animationTimer) * 1.0f; // More erratic
                    break;
                case EnemyType.Tank:
                    Y += (float)Math.Sin(_animationTimer * 0.5f) * 0.3f; // Slower movement
                    break;
                case EnemyType.Shooter:
                    Y += (float)Math.Sin(_animationTimer) * 0.7f;
                    break;
                default:
                    Y += (float)Math.Sin(_animationTimer) * 0.5f;
                    break;
            }
            
            // Shooting logic for shooter enemies
            if (CanShoot)
            {
                _shootCooldown -= 0.016f;
            }
        }

        public bool CanShootNow()
        {
            if (!CanShoot) return false;
            if (_shootCooldown > 0) return false;
            
            _shootCooldown = 2.0f; // 2 second cooldown
            return true;
        }

        public override void Draw(Graphics g)
        {
            g.DrawImage(_enemyImage, X, Y, Width, Height);
        }
    }
}