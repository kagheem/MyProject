# Expense Tracker

## Project idea

A personal expense tracker. The user records what they spent money on and how much. The same idea is rebuilt in five milestones during the semester. It starts as a simple console app and ends as a web API backed by a database.

## Milestones

| Milestone | Status |
|---|---|
| 01 - Basic Console | Done |
| 02 - OOP | Not started |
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

Descriptions and amounts live in two separate lists and two separate files, linked only by their position. If one list changes without the other, the data no longer matches. Milestone 02 fixes this with a single `Expense` class that keeps both values together.

### How to run

1. Open `Milestone01_BasicConsole.slnx` in Visual Studio.
2. Press F5.
3. Use the menu by typing a number and pressing Enter.

The data files `descriptions.json` and `amounts.json` are created next to the built program, in the `bin` folder of the project.
