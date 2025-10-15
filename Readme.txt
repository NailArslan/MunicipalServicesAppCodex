Municipal Services App

PROG7312 – Part 1 & Part 2

Nail Arslan

---

Repository Links

* Part 1 GitHub: https://github.com/VCSTDN2024/prog7312-part1-NailArslan
* Part 2 GitHub: https://github.com/VCSTDN2024/prog7312-part2-NailArslan

Video Presentation Part 2: https://youtu.be/n_zSoQMBPhE

---

Overview

The Municipal Services App is a Windows Forms application that enables citizens to:

* Report local issues such as potholes, power outages, and waste collection delays.
* View and filter municipal events and announcements.
* Receive personalized recommendations based on search history.

Part 1 introduced the *Report Issues* module.
Part 2 adds a complete *Events & Announcements* module with custom data structures, persistent JSON storage, and adaptive recommendations.

---

Custom Data Structures (Part 2)

1.  `EventItem` Class

A custom C# class used to represent each municipal event.
Each object stores:

* `Title`
* `Category`
* `Date`
* `Priority` (High / Medium / Low)
* `Description`

All EventItem objects are loaded from `Data/events.json` into a `List<EventItem>` for efficient filtering and display.

2. Dictionary for Search History

A `Dictionary<string, int>` is used to store how many times each search term or category has been used.
This structure powers the app’s **“Recommended For You”** feature by ranking topics based on user interest.

The dictionary is persisted in `Data/searchHistory.json`, allowing the app to remember preferences between sessions.

---

How These Structures Are Integrated

* All data operations are handled by the `EventsRepository` class.
* It loads events from JSON, performs search and filter operations, records user search history, and writes updates back to file.
* When the user searches (e.g., “Roads” or “Electricity”), the dictionary updates the count for that term.
* `GetRecommendations()` uses the dictionary to return the three most relevant events, balancing past search frequency with upcoming dates.

---

Features Demonstrated in Part 2

* Dynamic DataGridView listing events from `events.json`
* Search bar with real-time filtering by title or description
* Drop-down filters for Category, Date, and Priority
* “Recommended For You” panel that adapts to user search history
* Persistent storage of search patterns across sessions
* Clean modern UI matching the theme of Part 1

---

How to Compile and Run the Application

Prerequisites

* Operating System: Windows 10 or 11
* Software: Visual Studio 2022
* Installed “.NET desktop development” workload
* Framework: .NET Framework 4.8 (or 4.7.2 if 4.8 not available)

---

Steps to Compile

1. Download and extract the project ZIP file.
2. Open Visual Studio 2022.
3. Go to File → Open → Project/Solution…
4. Select the solution file `MunicipalServicesApp.sln`.
5. Right-click MunicipalServicesApp in Solution Explorer → Set as Startup Project.
6. In the toolbar choose:

   * Debug (or Release for submission)
   * x86 or Any CPU
7. Build the solution with Ctrl + Shift + B or Build → Build Solution.

---

Steps to Run

1. Press F5 (Start with Debugging) or Ctrl + F5 (Start without Debugging).
2. The Main Menu will appear with three buttons:

   * Report Issues
   * Local Events & Announcements
   * Service Request Status
3. Click Report Issues to open the form.

   * Enter Location → Select Category → Type Description.
   * Attach media (optional).
   * Click Submit Report to see a progress bar and thank-you message.
   * Click View Issues to see a summary table.
4. Click Local Events & Announcements to view the new Part 2 module:

   * Use the search bar and filters to find events.
   * See real-time updates in the main event grid.
   * Observe personalized recommendations below the grid based on past search behavior.
5. Use Back to Main Menu to return at any time.

---

Deliverables for Part 1 and Part 2

Part 1 Deliverables

* Research Report – strategies and explanation of design
* Application Source Code – Visual Studio solution for Report Issues
* README – compile and run instructions
* Update Log – notes on feedback and improvements

Part 2 Deliverables

* Updated application source code with:

  * Events UI and DataGridView
  * Custom `EventItem` class
  * Dictionary-based recommendation system
  * Persistent JSON data storage
* Video presentation link (YouTube)
* Updated README file (this document)


