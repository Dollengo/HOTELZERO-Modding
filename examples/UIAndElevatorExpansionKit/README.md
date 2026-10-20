# UI & Elevator Expansion Kit

**SDK Version:** v1.2.2  
**License:** HZML v1.0  
**Category:** Cosmetic / UI & World Expansion  

---

## Overview

The **UI & Elevator Expansion Kit** is an official reference mod demonstrating how to use the expanded UI, Credits, and Elevator APIs introduced in HOTELZERO SDK v1.2.2.

It showcases **5 practical examples**:

6. **Main Menu Customization (`Menu/DollengoLogo` Protected)** — How to style and adjust menu layouts while strictly respecting the protected Credits button (`Menu/DollengoLogo`).
7. **Official Mod Credits Registration** — How to register community attribution metadata (name, author, role, contributors) seamlessly integrated into the base game's official Credits roll.
8. **HUD & Equipment / Pause Menu Customizers** — How to attach custom HUD widgets, customize menus, and safely query read-only player telemetry (`CurrentHealth`, `CurrentAmmo`, `CurrentFloor`, etc.) without exposing internal game scripts.
9. **Elevator Instance Reuse (`res://Scenes/elevator.tscn`)** — How to instantiate the base elevator scene in custom maps and connect custom activation/completion triggers.
10. **Elevator Visual Variations** — How to create themed elevator variations (materials, colors, lighting, audio) without redistributing proprietary internal game code.

---

## File Structure

```
UIAndElevatorExpansionKit/
├── mod.json                          # Mod manifest
├── UIAndElevatorExpansionKit.csproj  # C# build project referencing HotelZero.ModAPI
├── README.md                         # Documentation & usage instructions
├── assemblies/
│   └── UIAndElevatorExpansionKit.dll # Compiled mod assembly
└── src/
    └── UIAndElevatorEntry.cs         # Source code with all 5 example implementations
```

---

## How It Works

### Example 6 & 7: Main Menu Customization & Credits
```csharp
// Register official credits
var credit = new ModCreditEntry
{
    ModId = context.Manifest.Id,
    ModName = "Community Mod Name",
    Author = "Creator / Team",
    RoleOrDescription = "Level Design & Audio",
    Contributors = new List<string> { "Collaborator 1", "Collaborator 2" }
};
context.Credits.RegisterModCredit(credit);

// Customize menu without touching Menu/DollengoLogo
context.UI.RegisterMainMenuCustomizer(menuRoot =>
{
    // Custom styling
});
```

### Example 8: Safe Player Telemetry in HUD
```csharp
var hudWidget = new CustomHudElement("my_mod_hud", () =>
{
    var label = new Label();
    // Query safe read-only snapshot
    PlayerHudState state = context.UI.GetPlayerHudState();
    label.Text = $"Floor: {state.CurrentFloor} | HP: {state.CurrentHealth}";
    return label;
});
context.UI.RegisterHudElement(hudWidget);
```

### Example 9 & 10: Elevator Reuse & Theming
```csharp
// Instantiate with visual theming
var config = new ElevatorVisualConfig
{
    LightColor = new Color(0.2f, 0.85f, 1.0f),
    LightEnergy = 1.4f,
    WallColor = new Color(0.1f, 0.12f, 0.18f)
};
var elevator = context.Elevators.CreateElevatorInstance(config);

// Connect triggers
context.Elevators.ConnectElevatorTrigger(elevator, onActivated: () =>
{
    // Trigger map completion
});
```

---

## Testing & Packaging

1. Build assembly:
   ```bash
   dotnet build UIAndElevatorExpansionKit.csproj
   ```
2. Package into a zip archive with `mod.json` at the root:
   ```bash
   hzmod pack . -o ../../downloads/UIAndElevatorExpansionKit.zip
   ```
3. Copy or extract into `user://Mods/UIAndElevatorExpansionKit/` or run directly in Godot.
