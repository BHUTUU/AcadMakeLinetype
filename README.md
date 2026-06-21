# AcadMakeLinetype

AcadMakeLinetype is an AutoCAD .NET plugin that creates custom linetypes directly from user-provided text and applies them to selected entities.

The plugin is useful when:

- You need text-based linetypes such as `GAS`, `WATER`, `FO`, `SEWER`, etc.
- The required linetype does not already exist in the drawing.
- You want to quickly generate and use a custom linetype without manually editing `.LIN` files.

---

## Features

✔ Create custom text linetypes from a command prompt.

✔ Automatically generate the linetype definition.

✔ Load the newly created linetype into the current drawing.

✔ Apply the linetype to selected entities.

✔ Prevent duplicate creation if the linetype already exists.

✔ Works completely inside AutoCAD.

---

## Requirements

- AutoCAD 2021 or later
- .NET 8.0 Windows
- x64 Platform

---

## Installation

### Method 1 - NETLOAD

1. Build the project in **Release x64** mode.
2. Open AutoCAD.
3. Type:

```text
NETLOAD
```

4. Select:

```text
AcadMakeLinetype.dll
```

5. Press Enter.

---

## Usage

After loading the plugin, run:

```text
ACADMAKELINETYPE
```

or the command name configured in the source.

### Example

Input:

```text
WATER
```

The plugin will:

1. Create a linetype named:

```text
WATER
```

2. Generate the corresponding linetype definition.

3. Load it into the current drawing.

4. Ask you to select objects.

5. Apply the new linetype to the selected objects.

---

## Typical Use Cases

Create utility line styles such as:

| Text |
|------|
| GAS |
| WATER |
| SEWER |
| ELECTRIC |
| FIBER |
| FO |
| OFC |
| TELECOM |
| STORM |
| DRAIN |

---

## Building From Source

Clone the repository:

```bash
git clone <repository-url>
```

Open the solution in Visual Studio.

Build settings:

```text
Configuration : Release
Framework     : net8.0-windows
Platform       : x64
```

Build the solution and load the generated DLL using `NETLOAD`.

---

## Project Structure

```text
AcadMakeLinetype
│
├── AcadMakeLinetype.cs   # Linetype creation logic
├── AcadMakeLinetype.csproj
└── README.md
```

---

## Notes

- Existing linetypes are reused whenever possible.
- The plugin only affects objects selected by the user.
- No manual `.LIN` file editing is required.
- Generated linetypes become available in the current drawing after creation.

---

## License

This project is released under the MIT License.

Feel free to use, modify, and distribute it.
