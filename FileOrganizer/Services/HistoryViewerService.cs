using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using FileOrganizerApp.Data;
using System.Reflection.Metadata.Ecma335;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace FileOrganizerApp.Services
{
    public class HistoryViewerService
    {
        private readonly AppDbContext _context;

        public HistoryViewerService(AppDbContext context)
        {
            _context = context;
        }

        public void ShowAllRuns() 
        {
            var runs = _context.OrganizationRuns
                .OrderByDescending(r => r.StartTime)
                .ToList();

            if (!runs.Any()) 
            {
                Console.WriteLine("No history runs found.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("=== Saved Organization Runs ===");

            foreach (var run in runs)
            {
                Console.WriteLine("----------------------------------------");
                Console.WriteLine($"DB Id: {run.Id}");
                Console.WriteLine($"Run Guid: {run.RunGuid}");
                Console.WriteLine($"Source Folder: {run.SourceFolder}");
                Console.WriteLine($"Started: {run.StartTime}");
                Console.WriteLine($"Ended: {run.EndTime}");
                Console.WriteLine($"Total Files: {run.TotalFiles}");
                Console.WriteLine($"Moved: {run.MovedCount}");
                Console.WriteLine($"Skipped: {run.SkippedCount}");
                Console.WriteLine($"Errors: {run.ErrorCount}");
            }

            Console.WriteLine("----------------------------------------");
        }

        public void ShowRunActions(int runId)
        {
            var run = _context.OrganizationRuns
                .FirstOrDefault(r => r.Id == runId);

            if (run == null)
            {
                Console.WriteLine($"No run found with DB id {run.Id}");
                return;
            }

            var actions = _context.OrganizationActions
                .Where(a => a.OrganizationRunId == runId)
                .OrderBy(a => a.Timestamp)
                .ToList();

            Console.WriteLine();
            Console.WriteLine($"=== Actions For Run {run.Id} ===");
            Console.WriteLine($"Run Guid: {run.RunGuid}");
            Console.WriteLine($"Source Folder: {run.SourceFolder}");
            Console.WriteLine();

            if (!actions.Any())
            {
                Console.WriteLine("No actions found for this run.");
                return;
            }

            foreach (var action in actions)
            {
                Console.WriteLine("----------------------------------------");
                Console.WriteLine($"File Name: {action.FileName}");
                Console.WriteLine($"Original Path: {action.OriginalPath}");
                Console.WriteLine($"New Path: {action.NewPath}");
                Console.WriteLine($"Status: {action.Status}");
                Console.WriteLine($"Method: {action.ClassificationMethod}");
                Console.WriteLine($"Reason: {action.Reason}");
                Console.WriteLine($"Error: {action.ErrorMessage}");
                Console.WriteLine($"Timestamp: {action.Timestamp}");
            }

            Console.WriteLine("----------------------------------------");
        }
    }
}
