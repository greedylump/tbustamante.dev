namespace TBustamante.Web.Models
{
    public sealed class HomePageViewModel
    {
        public IReadOnlyList<WorkItemViewModel> RecentWork { get; init; } = [];

        public IReadOnlyList<ProjectItemViewModel> Projects { get; init; } = [];

        public IReadOnlyList<SkillGroupViewModel> SkillGroups { get; init; } = [];
    }
}