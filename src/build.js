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
      { id: "security", title: "Package Security & Sandboxing", source: "SECURITY.md", path: "security" }
    ]
  },
  {
    category: "C# Modding API",
    items: [
      { id: "api-ref", title: "API Reference", source: "API_REFERENCE.md", path: "api" },
      { id: "gameplay", title: "Gameplay Systems", source: "GAMEPLAY_MODDING.md", path: "gameplay" },
      { id: "hooks", title: "Hooks & Overrides", source: "HOOKS_AND_OVERRIDES.md", path: "hooks" },
      { id: "items", title: "Items & Abilities", source: "ITEMS_AND_ABILITIES.md", path: "items" },
      { id: "scenarios", title: "Rooms & Procedural Gen", source: "MAPS_AND_PROCEDURAL_GENERATION.md", path: "scenarios" },
      { id: "narrative", title: "Story & Quests", source: "STORY_AND_EVENTS.md", path: "narrative" },
      { id: "enemies", title: "Enemies & AI", source: "ENEMIES_AND_AI.md", path: "enemies" },
      { id: "input", title: "Custom Input Actions", source: "INPUT_ACTIONS_AND_REBINDING.md", path: "input" }
    ]
  },
  {
    category: "Systems & Configuration",
    items: [
      { id: "commands", title: "Chat Commands", source: "CHAT_COMMANDS.md", path: "commands" },
      { id: "settings", title: "Mod Settings & UI", source: "MOD_SETTINGS.md", path: "settings" },
      { id: "graphics", title: "Graphics & Visual Profiles", source: "GRAPHICS_MODDING.md", path: "graphics" },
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
      { id: "changelog", title: "Changelog", source: "CHANGELOG.md", path: "changelog" }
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
  const lines = markdown.split('\n');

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
  const lines = markdown.split('\n');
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
function getDownloadPageContent() {
  return `
    <p>To start creating mods for HOTELZERO, you only need the official development kit, which includes the C# SDK contracts, the <code>hzmod</code> CLI toolkit, and reference examples. <strong>You do not need to download the documentation website source code or web dependencies.</strong></p>

    <h2>Option 1: Quick Download Bundle (Standalone ZIP)</h2>
    <p>Download the standalone developer distribution package containing the complete SDK, toolkit binaries, and offline reference guides:</p>
    
    <div class="callout tip">
      <div class="callout-title">Official Developer Bundle</div>
      <p>Download <strong>HOTELZERO_Modding_SDK.zip</strong> containing:</p>
      <ul>
        <li><code>lib/HotelZero.ModAPI.dll</code> & <code>lib/GodotSharp.dll</code></li>
        <li><code>tools/HOTELZERO-Modding-Toolkit/</code> (hzmod CLI)</li>
        <li><code>examples/</code> (ModdingShowcase, DevToolsDemo, RetroHotel)</li>
        <li>Offline Markdown Documentation Guides</li>
      </ul>
      <p style="margin-top: 1rem;">
        <a href="https://github.com/Dollengo/HOTELZERO_Modding/archive/refs/heads/main.zip" class="nav-action-btn primary" target="_blank" rel="noopener">Download Official Repository ZIP (main)</a>
      </p>
    </div>

    <h2>Option 2: Clone via Git (Recommended for Modders)</h2>
    <p>If you have Git installed, clone the official repository directly:</p>

    <div class="code-block-wrapper">
      <div class="code-header"><span class="code-lang">bash</span><button class="copy-btn">Copy</button></div>
      <pre><code class="hljs language-bash">git clone https://github.com/Dollengo/HOTELZERO_Modding.git</code></pre>
    </div>

    <h2>Directory Layout for Modders</h2>
    <p>Once cloned or unzipped, your development folder is organized as follows:</p>

    <div class="code-block-wrapper">
      <div class="code-header"><span class="code-lang">text</span><button class="copy-btn">Copy</button></div>
      <pre><code class="hljs language-text">HOTELZERO_Modding/
├── lib/                     # Reference DLLs (HotelZero.ModAPI.dll, GodotSharp.dll)
├── sdk/                     # HotelZero.ModAPI C# project source
├── tools/                   # HOTELZERO-Modding-Toolkit (hzmod command-line tool)
├── examples/                # Fully functional sample mods (Showcase, DevTools, RetroHotel)
├── LICENSE_HZML.txt         # Official HOTELZERO Modding License v1.0
└── *.md                     # Complete offline technical documentation</code></pre>
    </div>

    <h2>Setting the Environment Variable</h2>
    <p>To ensure automated build scripts and your IDE always locate the HotelZero ModAPI DLLs, set the <code>HOTELZERO_MOD_SDK</code> environment variable to your cloned folder:</p>

    <div class="code-block-wrapper">
      <div class="code-header"><span class="code-lang">powershell</span><button class="copy-btn">Copy</button></div>
      <pre><code class="hljs language-powershell">[Environment]::SetEnvironmentVariable("HOTELZERO_MOD_SDK", "C:\\Projetos\\HOTELZERO_Modding", "User")</code></pre>
    </div>

    <h2>Next Steps</h2>
    <p>Follow the <a href="${BASE_PATH}/getting-started/">Getting Started Guide</a> to create and test your very first mod in less than 5 minutes!</p>
  `;
}

function getExamplesPageContent() {
  return `
    <p>HOTELZERO includes three complete, officially maintained example mods in the <code>examples/</code> directory of the repository. Each mod showcases distinct architectures, lifecycle hooks, settings, and achievement classifications.</p>

    <h2>1. HOTELZERO Modding Showcase (<code>modding_showcase</code>)</h2>
    <p>A full-featured C# gameplay mod demonstrating how to alter movement mechanics, register new usable inventory items, inject custom 3D props into procedural levels, and attach story quests.</p>
    <ul>
      <li><strong>Directory:</strong> <code>examples/ModdingShowcase/</code></li>
      <li><strong>Achievement Classification:</strong> <code>GameplayImpact</code> (Disables achievements due to double-jump kinetic mobility).</li>
      <li><strong>Key Features:</strong>
        <ul>
          <li><code>KineticJumpHook</code> implementing <code>IJumpHook</code> for mid-air double jump thrust.</li>
          <li><code>KineticCombatHook</code> implementing <code>ICombatHook</code> for shield deflection.</li>
          <li>Custom usable item: <strong>Reusable Kinetic Battery</strong>.</li>
          <li>Custom procedural 3D room decoration in <code>GuestRoom</code>.</li>
          <li>Custom narrative quest: <em>Operation Kinetic Overdrive</em>.</li>
          <li>Configurable mod settings: Boolean, Text (callsign), and Numeric (shield capacity).</li>
        </ul>
      </li>
    </ul>

    <h2>2. Developer Tools Demo (<code>modding_devtools_demo</code>)</h2>
    <p>Demonstrates chat commands with multi-parameter contextual autocomplete, custom Godot InputMap actions with player rebinding, and developer diagnostics without disabling achievements.</p>
    <ul>
      <li><strong>Directory:</strong> <code>examples/ModdingDeveloperToolsDemo/</code></li>
      <li><strong>Achievement Classification:</strong> <code>CompatibleContent</code> (Achievements stay <strong>100% enabled</strong>).</li>
      <li><strong>Key Features:</strong>
        <ul>
          <li>Chat command <code>/devtools &lt;action&gt; [target] [format]</code> with parameter choices and contextual autocomplete.</li>
          <li>Custom input action <code>dev_inspect_trigger</code> (default: <kbd>F8</kbd> or <kbd>Joypad Back</kbd>) with save persistence.</li>
          <li>Diagnostic benchmarks and metrics overlay.</li>
          <li>Configurable mod settings: Debug overlay toggle, Log verbosity choice, and Benchmark interval.</li>
        </ul>
      </li>
    </ul>

    <h2>3. Retro Hotel Visuals (<code>retro_hotel_cosmetic</code>)</h2>
    <p>A purely cosmetic visual enhancement mod showcasing camera post-processing, film grain shaders, and color grading profiles.</p>
    <ul>
      <li><strong>Directory:</strong> <code>examples/RetroHotel_Cosmetic/</code></li>
      <li><strong>Achievement Classification:</strong> <code>Cosmetic</code> (Achievements stay <strong>100% enabled</strong>).</li>
      <li><strong>Key Features:</strong>
        <ul>
          <li>CCTV 90s film grain overlay.</li>
          <li>Vignette edge darkening shader with adjustable intensity.</li>
          <li>Multiple color grading palettes (Classic Hotel, Sepia 1984, Cold Corridor).</li>
          <li>Strict <code>cosmetic_only</code> permission certification.</li>
        </ul>
      </li>
    </ul>

    <h2>Testing Example Mods In-Game</h2>
    <p>When running HOTELZERO from the Godot Editor or in debug builds, the engine automatically copies and extracts all three example mods into your user data directory (<code>user://Mods/</code>). Open the Main Menu or Pause Menu, click <strong>MODS</strong>, and use the arrow button to inspect and tweak real-time settings for each mod!</p>
  `;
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

      fs.writeFileSync(targetFile, finalHtml, 'utf-8');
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

  fs.writeFileSync(path.join(DIST_DIR, '404.html'), notFoundHtml, 'utf-8');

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
