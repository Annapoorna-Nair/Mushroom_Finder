using System.Text.Json;

using Microsoft.AspNetCore.Mvc.RazorPages;



namespace Mushroom_Finder.Pages

{

    public class Search_csModel : PageModel

    {

        private readonly IWebHostEnvironment _environment;



        public Search_csModel(IWebHostEnvironment environment)

        {

            _environment = environment;

        }



        public List<Mushroom> Mushrooms { get; private set; } = [];



        public List<string> Regions { get; private set; } = [];



        public List<string> Seasons { get; private set; } = [];



        public void OnGet()

        {

            var dataPath = Path.Combine(_environment.ContentRootPath, "Data", "Mushroom_Search.json");

            var json = System.IO.File.ReadAllText(dataPath);

            Mushrooms = JsonSerializer.Deserialize<List<Mushroom>>(json, new JsonSerializerOptions

            {

                PropertyNameCaseInsensitive = true

            }) ?? [];



            Regions = Mushrooms

            .SelectMany(mushroom => mushroom.Regions)

            .Where(region => !string.Equals(region, "NA", StringComparison.OrdinalIgnoreCase))

            .Distinct(StringComparer.OrdinalIgnoreCase)

            .OrderBy(region => region, StringComparer.OrdinalIgnoreCase)

            .ToList();



            Seasons = Mushrooms

            .SelectMany(mushroom => mushroom.Seasons)

            .Where(season => !string.Equals(season, "NA", StringComparison.OrdinalIgnoreCase))

            .Distinct(StringComparer.OrdinalIgnoreCase)

            .OrderBy(season => season, StringComparer.OrdinalIgnoreCase)

            .ToList();

        }



        public sealed class Mushroom

        {

            public string ScientificName { get; set; } = string.Empty;



            public string Slug { get; set; } = string.Empty;



            public string ImageUrl { get; set; } = string.Empty;



            public List<string> Regions { get; set; } = [];



            public List<string> States { get; set; } = [];



            public List<string> Seasons { get; set; } = [];



            public string AttributionText { get; set; } = string.Empty;



            public string SourceUrl { get; set; } = string.Empty;

        }

    }

}

