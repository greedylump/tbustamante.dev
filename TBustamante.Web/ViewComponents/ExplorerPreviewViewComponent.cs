using Microsoft.AspNetCore.Mvc;
using TBustamante.Web.Services;

namespace TBustamante.Web.ViewComponents
{
    public sealed class ExplorerPreviewViewComponent : ViewComponent
    {
        private readonly IPortfolioDataService _service;

        public ExplorerPreviewViewComponent(IPortfolioDataService service)
        {
            _service = service;
        }

        public IViewComponentResult Invoke(string section)
        {
            IReadOnlyList<string> items = section.ToLowerInvariant() switch
            {
                "work" => _service
                    .GetWorkItems()
                    .Where(x => !string.IsNullOrWhiteSpace(x.Title))
                    .Take(3)
                    .Select(x => x.Title)
                    .ToList(),

                "projects" => _service
                    .GetProjects()
                    .Where(x => !string.IsNullOrWhiteSpace(x.Name))
                    .Take(3)
                    .Select(x => x.Name)
                    .ToList(),

                _ => []
            };

            return View(new ExplorerPreviewModel
            {
                Items = items
            });
        }
    }
}