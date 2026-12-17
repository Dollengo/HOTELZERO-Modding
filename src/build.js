// HOTELZERO Official Documentation Builder
// Compiles Markdown from the repository root into clean, production-ready static HTML for GitHub Pages.

const fs = require('fs');
const path = require('path');
const { marked } = require('marked');
const hljs = require('highlight.js');

const WEBSITE_DIR = fs.existsSync(path.resolve(__dirname, '../package.json'))
  ? path.resolve(__dirname, '..')
  : path.resolve(__dirname, '../website');

const ROOT_DIR = process.env.DOCS_DIR
  ? path.resolve(process.env.DOCS_DIR)
  : (fs.existsSync(path.resolve(WEBSITE_DIR, '..', 'GETTING_STARTED.md'))
      ? path.resolve(WEBSITE_DIR, '..')
      : path.resolve(WEBSITE_DIR, '../main-docs'));

const DIST_DIR = path.resolve(WEBSITE_DIR, 'dist');
const TEMPLATE_PATH = path.resolve(__dirname, 'template.html');

// Determine base path (e.g., for GitHub Pages repository subpath /HOTELZERO-Modding)
const BASE_PATH = process.env.BASE_PATH ? process.env.BASE_PATH : '/HOTELZERO-Modding';

// Documentation Navigation & Page Hierarchy
const NAVIGATION = [
  {
    category: "Getting Started",
    items: [
      { id: "intro", title: "Introduction & Overview", source: "README.md", path: "" },
      { id: "quickstart", title: "Getting Started", source: "GETTING_STARTED.md", path: "getting-started" },
      { id: "toolkit", title: "Modding Toolkit CLI", source: "TOOLKIT.md", path: "toolkit" },
      { id: "download", title: "Developer Kit Download", isCustom: true, customType: "download", path: "download" }
    ]
  },
  {
    category: "Architecture & Packaging",
    items: [
      { id: "structure", title: "Mod Structure & Manifest", source: "MOD_STRUCTURE.md", path: "mod-structure" },
      { id: "assets", title: "Assets & Resources", source: "ASSETS_AND_RESOURCES.md", path: "assets" },
      { id: "dependencies", title: "Dependencies & Load Order", source: "LOAD_ORDER_AND_DEPENDENCIES.md", path: "dependencies" },
      { id: "security", title: "Package Security & Integrity", source: "SECURITY.md", path: "security" }
    ]
  },
  {
    category: "C# Modding API",
    items: [
      { id: "run-sessions", title: "Run Sessions & Checkpoints", source: "RUN_SESSIONS.md", path: "run-sessions" },
      { id: "api-ref", title: "API Reference", source: "API_REFERENCE.md", path: "api" },
      { id: "gameplay", title: "Gameplay Systems", source: "GAMEPLAY_MODDING.md", path: "gameplay" },
      { id: "hooks", title: "Hooks & Overrides", source: "HOOKS_AND_OVERRIDES.md", path: "hooks" },
      { id: "items", title: "Items & Abilities", source: "ITEMS_AND_ABILITIES.md", path: "items" },
      { id: "scenarios", title: "Rooms & Procedural Gen", source: "MAPS_AND_PROCEDURAL_GENERATION.md", path: "scenarios" },
      { id: "narrative", title: "Story & Quests", source: "STORY_AND_EVENTS.md", path: "narrative" },
      { id: "enemies", title: "Enemies & AI", source: "ENEMIES_AND_AI.md", path: "enemies" },
      { id: "ui", title: "UI, HUD & Skill Indicators", source: "UI_AND_INPUT.md", path: "ui" },
      { id: "input", title: "Custom Input Actions", source: "INPUT_ACTIONS_AND_REBINDING.md", path: "input" }
    ]
  },
  {
    category: "Systems & Configuration",
    items: [
      { id: "commands", title: "Chat Commands", source: "CHAT_COMMANDS.md", path: "commands" },
      { id: "settings", title: "Mod Settings & UI", source: "MOD_SETTINGS.md", path: "settings" },
      { id: "graphics", title: "Graphics & Visual Profiles", source: "GRAPHICS_MODDING.md", path: "graphics" },
      { id: "steam-presence", title: "Steam Rich Presence", source: "STEAM_RICH_PRESENCE.md", path: "steam-presence" },
      { id: "workshop", title: "Steam Workshop UGC", source: "STEAM_WORKSHOP.md", path: "workshop" }
    ]
  },
  {
    category: "Integrity, Saves & Legal",
    items: [
      { id: "achievements", title: "Achievements & Anti-Tamper", source: "ACHIEVEMENTS_AND_ELIGIBILITY.md", path: "achievements" },
      { id: "save-data", title: "Save Data & Persistence", source: "SAVE_DATA_AND_MOD_PERSISTENCE.md", path: "save-data" },
      { id: "license", title: "Official License (HZML)", source: "LICENSE_HZML.txt", isLicense: true, path: "license" }
    ]
  },
  {
    category: "Examples & Maintenance",
    items: [
      { id: "examples", title: "Examples Walkthrough", isCustom: true, customType: "examples", path: "examples" },
      { id: "compatibility", title: "Compatibility Matrix", source: "COMPATIBILITY.md", path: "compatibility" },
      { id: "troubleshooting", title: "Troubleshooting Guide", source: "TROUBLESHOOTING.md", path: "troubleshooting" },
      { id: "changelog", title: "Changelog", isCustom: true, customType: "release-notes", path: "changelog" }
    ]
  }
];

// Custom Marked Renderer for syntax highlighting, callouts, and clean IDs
const renderer = new marked.Renderer();

// Custom heading renderer to assign clean anchors
renderer.heading = function (text, level) {
  const plainText = text.replace(/<[^>]*>/g, '');
  const slug = plainText.toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/(^-|-$)/g, '');
  return `
    <h${level} id="${slug}">
      ${text}
      <a href="#${slug}" class="header-anchor" aria-label="Link to ${plainText}">#</a>
    </h${level}>
  `;
};

// Custom code block renderer with syntax highlighting and copy button
renderer.code = function (code, lang) {
  let highlighted = code;
  let language = lang || 'plaintext';

  if (hljs.getLanguage(language)) {
    try {
      highlighted = hljs.highlight(code, { language }).value;
    } catch (_) {}
  } else {
    try {
      highlighted = hljs.highlightAuto(code).value;
    } catch (_) {}
  }

  return `
    <div class="code-block-wrapper">
      <div class="code-header">
        <span class="code-lang">${language}</span>
        <button class="copy-btn" aria-label="Copy code to clipboard">Copy</button>
      </div>
      <pre><code class="hljs language-${language}">${highlighted}</code></pre>
    </div>
  `;
};

// Custom table renderer to ensure responsive wrapper
renderer.table = function (header, body) {
  return `
    <div class="table-wrapper">
      <table>
        <thead>${header}</thead>
        <tbody>${body}</tbody>
      </table>
    </div>
  `;
};

marked.setOptions({ renderer });

// Transform GitHub-style blockquote alerts (> [!NOTE], > [!TIP], etc.)
function processAlerts(markdown) {
  return markdown.replace(
    /^>\s*\[!(NOTE|TIP|IMPORTANT|WARNING|CAUTION)\]\s*\n((?:>.*(?:\n|$))*)/gim,
    (match, alertType, contentLines) => {
      const type = alertType.toLowerCase();
      const content = contentLines
        .split('\n')
        .map(l => l.replace(/^>\s?/, ''))
        .join('\n')
        .trim();

      const titles = {
        note: 'Note',
        tip: 'Tip',
        important: 'Important',
        warning: 'Warning',
        caution: 'Caution'
      };

      const title = titles[type] || alertType;
      const htmlContent = marked.parse(content);

      return `
<div class="callout ${type}">
  <div class="callout-title">${title}</div>
  ${htmlContent}
</div>
`;
    }
  );
}

// Extract headings for Table of Contents
function extractHeadings(markdown) {
  const headings = [];
  const lines = markdown.split(/\r?\n/);

  for (const line of lines) {
    const match = line.match(/^(#{2,3})\s+(.+)$/);
    if (match) {
      const level = match[1].length;
      const text = match[2].trim().replace(/[*_`]/g, '');
      const id = text.toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/(^-|-$)/g, '');
      headings.push({ level, text, id });
    }
  }

  return headings;
}

// Generate Search Index Entry
function extractSearchableTokens(markdown, title, url, category) {
  const sections = [];
  const lines = markdown.split(/\r?\n/);
  let currentSection = title;
  let currentContent = [];

  for (const line of lines) {
    const hMatch = line.match(/^#{1,3}\s+(.+)$/);
    if (hMatch) {
      if (currentContent.length > 0) {
        sections.push({
          title,
          section: currentSection,
          category,
          url: currentSection === title ? url : `${url}#${currentSection.toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/(^-|-$)/g, '')}`,
          content: currentContent.join(' ').replace(/[#*_`[\]()]/g, ' ').replace(/\s+/g, ' ').trim()
        });
        currentContent = [];
      }
      currentSection = hMatch[1].trim().replace(/[*_`]/g, '');
    } else {
      currentContent.push(line);
    }
  }

  if (currentContent.length > 0) {
    sections.push({
      title,
      section: currentSection,
      category,
      url: currentSection === title ? url : `${url}#${currentSection.toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/(^-|-$)/g, '')}`,
      content: currentContent.join(' ').replace(/[#*_`[\]()]/g, ' ').replace(/\s+/g, ' ').trim()
    });
  }

  return sections;
}

// Build Sidebar HTML
function generateSidebarHtml(activeId) {
  return NAVIGATION.map(group => {
    const links = group.items.map(item => {
      const isActive = item.id === activeId ? 'active' : '';
      const href = item.path === '' ? `${BASE_PATH}/` : `${BASE_PATH}/${item.path}/`;
      return `<li><a href="${href}" class="sidebar-link ${isActive}">${item.title}</a></li>`;
    }).join('');

    return `
      <div class="sidebar-group">
        <div class="sidebar-title">${group.category}</div>
        <ul class="sidebar-links">
          ${links}
        </ul>
      </div>
    `;
  }).join('');
}

// Build TOC HTML
function generateTocHtml(headings) {
  if (headings.length === 0) {
    return '<li><span class="toc-link" style="opacity: 0.5;">No sections</span></li>';
  }

  return headings.map(h => {
    const subClass = h.level === 3 ? 'subheading' : '';
    return `<li><a href="#${h.id}" class="toc-link ${subClass}">${h.text}</a></li>`;
  }).join('');
}

// Build Pagination (Prev / Next) HTML
function generatePaginationHtml(activeId) {
  const flatItems = [];
  NAVIGATION.forEach(g => flatItems.push(...g.items));
  const idx = flatItems.findIndex(i => i.id === activeId);

  let prevHtml = '';
  let nextHtml = '';

  if (idx > 0) {
    const prev = flatItems[idx - 1];
    const prevHref = prev.path === '' ? `${BASE_PATH}/` : `${BASE_PATH}/${prev.path}/`;
    prevHtml = `
      <a href="${prevHref}" class="prev">
        <span class="pagination-label">← Previous</span>
        <span class="pagination-title">${prev.title}</span>
      </a>
    `;
  }

  if (idx < flatItems.length - 1) {
    const next = flatItems[idx + 1];
    const nextHref = next.path === '' ? `${BASE_PATH}/` : `${BASE_PATH}/${next.path}/`;
    nextHtml = `
      <a href="${nextHref}" class="next">
        <span class="pagination-label">Next →</span>
        <span class="pagination-title">${next.title}</span>
      </a>
    `;
  }

  return `${prevHtml}${nextHtml}`;
}

// Custom Content Generators
function getSdkVersion() {
  if (process.env.SDK_VERSION) return process.env.SDK_VERSION.replace(/^v/, '');
  const candidates = [
    [path.join(ROOT_DIR, 'README.md'), /SDK version:\*\*\s*([0-9]+\.[0-9]+\.[0-9]+)/i],
    [path.join(ROOT_DIR, 'tools', 'HOTELZERO-Modding-Toolkit', 'HotelZero.Modding.Toolkit.csproj'), /<Version>\s*([0-9]+\.[0-9]+\.[0-9]+)\s*<\/Version>/i],
    [path.join(ROOT_DIR, 'CHANGELOG.md'), /##\s*\[v?([0-9]+\.[0-9]+\.[0-9]+)\]/]
  ];
  for (const [file, expression] of candidates) {
    if (!fs.existsSync(file)) continue;
    const match = fs.readFileSync(file, 'utf8').match(expression);
    if (match) return match[1];
  }
  return '1.5.0';
}

function getDownloadPageContent() {
  const version = getSdkVersion();
  const versionedZip = `HOTELZERO_Modding_SDK_v${version}.zip`;
  const archivePath = [ROOT_DIR, WEBSITE_DIR]
    .map(directory => path.join(directory, 'downloads', versionedZip))
    .find(candidate => fs.existsSync(candidate));
  const archiveSize = archivePath
    ? `${(fs.statSync(archivePath).size / (1024 * 1024)).toFixed(2)} MiB`
    : 'See download';

  return `Welcome to the official developer distribution portal for HOTELZERO. The developer kit contains the C# SDK contracts, the \`hzmod\` CLI toolkit, reference sample mods, and offline specifications.

> [!TIP]
> **No Git Clone Required**
> 
> You do **not** need to install Git or clone this repository. The standalone \`.zip\` distribution package below contains everything required to develop, compile, test, and package mods for HOTELZERO.

<div class="download-portal">
<div class="download-hero-card">
<div class="download-hero-header">
<div class="download-hero-titles">
<h3 class="download-hero-title">HOTELZERO Modding Developer SDK</h3>
<p class="download-hero-subtitle">Standalone developer suite &middot; Offline Reference &amp; CLI Toolkit &middot; Sample Mods</p>
</div>
<div class="download-hero-badge">
<span class="download-hero-badge-dot"></span>
v${version} STABLE
</div>
</div>
<div class="download-hero-actions">
<a href="${BASE_PATH}/downloads/${versionedZip}" class="download-btn-primary" download="${versionedZip}">
<svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5"><path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"></path><polyline points="7 10 12 15 17 10"></polyline><line x1="12" y1="15" x2="12" y2="3"></line></svg>
Download Developer SDK (.ZIP)
</a>
<a href="https://github.com/Dollengo/HOTELZERO-Modding/releases" target="_blank" rel="noopener" class="download-btn-secondary">
<svg width="18" height="18" viewBox="0 0 24 24" fill="currentColor"><path d="M12 0c-6.626 0-12 5.373-12 12 0 5.302 3.438 9.8 8.207 11.387.599.111.793-.261.793-.577v-2.234c-3.338.726-4.033-1.416-4.033-1.416-.546-1.387-1.333-1.756-1.333-1.756-1.089-.745.083-.729.083-.729 1.205.084 1.839 1.237 1.839 1.237 1.07 1.834 2.807 1.304 3.492.997.107-.775.418-1.305.762-1.604-2.665-.305-5.467-1.334-5.467-5.931 0-1.311.469-2.381 1.236-3.221-.124-.303-.535-1.524.117-3.176 0 0 1.008-.322 3.301 1.23.957-.266 1.983-.399 3.003-.404 1.02.005 2.047.138 3.006.404 2.291-1.552 3.297-1.23 3.297-1.23.653 1.653.242 2.874.118 3.176.77.84 1.235 1.911 1.235 3.221 0 4.609-2.807 5.624-5.479 5.921.43.372.823 1.102.823 2.222v3.293c0 .319.192.694.801.576 4.765-1.589 8.199-6.086 8.199-11.386 0-6.627-5.373-12-12-12z"/></svg>
View GitHub Releases
</a>
</div>
<div class="download-meta-grid">
<div class="download-meta-item">
<span class="download-meta-label">Package Name</span>
<span class="download-meta-val"><code>${versionedZip}</code></span>
</div>
<div class="download-meta-item">
<span class="download-meta-label">Archive Size</span>
<span class="download-meta-val">${archiveSize}</span>
</div>
<div class="download-meta-item">
<span class="download-meta-label">Target Engine</span>
<span class="download-meta-val">.NET 10 SDK or later &bull; Godot 4.8 (.NET / C#)</span>
</div>
<div class="download-meta-item">
<span class="download-meta-label">Software License</span>
<span class="download-meta-val">HZML v1.0 (Modding)</span>
</div>
</div>
</div>
</div>

## Package Contents

The downloaded package is clean of any website source or git tracking files, and is organized into:

| Component | Path | Description |
| :--- | :--- | :--- |
| **CLI Toolkit** | \`tools/\` | Pre-compiled \`hzmod.exe\` (Win) & \`hzmod\` (Linux) ready to use. |
| **Reference Assemblies** | \`lib/\` | \`HotelZero.ModAPI.dll\`, \`GodotSharp.dll\` for building C# mods. |
| **ModAPI Source & Scenes** | \`sdk/\` | \`HotelZero.ModAPI.csproj\`, interface definitions, and base scenes (\`elevator.tscn\`, \`interactable_icon.tscn\`). |
| **Sample Mods** | \`examples/\` | 6 complete working mod kits, including the Confetti Lobby Example with a custom tactical item and shop offer. |
| **Offline Guides** | \`*.md\` | Full technical documentation and API reference for offline use. |
| **License** | \`LICENSE_HZML.txt\` | Official HOTELZERO Modding License agreements and guidelines. |

## Quick Setup Guide

### 1. Extract the Archive
Extract \`${versionedZip}\` to a permanent folder on your computer, for example:
- **Windows:** \`C:\\HOTELZERO_Modding\` or \`D:\\Modding\\HOTELZERO_Modding\`
- **Linux/macOS:** \`~/HOTELZERO_Modding\`

### 2. Add \`hzmod\` to System PATH (Recommended)

**Windows (PowerShell):**
\`\`\`powershell
# Point to your extracted tools folder:
$ToolsDir = "C:\\HOTELZERO_Modding\tools"
[Environment]::SetEnvironmentVariable("Path", [Environment]::GetEnvironmentVariable("Path", [EnvironmentVariableTarget]::User) + ";$ToolsDir", [EnvironmentVariableTarget]::User)
\`\`\`

**Linux / macOS (Terminal):**
\`\`\`bash
chmod +x ~/HOTELZERO_Modding/tools/hzmod ~/HOTELZERO_Modding/tools/hzmod.sh
echo 'export PATH="$PATH:$HOME/HOTELZERO_Modding/tools"' >> ~/.bashrc
source ~/.bashrc
\`\`\`

### 3. Prerequisites
- **.NET 10 SDK or later:** [Download .NET SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- **Godot Engine 4.7+ (.NET / C# Edition):** [Download Godot Engine](https://godotengine.org/download)

### 4. Start Modding
Navigate to the [Getting Started Guide](${BASE_PATH}/getting-started/) to build your first mod in minutes!
`;
}

function getExamplesPageContent() {
  return `HOTELZERO includes six complete, officially maintained example mod kits in the \`examples/\` directory of the repository. Each mod showcases distinct architectures, lifecycle hooks, settings, procedural generation, UI extensions, and scene customization.

## 1. Confetti Lobby Example (\`confetti_lobby_example\`) — v1.0.1

A custom tactical item and shop reference for the physical-item API.

[Download Confetti Lobby Example v1.0.1](../downloads/confetti_lobby_example.zip). Correct held sizing requires a HOTELZERO build with the tactical model import-scale fix.

- **SDK package:** \`examples/confetti_lobby_example.zip\`
- **Achievement Classification:** \`GameplayImpact\` (achievements are disabled for the run).
- **Key Features:**
  - An independent tactical Confetti Grenade with a throw animation and synchronized confetti effect.
  - A purchasable shop offer and physical world pickup.
  - Host-authoritative \`/give\` and \`/spawn\` integration with autocomplete.
  - A safe lobby scene customizer that mounts decorative content to an authorized wall.

## 2. HOTELZERO Modding Showcase (\`modding_showcase\`)

A full-featured C# gameplay mod demonstrating how to alter movement mechanics, register new usable inventory items, inject custom 3D props into procedural levels, and attach story quests.

- **Directory:** \`examples/ModdingShowcase/\`
- **Achievement Classification:** \`GameplayImpact\` (Disables achievements due to double-jump kinetic mobility).
- **Key Features:**
  - \`KineticJumpHook\` implementing \`IJumpHook\` for mid-air double jump thrust.
  - \`KineticCombatHook\` implementing \`ICombatHook\` for shield deflection.
  - Custom usable item: **Reusable Kinetic Battery**.
  - Custom procedural 3D room decoration in \`GuestRoom\`.
  - Custom narrative quest: *Operation Kinetic Overdrive*.
  - Configurable mod settings: Boolean, Text (callsign), and Numeric (shield capacity).

## 3. Developer Tools Demo (\`modding_devtools_demo\`)

Demonstrates chat commands with multi-parameter contextual autocomplete, custom Godot InputMap actions with player rebinding, and developer diagnostics without disabling achievements.

- **Directory:** \`examples/ModdingDeveloperToolsDemo/\`
- **Achievement Classification:** \`CompatibleContent\` (Achievements stay **100% enabled**).
- **Key Features:**
  - Chat command \`/devtools <action> [target] [format]\` with parameter choices and contextual autocomplete.
  - Custom input action \`dev_inspect_trigger\` (default: \`F8\` or \`Joypad Back\`) with save persistence.
  - Diagnostic benchmarks and metrics overlay.
  - Configurable mod settings: Debug overlay toggle, Log verbosity choice, and Benchmark interval.

## 4. Retro Hotel Visuals (\`retro_hotel_cosmetic\`)

A purely cosmetic visual enhancement mod showcasing camera post-processing, film grain shaders, and color grading profiles.

- **Directory:** \`examples/RetroHotel_Cosmetic/\`
- **Achievement Classification:** \`Cosmetic\` (Achievements stay **100% enabled**).
- **Key Features:**
  - CCTV 90s film grain overlay.
  - Vignette edge darkening shader with adjustable intensity.
  - Multiple color grading palettes (Classic Hotel, Sepia 1984, Cold Corridor).
  - Strict \`cosmetic_only\` permission certification.

## 5. Hotel Expansion Kit (\`hotel_expansion_kit\`) — v1.2.2

Demonstrates scene overrides and procedural generation extensions introduced in SDK v1.2.2:

- **Directory:** \`examples/HotelExpansionKit/\`
- **Achievement Classification:** \`CompatibleContent\` (Visual & environmental expansion).
- **5 Core Demonstrations:**
  1. **Lobby Customization & Composition:** Modifying \`hotel.tscn\` nodes, dynamic decorative banners, lighting adjustments.
  2. **Corridor Ambient Customization:** Enriching \`hotel_corridors.tscn\` with custom lighting, atmospheric fog, and wall sconces.
  3. **Procedural Room Registration:** Registering custom \`CustomProceduralRoom\` definitions into the world generator via \`IModRoomService.RegisterRoom()\`, respecting floor ranges and selection weights.
  4. **Outside Environment Override:** Replacing and customizing \`outside_enviroment.tscn\` with custom sky tint, terrain meshes, and vegetation.
  5. **Main Menu Background Customization:** Overriding \`main_menu_bg.tscn\` with procedural 3D scenery without affecting the core UI.

## 6. UI and Elevator Expansion Kit (\`ui_and_elevator_expansion_kit\`) — v1.2.2

Demonstrates anti-tamper UI extensions, credits roll integration, and elevator reuse introduced in SDK v1.2.2:

- **Directory:** \`examples/UIAndElevatorExpansionKit/\`
- Includes a \`ProgressStep\` tint customizer for all 30 skill rank indicators; texture and material replacements use the same hook.
- **Achievement Classification:** \`CompatibleContent\` (UI enhancement & asset variations).
- **5 Core Demonstrations:**
  6. **Main Menu Layout Customization:** Customizing main menu composition while strictly honoring the protected \`Menu/DollengoLogo\` credits button.
  7. **Official Mod Credits Registration:** Registering mod author and contributor metadata into the game credits screen via \`IModCreditsService.RegisterCredit()\`.
  8. **HUD, Pause Menu & Equipment Menu Extensions:** Listening to live telemetry via \`IModUiService.PlayerHudState\` and customizing in-game menus.
  9. **In-Engine Elevator Instance Reuse:** Instantiating the official base \`elevator.tscn\` asset and binding arrival triggers via \`IModElevatorService\`.
  10. **Elevator Visual Variations:** Modifying elevator cabin materials, lighting, floor indicators, and door models without extracting base game code.

## Testing Example Mods In-Game

When running HOTELZERO from the Godot Editor or in debug builds, the engine automatically copies and extracts example mods into your user data directory (\`user://Mods/\`). Open the Main Menu or Pause Menu, click **MODS**, and inspect or tweak real-time settings for each mod!
`;
}

function getReleaseNotesContent() {
  return `## SDK v1.5.0

- Added host-authoritative custom item support for \`/give\` and \`/spawn\`, including contextual autocomplete and qualified \`mod_id:item_id\` names.
- Added physical custom item pickups, shop stock, drop panels, and synchronized cosmetic item-use effects.
- Added the bundled **Confetti Lobby Example**, including source and a ready-to-install ZIP package.
- Updated the Windows \`hzmod\` toolkit to resolve public API libraries from an extracted SDK.
- Gameplay-affecting mods continue to require matching multiplayer content and disable achievements; compatible cosmetic item content can preserve achievement eligibility.

The current download is built from the latest SDK source and is available from the Developer Kit Download page.`;
}

// Main Build Function
async function buildDocumentation() {
  console.log('=== HOTELZERO Modding Documentation Builder ===');
  console.log(`Base Path: "${BASE_PATH}"`);
  console.log(`Output Directory: ${DIST_DIR}`);

  // Ensure clean dist directory
  if (fs.existsSync(DIST_DIR)) {
    fs.rmSync(DIST_DIR, { recursive: true, force: true });
  }
  fs.mkdirSync(DIST_DIR, { recursive: true });

  // Copy static assets
  const publicDir = path.resolve(WEBSITE_DIR, 'public');
  if (fs.existsSync(publicDir)) {
    fs.cpSync(publicDir, DIST_DIR, { recursive: true });
    console.log('Copied public/ assets to dist/');
  }

  // Copy downloads (SDK packages)
  const downloadsDst = path.join(DIST_DIR, 'downloads');
  fs.mkdirSync(downloadsDst, { recursive: true });

  // package-sdk.js has just refreshed this branch's download directory. Do not
  // copy an ignored, stale local game checkout over the current SDK artifact.
  const candidateDownloads = [path.resolve(WEBSITE_DIR, 'downloads')];

  for (const cand of candidateDownloads) {
    if (fs.existsSync(cand)) {
      for (const file of fs.readdirSync(cand)) {
        if (file.endsWith('.zip')) {
          fs.copyFileSync(path.join(cand, file), path.join(downloadsDst, file));
        }
      }
    }
  }

  // Ensure generic alias HOTELZERO_Modding_SDK.zip exists in dist/downloads
  const genericZip = path.join(downloadsDst, 'HOTELZERO_Modding_SDK.zip');
  if (!fs.existsSync(genericZip)) {
    const version = getSdkVersion();
    const versionedZip = path.join(downloadsDst, `HOTELZERO_Modding_SDK_v${version}.zip`);
    if (fs.existsSync(versionedZip)) {
      fs.copyFileSync(versionedZip, genericZip);
    } else {
      const zips = fs.readdirSync(downloadsDst).filter(f => f.startsWith('HOTELZERO_Modding_SDK') && f.endsWith('.zip'));
      if (zips.length > 0) {
        fs.copyFileSync(path.join(downloadsDst, zips[0]), genericZip);
      }
    }
  }

  // Copy styles
  const stylesDst = path.join(DIST_DIR, 'styles');
  fs.mkdirSync(stylesDst, { recursive: true });
  fs.copyFileSync(path.resolve(WEBSITE_DIR, 'src/styles/main.css'), path.join(stylesDst, 'main.css'));

  // Copy scripts
  const scriptsDst = path.join(DIST_DIR, 'scripts');
  fs.mkdirSync(scriptsDst, { recursive: true });
  fs.copyFileSync(path.resolve(WEBSITE_DIR, 'src/scripts/main.js'), path.join(scriptsDst, 'main.js'));
  fs.copyFileSync(path.resolve(WEBSITE_DIR, 'src/scripts/search.js'), path.join(scriptsDst, 'search.js'));

  // Load master template
  const templateHtml = fs.readFileSync(TEMPLATE_PATH, 'utf-8');

  const searchIndex = [];
  let pageCount = 0;

  for (const group of NAVIGATION) {
    for (const item of group.items) {
      let markdownContent = '';
      let pageTitle = item.title;
      let pageDescription = '';

      if (item.isCustom) {
        if (item.customType === 'download') {
          markdownContent = getDownloadPageContent();
          pageDescription = 'Download the standalone HOTELZERO Modding SDK and Toolkit without web dependencies.';
        } else if (item.customType === 'examples') {
          markdownContent = getExamplesPageContent();
          pageDescription = 'Deep-dive into the official reference mods: ModdingShowcase, DevToolsDemo, and RetroHotel.';
          } else if (item.customType === 'release-notes') {
            markdownContent = getReleaseNotesContent();
            pageDescription = 'What is new in the current HOTELZERO Modding SDK release.';
        }
      } else {
        const sourcePath = path.resolve(ROOT_DIR, item.source);
        if (fs.existsSync(sourcePath)) {
          markdownContent = fs.readFileSync(sourcePath, 'utf-8');
        } else {
          try {
            const { execSync } = require('child_process');
            markdownContent = execSync(`git show main:${item.source}`, { encoding: 'utf-8', stdio: ['pipe', 'pipe', 'ignore'] });
          } catch (_) {
            console.warn(`[WARN] Source file not found: ${sourcePath} (nor in git main:${item.source})`);
            markdownContent = `# ${item.title}\n\nDocumentation for this section is being prepared.`;
          }
        }

        if (item.isLicense) {
          // Wrap raw license in clean presentation
          markdownContent = `
# HOTELZERO Modding License (HZML) — Version 1.0

This is the official, full legal text of the **HOTELZERO Modding License (HZML v1.0)** governing all modifications created for HOTELZERO.

> [!IMPORTANT]
> All mods packaged for HOTELZERO must adopt this license and specify \`"license_id": "HZML"\` and \`"license_version": "1.0"\` in their \`mod.json\` manifest.

\`\`\`text
${markdownContent}
\`\`\`
          `;
        }
      }

      // Extract title and description from markdown if available
      const titleMatch = markdownContent.match(/^#\s+(.+)$/m);
      if (titleMatch && !item.isCustom) {
        pageTitle = titleMatch[1].replace(/[*_`]/g, '').trim();
        // Remove first h1 from content since template renders page title
        markdownContent = markdownContent.replace(/^#\s+.+$/m, '').trim();
      }

      // Extract lead description
      const descMatch = markdownContent.match(/^([^#\n\r].{20,200}\.)(?:\r?\n|$)/m);
      if (descMatch && !pageDescription) {
        pageDescription = descMatch[1].replace(/[#*_`[\]()]/g, '').trim();
      }

      // Process Alerts & Markdown
      const withAlerts = processAlerts(markdownContent);
      const articleHtml = marked.parse(withAlerts);

      // Extract Headings for TOC
      const headings = extractHeadings(markdownContent);
      const tocHtml = generateTocHtml(headings);

      // Generate Navigation & Breadcrumbs
      const sidebarHtml = generateSidebarHtml(item.id);
      const paginationHtml = generatePaginationHtml(item.id);

      // Search tokens
      const pageUrl = item.path === '' ? '/' : `/${item.path}/`;
      const tokens = extractSearchableTokens(markdownContent, pageTitle, pageUrl, group.category);
      searchIndex.push(...tokens);

      // Assemble Full Page HTML
      let finalHtml = templateHtml
        .replace(/{{PAGE_TITLE}}/g, pageTitle)
        .replace(/{{PAGE_DESCRIPTION}}/g, pageDescription || 'Official technical documentation for HOTELZERO Modding.')
        .replace(/{{BASE_PATH}}/g, BASE_PATH)
        .replace(/{{CATEGORY_NAME}}/g, group.category)
        .replace(/{{SIDEBAR_HTML}}/g, sidebarHtml)
        .replace(/{{ARTICLE_CONTENT}}/g, articleHtml)
        .replace(/{{TOC_HTML}}/g, tocHtml)
        .replace(/{{PAGINATION_HTML}}/g, paginationHtml);

      if (pageDescription) {
        finalHtml = finalHtml
          .replace('{{#IF_PAGE_DESCRIPTION}}', '')
          .replace('{{/IF_PAGE_DESCRIPTION}}', '');
      } else {
        finalHtml = finalHtml.replace(/{{#IF_PAGE_DESCRIPTION}}[\s\S]*?{{\/IF_PAGE_DESCRIPTION}}/, '');
      }

      // Output Target File
      let targetFile;
      if (item.path === '') {
        targetFile = path.join(DIST_DIR, 'index.html');
      } else {
        const pageDir = path.join(DIST_DIR, item.path);
        fs.mkdirSync(pageDir, { recursive: true });
        targetFile = path.join(pageDir, 'index.html');
      }

      fs.writeFileSync(targetFile, finalHtml.replace(/ +$/gm, String()), 'utf-8');
      pageCount++;
    }
  }

  // Create 404.html page
  const notFoundHtml = templateHtml
    .replace(/{{PAGE_TITLE}}/g, '404 — Page Not Found')
    .replace(/{{PAGE_DESCRIPTION}}/g, 'The requested documentation page could not be located.')
    .replace(/{{BASE_PATH}}/g, BASE_PATH)
    .replace(/{{CATEGORY_NAME}}/g, 'Error')
    .replace(/{{SIDEBAR_HTML}}/g, generateSidebarHtml(''))
    .replace(/{{ARTICLE_CONTENT}}/g, `
      <div style="text-align: center; padding: 4rem 1rem;">
        <h2 style="font-size: 3rem; margin-bottom: 1rem;">404</h2>
        <p style="font-size: 1.2rem; color: var(--text-secondary); margin-bottom: 2rem;">The requested document could not be found or has moved.</p>
        <a href="${BASE_PATH}/" class="nav-action-btn primary" style="display: inline-block;">Return to Documentation Home</a>
      </div>
    `)
    .replace(/{{TOC_HTML}}/g, '')
    .replace(/{{PAGINATION_HTML}}/g, '')
    .replace(/{{#IF_PAGE_DESCRIPTION}}[\s\S]*?{{\/IF_PAGE_DESCRIPTION}}/, '');

  fs.writeFileSync(path.join(DIST_DIR, '404.html'), notFoundHtml.replace(/ +$/gm, String()), 'utf-8');

  // Write Search Index JSON
  fs.writeFileSync(path.join(DIST_DIR, 'search-index.json'), JSON.stringify(searchIndex, null, 2), 'utf-8');
  console.log(`Generated search-index.json with ${searchIndex.length} searchable entries.`);

  // Create .nojekyll file to disable Jekyll on GitHub Pages
  fs.writeFileSync(path.join(DIST_DIR, '.nojekyll'), '', 'utf-8');

  // If running in a repository root on website branch, sync dist to root for direct GitHub Pages deployment
  if (fs.existsSync(path.resolve(WEBSITE_DIR, '.git'))) {
    const entries = fs.readdirSync(DIST_DIR);
    for (const entry of entries) {
      if (entry === 'dist' || entry === 'node_modules' || entry === '.git' || entry === 'src') continue;
      const srcPath = path.join(DIST_DIR, entry);
      const dstPath = path.join(WEBSITE_DIR, entry);
      if (entry === 'scripts') {
        fs.mkdirSync(dstPath, { recursive: true });
        for (const scriptFile of fs.readdirSync(srcPath)) {
          fs.copyFileSync(path.join(srcPath, scriptFile), path.join(dstPath, scriptFile));
        }
        continue;
      }
      if (fs.existsSync(dstPath)) {
        fs.rmSync(dstPath, { force: true, recursive: true });
      }
      if (fs.statSync(srcPath).isDirectory()) {
        fs.cpSync(srcPath, dstPath, { recursive: true });
      } else {
        fs.copyFileSync(srcPath, dstPath);
      }
    }
    console.log('Synced built documentation to website branch root for direct GitHub Pages branch hosting.');
  }

  console.log(`Successfully built ${pageCount} documentation pages + 404 page in dist/!`);
}

buildDocumentation().catch(err => {
  console.error('[FATAL] Build failed:', err);
  process.exit(1);
});
