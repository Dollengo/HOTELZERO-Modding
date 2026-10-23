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

---

## 6. Menu Customization & Anti-Tamper Protected Elements

SDK v1.2.2 introduces official hooks to customize the Main Menu, Pause Menu, and Equipment Menu layouts.

```csharp
// Customize Main Menu layout
context.UI.RegisterMainMenuCustomizer(mainMenuControl =>
{
    // Apply styling, rearrange layout, or add community indicators
});

// Customize Pause Menu
context.UI.RegisterPauseMenuCustomizer(pauseMenuControl =>
{
    // Add custom buttons or telemetry displays
});

// Customize Equipment Menu
context.UI.RegisterEquipmentMenuCustomizer(equipmentMenuControl =>
{
    // Add custom inventory tabs or tooltips
});
```

### Skill rank indicators: `ProgressStep`

Every base-game skill frame contains a `TextureProgressBar` named `ProgressStep`, for example:
`EquipmentMenu/SkillsTab/LevelFrame_Mobility/Control/SkillFrame3/ProgressStep`.
The same structure exists under `LevelFrame_Combat` and `LevelFrame_Survival`.

These bars are customizable through the existing equipment menu hook, without private game scripts:

```csharp
context.UI.RegisterEquipmentMenuCustomizer(anchor =>
{
    // The callback receives a Control inside the CanvasLayer, or a custom menu root.
    var skills = anchor.GetNodeOrNull<Control>("SkillsTab")
        ?? anchor.GetParent()?.GetNodeOrNull<Control>("SkillsTab");
    if (skills == null) return;
    foreach (Node node in skills.FindChildren("ProgressStep", "TextureProgressBar", true, false))
    {
        var bar = (TextureProgressBar)node;
        bar.TintProgress = new Color(0.25f, 0.85f, 1f);
        // Optional replacement textures loaded from your mod folder:
        // bar.TextureUnder = context.AssetLoader.LoadTexture("textures/steps_empty.png");
        // bar.TextureProgress = context.AssetLoader.LoadTexture("textures/steps_full.png");
        // Material, FillMode, tints, anchors and offsets can also be customized.
    }
});
```

The game updates `Value` to the owned rank, sets the range to `0..2`, and makes the bar visible only when its value is greater than zero. Styling survives UI refreshes. Keep `SkillProgress` (hold-to-unlock feedback) separate from `ProgressStep` (owned rank).

All three reachable paths must be completed before phase 2 opens. Mutually exclusive alternatives count as resolved for the current phase. The tree then reopens from its roots, preserving the chosen skill IDs, owned bonuses and `1/2` indicators. Repurchasing a skill upgrades its magnitude to twice its base value and displays `2/2`; ranks stop at 2. A different fork choice in phase 2 starts that alternative at rank 1. Explicit respecs and new runs clear both ranks.

Mods can read `context.Skills.GetSkillRank(id)`, `GetSkillPhase()` and `GetSkillValue(id)`. `IsSkillUnlocked(id)` remains true for owned skills after phase rollover. Unlock hooks run on each purchase; use the rank query to apply the intended total or incremental effect. `UnlockSkill(id)` grants a rank without consuming points, limited to one grant per phase and a maximum rank of 2.

The compiled example in `examples/UIAndElevatorExpansionKit` demonstrates bar tint customization.

### 6.1. Protected Node: `Menu/DollengoLogo` (Main Menu)
> [!IMPORTANT]
> The node `Menu/DollengoLogo` opens the official Credits screen.
> The game's engine actively monitors this button: mods **cannot** remove, hide, disable, or unhook it.
> Even if a mod replaces or restyles the main menu, the engine guarantees `Menu/DollengoLogo` remains present, visible, enabled, and linked to the credits system.

### 6.2. Protected Nodes: `Main/DangerIcon` & `Main/DangerIcon/ModName` (Pause Menu)
> [!WARNING]
> The nodes `Main/DangerIcon` (`TextureRect`) and `Main/DangerIcon/ModName` (`Label`) inform players when active mods alter gameplay balance or disable achievements.
> The engine actively ensures these elements remain visible and untampered with whenever an active mod disables achievements, even if a mod replaces the pause menu scene.

---

## 7. Official Mod Credits Registration (`IModCreditsService`)

Mods can register their creator attribution, which is automatically displayed in the game's official Credits roll:

```csharp
var credit = new ModCreditEntry
{
    ModId = context.Manifest.Id,
    ModName = "Underground Overhaul",
    Author = "Alex Mercer",
    RoleOrDescription = "Level Design & Atmospheric Audio",
    Contributors = new List<string> { "John Doe (Textures)", "Jane Smith (Soundtrack)" }
};

context.Credits.RegisterModCredit(credit);
```

---

## 8. Safe Player Telemetry for Custom HUDs (`PlayerHudState`)

Custom HUD widgets can query real-time player telemetry without needing access to base game internal scripts:

```csharp
var hudElement = new CustomHudElement("floor_stats_widget", () =>
{
    var label = new Label();
    var timer = new Godot.Timer { WaitTime = 0.5f, Autostart = true };
    timer.Timeout += () =>
    {
        if (GodotObject.IsInstanceValid(label))
        {
            PlayerHudState telemetry = context.UI.GetPlayerHudState();
            label.Text = $"Floor {telemetry.CurrentFloor} | HP: {telemetry.CurrentHealth}/{telemetry.MaxHealth} | Ammo: {telemetry.CurrentAmmo}";
        }
    };
    label.AddChild(timer);
    return label;
});

context.UI.RegisterHudElement(hudElement);
```



## Session UI (SDK 1.3.1)

The main menu uses Play, Continue, Offline, Host and Join controls. Card and save-row interactions use Godot focusable button surfaces. Back hints follow `InputIconMapper` and `ui_cancel`; deletion is modal and defaults to No. Lobby codes are uppercase alphanumeric, with a maximum of six characters. Core save deletion, roster replacement and achievement flags are unavailable to UI mods. Use [run observation](RUN_SESSIONS.md) to react to checkpoints.
