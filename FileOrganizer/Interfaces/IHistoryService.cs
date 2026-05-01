using FileOrganizerApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FileOrganizerApp.Interfaces
{
    public interface IHistoryService
    {
        OrganizationRun StartRun(string sourceFolder);
        void RecordAction(OrganizationAction action);
        void CompleteRun(OrganizationRun run);
        List<OrganizationAction> GetActionsForRun(int runId);
    }
}
