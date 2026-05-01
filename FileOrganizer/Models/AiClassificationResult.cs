using System;
using System.Collections.Generic;
using System.Text;

namespace FileOrganizerApp.Models
{
    public class AiClassificationResult
    {
        public string CategoryFolder { get; set; } = string.Empty;
        public string SuggestedFileName { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public double Confidence { get; set; }
        public bool ShouldRename { get; set; }
    }
}
