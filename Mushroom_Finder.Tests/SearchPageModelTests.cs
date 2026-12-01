using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Mushroom_Finder.Models;
using Mushroom_Finder.Services;

namespace Mushroom_Finder.Pages
{
    public class Search_csModel : PageModel
    {
        private readonly IMushroomCatalog _catalog;
        private readonly ILogger<Search_csModel> _logger;

        public Search_csModel(
            IMushroomCatalog catalog,
            ILogger<Search_csModel> logger)
        {
            _catalog = catalog;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public List<Mushroom> Mushrooms { get; private set; } = [];

        public List<string> Regions { get; private set; } = [];

        public List<string> Seasons { get; private set; } = [];

        public void OnGet()
        {
            try
            {
                Mushrooms = _catalog.GetAll().ToList();
            }
            catch (Exception exception)
            {
                Mushrooms = [];
                _logger.LogError(exception, "Failed to load the mushroom catalog.");
            }

            Regions = Mushrooms
                .SelectMany(mushroom => mushroom.Regions)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(region => region, StringComparer.OrdinalIgnoreCase)
                .ToList();

            Seasons = Mushrooms
                .SelectMany(mushroom => mushroom.Seasons)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(season => season, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
    }
}
