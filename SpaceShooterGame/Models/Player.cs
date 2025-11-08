using SpaceShooterGame.Enums;
using SpaceShooterGame.Models;
using System.Drawing;

namespace SpaceShooterGame.Models
{
    public class Player : GameObject
    {
        public int Lives { get; set; } = 3;
        public int Score { get; set; }
        public bool IsMovingLeft { get; set; }
        public bool IsMovingRight { get; set; }
        public bool HasShield { get; set; }
        public float SpeedBoost { get; set; } = 1.0f;
        public Weapon CurrentWeapon { get; set; }
        public float InvulnerabilityTimer { get; set; }
        
        private readonly Image _shipImage;
        private readonly Image _shipWithShieldImage;

        public Player()
        {
            Width = 50;
            Height = 40;
            CurrentWeapon = new Weapon { Type = WeaponType.Basic };
            _shipImage = CreateShipImage();
            _shipWithShieldImage = CreateShipWithShieldImage();
        }

        public List<Bullet> Shoot(float currentTime)
        {
            return CurrentWeapon.Fire(this, currentTime);
        }

        public override void Update()
        {
            var speed = 7 * SpeedBoost;
            if (IsMovingLeft) X -= speed;
            if (IsMovingRight) X += speed;
            
            // Keep player in bounds
            X = Math.Max(0, Math.Min(750, X));
            
            // Update invulnerability
            if (InvulnerabilityTimer > 0)
                InvulnerabilityTimer -= 0.016f;
            
            // Gradually reduce speed boost
            if (SpeedBoost > 1.0f)
                SpeedBoost = Math.Max(1.0f, SpeedBoost - 0.001f);
        }

        public override void Draw(Graphics g)
        {
            var image = HasShield ? _shipWithShieldImage : _shipImage;
            g.DrawImage(image, X, Y, Width, Height);
            
            // Draw shield effect
            if (HasShield)
            {
                using var shieldPen = new Pen(Color.Cyan, 3) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
                g.DrawEllipse(shieldPen, X - 5, Y - 5, Width + 10, Height + 10);
            }
            
            // Flash during invulnerability
            if (InvulnerabilityTimer > 0 && (int)(InvulnerabilityTimer * 10) % 2 == 0)
            {
                using var flash = new SolidBrush(Color.FromArgb(100, Color.White));
                g.FillRectangle(flash, X, Y, Width, Height);
            }
        }

        public void TakeDamage()
        {
            if (InvulnerabilityTimer > 0 || HasShield)
            {
                if (HasShield)
                    HasShield = false;
                return;
            }
            
            Lives--;
            InvulnerabilityTimer = 2.0f; // 2 seconds of invulnerability
        }

        private Bitmap CreateShipImage() => CreateShipImageBase(Brushes.LimeGreen);
        private Bitmap CreateShipWithShieldImage() => CreateShipImageBase(Brushes.Cyan);

        private Bitmap CreateShipImageBase(Brush color)
        {
            var bitmap = new Bitmap((int)Width, (int)Height);
            using var g = Graphics.FromImage(bitmap);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            
            var points = new PointF[]
            {
                new(Width / 2, 0),
                new(Width, Height),
                new(Width / 2, Height - 10),
                new(0, Height)
            };
            
            g.FillPolygon(color, points);
            g.DrawPolygon(Pens.White, points);
            g.FillRectangle(Brushes.Yellow, Width / 2 - 5, Height - 5, 10, 5);
            
            return bitmap;
        }
    }
}