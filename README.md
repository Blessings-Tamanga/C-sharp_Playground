# C# Playground

Practice tasks from section 5.4 (Tasks) of my C# course. Each task is one file, and each file has its own `Main`.

## How to run a task

A C# project can only have one entry point (`Main`), so choose which task to run by setting `<StartupObject>` in `C#_Playground.csproj`:

```xml
<PropertyGroup>
  <OutputType>Exe</OutputType>
  <TargetFramework>net8.0</TargetFramework>
  <RootNamespace>C__Playground</RootNamespace>
  <ImplicitUsings>enable</ImplicitUsings>
  <Nullable>enable</Nullable>
  <StartupObject>MyApplication.StatisticalData</StartupObject>
</PropertyGroup>
```

| Task | File | `StartupObject` value |
|------|------|-----------------------|
| 1 | `Task1.cs` | `MyApplication.StatisticalData` |
| 2 | `Task2.cs` | `Book.Book` |
| 3 | `Task3.cs` | `Movies.Movie` |
| 4 | `Task4.cs` | `Albums.Album` |

Then run it from the project folder:

```
dotnet run
```

(or press F5 in Visual Studio). Change the `StartupObject` value to switch tasks. Without it, the build fails with error CS0017 (more than one entry point).

All tasks read from the keyboard, so type each value and press Enter when asked.

---

## Task 1: StatisticalData

**What it does:** the `StatisticalData` class holds three integers, which the constructor asks the user to enter. It has methods for the **largest**, **smallest** and **average** of the three. `Main` creates five objects and prints all three values for each.

**How to test:** type 15 numbers, 3 for each of the 5 objects.

| Input (3 numbers) | Expected output |
|---|---|
| `5, 2, 9` | largest 9, smallest 2, average 5.333... |
| `1, 1, 1` | largest 1, smallest 1, average 1 |
| `-4, 10, 0` | largest 10, smallest -4, average 2 |
| `7, 8, 6` | largest 8, smallest 6, average 7 |
| `100, 50, 75` | largest 100, smallest 50, average 75 |

Finally it prints `Program ended`.

---

## Task 2: Book

**What it does:** the `Book` class stores a title, author name, ISBN and genre. The constructor sets them from user input. `Matches(searchBy, query)` queries them, searching by `title`, `author`, `isbn` or `genre` (partial text, ignoring upper or lower case). `Main` stores four books and prints every book that matches the search.

**How to test:**

1. Enter four books, for example:
   - `Hobbit`, `Tolkien`, `111`, `Fantasy`
   - `Dune`, `Herbert`, `222`, `Sci-Fi`
   - `Eragon`, `Paolini`, `333`, `fantasy`
   - `Emma`, `Austen`, `444`, `Romance`
2. Search by `genre` for `fantasy`. **Expected:** Hobbit and Eragon are listed.
3. Run again and search by `title` for `nothing`. **Expected:** `No matching book found`.

---

## Task 3: Movie

**What it does:** the `Movie` class stores a title, year of release and runtime. `Main` stores four movies, asks for a minimum and maximum runtime, and prints the title of the **first** movie whose runtime is in that range (the limits count as in range).

**How to test:**

1. Enter four movies:
   - `Long Film`, `2000`, `180`
   - `Short Film`, `2010`, `95`
   - `Mid Film`, `2015`, `110`
   - `Tiny`, `2020`, `30`
2. Enter minimum `60` and maximum `120`. **Expected:** `Movie: Short Film`. Mid Film also fits but comes second, so only the first match is shown.
3. Edge case: use runtimes `200`, `300`, `10`, `120` with minimum `60` and maximum `120`. **Expected:** only the fourth movie matches, so its title is printed. This shows the limit of 120 is included.
4. If no movie is in range, nothing is printed.

---

## Task 4: Album

**What it does:** the `Album` class stores a title, artist and genre. `Main` stores six albums, asks for a genre, and prints **every** album with that genre (ignoring upper or lower case).

**How to test:**

1. Enter six albums:
   - `Abbey Road`, `Beatles`, `Rock`
   - `Thriller`, `MJ`, `Pop`
   - `Back in Black`, `ACDC`, `rock`
   - `Kind of Blue`, `Miles`, `Jazz`
   - `Folklore`, `Swift`, `Pop`
   - `Nevermind`, `Nirvana`, `Grunge`
2. Search for genre `ROCK`. **Expected:**
   ```
   Album: Abbey Road by Beatles
   Album: Back in Black by ACDC
   ```
3. Run again and search for a genre nobody has, such as `Country`. **Expected:** `No albums found for that genre`.

---

## Notes

- Numbers are read with `Convert.ToInt32`, so typing letters where a number is expected will crash the program. Type whole numbers only.
- Targets .NET 8 (`net8.0`).
