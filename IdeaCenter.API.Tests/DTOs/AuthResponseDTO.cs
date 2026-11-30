using System;
using System.Collections.Generic;
using System.Text;

namespace IdeaCenter.API.Tests.DTOs
{
    public class AuthResponseDTO
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string AccessToken { get; set; } = string.Empty;
    }
}
