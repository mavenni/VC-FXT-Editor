<p align="center">
  <img src="https://socialify.dev/mavenni/VC-FXT-Editor/image?description=1&font=Inter&language=1&name=1&owner=1&pattern=Plus&stargazers=1&theme=Light" alt="VC-FXT-Editor" />
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white" alt=".NET 9.0" />
  <img src="https://img.shields.io/badge/Platform-Windows-0078D6?logo=windows&logoColor=white" alt="Windows" />
  <img src="https://img.shields.io/badge/Game-GTA%3A%20Vice%20City%20(CLEO)-ff69b4" alt="GTA Vice City CLEO" />
</p>

<p align="center">
  <strong>A lightweight, IDE-style FXT editor for Grand Theft Auto: Vice City CLEO modding.</strong>
</p>

<p align="center">
  <a href="#features">Features</a> •
  <a href="#screenshots">Screenshots</a> •
  <a href="#architecture">Architecture</a> •
  <a href="#getting-started">Getting Started</a> •
  <a href="#fxt-syntax-reference">FXT Syntax Reference</a> •
  <a href="#contributing">Contributing</a>
</p>

---

## Overview

**VC FXT Editor** is a desktop application built for **Grand Theft Auto: Vice City CLEO** modders. It provides tools to inspect, edit, validate, and preview `.fxt` localization files in a structured environment.

Instead of manually editing raw text files and risking broken formatting tokens, duplicate keys, or oversized key names, VC FXT Editor offers structured editing, syntax diagnostics, token insertion, and a live formatted text preview.

The editor also preserves comments and blank lines, allowing you to keep your FXT files organized while working with them.

---

## Features

- **Structured Key–Value Grid:** View, add, edit, and organize FXT entries in a clean tabular interface.
- **Comment and Blank Line Preservation:** Keep comments and empty lines in their original positions. Toggle their visibility in the editor without removing them from the file.
- **Dedicated Text Editor with Live Preview:** Edit individual FXT strings and preview their formatting through a custom `PreviewRenderer`.
- **Quick Token Insertion:** Insert color codes, key bindings, formatting tags, and placeholders directly into the text editor.
- **Real-Time Diagnostics:** Detect common FXT issues, including:
  - Duplicate entry keys
  - Keys exceeding Vice City's 7-character limit
  - Unclosed or malformed formatting tokens
  - Unknown tokens
  - Potentially incorrect key-binding syntax
- **Safe File Saving:** Uses temporary staging files (`.tmp`) and supports Latin-1 encoding to help prevent corrupted FXT files during unexpected interruptions.
- **Modular Solution Structure:** Separates the Windows Forms interface (`Editor`), parsing and validation engine (`Core`), and automated tests (`Tests`).

---

## Screenshots


### Main Editor
Inspect and manage FXT keys and text entries in a clean, responsive grid.

<p align="center">
  <img src="docs/screenshots/00-editor-main.png" alt="Main Editor - Empty / Overview" width="800" />
</p>

<p align="center">
  <img src="docs/screenshots/01-editor-main.png" alt="Main Editor - Loaded FXT Entries" width="800" />
</p>

### Text Editor & Live Preview
Edit FXT strings with quick token insertion (`Insert Key`, `Insert Color`, `B`, `Flash`, `~1~ Number`, `~a~ Text`) and preview supported formatting in real time.

<p align="center">
  <img src="docs/screenshots/03-texteditor.png" alt="Text Editor and Live Preview" width="650" />
</p>

### Diagnostics
Inspect duplicate keys, key length violations, and malformed formatting tokens through line-level diagnostic messages.

<p align="center">
  <img src="docs/screenshots/02-diagnostics.png" alt="Diagnostics Window" width="650" />
</p>

### About
<p align="center">
  <img src="docs/screenshots/04-about.png" alt="About Dialog" width="520" />
</p>

---

## Architecture

The solution is organized into three projects:

```text
VC-FXT-Editor/
├── Core/                  # FXT reading, lexing, interpretation, and diagnostics
├── Editor/                # Windows Forms application and UI components
├── Tests/                 # Automated tests
└── docs/
    └── screenshots/       # Application screenshots
```

- **`Core`**: Contains the FXT processing pipeline, including `FxtReader`, `FxtLexer`, `FxtAnalyzer`, `FxtInterpreter`, and `FxtProcessor`. It handles text processing and diagnostics independently of the UI framework.
- **`Editor`**: Implements the Windows Forms interface, including the main editor, `TextEditorForm`, `PreviewRenderer`, and `DiagnosticsForm`.
- **`Tests`**: Contains automated tests for tokenization, parsing, and validation rules.
---

## Getting Started
### Prerequisites

* **Windows 10 / 11**
* **.NET 9.0 SDK** (Windows Desktop Runtime)
* **Visual Studio 2022** (with *.NET desktop development* workload) or `dotnet` CLI

### Build & Run

1. **Clone the repository:**
```bash
git clone [https://github.com/mavenni/VC-FXT-Editor.git](https://github.com/mavenni/VC-FXT-Editor.git)
cd VC-FXT-Editor

```


2. **Build the solution:**
```bash
dotnet build

```


3. **Run tests:**
```bash
dotnet test

```


4. **Launch the editor:**
Open the solution in Visual Studio and run the `Editor` startup project, or run:
```bash
dotnet run --project Editor

```



---

## FXT Syntax Reference

VC FXT Editor recognizes common GTA: Vice City CLEO FXT formatting tokens.

| Token                                                                       | Description                                                | Example                   |
| --------------------------------------------------------------------------- | ---------------------------------------------------------- | ------------------------- |
| `KEY Text`                                                                  | Defines an FXT key and its display string.                 | `PKT_INF ~w~Press ~y~...` |
| `~b~`, `~g~`, `~h~`, `~o~`, `~p~`, `~q~`, `~r~`, `~t~`, `~w~`, `~x~`, `~y~` | Changes the text color.                                    | `~r~SUPER CAR`            |
| `~l~`                                                                       | Disables color formatting throughout the entire FXT value. | `~l~Default color`        |
| `~k~~KEY_NAME~`                                                             | Displays the player's bound control key.                   | `~k~~PED_FIREWEAPON~`     |
| `~B~`                                                                       | Toggles bold formatting.                                   | `~B~Important~B~`         |
| `~f~`                                                                       | Toggles flashing text.                                     | `~f~Warning!~f~`          |
| `~1~`                                                                       | Numeric placeholder substituted by a CLEO script.          | `Cost: $~1~`              |
| `~a~`                                                                       | String placeholder substituted by a CLEO script.           | `Target: ~a~`             |

**Note:** Token behavior may depend on the game language configuration and the context in which the text is displayed. The editor's preview is intended to assist with formatting, not to replace in-game testing.

---

## Roadmap

- [ ] Search and filter across keys and values
- [ ] Export / batch validation support
- [ ] Customizable preview themes and font options
- [ ] Prebuilt binary releases under GitHub Releases

---

## Contributing

Contributions, bug reports, and feature suggestions are welcome!

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/your-feature`)
3. Commit your changes (`git commit -m "Add your feature"`)
4. Push to the branch (`git push origin feature/your-feature`)
5. Open a Pull Request

---

## License
This project is open source. See the [LICENSE](LICENSE) file for details.
This project is open source. See the repository license file for details.

---
