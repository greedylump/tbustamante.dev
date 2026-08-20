namespace TBustamante.Web.Models
{
    public sealed class SkillGroupViewModel
    {
        public required string Name { get; init; }

        public IReadOnlyList<string> Skills { get; init; } = [];
    }
    public sealed class SkillsPageViewModel
    {
        public required PageHeaderViewModel Header { get; init; }

        public IReadOnlyList<SkillGroupViewModel> Groups { get; init; } = [];
    }
}
