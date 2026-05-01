using System;
using System.Collections.Generic;
using System.Text;

namespace FileOrganizerApp.Models
{
    public class OpenAiSettings
    {
        public string ApiKey { get; set; } = string.Empty;
        public string Model { get; set; } = "gpt-4.1-mini";
    }
}
