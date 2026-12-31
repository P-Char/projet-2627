# Hero Academy (Académie des Héros)

Desktop application built in **C#** with **Windows Forms (.NET)** for a course at the **Haute École Libre de Bruxelles (HELB)**.

The application is used to manage an academy of heroes.
<!-- TO DO: one or two sentences on exactly what the application does (e.g. manage heroes, their classes, their missions...) -->

---
<!--
## Preview

 TO DO: add one or two screenshots -->
<!-- ![Main window](docs/screenshots/main.png) 

--- 
-->
## Features

<!-- TO DO: adapt this list to what your application really does -->

- Display the list of heroes
- Add a new hero through a form
- Edit and delete a hero
- Validate the entered data before saving

---

## Tech stack

| Technology | Used for |
|---|---|
| C# | Main language |
| .NET | Platform |
| Windows Forms | Graphical user interface |
| Visual Studio | Development environment |
<!-- TO DO: .NET version, database or save file if used -->

---

## Getting started

### Requirements

- Windows
- Visual Studio 2022 (or newer) with the **.NET desktop development** workload
- .NET SDK <!-- TO DO: version, e.g. .NET 8 -->

### Run the project

1. Clone the repository:

   ```bash
   git clone https://github.com/<your-username>/hero-academy.git
   ```

2. Open `HeroAcademy.sln` in Visual Studio.
3. Start the application with **F5** (or the **Start** button).

### From the command line

```bash
cd hero-academy
dotnet build
dotnet run --project HeroAcademy
```

---

## Project structure

<!-- TO DO: replace with the real names of your classes and forms -->

```
projet-2627/  
   projet-2627.sln  
   projet-2627/    
      Program.cs                       Application entry point
      HeroAcademy.BusinessLogic/          
      HeroAcademy.DataAccess/    
      HeroAcademy.Models/              Business classes (Hero, ...)
      HeroAcademy.Presentation/        Windows (main form, add forms...)
      HeroAcademy.Tests/               Validation of the entered data
```

---

## Author

**Charles Pereira Cortes**
Computer science student, Haute École Libre de Bruxelles (HELB)

---

## License

School project, Haute École Libre de Bruxelles (HELB).
