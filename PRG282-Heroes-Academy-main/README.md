# 🦸‍♂️ ProjectPRG282: Hero Management System

A modular Windows Forms application built in C# to manage, validate, and report on a roster of fictional heroes. Designed with a layered architecture, the system separates concerns across **Presentation**, **Business**, **Data**, and **Validation** layers — making it scalable, maintainable, and developer-friendly.

---

## User Interface
<p align="center">
  <img src="./PRG282-One-Kick-Heroes-Academy/images/Home.png" alt="Interface1" width="600"/>
</p>

<p align="center">
  <img src="./PRG282-One-Kick-Heroes-Academy/images/Dashboard.png" alt="Interface2" width="600"/>
</p>


## 📐 Architecture Overview

📐 Architecture Overview
Code
ProjectPRG282/
├── Program.cs                 # Entry point
├── presentationLayer/        # UI forms and user interaction
├── businessLayer/            # Core logic and orchestration
├── dataLayer/                # File I/O, data access, validation

---

## 🚀 Getting Started

### Requirements
- .NET Framework (Windows Forms compatible)
- Visual Studio or any C# IDE

### How to Run
1. Clone the repository
2. Open the solution in Visual Studio
3. Build and run the project
4. The main form (`Form1`) will launch

---

## 🧊 Layers Explained

### 🖥️ Presentation Layer (`presentationLayer`)
- Contains forms like `SummaryReport.cs`
- Displays:
  - Total number of heroes
  - Average age and exam score
  - Hero rankings (S, A, B, C, Non-Ranked)
- Uses `DataGridView` for tabular display
- Calls business logic to retrieve data

---

### 🧠 Business Layer (`businessLayer`)
- Encapsulates core logic and rules
- Bridges UI and data layers
- Key class: `dataHandeling.cs`

#### Methods:
- `totalAverages()` – Calculates total heroes, average age, and exam score
- `herosRankings()` – Categorizes heroes by rank

> 💡 Note: This layer should avoid UI elements like `MessageBox`. Keep it logic-only.

---

### 📁 Data Layer (`dataLayer`)
- Handles persistent storage and error logging
- Key class: `fileHandler.cs`

#### Features:
- `fileAddingMemeber()` – Adds hero with rank and threat level
- `fileRemovingMemeber()` – Deletes hero by ID
- `fileUpdatingMember()` – Updates hero details
- `fileGettingMembers()` – Reads all hero records
- `fileExceptionHandling()` – Logs exceptions to `errors.txt`

> ⚠ Confirmation dialogs should be moved to the UI layer to avoid unintended popups during method reuse.

---

### ✅ Validation Layer (`dataLayer/validation.cs`)
- Ensures clean and safe user input

#### Methods:
- `IsEmpty()` – Checks for empty fields
- `IsNumeric()` – Validates numeric input
- `IsWithinRange()` – Ensures age ≥ 10 and exam score between 0–100

> 🧪 Designed for use in forms before passing data to business logic.

---

## 🎨 Design Philosophy

- **Modular & Reusable** – Each layer has a clear responsibility
- **User-Centric Feedback** – MessageBoxes guide users through errors and confirmations
- **Layered Separation** – Presentation, business, data, and validation logic are cleanly divided
- **Playful Touches** – Threat levels like "Finals Week" and "Pop Quiz" add personality

---

## 🛠️ Future Improvements

- Refactor `dataHandeling.cs` into a true business layer folder
- Add unit tests for validation and business logic
- Improve error handling with logging levels
- Introduce role-based access or admin controls

---

## 📄 License

This project is for educational purposes. Feel free to fork, modify, and build upon it.
