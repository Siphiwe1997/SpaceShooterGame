using System.Diagnostics;
using SpaceShooterGame.Models;
using SpaceShooterGame.Services;
using SpaceShooterGame.Enums;
using System.Drawing;
using System.Drawing.Text;

namespace SpaceShooterGame;

public partial class MainForm : Form
{
    private readonly System.Windows.Forms.Timer _gameTimer;
    private readonly Stopwatch _stopwatch;
    private readonly Font _gameFont;
    private readonly Font _bigFont;
    
    // Game objects
    private Player _player;
    private readonly List<Enemy> _enemies;
    private readonly List<Bullet> _bullets;
    private readonly List<PowerUp> _powerUps;
    private Boss _currentBoss;
    
    // Services
    private readonly SoundService _soundService;
    private readonly SaveGameService _saveService;
    private readonly ParticleSystem _particleSystem;
    private readonly WaveManager _waveManager;
    
    // Game state
    private readonly HashSet<Keys> _pressedKeys;
    private float _gameTime;
    private float _deltaTime;
    private int _level;
    private bool _gameRunning;
    private bool _isPaused;
    private GameState _gameState;
    private int _enemiesKilledThisWave;
    private int _enemiesToSpawn;
    private float _waveTimer;
    private bool _waitingForWave;
    
    // Visual effects
    private float _screenShakeTimer;
    private float _screenShakeIntensity;
    private readonly Random _random;

    public MainForm()
    {
        InitializeComponent();
        
        // Set up form properties
        DoubleBuffered = true;
        ClientSize = new Size(800, 600);
        Text = "Space Shooter Game";
        BackColor = Color.Black;
        
        // Initialize fonts
        _gameFont = new Font("Arial", 12, FontStyle.Bold);
        _bigFont = new Font("Arial", 36, FontStyle.Bold);
        
        // Initialize game objects
        _player = new Player();
        _enemies = new List<Enemy>();
        _bullets = new List<Bullet>();
        _powerUps = new List<PowerUp>();
        _random = new Random();
        _pressedKeys = new HashSet<Keys>();
        
        // Initialize services
        _soundService = new SoundService();
        _saveService = new SaveGameService();
        _particleSystem = new ParticleSystem();
        _waveManager = new WaveManager();
        _gameState = _saveService.LoadGame();
        
        // Initialize game state
        _level = 1;
        _gameRunning = true;
        _isPaused = false;
        
        _stopwatch = new Stopwatch();
        _gameTimer = new System.Windows.Forms.Timer { Interval = 16 }; // ~60 FPS
        _gameTimer.Tick += GameLoop;
        
        InitializeGame();
        
        // Start the game
        _stopwatch.Start();
        _gameTimer.Start();
        
        // Focus the form for keyboard input
        Focus();
        KeyPreview = true;
    }

    private void InitializeGame()
    {
        _player = new Player { X = 375, Y = 500 };
        _enemies.Clear();
        _bullets.Clear();
        _powerUps.Clear();
        _currentBoss = null;
        _particleSystem.Clear();
        _waveManager.Reset();
        
        _level = 1;
        _gameTime = 0;
        _enemiesKilledThisWave = 0;
        _enemiesToSpawn = 8;
        _waveTimer = 0;
        _waitingForWave = false;
        
        SpawnEnemyWavePublic(_level);
        
        _screenShakeTimer = 0;
        _screenShakeIntensity = 0;
    }

    public void SpawnEnemyWavePublic(int waveNumber)
    {
        int enemyCount = _waveManager.GetEnemiesForWave(waveNumber);
        _enemiesToSpawn = enemyCount;
        _enemiesKilledThisWave = 0;
        
        for (int i = 0; i < enemyCount; i++)
        {
            SpawnEnemy(waveNumber);
        }
        
        _waitingForWave = false;
    }

    private void SpawnEnemy(int waveNumber)
    {
        EnemyType enemyType = GetRandomEnemyType(waveNumber);
        Enemy enemy = new Enemy(enemyType);
        
        enemy.X = _random.Next(50, ClientSize.Width - 50);
        enemy.Y = -40 - _random.Next(100);
        
        // Apply wave difficulty
        ApplyWaveDifficulty(enemy, waveNumber);
        
        _enemies.Add(enemy);
    }

    private EnemyType GetRandomEnemyType(int waveNumber)
    {
        var roll = _random.Next(100);
        
        if (waveNumber >= 10 && roll < 10) return EnemyType.Shooter;
        if (waveNumber >= 6 && roll < 25) return EnemyType.Tank;
        if (waveNumber >= 3 && roll < 45) return EnemyType.Fast;
        
        return EnemyType.Basic;
    }

    private void ApplyWaveDifficulty(Enemy enemy, int wave)
    {
        float multiplier = 1.0f + (wave * 0.1f);
        enemy.SpeedX *= multiplier;
        enemy.Health *= multiplier;
        enemy.PointValue = (int)(enemy.PointValue * multiplier);
    }

    public void SpawnBossPublic()
    {
        _currentBoss = new Boss
        {
            X = ClientSize.Width / 2 - 60,
            Y = 50,
            Health = 800 + (_level * 200),
            MaxHealth = 800 + (_level * 200)
        };
        
        // Clear existing enemies during boss fight
        _enemies.Clear();
        _soundService.PlaySound("boss");
    }

    public void ActivateBomb()
    {
        // Clear all enemies and enemy bullets
        foreach (var enemy in _enemies.ToList())
        {
            _player.Score += enemy.PointValue;
            _particleSystem.CreateExplosion(enemy.X + enemy.Width / 2, enemy.Y + enemy.Height / 2, Color.Orange, 15);
            _enemies.Remove(enemy);
        }
        
        // Clear enemy bullets
        foreach (var bullet in _bullets.ToList().Where(b => b.IsEnemyBullet))
        {
            bullet.IsActive = false;
        }
        
        _soundService.PlaySound("explosion");
        AddScreenShake(1.5f, 20.0f);
    }

    private void SpawnPowerUp(float x, float y)
    {
        if (_random.NextDouble() > 0.3) return; // 30% chance to spawn power-up
        
        var powerUpTypes = Enum.GetValues<PowerUpType>();
        var type = powerUpTypes[_random.Next(powerUpTypes.Length)];
        
        var powerUp = new PowerUp(type)
        {
            X = x,
            Y = y,
            SpeedY = 2.0f
        };
        
        _powerUps.Add(powerUp);
    }

    private void GameLoop(object? sender, EventArgs e)
    {
        if (!_gameRunning) return;
        
        _deltaTime = _stopwatch.ElapsedMilliseconds / 1000f;
        _gameTime += _deltaTime;
        _stopwatch.Restart();
        
        if (!_isPaused)
        {
            UpdateGame();
        }
        
        Invalidate();
    }

    private void UpdateGame()
    {
        // Update screen shake
        if (_screenShakeTimer > 0)
        {
            _screenShakeTimer -= _deltaTime;
        }
        
        // Update game objects
        _player.Update();
        UpdateEnemies();
        UpdateBullets();
        UpdatePowerUps();
        UpdateBoss();
        _particleSystem.Update();
        
        // Update wave system
        UpdateWaveSystem();
        
        CheckCollisions();
        HandleInput();
        
        // Auto-spawn power-ups occasionally
        if (_random.NextDouble() < 0.002)
        {
            SpawnPowerUp(_random.Next(100, ClientSize.Width - 100), -30);
        }
        
        // Update wave manager
        _waveManager.Update(_gameTime, this);
    }

    private void UpdateWaveSystem()
    {
        if (_currentBoss != null) return;
        
        if (_enemies.Count == 0 && !_waitingForWave)
        {
            _waitingForWave = true;
            _waveTimer = 3.0f;
        }
        
        if (_waitingForWave)
        {
            _waveTimer -= _deltaTime;
            if (_waveTimer <= 0)
            {
                _level++;
                if (_level % 5 == 0)
                {
                    SpawnBossPublic();
                }
                else
                {
                    SpawnEnemyWavePublic(_level);
                }
            }
        }
    }

    private void UpdateEnemies()
    {
        bool changeDirection = false;
        
        foreach (var enemy in _enemies.ToList())
        {
            if (!enemy.IsActive)
            {
                _enemies.Remove(enemy);
                continue;
            }
            
            enemy.Update();
            
            // Check bounds for direction change
            if (enemy.X <= 0 || enemy.X >= ClientSize.Width - enemy.Width)
                changeDirection = true;
                
            // Check if enemies reached bottom
            if (enemy.Y >= ClientSize.Height - 100)
            {
                GameOver();
                return;
            }
            
            // Enemy shooting logic
            if (enemy.CanShootNow())
            {
                _bullets.Add(new Bullet
                {
                    X = enemy.X + enemy.Width / 2 - 2.5f,
                    Y = enemy.Y + enemy.Height,
                    Width = 5,
                    Height = 15,
                    SpeedY = 4.0f,
                    Damage = 1,
                    IsEnemyBullet = true
                });
                _soundService.PlaySound("shoot");
            }
        }
        
        // Change direction if any enemy hit the wall
        if (changeDirection)
        {
            foreach (var enemy in _enemies)
            {
                enemy.SpeedX *= -1;
                enemy.Y += 25;
            }
        }
    }

    private void UpdateBullets()
    {
        foreach (var bullet in _bullets.ToList())
        {
            if (!bullet.IsActive)
            {
                _bullets.Remove(bullet);
                continue;
            }
            
            bullet.Update();
            
            // Remove bullets that go off screen
            if (bullet.Y < -50 || bullet.Y > ClientSize.Height + 50)
                bullet.IsActive = false;
        }
    }

    private void UpdatePowerUps()
    {
        foreach (var powerUp in _powerUps.ToList())
        {
            if (!powerUp.IsActive)
            {
                _powerUps.Remove(powerUp);
                continue;
            }
            
            powerUp.Update();
            
            // Remove power-ups that go off screen
            if (powerUp.Y > ClientSize.Height + 50)
                powerUp.IsActive = false;
        }
    }

    private void UpdateBoss()
    {
        if (_currentBoss == null) return;
        
        _currentBoss.Update();
        
        // Update boss bullets
        foreach (var bullet in _currentBoss.GetBullets().ToList())
        {
            bullet.Update();
            if (bullet.Y > ClientSize.Height + 50)
                bullet.IsActive = false;
        }
        
        // Check if boss is defeated
        if (_currentBoss.Health <= 0)
        {
            _player.Score += _currentBoss.PointValue;
            _particleSystem.CreateExplosion(_currentBoss.X + _currentBoss.Width / 2, 
                _currentBoss.Y + _currentBoss.Height / 2, Color.Purple, 80);
            _soundService.PlaySound("explosion");
            AddScreenShake(2.0f, 10.0f);
            _currentBoss = null;
            _waitingForWave = true;
            _waveTimer = 2.0f;
        }
    }

    private void HandleInput()
    {
        // Movement
        _player.IsMovingLeft = _pressedKeys.Contains(Keys.Left) || _pressedKeys.Contains(Keys.A);
        _player.IsMovingRight = _pressedKeys.Contains(Keys.Right) || _pressedKeys.Contains(Keys.D);
        
        // Shooting
        if (_pressedKeys.Contains(Keys.Space) || _pressedKeys.Contains(Keys.Up) || _pressedKeys.Contains(Keys.W))
        {
            var newBullets = _player.Shoot(_gameTime);
            if (newBullets.Count > 0)
            {
                _bullets.AddRange(newBullets);
                _soundService.PlaySound("shoot");
                
                // Add muzzle flash particles
                foreach (var bullet in newBullets)
                {
                    _particleSystem.CreateExplosion(bullet.X + bullet.Width / 2, 
                        bullet.Y + bullet.Height, Color.Yellow, 3);
                }
            }
        }
        
        // Bomb (clear screen)
        if (_pressedKeys.Contains(Keys.B) && _player.Score >= 1000)
        {
            _player.Score -= 1000;
            ActivateBomb();
        }
    }

    private void CheckCollisions()
    {
        // Player bullets vs Enemies
        foreach (var bullet in _bullets.ToList().Where(b => !b.IsEnemyBullet))
        {
            foreach (var enemy in _enemies.ToList())
            {
                if (bullet.CollidesWith(enemy))
                {
                    HandleBulletHit(bullet, enemy);
                    break;
                }
            }
            
            // Player bullets vs Boss
            if (_currentBoss != null && bullet.CollidesWith(_currentBoss))
            {
                _currentBoss.Health -= bullet.Damage;
                bullet.IsActive = false;
                _particleSystem.CreateExplosion(bullet.X, bullet.Y, Color.Purple, 8);
                _soundService.PlaySound("shoot");
            }
        }
        
        // Enemy bullets vs Player
        foreach (var bullet in _bullets.ToList().Where(b => b.IsEnemyBullet))
        {
            if (bullet.CollidesWith(_player))
            {
                _player.TakeDamage();
                bullet.IsActive = false;
                _particleSystem.CreateExplosion(bullet.X, bullet.Y, Color.Red, 8);
                _soundService.PlaySound("explosion");
                AddScreenShake(0.5f, 8.0f);
                
                if (_player.Lives <= 0)
                {
                    GameOver();
                    return;
                }
            }
        }
        
        // Boss bullets vs Player
        if (_currentBoss != null)
        {
            foreach (var bullet in _currentBoss.GetBullets().ToList())
            {
                if (bullet.CollidesWith(_player))
                {
                    _player.TakeDamage();
                    bullet.IsActive = false;
                    _particleSystem.CreateExplosion(bullet.X, bullet.Y, Color.Purple, 10);
                    _soundService.PlaySound("explosion");
                    AddScreenShake(0.5f, 8.0f);
                    
                    if (_player.Lives <= 0)
                    {
                        GameOver();
                        return;
                    }
                }
            }
        }
        
        // Enemies vs Player (collision damage)
        foreach (var enemy in _enemies.ToList())
        {
            if (enemy.CollidesWith(_player))
            {
                _player.TakeDamage();
                _enemies.Remove(enemy);
                _particleSystem.CreateExplosion(enemy.X + enemy.Width / 2, enemy.Y + enemy.Height / 2, Color.Red, 20);
                _soundService.PlaySound("explosion");
                AddScreenShake(0.7f, 12.0f);
                
                if (_player.Lives <= 0)
                {
                    GameOver();
                    return;
                }
                break;
            }
        }
        
        // Power-ups vs Player
        foreach (var powerUp in _powerUps.ToList())
        {
            if (powerUp.CollidesWith(_player))
            {
                powerUp.ApplyEffect(_player, this);
                _powerUps.Remove(powerUp);
                _soundService.PlaySound("powerup");
                _particleSystem.CreateExplosion(powerUp.X + powerUp.Width / 2, powerUp.Y + powerUp.Height / 2, Color.Gold, 15);
            }
        }
    }

    private void HandleBulletHit(Bullet bullet, Enemy enemy)
    {
        enemy.Health -= bullet.Damage;
        bullet.IsActive = false;
        
        if (enemy.Health <= 0)
        {
            _enemies.Remove(enemy);
            _player.Score += enemy.PointValue;
            _enemiesKilledThisWave++;
            _gameState.TotalEnemiesKilled++;
            
            _particleSystem.CreateExplosion(enemy.X + enemy.Width / 2, enemy.Y + enemy.Height / 2, Color.Red, 15);
            _soundService.PlaySound("explosion");
            AddScreenShake(0.3f, 5.0f);
            
            SpawnPowerUp(enemy.X, enemy.Y);
        }
        else
        {
            _particleSystem.CreateExplosion(bullet.X, bullet.Y, Color.Orange, 5);
        }
    }

    private void AddScreenShake(float duration, float intensity)
    {
        _screenShakeTimer = duration;
        _screenShakeIntensity = intensity;
    }

    private void GameOver()
    {
        _gameRunning = false;
        _gameTimer.Stop();
        
        // Big explosion effect
        _particleSystem.CreateExplosion(_player.X + _player.Width / 2, _player.Y + _player.Height / 2, Color.White, 50);
        AddScreenShake(2.0f, 20.0f);
        _soundService.PlaySound("explosion");
        
        // Save high score
        if (_player.Score > _gameState.HighScore)
        {
            _gameState.HighScore = _player.Score;
        }
        _gameState.TotalGamesPlayed++;
        _gameState.LastPlayed = DateTime.Now;
        _saveService.SaveGame(_gameState);
    }

    private void RestartGame()
    {
        _gameTimer.Stop();
        _stopwatch.Reset();
        
        InitializeGame();
        
        _gameRunning = true;
        _isPaused = false;
        
        _stopwatch.Start();
        _gameTimer.Start();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        
        // Apply screen shake
        float shakeX = 0, shakeY = 0;
        if (_screenShakeTimer > 0)
        {
            shakeX = (float)(_random.NextDouble() - 0.5) * _screenShakeIntensity;
            shakeY = (float)(_random.NextDouble() - 0.5) * _screenShakeIntensity;
        }
        g.TranslateTransform(shakeX, shakeY);
        
        // Draw space background with stars
        DrawBackground(g);
        
        // Draw game objects
        foreach (var enemy in _enemies)
            enemy.Draw(g);
            
        foreach (var bullet in _bullets)
            bullet.Draw(g);
            
        foreach (var powerUp in _powerUps)
            powerUp.Draw(g);
            
        _currentBoss?.Draw(g);
        _player.Draw(g);
        
        // Draw particle system
        _particleSystem.Draw(g);
        
        // Draw HUD
        DrawHUD(g);
        
        // Draw wave transition message
        if (_waitingForWave && _currentBoss == null)
        {
            DrawWaveTransitionMessage(g);
        }
        
        // Draw game over screen
        if (!_gameRunning)
        {
            DrawGameOverScreen(g);
        }
        
        // Draw pause screen
        if (_isPaused)
        {
            DrawPauseScreen(g);
        }
    }

    private void DrawBackground(Graphics g)
    {
        g.Clear(Color.Black);
        
        // Draw stars
        for (int i = 0; i < 200; i++)
        {
            var starX = (i * 997) % ClientSize.Width;
            var starY = (i * 647) % ClientSize.Height;
            var brightness = (i % 3) switch { 0 => 200, 1 => 150, _ => 100 };
            using var starBrush = new SolidBrush(Color.FromArgb(brightness, brightness, brightness));
            g.FillRectangle(starBrush, starX, starY, 2, 2);
        }
        
        // Draw nebula background effect
        using var nebulaBrush = new SolidBrush(Color.FromArgb(30, 0, 50, 100));
        g.FillRectangle(nebulaBrush, 0, 0, ClientSize.Width, ClientSize.Height);
    }

    private void DrawHUD(Graphics g)
    {
        // Score and stats
        g.DrawString($"Score: {_player.Score}", _gameFont, Brushes.White, 10, 10);
        g.DrawString($"High Score: {_gameState.HighScore}", _gameFont, Brushes.Yellow, 10, 35);
        g.DrawString($"Level: {_level}", _gameFont, Brushes.Cyan, 10, 60);
        g.DrawString($"Lives: {_player.Lives}", _gameFont, Brushes.Lime, 10, 85);
        
        // Weapon info
        string weaponInfo = _player.CurrentWeapon.Type switch
        {
            WeaponType.Triple => "TRIPLE SHOT",
            WeaponType.Laser => "LASER BEAM",
            WeaponType.Spread => "SPREAD SHOT",
            _ => "STANDARD"
        };
        g.DrawString($"Weapon: {weaponInfo}", _gameFont, Brushes.Orange, 10, 110);
        
        // Boss health bar
        if (_currentBoss != null)
        {
            var bossHealthPercent = _currentBoss.Health / _currentBoss.MaxHealth;
            var barWidth = 300;
            var barHeight = 20;
            var barX = ClientSize.Width / 2 - barWidth / 2;
            var barY = 10;
            
            g.FillRectangle(Brushes.DarkRed, barX, barY, barWidth, barHeight);
            g.FillRectangle(Brushes.Red, barX, barY, barWidth * bossHealthPercent, barHeight);
            g.DrawRectangle(Pens.White, barX, barY, barWidth, barHeight);
            g.DrawString($"BOSS HP: {_currentBoss.Health:F0}/{_currentBoss.MaxHealth:F0}", 
                _gameFont, Brushes.White, barX, barY + 25);
        }
        
        // Power-up indicators
        if (_player.HasShield)
        {
            g.DrawString("SHIELD ACTIVE", _gameFont, Brushes.Cyan, ClientSize.Width - 150, 10);
        }
        if (_player.SpeedBoost > 1.0f)
        {
            g.DrawString($"SPEED BOOST: {_player.SpeedBoost:F1}x", _gameFont, Brushes.Yellow, ClientSize.Width - 200, 35);
        }
        
        // Sound indicator
        g.DrawString($"Sound: {(_soundService.IsSoundEnabled ? "ON" : "OFF")}", _gameFont, Brushes.Gray, ClientSize.Width - 120, ClientSize.Height - 30);
    }

    private void DrawWaveTransitionMessage(Graphics g)
    {
        var message = _level == 1 ? "GET READY!" : $"WAVE {_level} INCOMING!";
        var textSize = g.MeasureString(message, _bigFont);
        var x = ClientSize.Width / 2 - textSize.Width / 2;
        var y = ClientSize.Height / 2 - textSize.Height / 2;
        
        // Background
        g.FillRectangle(new SolidBrush(Color.FromArgb(128, 0, 0, 50)), 
            x - 20, y - 20, textSize.Width + 40, textSize.Height + 40);
        
        // Text with glow effect
        for (int i = 0; i < 3; i++)
        {
            g.DrawString(message, _bigFont, Brushes.Cyan, x - i, y - i);
            g.DrawString(message, _bigFont, Brushes.Cyan, x + i, y + i);
        }
        g.DrawString(message, _bigFont, Brushes.White, x, y);
        
        // Countdown
        var countdown = $"Starting in: {_waveTimer:F1}";
        var countdownSize = g.MeasureString(countdown, _gameFont);
        g.DrawString(countdown, _gameFont, Brushes.Yellow, 
            ClientSize.Width / 2 - countdownSize.Width / 2, y + textSize.Height + 20);
    }

    private void DrawGameOverScreen(Graphics g)
    {
        var overlay = new SolidBrush(Color.FromArgb(180, 0, 0, 0));
        g.FillRectangle(overlay, ClientRectangle);
        
        var gameOverText = "GAME OVER";
        var textSize = g.MeasureString(gameOverText, _bigFont);
        var x = ClientSize.Width / 2 - textSize.Width / 2;
        var y = ClientSize.Height / 2 - textSize.Height - 50;
        
        // Glow effect
        for (int i = 0; i < 5; i++)
        {
            g.DrawString(gameOverText, _bigFont, Brushes.DarkRed, x - i, y - i);
            g.DrawString(gameOverText, _bigFont, Brushes.DarkRed, x + i, y + i);
        }
        g.DrawString(gameOverText, _bigFont, Brushes.Red, x, y);
        
        // Stats
        g.DrawString($"Final Score: {_player.Score}", _gameFont, Brushes.White, 
            ClientSize.Width / 2 - 100, y + textSize.Height + 20);
        g.DrawString($"High Score: {_gameState.HighScore}", _gameFont, Brushes.Yellow, 
            ClientSize.Width / 2 - 100, y + textSize.Height + 50);
        g.DrawString($"Wave Reached: {_level}", _gameFont, Brushes.Cyan, 
            ClientSize.Width / 2 - 100, y + textSize.Height + 80);
        g.DrawString("Press R to Restart", _gameFont, Brushes.Lime, 
            ClientSize.Width / 2 - 100, y + textSize.Height + 120);
    }

    private void DrawPauseScreen(Graphics g)
    {
        var overlay = new SolidBrush(Color.FromArgb(128, 0, 0, 0));
        g.FillRectangle(overlay, ClientRectangle);
        
        var pauseText = "PAUSED";
        var textSize = g.MeasureString(pauseText, _bigFont);
        var x = ClientSize.Width / 2 - textSize.Width / 2;
        var y = ClientSize.Height / 2 - textSize.Height / 2;
        
        g.DrawString(pauseText, _bigFont, Brushes.White, x, y);
        g.DrawString("Press P to continue", _gameFont, Brushes.Yellow, 
            ClientSize.Width / 2 - 80, y + textSize.Height + 20);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        _pressedKeys.Add(e.KeyCode);
        
        if (e.KeyCode == Keys.R && !_gameRunning)
        {
            RestartGame();
        }
        else if (e.KeyCode == Keys.P)
        {
            _isPaused = !_isPaused;
        }
        else if (e.KeyCode == Keys.M)
        {
            _soundService.ToggleSound();
        }
        else if (e.KeyCode == Keys.Escape)
        {
            Close();
        }
        
        base.OnKeyDown(e);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        _pressedKeys.Remove(e.KeyCode);
        base.OnKeyUp(e);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _gameTimer?.Stop();
        _gameFont?.Dispose();
        _bigFont?.Dispose();
        base.OnFormClosed(e);
    }
}