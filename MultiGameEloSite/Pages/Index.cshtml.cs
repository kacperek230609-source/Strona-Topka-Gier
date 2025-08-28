using Microsoft.AspNetCore.Mvc.RazorPages;
using MultiGameEloSite.Services;

namespace MultiGameEloSite.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IGameLeaderboardService _svc;
        public Dictionary<string, IReadOnlyList<Models.PlayerElo>> Data { get; set; } = new();

        public IndexModel(IGameLeaderboardService svc) { _svc = svc; }

        public async Task OnGet()
        {
            // Get data from configured APIs
            Data = (await _svc.GetAllAsync()).ToDictionary(kv => kv.Key, kv => kv.Value);

            // Inject Minecraft manually as an empty leaderboard
            if (!Data.ContainsKey("Minecraft"))
            {
                Data["Minecraft"] = new List<Models.PlayerElo>();
            }
        }
    }
}
