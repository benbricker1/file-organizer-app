using FileOrganizerApp.Interfaces;
using FileOrganizerApp.Models;

namespace FileOrganizerApp.Services
{
    public class HybridClassifier : IClassifier
    {
        private readonly IClassifier _ruleClassifier;
        private readonly IContentExtractor _contentExtractor;
        private readonly IAiClassifier _aiClassifier;

        public HybridClassifier(
            IClassifier ruleClassifier,
            IContentExtractor contentExtractor,
            IAiClassifier aiClassifier)
        {
            _ruleClassifier = ruleClassifier;
            _contentExtractor = contentExtractor;
            _aiClassifier = aiClassifier;
        }

        public async Task<ClassificationResult> ClassifyAsync(FileItem file, AppConfig config)
        {
            var ruleResult = await _ruleClassifier.ClassifyAsync(file, config);

            if (ruleResult.ClassificationMethod == "Ignored" || ruleResult.ClassificationMethod == "Rule")
            {
                return ruleResult;
            }

            var extractedContent = _contentExtractor.Extract(file);
            var aiResult = await _aiClassifier.ClassifyAsync(file, extractedContent, config);

            if (aiResult.Confidence >= 0.75)
            {
                return new ClassificationResult
                {
                    CategoryFolder = aiResult.CategoryFolder,
                    ClassificationMethod = "AI",
                    Reason = aiResult.Reason,
                    SuggestedFileName = aiResult.ShouldRename &&
                                        !string.IsNullOrWhiteSpace(aiResult.SuggestedFileName)
                        ? aiResult.SuggestedFileName
                        : file.FileName
                };
            }

            return ruleResult;
        }
    }
}