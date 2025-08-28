namespace MultiGameEloSite.Models
{
    public class PlayerElo
    {
        public string Username { get; set; } = string.Empty;
        public int Elo { get; set; }

        // Alias so Razor pages using PlayerName still work
        public string PlayerName
        {
            get => Username;
            set => Username = value;
        }
    }
}
