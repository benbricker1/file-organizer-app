using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text;

namespace FileOrganizerApp.Models
{
    public class AppConfig
    {
        public string SourceFolder { get; set; } = string.Empty;
        public string DestinationFolder { get; set; } = string.Empty;

        //Dry run Context = preview mode, files not yet moved
        public bool DryRun { get; set; } = true;
        public List<FileRule> Rules { get; set; } = new();
        public List<string> IgnoredExtensions { get; set; } = new();
        public OpenAiSettings OpenAi { get; set; } = new();
    }
}
