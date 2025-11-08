using System.Drawing;

namespace SpaceShooterGame.Models
{
    public class Bullet : GameObject
    {
        public float LifeTime { get; set; } = 3.0f;
        private float _age;

        public Bullet()
        {
            Width = 5;
            Height = 15;
        }

        public override void Update()
        {
            base.Update();
            _age += 0.016f;
            
            if (_age >= LifeTime)
                IsActive = false;
        }

        public override void Draw(Graphics g)
        {
            var color = IsEnemyBullet ? Brushes.Red : Brushes.Yellow;
            g.FillRectangle(color, X, Y, Width, Height);
            
            // Glow effect
            if (!IsEnemyBullet)
            {
                using var glow = new SolidBrush(Color.FromArgb(100, Color.Yellow));
                g.FillRectangle(glow, X - 1, Y - 1, Width + 2, Height + 2);
            }
        }
    }
}