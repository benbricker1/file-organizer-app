using FileOrganizerApp.Data;
using FileOrganizerApp.Interfaces;
using FileOrganizerApp.Models;

namespace FileOrganizerApp.Services
{
    public class HistoryService : IHistoryService
    {
        private readonly AppDbContext _context;
        private OrganizationRun? _currentRun;

        public HistoryService(AppDbContext context)
        {
            _context = context;
        }

        public OrganizationRun StartRun(string sourceFolder)
        {
            _currentRun = new OrganizationRun
            {
                SourceFolder = sourceFolder,
                StartTime = DateTime.Now
            };

            _context.OrganizationRuns.Add(_currentRun);
            _context.SaveChanges();

            return _currentRun;
        }

        public void RecordAction(OrganizationAction action)
        {
            if (_currentRun == null)
            {
                throw new InvalidOperationException("No active run exists.");
            }

            action.OrganizationRunId = _currentRun.Id;

            _context.OrganizationActions.Add(action);
            _context.SaveChanges();
        }

        public void CompleteRun(OrganizationRun run)
        {
            var actions = _context.OrganizationActions
                .Where(a => a.OrganizationRunId == run.Id)
                .ToList();

            run.EndTime = DateTime.Now;
            run.TotalFiles = actions.Count;
            run.MovedCount = actions.Count(a => a.Status == "Moved" || a.Status == "Preview");
            run.SkippedCount = actions.Count(a => a.Status == "Skipped");
            run.ErrorCount = actions.Count(a => a.Status == "Error");

            _context.OrganizationRuns.Update(run);
            _context.SaveChanges();
        }

        public List<OrganizationAction> GetActionsForRun(int runId)
        {
            return _context.OrganizationActions
                .Where(a => a.OrganizationRunId == runId)
                .OrderBy(a => a.Timestamp)
                .ToList();
        }
    }
}