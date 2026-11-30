using System;
using System.Collections.Generic;
using System.Text;

namespace IdeaCenter.API.Tests.DTOs
{
    public class ApiResponseDTO
    {
        public string Msg { get; set; } = string.Empty;
        public string? IdeaId { get; set; }
    }
}
