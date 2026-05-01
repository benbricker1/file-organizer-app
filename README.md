# Intelligent File Organizer

## Overview
The Intelligent File Organizer is a .NET 10 console application that scans a source folder, classifies files, and organizes them into destination folders. The app uses a hybrid approach that combines rule-based sorting with AI-assisted classification when a file does not receive a strong direct rule match.

The project was built to demonstrate practical .NET development skills including file I/O, object-oriented design, JSON configuration, asynchronous programming, SQLite history tracking, and API integration.

## Features
- Scans a configured source folder for files
- Organizes files into destination folders based on configurable rules
- Supports ignored file extensions
- Uses AI-assisted classification for files that do not have a strong direct rule match
- Stores run history and file actions in SQLite
- Includes a console-based history viewer
- Supports dry-run mode for previewing organization results without moving files

## Technologies Used
- C#
- .NET 10
- Entity Framework Core
- SQLite
- System.IO
- System.Text.Json
- OpenAI API

## Project Structure
```text
FileOrganizerApp
│
├── Config
│   └── config.json
├── Data
│   └── AppDbContext.cs
├── Interfaces
│   ├── IClassifier.cs
│   ├── IHistoryService.cs
│   ├── IContentExtractor.cs
│   └── IAiClassifier.cs
├── Models
│   ├── AppConfig.cs
│   ├── FileRule.cs
│   ├── FileItem.cs
│   ├── ClassificationResult.cs
│   ├── OrganizationAction.cs
│   ├── OrganizationRun.cs
│   ├── ExtractedContent.cs
│   ├── AiClassificationResult.cs
│   ├── OpenAiSettings.cs
│   └── OpenAiClassifierDto.cs
├── Services
│   ├── ConfigService.cs
│   ├── FileScanner.cs
│   ├── RuleClassifier.cs
│   ├── FileMover.cs
│   ├── HistoryService.cs
│   ├── HistoryViewerService.cs
│   ├── FileOrganizer.cs
│   ├── ContentExtractionService.cs
│   ├── HybridClassifier.cs
│   └── OpenAiClassifier.cs
└── Program.cs
```

## How the App Works
1. The app loads settings from `Config/config.json`.
2. It scans the configured source folder.
3. It classifies each file using the hybrid classifier:
   - Rule-based classification is attempted first
   - If the result is weak, the app extracts supported content and sends it to OpenAI
4. The file is moved to its destination folder, or previewed if dry-run mode is enabled
5. The app records the run and file actions in SQLite
6. The user can review past runs and actions through the history menu

## Configuration
The app uses a `config.json` file to store settings such as:
- `SourceFolder`
- `DestinationFolder`
- `DryRun`
- `Rules`
- `IgnoredExtensions`
- `OpenAi` settings

Example:
```json
{
  "SourceFolder": "C:\\test\\TestSource",
  "DestinationFolder": "C:\\test\\TestOrganized",
  "DryRun": true,
  "Rules": [
    { "Extension": ".pdf", "CategoryFolder": "PDFs" },
    { "Extension": ".jpg", "CategoryFolder": "Images" },
    { "Extension": ".png", "CategoryFolder": "Images" },
    { "Extension": ".docx", "CategoryFolder": "Documents" },
    { "Extension": ".txt", "CategoryFolder": "TextFiles" },
    { "Extension": ".zip", "CategoryFolder": "Archives" }
  ],
  "IgnoredExtensions": [ ".tmp" ],
  "OpenAi": {
    "ApiKey": "",
    "Model": "gpt-5.4-mini"
  }
}
```

## Requirements
- .NET 10 SDK
- Visual Studio 2022 or later
- An OpenAI API key stored as an environment variable named `OPENAI_API_KEY`
- A valid source folder with test files

## How to Run the App
1. Clone or download the project.
2. Open the solution in Visual Studio.
3. Restore NuGet packages.
4. Make sure `Config/config.json` is included in the project and set to:
   - **Build Action:** Content
   - **Copy to Output Directory:** Copy if newer
5. Create the folders used in `config.json`, or update the config paths to match your machine.
6. Add test files to the source folder.
7. Set your OpenAI API key as an environment variable:
   - `OPENAI_API_KEY`
8. Build and run the project.

## How to Set the OpenAI API Key on Windows
Open Command Prompt and run:
```bat
setx OPENAI_API_KEY "your-api-key-here"
```

Then close and reopen Visual Studio before running the app.

## Using the App
When the app starts, it displays a menu:
- Run organizer
- View all history runs
- View actions for a specific run
- Exit

For safest testing:
1. Set `DryRun` to `true`
2. Run the organizer
3. Review the output
4. Change `DryRun` to `false` when you are ready to move files

## History Tracking
The app stores history in SQLite. Each run records:
- run ID
- source folder
- start and end time
- total files
- moved count
- skipped count
- error count

Each file action records:
- file name
- original path
- new path
- status
- classification method
- reason
- error message if applicable

## Notes
- Strong direct rule matches are handled without AI
- AI classification is used for weaker or fallback cases
- The current content extraction is strongest for supported text-based files
- Future improvements could include richer PDF, DOCX, and image analysis

## Future Improvements
- Better document content extraction
- Image understanding
- AI-based file renaming improvements
- WPF or WinForms GUI
- Improved analytics and reporting
