
How to Compile and Run the Application

Prerequisites

Operating System: Windows 10 / 11
Software:

  * Visual Studio 2022
  * Installed “.NET desktop development” workload
Framework: .NET Framework 4.8 (or 4.7.2 if 4.8 not available)

---

Steps to Compile

1. Download and Extract the project ZIP file provided.

2. Open Visual Studio 2022.

3. Click File ➜ Open ➜ Project/Solution…

4. Browse to the folder and select the solution file:

MunicipalServicesApp.sln

5. Once the solution loads, ensure "MunicipalServicesApp" is set as the Startup Project:

   * Right-click the project in Solution Explorer
   * Click Set as Startup Project

6. In the toolbar, confirm the build configuration is:

   * Debug (or Release for submission)
   * x86 or Any CPU

7. Compile the solution:

   * Press Ctrl + Shift + B
   * Or click Build ➜ Build Solution

---

Steps to Run

1. Press F5 (Start with Debugging) or Ctrl + F5 (Start without Debugging).

2. The Main Menu window will appear with three options:

   * Report Issues (Enabled)
   * Local Events & Announcements (Disabled in Part 1)
   * Service Request Status (Disabled in Part 1)

3. Click "Report Issues" to open the issue submission form.

4. Fill in the fields:

   * Enter Location
   * Select Category
   * Type a Description
   * Optionally attach media via the "Attach Media…" button

5. Click "Submit Report":

   * A progress bar will animate
   * A Thank you message + unique Reference ID will appear
   * The form will reset for the next issue

6. Click "View Issues" to see all submitted issues in a read-only table.

7. Use Back to "Main Menu" to return.

---

Deliverables for Part 1

Research Report: Word document with strategies and explanation
Application Source Code: The full Visual Studio solution
README: This file (compile/run instructions)
Update Log: Notes of improvements made after lecturer feedback


