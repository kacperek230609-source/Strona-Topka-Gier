using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using MultiGameEloSite.Services;
using MultiGameEloSite.Models;

namespace MultiGameEloSite.Pages.Games
{
    public class GameModel : PageModel
    {
        private readonly IGameLeaderboardService _svc;
        public string Game { get; set; } = string.Empty;
        public List<PlayerElo> Players { get; set; } = new();

        public GameModel(IGameLeaderboardService svc) { _svc = svc; }

        public async Task<IActionResult> OnGet(string game)
        {
            if (string.IsNullOrWhiteSpace(game))
                return RedirectToPage("/Index");

            Game = game;
            Players = (await _svc.GetGameLeaderboardAsync(game)).ToList();
            return Page();
        }
    }
}
