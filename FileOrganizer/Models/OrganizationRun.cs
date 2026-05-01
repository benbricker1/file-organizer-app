using System;
using System.Collections.Generic;
using System.Text;

namespace FileOrganizerApp.Models
{
    public class OrganizationRun
    {
        public int Id { get; set; }
        public Guid RunGuid { get; set; } = Guid.NewGuid();
        public string SourceFolder { get; set; } = string.Empty;
        public DateTime StartTime { get; set; } = DateTime.Now;
        public DateTime? EndTime { get; set; }
        public int TotalFiles { get; set; }
        public int MovedCount { get; set; }
        public int SkippedCount { get; set; }
        public int ErrorCount { get; set; }

        public List<OrganizationAction> Actions { get; set; } = new();

    }
}
