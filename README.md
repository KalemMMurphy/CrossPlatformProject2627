# Reading Tracker

## Overview

Reading Tracker is a cross-platform .NET MAUI application developed in C#. It helps users discover books, manage their personal reading library, track their reading progress, and monitor their reading goals.

The application is designed to run on Windows and Android.

## Features

### Book discovery
- Search for books by title or author using the Open Library Search API.
- View book titles, authors, publication years, and available cover images.
- Add books from search results to a personal library.
- Use cached search results when an internet connection is unavailable.

### Personal library
- Organise books into three reading statuses:
  - Want to Read
  - Currently Reading
  - Completed
- Track current page and total page count.
- View reading progress.
- Add personal ratings and written reviews.
- Search, filter, and sort the library.
- Export the library as a CSV file.

### Reading statistics
- Set an annual reading goal.
- Track completed books and annual goal progress.
- View average book ratings.
- See monthly reading statistics.
- View completed books by author.
- Track reading streaks.

### Reading history
- View completed books and their completion dates.
- Review previously completed books and their ratings.

### Profile and settings
- Select a personal profile picture using the device's file picker.
- Choose application theme preferences.
- Save library sorting preferences.
- Set a default reading status for newly added books.
- Restore saved preferences when the application is reopened.

## Data storage

The application uses JSON file storage in the MAUI application data directory.

Saved information includes:
- Personal library and reading progress.
- Ratings and reviews.
- Reading goals and completion dates.
- Cached book search results.
- Profile picture information and application settings.

The application handles first-time use and common file-loading errors.

## Technologies used

- C#
- .NET 10
- .NET MAUI
- XAML
- Visual Studio
- JSON serialization
- Open Library Search API
- Git and GitHub

## External API

Book search data is provided by the Open Library Search API:

https://openlibrary.org/developers/api

Book cover images are provided by the Open Library Covers API:

https://openlibrary.org/dev/docs/api/covers

An internet connection is required for new searches. Previously cached results can be used when the connection is unavailable.

## Running the application

1. Install Visual Studio with the .NET MAUI development workload.
2. Install the .NET 10 SDK.
3. Clone or download the project repository.
4. Open the solution file in Visual Studio.
5. Allow NuGet packages to restore.
6. Select a Windows or Android target.
7. Build and run the application.

## Testing

The application has been built and tested on Windows and Android.

Testing included:
- Searching for books and displaying results.
- Adding books to the personal library.
- Updating reading statuses and page progress.
- Saving ratings and reviews.
- Checking search cache behaviour without an internet connection.
- Saving and restoring application data after restarting.
- Changing and restoring settings.
- Selecting and restoring a profile picture.
- Checking reading statistics, history, and streaks.
- Exporting the personal library to CSV.

## Project purpose

This project was developed as a cross-platform application demonstrating C# programming, .NET MAUI user interface development, API integration, asynchronous operations, JSON data persistence, and Git version control.