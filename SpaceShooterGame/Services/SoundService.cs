using System.Media;
using System.Collections.Generic;

namespace SpaceShooterGame.Services
{
    public class SoundService
    {
        private readonly Dictionary<string, SoundPlayer> _sounds = new();
        private bool _soundEnabled = true;

        public SoundService()
        {
        }

        public void PlaySound(string soundName)
        {
            if (!_soundEnabled) return;
            
            try
            {
                switch (soundName)
                {
                    case "shoot":
                        SystemSounds.Beep.Play();
                        break;
                    case "explosion":
                        SystemSounds.Exclamation.Play();
                        break;
                    case "powerup":
                        SystemSounds.Asterisk.Play();
                        break;
                    case "boss":
                        SystemSounds.Hand.Play();
                        break;
                }
            }
            catch
            {
            }
        }

        public void ToggleSound() => _soundEnabled = !_soundEnabled;
        public bool IsSoundEnabled => _soundEnabled;
    }
}