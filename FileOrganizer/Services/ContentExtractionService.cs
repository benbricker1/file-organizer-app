using System;
using System.Collections.Generic;
using System.Text;
using FileOrganizerApp.Interfaces;
using FileOrganizerApp.Models;
namespace FileOrganizerApp.Services
{
    public class ContentExtractionService : IContentExtractor
    {
        public ExtractedContent Extract(FileItem file)
        {
            var supportedTextExtensions = new[] { ".txt", ".md", ".json", ".cs", ".xml" };

            if (!supportedTextExtensions.Contains(file.Extension))
            {
                return new ExtractedContent
                {
                    HasText = false,
                    ExtractedText = string.Empty,
                    ExtractionMethod = "NotSupportedYet"
                };
            }

            try
            {
                var text = File.ReadAllText(file.FullPath);

                if (text.Length > 4000)
                {
                    text = text.Substring(0, 4000);
                }

                return new ExtractedContent
                {
                    HasText = true,
                    ExtractedText = text,
                    ExtractionMethod = "PlainText"
                };
            }
            catch (Exception)
            {
                return new ExtractedContent
                {
                    HasText = false,
                    ExtractedText = string.Empty,
                    ExtractionMethod = "ReadFailed"
                };
            }
        }
    }
}