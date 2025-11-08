namespace SpaceShooterGame.Models
{
    public class GameState
    {
        public int HighScore { get; set; }
        public int TotalGamesPlayed { get; set; }
        public int TotalEnemiesKilled { get; set; }
        public DateTime LastPlayed { get; set; }
        public List<string> UnlockedAchievements { get; set; } = new();
    }
}