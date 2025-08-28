using System.Net.Http.Json;
using MultiGameEloSite.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace MultiGameEloSite.Services
{
    public class GameLeaderboardService : IGameLeaderboardService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly ILogger<GameLeaderboardService> _logger;

        public GameLeaderboardService(HttpClient httpClient, IConfiguration config, ILogger<GameLeaderboardService> logger)
        {
            _httpClient = httpClient;
            _config = config;
            _logger = logger;
        }

        public async Task<IReadOnlyList<PlayerElo>> GetGameLeaderboardAsync(string game)
        {
            if (string.Equals(game, "CS2", StringComparison.OrdinalIgnoreCase))
            {
                return await GetCs2LeaderboardAsync();
            }

            return GetCustomLeaderboard(game);
        }

        public async Task<IReadOnlyDictionary<string, IReadOnlyList<PlayerElo>>> GetAllAsync()
        {
            var result = new Dictionary<string, IReadOnlyList<PlayerElo>>
            {
                ["CS2"] = await GetCs2LeaderboardAsync(),
                ["Fortnite"] = GetCustomLeaderboard("Fortnite"),
                ["Valorant"] = GetCustomLeaderboard("Valorant"),
                ["Minecraft"] = GetCustomLeaderboard("Minecraft")
            };

            return result;
        }

        private async Task<IReadOnlyList<PlayerElo>> GetCs2LeaderboardAsync()
        {
            try
            {
                var url = _config["ExternalApis:FaceitLeaderboard"];
                var apiKey = _config["Faceit:ApiKey"];

                if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(apiKey))
                {
                    _logger.LogError("Faceit API configuration missing!");
                    return new List<PlayerElo>();
                }

                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Add("Authorization", $"Bearer {apiKey}");

                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Faceit API request failed: {Status}", response.StatusCode);
                    return new List<PlayerElo>();
                }

                var json = await response.Content.ReadFromJsonAsync<JsonElement>();

                var items = json.GetProperty("items").EnumerateArray();

                return items.Select(item => new PlayerElo
                {
                    Username = item.GetProperty("nickname").GetString() ?? "Unknown",
                    Elo = item.GetProperty("faceit_elo").GetInt32()
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching CS2 leaderboard");
                return new List<PlayerElo>();
            }
        }

        private IReadOnlyList<PlayerElo> GetCustomLeaderboard(string game)
        {
            var section = _config.GetSection($"CustomData:{game}");
            if (!section.Exists()) return new List<PlayerElo>();

            var players = new List<PlayerElo>();
            foreach (var child in section.GetChildren())
            {
                if (int.TryParse(child["Elo"], out var elo))
                {
                    players.Add(new PlayerElo
                    {
                        Username = child["Username"] ?? "Unknown",
                        Elo = elo
                    });
                }
            }

            return players;
        }
    }
}
