using TBustamante.Web.Models;
using System.Linq;

namespace TBustamante.Web.Services
{
    public interface IPortfolioDataService
    {
        IReadOnlyList<WorkItemViewModel> GetWorkItems();
        IReadOnlyList<ProjectItemViewModel> GetProjects();
        IReadOnlyList<SkillGroupViewModel> GetSkillGroups();
    }

    public sealed class MockPortfolioDataService : IPortfolioDataService
    {
        public IReadOnlyList<WorkItemViewModel> GetWorkItems()
        {
            var items = new WorkItemViewModel[]
            {
                new WorkItemViewModel
        {
            Category = "Advertising & Analytics",
            Title = "Sponsored Content Platform",
            Paragraphs =
            [
                "Designed and implemented an advertising subsystem for community websites, covering both administrative workflows and runtime delivery.",
                "The system included campaign and advertisement management, eligibility and selection rules, clustered placement strategies, rendering, impression and click tracking, metrics, reporting, and snapshot generation.",
                "The feature crossed controllers, services, models, persistence, Razor views, client-side behavior, and styling, making it one of the broader end-to-end systems I have implemented within the platform."
            ],
            Meta = "C# · ASP.NET MVC · SQL Server · JavaScript · Razor",
            LinkUrl = "#",
            LinkText = "Case study coming soon →",
             Date = new DateOnly(2026, 7, 1)
        },

        new WorkItemViewModel
        {
            Category = "Payments & Commerce",
            Title = "Payment Platform",
            Paragraphs =
            [
                "Designed and implemented payment and e-commerce functionality integrated into the existing Sengii platform.",
                "The work included Stripe integration, guest purchasing, member and nonmember pricing, coupon handling, receipts, transaction history, product support, pricing calculations, database schema changes, and administrative tooling.",
                "The system evolved through repeated business-rule, database, administrative, and user-interface changes as payment functionality expanded across the platform."
            ],
            Meta = "C# · ASP.NET · Stripe · SQL Server · JavaScript",
            LinkUrl = "#",
            LinkText = "Case study coming soon →",
             Date = new DateOnly(2025, 7, 1)
        },
        new WorkItemViewModel
        {
            Category = "Greenfield Application Development",
            Title = "GStitch",
            Date = new DateOnly(2025, 3, 1), // replace with a better approximate date if known
            Paragraphs =
            [
                "Built a greenfield collaboration application using ASP.NET Core and React, with DynamoDB for persistence and integrations with Google Workspace services.",
                "The application included a separate gmeeting component with token handoff between applications, requiring coordination across authentication, routing, API communication, and client-side state.",
                "Unlike much of my long-term work on established systems, GStitch was built from the ground up and involved making architectural and technology choices for a new application."
            ],
            Meta = ".NET Core · React · DynamoDB · AWS · Google APIs",
            LinkUrl = "https://gstitch.com",
            LinkText = "Visit GStitch →"
        },
        new WorkItemViewModel
        {
            Category = "Workflow & Automation",
            Title = "Kanban & Task Systems",
            Paragraphs =
            [
                "Developed significant enhancements to an enterprise Kanban and task-management system used for ongoing organizational workflows.",
                "Work included task assignment, recurring work, automated due-soon and overdue notifications, assignment notifications, polling services, workflow rules, controller enhancements, and task-focused email templates.",
                "Calendar functionality was integrated into these workflows through Google Calendar services and recurring-event support, along with improvements to ICS generation and calendar export."
            ],
            Meta = "C# · ASP.NET · Google Calendar API · Background Processing · SQL Server · ICS",
             Date = new DateOnly(2025, 2, 1)
        },

        new WorkItemViewModel
        {
            Category = "Applied AI & R&D",
            Title = "AI Content & Evaluation Pipeline",
            Paragraphs =
            [
                "Designed and implemented experimental AI-powered content workflows for community websites, with an emphasis on testing models and processing strategies rather than treating a single provider as a fixed dependency.",
                "The work included evaluating multiple LLMs, comparing local and cloud inference, building modular prompt pipelines, ingesting news content, experimenting with multi-stage prompting, routing between inference providers, and building batch-testing harnesses for evaluation.",
                "I also created standalone console tooling for rapid AI experimentation and reusable service components integrating Azure OpenAI, Azure Text Analytics, and application-specific AI abstractions."
            ],
            Meta = "C# · Ollama · Azure OpenAI · REST APIs · JSON · Prompt Workflows",
             Date = new DateOnly(2025, 1, 1),
        },

        new WorkItemViewModel
        {
            Category = "Integrations & Infrastructure",
            Title = "External Services & Technical Feasibility",
            Paragraphs =
            [
                "Implemented, maintained, or evaluated integrations across a wide range of external platforms and infrastructure services.",
                "Examples include Google Calendar and Workspace APIs, Amazon SES, DKIM processing, Zapier, Stripe, AWS S3, Zoom, HubSpot, YouTube, and Azure AI services.",
                "Some of this work involved production integrations; other efforts were feasibility investigations or prototypes, including mail-platform migration work where testing ultimately showed that the proposed approach was not suitable and development was stopped."
            ],
            Meta = "REST APIs · AWS · Azure · Google APIs · Amazon SES · DKIM · Zapier",
             Date = new DateOnly(2022, 7, 1),
        },

        new WorkItemViewModel
        {
            Category = "Real-Time & Internal Tooling",
            Title = "Production Support Systems",
            Paragraphs =
            [
                "Built real-time browser functionality using SignalR, including network-connected printing workflows, along with reporting, analytics, administrative tools, and internal support utilities.",
                "My broader platform work has also included production troubleshooting, database design, deployment support, accessibility remediation, legacy modernization, and ongoing feature evolution across mixed ASP.NET MVC, ASP.NET Core, WebForms, React, and JavaScript codebases."
            ],
            Meta = "SignalR · C# · ASP.NET MVC/Core · SQL Server · IIS · JavaScript · React",
             Date = new DateOnly(2022, 7, 1),
        },

        new WorkItemViewModel
        {
            Category = "Approach",
            Paragraphs =
            [
                "Across these projects, my role has often been to translate business needs into practical implementations spanning application logic, data, integrations, and UI."
            ],
            LinkUrl = "/skills",
            LinkText = "Explore skills & technologies →"
        }
            };

            return items
                .OrderByDescending(x => x.Date ?? DateOnly.MinValue)
                .ToList();
        }

        public IReadOnlyList<ProjectItemViewModel> GetProjects()
        {
            var items = new ProjectItemViewModel[]
            {
                new ProjectItemViewModel
        {
            Name = "tbustamante.dev",
            Summary = "A modern ASP.NET Core 10 portfolio application used as both a professional portfolio and a hands-on modernization project.",
            Status = "In Progress",
            Technologies =
            [
                "C#",
                ".NET 10",
                "ASP.NET Core MVC",
                "Razor",
                "Bootstrap"
            ],
            RepositoryUrl = null,
            DemoUrl = null,
            DetailActionName = null
        }
            };

            return items
                .OrderByDescending(x => x.Date ?? DateOnly.MinValue)
                .ToList();
        }
        public IReadOnlyList<SkillGroupViewModel> GetSkillGroups()
        {
            return
            [
                new SkillGroupViewModel
        {
            Name = "Core",
            Skills =
            [
                "C#",
                ".NET",
                "ASP.NET Core",
                "ASP.NET MVC",
                "Web API",
                "Razor",
                "Entity Framework",
                "LINQ",
                "SQL Server"
            ]
        },

        new SkillGroupViewModel
        {
            Name = "Front End",
            Skills =
            [
                "JavaScript",
                "React",
                "Bootstrap",
                "jQuery",
                "HTML",
                "CSS"
            ]
        },

        new SkillGroupViewModel
        {
            Name = "Cloud & Integrations",
            Skills =
            [
                "AWS",
                "Azure",
                "REST APIs",
                "Stripe",
                "Google APIs",
                "Amazon SES",
                "SignalR",
                "Zapier",
                "DynamoDB"
            ]
        },

        new SkillGroupViewModel
        {
            Name = "Applied AI & R&D",
            Skills =
            [
                "Azure OpenAI",
                "Ollama",
                "LLM API Integration",
                "Prompt Workflows",
                "Model Evaluation",
                "AI Content Pipelines"
            ]
        },

        new SkillGroupViewModel
        {
            Name = "Expanding Stack",
            Skills =
            [
                "PostgreSQL",
                "Linux",
                "Nginx",
                "Modern .NET Deployment",
                "Testing",
                "Observability",
                "CI/CD"
            ]
        },

        new SkillGroupViewModel
        {
            Name = "In the Lab",
            Skills =
            [
                "Python",
                "System Modeling",
                "Data Analysis",
                "Scientific Computing"
            ]
        },

        new SkillGroupViewModel
        {
            Name = "Beyond the Core",
            Skills =
            [
                "Game Data Tooling",
                "Numerical Methods",
                "Technical Experimentation"
            ]
        }
            ];
        }
    }
}
