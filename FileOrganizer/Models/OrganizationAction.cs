using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Text;

namespace FileOrganizerApp.Models
{
    public class OrganizationAction
    {
        public int Id { get; set; }
        public int OrganizationRunId { get; set; }


        public string FileName { get; set; } = string.Empty;
        public string OriginalPath { get; set; } = string.Empty;
        public string NewPath { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ClassificationMethod { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;

        public OrganizationRun? OrganizationRun { get; set; }

    }
}