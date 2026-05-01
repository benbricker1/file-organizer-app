using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;
using System.Text;

using FileOrganizerApp.Interfaces;
using FileOrganizerApp.Models;

namespace FileOrganizerApp.Services
{
    public class RuleClassifier : IClassifier
    {
        public Task<ClassificationResult> ClassifyAsync(FileItem file, AppConfig config)
        {
            if (config.IgnoredExtensions.Contains(file.Extension))
            {
                return Task.FromResult(new ClassificationResult
                {
                    CategoryFolder = "Ignored",
                    ClassificationMethod = "Ignored",
                    Reason = $"Extension {file.Extension} is ignored"
                });
            }

            var rule = config.Rules
                .FirstOrDefault(r => r.Extension.Equals(file.Extension, StringComparison.OrdinalIgnoreCase));

            if (rule != null)
            {
                return Task.FromResult(new ClassificationResult
                {
                    CategoryFolder = rule.CategoryFolder,
                    ClassificationMethod = "Rule",
                    Reason = $"Matched extension rule: {file.Extension}",
                    SuggestedFileName = file.FileName
                });
            }

            var fileName = file.FileName.ToLower();

            if (fileName.Contains("lab") || fileName.Contains("assignment") || fileName.Contains("homework"))
            {
                return Task.FromResult(new ClassificationResult
                {
                    CategoryFolder = "School",
                    ClassificationMethod = "Keyword",
                    Reason = "Filename suggests school-related content",
                    SuggestedFileName = file.FileName
                });
            }

            if (fileName.Contains("invoice") || fileName.Contains("receipt") || fileName.Contains("bill"))
            {
                return Task.FromResult(new ClassificationResult
                {
                    CategoryFolder = "Finance",
                    ClassificationMethod = "Keyword",
                    Reason = "Filename suggests finance-related content",
                    SuggestedFileName = file.FileName
                });
            }

            return Task.FromResult(new ClassificationResult
            {
                CategoryFolder = "Misc",
                ClassificationMethod = "Fallback",
                Reason = "No rule match found; assigned to Misc",
                SuggestedFileName = file.FileName
            });
        }
    }
}