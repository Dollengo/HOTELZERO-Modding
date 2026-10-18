# UI and Input Integration

HOTELZERO features unified controller, keyboard, and mouse support across all menus and gameplay HUDs.

---

## 1. Mods Menu Integration

The Mods panel is embedded into both the Main Menu and the Pause Menu:

- **Main Menu Path**: `Menu/VBoxContainer/ModsButton` -> opens `Mods` Control.
- **Pause Menu Path**: `Main/VBoxContainer/Mods` -> opens `Mods` Control.
- **Item Container**: `Mods/ScrollContainer/VBoxContainer` populated with instances of `res://Scenes/sample_mod.tscn`.

---

## 2. Controller Navigation & Checkbox Rules

To ensure seamless gamepad operation:
- The `ToggleMod` CheckBox has `FocusMode = FocusModeEnum.None` when navigating with a gamepad.
- Gamepad D-Pad and analog stick navigation moves focus across the entire mod item, rather than getting stuck inside individual checkboxes.
- The gamepad confirm button selects the item; it does **not** inadvertently toggle the mod state.
- Mouse input can click the checkbox to toggle mods on the Main Menu.
- In the Pause Menu, all checkboxes are locked to prevent mid-run tampering.

---

## 3. Dynamic Device Icons (EscKey / Back Button)

The `EscKey` TextureRect at `Mods/EscKey` automatically adapts its glyph based on the active input device:

- **Keyboard/Mouse**: Standard `Esc` key glyph (`Images/InputIcons/Keyboard & Mouse/Default/keyboard_escape.png`).
- **Xbox Controller**: `B` button glyph (`Images/InputIcons/Xbox Series/Default/xbox_button_b.png`).
- **PlayStation Controller**: Circle (`○`) button glyph (`Images/InputIcons/PlayStation 5/Default/playstation_button_circle.png`).
- **Nintendo Switch**: `B` button glyph (`Images/InputIcons/Nintendo Switch/Default/switch_button_b.png`).

Device switches are detected dynamically as input occurs.

---

## 4. Hover Tooltip Delay and Fade Transitions

All tooltips in the Mods menu employ an intuitive hover delay:
- Hovering over a mod item triggers a smooth fade-in of the mod's description panel using `res://Fonts/Elms_Sans/static/ElmsSans-Bold.ttf`.
- Moving the cursor away immediately cancels the timer and fades the description out.
- Hovering over the `DangerIcon` displays a contextual reason for achievement disqualification. When playing on gamepad/controller, the disqualification description is displayed underneath the mod description for streamlined gamepad navigation.

---

## 5. Dynamic Fonts, Typography & Text Overrides

Mods can alter fonts, text, font sizes, colors, and horizontal/vertical alignments across the entire UI hierarchy.

### 5.1 Dynamic Font Loading
Load TTF, OTF, WOFF, or WOFF2 fonts bundled directly within your mod folder:

```csharp
Font customFont = context.AssetLoader.LoadFont("fonts/gothic_creepy.ttf");
```

### 5.2 Direct Control Customization
Modify individual controls directly in code:

```csharp
// Set font and font size
context.Ui.SetControlFont(myLabel, customFont);
context.Ui.SetControlFontSize(myLabel, 28);

// Adjust alignment
context.Ui.SetControlAlignment(myLabel, HorizontalAlignment.Center, VerticalAlignment.Center);

// Set text directly
context.Ui.SetControlText(myLabel, "Hotel Zero - Modded Edition");
```

### 5.3 Typography Rules & Global Overrides
Register declarative rules to automatically style matching UI nodes across menus:

```csharp
// 1. Set global default font for all UI controls
context.Ui.SetGlobalFont(customFont);

// 2. Override specific node types or names
context.Ui.RegisterTypographyOverride(context.Manifest.Id, new TypographyOverrideRule
{
    TargetNodeNameOrType = "Button", // Or "Label", "RichTextLabel", "*", or specific Node Name
    Font = customFont,
    FontSize = 20,
    HorizontalAlign = HorizontalAlignment.Center,
    VerticalAlign = VerticalAlignment.Center,
    FontColor = new Color(0.9f, 0.85f, 0.7f)
});

// 3. String & localization overrides
context.Ui.RegisterTextOverride("PLAY", "ENTER THE NIGHTMARE");
context.Ui.RegisterTextOverride("MODS", "CUSTOM EXPANSIONS");

// 4. Apply overrides recursively across the active scene tree
if (Engine.GetMainLoop() is SceneTree tree && tree.Root != null)
{
    context.Ui.ApplyTypographyOverrides(tree.Root);
}
```

All registered typography rules and custom HUD elements are automatically cleaned up when the mod is unloaded or disabled.

