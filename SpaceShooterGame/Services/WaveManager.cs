using SpaceShooterGame.Models;

namespace SpaceShooterGame.Services
{
    public class WaveManager
    {
        private int _currentWave;
        private float _waveTimer;
        
        public int CurrentWave => _currentWave;
        
        public int GetEnemiesForWave(int wave)
        {
            return 6 + (wave * 2) + (int)Math.Pow(wave * 0.7, 2);
        }
        
        public float GetWaveDuration(int wave)
        {
            return Math.Max(20f, 30f - (wave * 0.5f)); // Waves get faster
        }

        public void Update(float gameTime, MainForm gameForm)
        {
            _waveTimer += 0.016f;
            
            if (_waveTimer >= GetWaveDuration(_currentWave))
            {
                _currentWave++;
                _waveTimer = 0;
                
                if (_currentWave % 5 == 0) // Boss every 5 waves
                {
                    gameForm.SpawnBossPublic();
                }
                else
                {
                    gameForm.SpawnEnemyWavePublic(_currentWave);
                }
            }
        }

        public void Reset()
        {
            _currentWave = 0;
            _waveTimer = 0;
        }
    }
}