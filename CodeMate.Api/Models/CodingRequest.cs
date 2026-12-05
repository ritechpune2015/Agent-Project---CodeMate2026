using System.ComponentModel.DataAnnotations;

namespace CodeMate.Api.Models
{
    public class CodingRequest
    {
        [Required]
        [MinLength(5)]
        public string SourceCode { get; set; } = string.Empty;

        [Required]
        [MinLength(5)]
        public string Task { get; set; } = string.Empty;

        public string Language { get; set; } = "C#";
    }

}
