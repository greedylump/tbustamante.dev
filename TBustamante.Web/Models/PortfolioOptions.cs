using System.ComponentModel.DataAnnotations;

namespace TBustamante.Web.Models
{
    public class PortfolioOptions
    {
        [Required]
        public string SiteName { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        [Required]
        public string Availability { get; set; } = string.Empty;

        [Required]
        public string GitHubUrl { get; set; } = string.Empty;

        [Required]
        public string LinkedInUrl { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
