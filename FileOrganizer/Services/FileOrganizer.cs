using System;
using System.Collections.Generic;
using System.Text;
using FileOrganizerApp.Interfaces;
using FileOrganizerApp.Models;

namespace FileOrganizerApp.Services
{
    public class FileOrganizer
    {
        private readonly FileScanner _scanner;
        private readonly IClassifier _classifier;
        private readonly FileMover _mover;
        private readonly IHistoryService _historyService;

        public FileOrganizer(
            FileScanner scanner,
            IClassifier classifier,
            FileMover mover,
            IHistoryService historyService)
        {
            _scanner = scanner;
            _classifier = classifier;
            _mover = mover;
            _historyService = historyService;
        }

        public async Task<OrganizationRun> OrganizeAsync(AppConfig config)
        {
            var run = _historyService.StartRun(config.SourceFolder);
            var files = _scanner.ScanFolder(config.SourceFolder);

            Console.WriteLine();
            Console.WriteLine("=== Organizing Files ===");

            foreach (var file in files)
            {
                try
                {
                    var result = await _classifier.ClassifyAsync(file, config);

                    if (result.ClassificationMethod == "Ignored")
                    {
                        _historyService.RecordAction(new OrganizationAction
                        {
                            FileName = file.FileName,
                            OriginalPath = file.FullPath,
                            Status = "Skipped",
                            ClassificationMethod = result.ClassificationMethod,
                            Reason = result.Reason
                        });

                        Console.WriteLine($"Skipped: {file.FileName}");
                        Console.WriteLine($"  Method: {result.ClassificationMethod}");
                        Console.WriteLine($"  Reason: {result.Reason}");
                        Console.WriteLine();
                        continue;
                    }

                    var destinationPath = _mover.BuildDestinationPath(config, result, file);

                    if (config.DryRun)
                    {
                        _historyService.RecordAction(new OrganizationAction
                        {
                            FileName = file.FileName,
                            OriginalPath = file.FullPath,
                            NewPath = destinationPath,
                            Status = "Preview",
                            ClassificationMethod = result.ClassificationMethod,
                            Reason = result.Reason
                        });

                        Console.WriteLine($"Preview: {file.FileName} -> {destinationPath}");
                        Console.WriteLine($"  Method: {result.ClassificationMethod}");
                        Console.WriteLine($"  Reason: {result.Reason}");
                        Console.WriteLine();
                    }
                    else
                    {
                        _mover.MoveFile(file.FullPath, destinationPath);

                        _historyService.RecordAction(new OrganizationAction
                        {
                            FileName = file.FileName,
                            OriginalPath = file.FullPath,
                            NewPath = destinationPath,
                            Status = "Moved",
                            ClassificationMethod = result.ClassificationMethod,
                            Reason = result.Reason
                        });

                        Console.WriteLine($"Moved: {file.FileName} -> {destinationPath}");
                        Console.WriteLine($"  Method: {result.ClassificationMethod}");
                        Console.WriteLine($"  Reason: {result.Reason}");
                        Console.WriteLine();
                    }
                }
                catch (Exception ex)
                {
                    _historyService.RecordAction(new OrganizationAction
                    {
                        FileName = file.FileName,
                        OriginalPath = file.FullPath,
                        Status = "Error",
                        ErrorMessage = ex.Message
                    });

                    Console.WriteLine($"Error: {file.FileName}");
                    Console.WriteLine($"  Message: {ex.Message}");
                    Console.WriteLine();
                }
            }

            _historyService.CompleteRun(run);
            return run;
        }
    }
}