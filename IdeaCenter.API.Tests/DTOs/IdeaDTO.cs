using System;
using System.Collections.Generic;
using System.Text;

namespace IdeaCenter.API.Tests.DTOs
{
    public class IdeaDTO
    {
        public string? AuthorUsername { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Url { get; set; }
    }
}