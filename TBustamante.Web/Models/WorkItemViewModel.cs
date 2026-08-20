namespace TBustamante.Web.Models
{
    public class WorkItemViewModel
    {
        public string? Category { get; set; }
        public string Title { get; set; } = string.Empty;
        public IReadOnlyList<string> Paragraphs { get; init; } = [];
        public string? Meta { get; set; }
        public string? LinkText { get; set; }
        public string? LinkUrl { get; set; }
        public DateOnly? Date { get; init; }
    }


    public sealed class WorkPageViewModel
    {
        public required PageHeaderViewModel Header { get; init; }

        public IReadOnlyList<WorkItemViewModel> Items { get; init; } = [];
    }
}
