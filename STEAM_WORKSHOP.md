# Steam Workshop UGC Integration Guide

HOTELZERO features built-in Steam Workshop integration ([Steam Community](https://steamcommunity.com/id/dollengo/)) powered by GodotSteam UGC APIs. Players can subscribe to mods directly through Steam or the in-game Mod Manager, while creators can publish and update their creations using the HOTELZERO Modding Toolkit CLI (`hzmod`).

---

## 1. Overview & Architecture

The workshop pipeline is coordinated by `ModWorkshopService`, which interfaces directly with GodotSteam:

```
[ Steam Workshop ] 
        │ (Subscribe / Download)
        ▼
[ GodotSteam UGC API ] 
        │ (Item State & Download Info)
        ▼
[ ModWorkshopService ]
        │ (Verification, Staging, Manifest Validation)
        ▼
[ ModManager / ModLoader ]
        │ (Mounting into In-Game Mod Registry)
        ▼
[ Active Game Session ]
```

### Core Capabilities
- **Automatic Subscription Discovery**: On startup, the game scans `SteamUGC.GetSubscribedItems()` to discover installed or pending items.
- **Real-Time Progress Tracking**: Download progress is tracked via `SteamUGC.GetItemDownloadInfo()` and reported to the UI through the `DownloadProgress` event.
- **Safe Staging & Verification**: Workshop items are verified for manifest validity, zip-slip security, and HZML license compliance before activation.
- **Local vs. Workshop Isolation**: Mods are clearly flagged with `IsWorkshopMod` and `WorkshopFileId` to differentiate user-created local mods from subscribed cloud items.

---

## 2. In-Game Lifecycle & Service API

The `ModWorkshopService` provides programmatic access to UGC operations:

```csharp
var workshop = ModWorkshopService.Instance;

// Subscribe to a workshop item
workshop.SubscribeMod(publishedFileId);

// Unsubscribe from a workshop item
workshop.UnsubscribeMod(publishedFileId);

// Track download progress
workshop.DownloadProgress += (fileId, downloadedBytes, totalBytes) =>
{
    float percent = totalBytes > 0 ? (float)downloadedBytes / totalBytes * 100f : 0f;
    GD.Print($"Downloading UGC {fileId}: {percent:F1}%");
};

// Manually trigger workshop synchronization
workshop.SynchronizeSubscribedMods();
```

---

## 3. Mandatory License Requirements (HZML v1.0)

All items submitted to the HOTELZERO Steam Workshop **must** comply with the HOTELZERO Modding License:

1. **Manifest Declaration**: `mod.json` must contain:
   ```json
   {
     "id": "my_workshop_mod",
     "name": "My Workshop Mod",
     "version": "v1.0.0",
     "license_id": "HZML",
     "license_version": "1.0"
   }
   ```
2. **License File**: The root directory of the mod archive must contain a valid copy of `LICENSE.txt` containing the full text of HZML v1.0.
3. Submissions lacking HZML compliance will be rejected by both the Modding Toolkit (`hzmod`) and the in-game validation engine.

---

## 4. Publishing & Updating via the Modding Toolkit (`hzmod`)

The official CLI toolkit (`hzmod`) includes dedicated commands to build, validate, and upload mods to the Steam Workshop.

### Prerequisites
- Steam Client must be running and logged in.
- The account must own the HOTELZERO base game or playtest app ID.

### Publishing a New Mod
```bash
# 1. Build and package your mod into a compliant ZIP
hzmod build ./MyModFolder --output ./dist/MyMod.zip

# 2. Validate the package for security and HZML compliance
hzmod validate ./dist/MyMod.zip

# 3. Publish to Steam Workshop
hzmod workshop publish ./dist/MyMod.zip \
  --title "Tactical Flashlight Mod" \
  --desc "Adds customizable tactical lighting and lens flare." \
  --tags "Lighting,Cosmetic" \
  --preview ./preview.png
```

Upon successful upload, `hzmod` will output your new `PublishedFileId` (e.g. `3489102831`).

### Updating an Existing Workshop Item
```bash
hzmod workshop update 3489102831 ./dist/MyMod_v1.1.0.zip \
  --changelog "Updated to v1.1.0 with improved battery efficiency."
```

---

## 5. Publishing via the Graphical Tool (`SteamWorkshopUploader`)

HOTELZERO also provides the official `SteamWorkshopUploader` standalone desktop utility:

```text
SteamWorkshopUploader/
├── SteamWorkshopUploader.exe   # GUI tool for Windows
├── steam_appid.txt             # Steam App ID configuration
└── WorkshopContent/            # Folder containing your mod directories and JSON configurations
```

### Publishing Steps:
1. Place your mod's content folder (e.g. `ModdingDeveloperToolsDemo`) and preview image inside `WorkshopContent/`.
2. Configure your `<ModName>.workshop.json` file:
   ```json
   {
     "publishedfileid": "",
     "contentfolder": "ModdingDeveloperToolsDemo",
     "previewfile": "ModdingDeveloperToolsDemo.png",
     "visibility": 0,
     "title": "Developer Tools Demo (Official Modding Showcase)",
     "description": "Your detailed mod description...",
     "tags": ["Tools", "Developer"]
   }
   ```
   > **Crucial Tip for New Items**: Leave `"publishedfileid": ""` empty. When you click **Submit**, the uploader calls Steam's `CreateItem()` to generate a brand new item under your Steam account and assigns your real `publishedfileid` automatically.
3. Launch `SteamWorkshopUploader.exe`.
4. Select your modpack from the left sidebar.
5. Click **Submit**. Steam will register the item and upload your content and thumbnail directly to the Workshop!

---

## 6. Storage & Download Paths

Steam automatically stages and manages UGC files in the default Steam workshop folder:

- **Steam UGC Cache**: `<SteamLibrary>\steamapps\workshop\content\<AppId>\<PublishedFileId>\`
- **Release Game Mods**: `<SteamLibrary>\steamapps\common\HOTELZERO\Mods\`
- **Development / Editor Testing**: `%APPDATA%\Godot\app_userdata\HOTELZERO\Mods\` (for local dev testing and debugging)

The game creates symbolic mounts or direct read streams to the Steam UGC cache, eliminating the need to duplicate large assets on the player's hard drive.
