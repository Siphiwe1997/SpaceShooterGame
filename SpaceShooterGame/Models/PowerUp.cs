using SpaceShooterGame.Enums;
using System.Drawing;

namespace SpaceShooterGame.Models
{
    public class PowerUp : GameObject
    {
        public PowerUpType Type { get; set; }
        private float _bobTimer;
        private readonly Image _icon;

        public PowerUp(PowerUpType type)
        {
            Type = type;
            Width = 30;
            Height = 30;
            SpeedY = 1;
            _icon = CreateIcon();
        }

        private Image CreateIcon()
        {
            var bitmap = new Bitmap((int)Width, (int)Height);
            using var g = Graphics.FromImage(bitmap);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            
            var brush = Type switch
            {
                PowerUpType.Health => Brushes.Red,
                PowerUpType.TripleShot => Brushes.Blue,
                PowerUpType.Shield => Brushes.Cyan,
                PowerUpType.Speed => Brushes.Yellow,
                PowerUpType.Bomb => Brushes.Orange,
                PowerUpType.LaserBeam => Brushes.Purple,
                _ => Brushes.White
            };
            
            g.FillEllipse(brush, 2, 2, Width - 4, Height - 4);
            g.DrawEllipse(Pens.White, 2, 2, Width - 4, Height - 4);
            
            // Draw type-specific symbol
            DrawSymbol(g);
            
            return bitmap;
        }

        private void DrawSymbol(Graphics g)
        {
            switch (Type)
            {
                case PowerUpType.Health:
                    g.FillRectangle(Brushes.White, Width/2 - 3, Height/2 - 6, 6, 12);
                    g.FillRectangle(Brushes.White, Width/2 - 6, Height/2 - 3, 12, 6);
                    break;
                case PowerUpType.TripleShot:
                    g.FillRectangle(Brushes.White, Width/2 - 1, Height/2 - 8, 2, 16);
                    g.FillRectangle(Brushes.White, Width/2 - 8, Height/2 - 1, 16, 2);
                    g.FillRectangle(Brushes.White, Width/2 - 8, Height/2 - 8, 16, 2);
                    g.FillRectangle(Brushes.White, Width/2 - 8, Height/2 + 6, 16, 2);
                    break;
                case PowerUpType.Shield:
                    g.DrawEllipse(new Pen(Color.White, 2), Width/2 - 6, Height/2 - 6, 12, 12);
                    break;
                case PowerUpType.Speed:
                    g.FillPolygon(Brushes.White, new PointF[] {
                        new(Width/2, Height/2 - 8),
                        new(Width/2 + 8, Height/2),
                        new(Width/2, Height/2 + 8)
                    });
                    break;
                case PowerUpType.Bomb:
                    g.FillEllipse(Brushes.White, Width/2 - 4, Height/2 - 4, 8, 8);
                    break;
                case PowerUpType.LaserBeam:
                    g.FillRectangle(Brushes.White, Width/2 - 6, Height/2 - 2, 12, 4);
                    break;
            }
        }

        public override void Update()
        {
            base.Update();
            _bobTimer += 0.1f;
            X += (float)Math.Sin(_bobTimer) * 0.5f; // Side-to-side movement
        }

        public override void Draw(Graphics g)
        {
            g.DrawImage(_icon, X, Y, Width, Height);
            
            // Pulsing glow effect
            var pulse = (Math.Sin(_bobTimer * 3) + 1) * 0.3f + 0.4f;
            using var glow = new SolidBrush(Color.FromArgb((int)(100 * pulse), Color.White));
            g.FillEllipse(glow, X - 5, Y - 5, Width + 10, Height + 10);
        }

        public void ApplyEffect(Player player, MainForm gameForm)
        {
            switch (Type)
            {
                case PowerUpType.Health:
                    player.Lives = Math.Min(player.Lives + 1, 5);
                    break;
                case PowerUpType.TripleShot:
                    player.CurrentWeapon = new Weapon { Type = WeaponType.Triple, FireRate = 0.4f };
                    break;
                case PowerUpType.Shield:
                    player.HasShield = true;
                    break;
                case PowerUpType.Speed:
                    player.SpeedBoost = 2.0f;
                    break;
                case PowerUpType.Bomb:
                    gameForm?.ActivateBomb();
                    break;
                case PowerUpType.LaserBeam:
                    player.CurrentWeapon = new Weapon { Type = WeaponType.Laser, FireRate = 0.6f };
                    break;
            }
        }
    }
}