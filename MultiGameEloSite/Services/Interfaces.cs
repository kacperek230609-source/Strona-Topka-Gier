using MultiGameEloSite.Models;

namespace MultiGameEloSite.Services
{
    public interface IGameLeaderboardService
    {
        Task<IReadOnlyList<MultiGameEloSite.Models.PlayerElo>> GetGameLeaderboardAsync(string game);
        Task<IReadOnlyDictionary<string, IReadOnlyList<MultiGameEloSite.Models.PlayerElo>>> GetAllAsync();
    }

    public interface IOverallAggregator
    {
        Task<IReadOnlyList<(string Player, double TotalElo)>> GetOverallAsync();
    }
}

