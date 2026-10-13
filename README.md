# Expense Tracker

## Project idea

A personal expense tracker. The user records what they spent money on and how much. The same idea is rebuilt in five milestones during the semester. It starts as a simple console app and ends as a web API backed by a database.

## Milestones

| Milestone | Status |
|---|---|
| 01 - Basic Console | Done |
| 02 - OOP | Done |
| 03 - Layered Console | Not started |
| 04 - Database | Not started |
| 05 - Web API | Not started |

## Milestone 01 - Basic Console

### What it demonstrates

- A console menu (Add, List, Find, Delete, Exit) that repeats until the user exits
- Variables and basic types (`string`, `decimal`, `int`, `bool`)
- Conditions (`if` / `else if` / `else`)
- Loops (`while` for the menu, `for` for going through the lists)
- Methods (`AddExpense`, `ListExpenses`, `FindExpense`, `DeleteExpense`, `SaveData`, `LoadData`)
- Collections: two `List<T>` lists, one for descriptions and one for amounts
- Input checks, using `TryParse` so wrong input does not crash the app
- JSON file persistence, so data is kept after the app closes

### Backend concepts added

Methods, collections, input handling, and file reading and writing.

### Database concepts added

None yet. Data is saved in two JSON files.

### Known limitation

Descriptions and amounts live in two separate lists and two separate files, linked only by their position. If one list changes without the other, the data no longer matches. Delete works by position, so the numbers shift after every delete. Milestone 02 fixes this.

### How to run

1. Open `Milestone01_BasicConsole.slnx` in Visual Studio.
2. In Solution Explorer, right-click `Milestone01_BasicConsole` and choose Set as Startup Project.
3. Press F5.
4. Use the menu by typing a number and pressing Enter.

The data files `descriptions.json` and `amounts.json` are created in the `bin` folder of the project.

## Milestone 02 - OOP and Persistence

### What it demonstrates

- A domain class, `Expense`, with the properties `Id`, `Description`, `Amount` and `Date`
- Objects: each expense is one `Expense` object, and the app keeps a single `List<Expense>`
- A constructor that creates a complete expense in one step
- Encapsulation: the properties can be read from outside the class but not changed, so an `Expense` cannot be altered after it is created
- Validation inside the class: an empty description or an amount of zero or less is rejected, so an invalid `Expense` cannot exist
- Exceptions: `ArgumentException` is thrown by the constructor and caught by the menu code, which prints a clear message
- `ToString()` to control how an expense is printed
- JSON persistence of the whole list in one file, `expenses.json`

### What changed from Milestone 01

- The two parallel lists became one list of `Expense` objects, so a description can no longer separate from its amount.
- The two JSON files became one.
- Delete now works by a permanent `Id` instead of a list position. A new `Id` is the highest existing `Id` plus one.
- Validation moved out of the menu code into the `Expense` class, so the rules are written once.
- Each expense now stores the date it was added.
- `for` loops with an index became `foreach` loops.

### Backend concepts added

Classes, objects, properties, constructors, encapsulation, validation in the domain model, exceptions (`throw`, `try` / `catch`), and `foreach`.

### Database concepts added

None yet. Data is saved in one JSON file. The `Id` field prepares the model for a database primary key in Milestone 04.

### Known limitation

The menu code, the saving code and the business rules all sit in one `Program.cs`. There is only one user. Milestone 03 separates the code into layers and adds users.

### How to run

1. Open `Milestone01_BasicConsole.slnx` in Visual Studio.
2. In Solution Explorer, right-click `Milestone02_OOP` and choose Set as Startup Project.
3. Press F5.

The data file `expenses.json` is created in the `bin` folder of the project.
