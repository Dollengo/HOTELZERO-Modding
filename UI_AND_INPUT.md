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

## 4. Two-Second Hover Delay and Fade Transitions

All tooltips in the Mods menu employ a 2.0-second delay:
- Hovering over a mod item for 2 seconds triggers a smooth fade-in of the mod's description panel using `res://Fonts/Elms_Sans/static/ElmsSans-Bold.ttf`.
- Moving the cursor away immediately cancels the timer and fades the description out.
- Hovering over the `DangerIcon` displays a contextual reason for achievement disqualification with the same 2-second delay.
