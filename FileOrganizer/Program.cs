using FileOrganizerApp.Data;
using FileOrganizerApp.Interfaces;
using FileOrganizerApp.Services;
using Microsoft.EntityFrameworkCore;

namespace FileOrganizerApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                var testKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

                if (string.IsNullOrWhiteSpace(testKey))
                {
                    Console.WriteLine("API key not found.");
                }
                else
                {
                    Console.WriteLine("API key loaded successfully.");
                }

                var configPath = Path.Combine(AppContext.BaseDirectory, "Config", "config.json");

                var configService = new ConfigService();
                var config = configService.LoadConfig(configPath);

                var options = new DbContextOptionsBuilder<AppDbContext>()
                    .UseSqlite("Data Source=organizer_history.db")
                    .Options;

                using var dbContext = new AppDbContext(options);
                dbContext.Database.EnsureCreated();

                var scanner = new FileScanner();

                IClassifier ruleClassifier = new RuleClassifier();
                var extractor = new ContentExtractionService();
                var aiClassifier = new OpenAiClassifier();

                IClassifier classifier = new HybridClassifier(
                    ruleClassifier,
                    extractor,
                    aiClassifier);

                var mover = new FileMover();
                IHistoryService historyService = new HistoryService(dbContext);
                var organizer = new FileOrganizer(scanner, classifier, mover, historyService);
                var historyViewer = new HistoryViewerService(dbContext);

                bool exitRequested = false;

                while (!exitRequested)
                {
                    Console.WriteLine();
                    Console.WriteLine("=== File Organizer ===");
                    Console.WriteLine("1. Run organizer");
                    Console.WriteLine("2. View all history runs");
                    Console.WriteLine("3. View actions for a specific run");
                    Console.WriteLine("4. Exit");
                    Console.Write("Choose an option: ");

                    var choice = Console.ReadLine();

                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            var run = await organizer.OrganizeAsync(config);

                            Console.WriteLine();
                            Console.WriteLine("=== Run Summary ===");
                            Console.WriteLine($"Database Run Id: {run.Id}");
                            Console.WriteLine($"Run Guid: {run.RunGuid}");
                            Console.WriteLine($"Source Folder: {run.SourceFolder}");
                            Console.WriteLine($"Started: {run.StartTime}");
                            Console.WriteLine($"Ended: {run.EndTime}");
                            Console.WriteLine($"Total Files: {run.TotalFiles}");
                            Console.WriteLine($"Moved/Previewed: {run.MovedCount}");
                            Console.WriteLine($"Skipped: {run.SkippedCount}");
                            Console.WriteLine($"Errors: {run.ErrorCount}");
                            break;

                        case "2":
                            historyViewer.ShowAllRuns();
                            break;

                        case "3":
                            Console.Write("Enter the DB Id of the run: ");
                            var input = Console.ReadLine();

                            if (int.TryParse(input, out int runId))
                            {
                                historyViewer.ShowRunActions(runId);
                            }
                            else
                            {
                                Console.WriteLine("Invalid run id.");
                            }
                            break;

                        case "4":
                            exitRequested = true;
                            Console.WriteLine("Exiting application...");
                            break;

                        default:
                            Console.WriteLine("Invalid option selected.");
                            break;
                    }

                    if (!exitRequested)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Press any key to return to the main menu...");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fatal Error: {ex.Message}");
                Console.WriteLine();
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
        }
    }
}