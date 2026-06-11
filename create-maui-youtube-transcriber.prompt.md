---
name: "Create MAUI YouTube Transcriber"
description: "Use when creating a simple .NET MAUI app that accepts a YouTube URL, fetches transcript text, and summarizes it into key points."
argument-hint: "Optional app constraints or preferences"
agent: "agent"
---

Create a simple **.NET MAUI** app named **YouTubeTranscript**.

## Goal
Build a cross-platform MAUI app where the user can:
1. Paste a **YouTube URL**
2. Tap a button to **get the transcript**
3. Tap a button to **summarize the transcript into key points**

## Functional requirements
- Use **MVVM**
- Create a clean UI with:
  - Entry for YouTube URL
  - "Get Transcript" button
  - Scrollable transcript section
  - "Summarize" button
  - Key-points summary section
  - Loading state and error message area
- Validate the YouTube URL before processing
- Separate concerns into:
  - Views
  - ViewModels
  - Services
  - Models

## Implementation guidance
- Prefer simple, maintainable code over advanced architecture
- Use `HttpClient` through a service layer
- Add an interface for transcript retrieval and another for summarization
- If no real API is available, scaffold the app with clear placeholder services and TODO markers for:
  - YouTube transcript retrieval
  - AI summarization
- Make the app runnable with mock data if external APIs are not configured
- Keep filenames, namespaces, and folder structure clean and consistent

## Expected output
Generate:
- MAUI project structure
- Main page UI
- ViewModel and models
- Transcript service and summary service
- Basic dependency injection setup
- Comments only where needed for API integration points

If APIs are required, explain exactly where to place keys and how to wire them in without hardcoding secrets.