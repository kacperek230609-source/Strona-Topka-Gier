using Microsoft.AspNetCore.Mvc.RazorPages;
using MultiGameEloSite.Services;

namespace MultiGameEloSite.Pages
{
    public class OverallModel : PageModel
    {
        private readonly IOverallAggregator _agg;
        public List<(string Player, double TotalElo)> Rankings { get; set; } = new();

        public OverallModel(IOverallAggregator agg) { _agg = agg; }

        public async Task OnGet()
        {
            Rankings = (await _agg.GetOverallAsync()).ToList();
        }
    }
}
