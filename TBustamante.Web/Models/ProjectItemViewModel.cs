namespace TBustamante.Web.Models
{
    public sealed class ProjectItemViewModel
    {
        public required string Name { get; init; }
        public required string Summary { get; init; }
        public string? Status { get; init; }
        public IReadOnlyList<string> Technologies { get; init; } = [];
        public string? RepositoryUrl { get; init; }
        public string? DemoUrl { get; init; }
        public string? DetailActionName { get; init; }
        public DateOnly? Date { get; init; }
    }
    public sealed class ProjectPageViewModel
    {
        public required PageHeaderViewModel Header { get; init; }

        public IReadOnlyList<ProjectItemViewModel> Items { get; init; } = [];
    }
}
