# CCARR - Intelligent File Organizer

## Competency
This project demonstrates competency in .NET application development by combining file system automation, configuration management, database persistence, asynchronous programming, and AI integration in one application. It shows practical use of object-oriented design, interfaces, service-based architecture, EF Core with SQLite, and API-based classification.

## Context
The project was created as a final project for a .NET Applications course. The goal was to build a realistic utility application that solves a common problem: unorganized files in folders such as Downloads, Desktop, or project directories. The project needed to showcase .NET skills while also being strong enough to include in a software development portfolio.

## Action
I designed and implemented a .NET 10 console-based Intelligent File Organizer that:
- scans a configured source folder
- applies rule-based file classification using extension mappings from JSON configuration
- uses a hybrid classifier to call OpenAI when a file does not receive a strong direct rule match
- extracts supported text content from files for AI-assisted classification
- moves files into organized destination folders
- records run history and file actions in SQLite using Entity Framework Core
- allows the user to review past runs and individual file actions through a console history viewer

To support future expansion, I separated the application into models, interfaces, services, data, and configuration files. This made it possible to add AI classification and history tracking without rewriting the entire app.

## Result
The result is a working .NET application that can automatically organize files, use AI to improve classification for less obvious files, and maintain a permanent record of previous runs. The app demonstrates both technical functionality and a clean software structure, making it suitable as a class final project and portfolio project.

The project successfully shows:
- file I/O and folder automation
- JSON-based configuration
- SQLite history persistence
- async API integration
- hybrid rule-based and AI-assisted classification
- modular architecture for future enhancements

## Reflection
This project helped me understand how to build a larger .NET application in stages instead of trying to implement every feature at once. I started with a basic rule-based organizer, then added JSON configuration, history tracking, and AI integration. That process reinforced the importance of planning, modular design, and using interfaces so future features can be added more easily.

If I continued developing the project, I would improve content extraction for PDFs, images, and Word documents, expand AI-based renaming, and add a GUI to make the application more user-friendly. Overall, this project strengthened my understanding of real-world .NET application structure and how to integrate modern AI services into a practical utility app.
