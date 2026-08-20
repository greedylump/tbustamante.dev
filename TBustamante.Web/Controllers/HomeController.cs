using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TBustamante.Web.Models;
using TBustamante.Web.Services;

namespace TBustamante.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IPortfolioDataService _portfolioData;
        public HomeController(IPortfolioDataService portfolioData)
        {
            _portfolioData = portfolioData;
        }
        [HttpGet("/")]
        public IActionResult Index()
        {
            var model = new HomePageViewModel
            {
                RecentWork = _portfolioData
                    .GetWorkItems()
                    .Where(x => x.Date.HasValue && !string.IsNullOrWhiteSpace(x.Title))
                    .OrderByDescending(x => x.Date)
                    .Take(3)
                    .ToList(),

                Projects = _portfolioData
                    .GetProjects()
                    .OrderByDescending(x => x.Date)
                    .Take(3)
                    .ToList(),

                SkillGroups = _portfolioData
                    .GetSkillGroups()
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }
        [HttpGet("/about")]
        public IActionResult About()
        {
            return View();
        }

     
        [HttpGet("/work")]
        public IActionResult Work()
        {
            var items = _portfolioData.GetWorkItems();
            var model = new WorkPageViewModel
            {
                Header = new PageHeaderViewModel
                {
                    Eyebrow = "Professional Work",
                    Title = "Systems, integrations, and product features built for real production software.",
                    Lead = "My work has spanned new product development, legacy modernization, workflow automation, payments, third-party integrations, internal tooling, real-time functionality, and technical R&D.",
                    Description = "Much of that experience comes from long-term work on Sengii Connect, a commercial community and collaboration platform, where I contributed across both modern and legacy parts of the application stack."
                },
                Items = items
            };

            return View(model);
        }

        [HttpGet("/projects")]
        public IActionResult Projects()
        {
            var items = _portfolioData.GetProjects();
            var model = new ProjectPageViewModel
            {
                Header = new PageHeaderViewModel
                {
                    Eyebrow = "Projects & R&D",
                    Title = "Projects and research experiments",
                    Lead = "Selected projects, prototypes, and technical experiments.",
                },
                Items = items
            };

            return View(model);
        }

        [HttpGet("/resume")]
        public IActionResult Resume()
        {
            return View();
        }

        [HttpGet("/contact")]
        public IActionResult Contact()
        {
            return View();
        }
        [HttpGet("/skills")]
        public IActionResult Skills()
        {
            var groups = _portfolioData.GetSkillGroups();
            var model = new SkillsPageViewModel
            {
                Header = new PageHeaderViewModel
                {
                    Eyebrow = "Skills & Technologies",
                    Title = "A working stack built around .NET, integrations, and production web applications.",
                    Lead = "My strongest experience is in C# and the Microsoft web stack, with additional work across front-end development, cloud services, integrations, data, and applied AI.",
                    Description = "I also keep part of the stack deliberately in motion: adding current tools, exploring adjacent technical areas, and using projects like this site to stay hands-on with newer application and deployment practices."
                },

                Groups = groups
            };

            return View(model);
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
