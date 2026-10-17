// scripts/package-sdk.js
// Packages the developer kit (tools, SDK, libraries, examples, guides) into a standalone ZIP
// excluding all website source code and web dependencies.

const fs = require('fs');
const path = require('path');
const { execSync } = require('child_process');

const websiteDir = fs.existsSync(path.resolve(__dirname, '../package.json'))
  ? path.resolve(__dirname, '..')
  : path.resolve(__dirname, '../website');

const rootDir = process.env.DOCS_DIR
  ? path.resolve(process.env.DOCS_DIR)
  : (fs.existsSync(path.resolve(websiteDir, '..', 'GETTING_STARTED.md'))
      ? path.resolve(websiteDir, '..')
      : path.resolve(websiteDir, '../main-docs'));

const downloadsDir = path.join(websiteDir, 'public', 'downloads');
const distDownloadsDir = path.join(websiteDir, 'dist', 'downloads');
const zipFileName = 'HOTELZERO_Modding_SDK.zip';
const zipFilePath = path.join(downloadsDir, zipFileName);

if (!fs.existsSync(downloadsDir)) {
  fs.mkdirSync(downloadsDir, { recursive: true });
}

console.log('Packaging HOTELZERO Modding Developer SDK...');
console.log('Target: ' + zipFilePath);

// We create a temporary staging directory in website/.tmp_sdk
const tempDir = path.join(websiteDir, '.tmp_sdk', 'HOTELZERO_Modding_SDK');
if (fs.existsSync(path.join(websiteDir, '.tmp_sdk'))) {
  fs.rmSync(path.join(websiteDir, '.tmp_sdk'), { recursive: true, force: true });
}
fs.mkdirSync(tempDir, { recursive: true });

function copyDirRecursive(src, dest) {
  if (!fs.existsSync(src)) return;
  fs.mkdirSync(dest, { recursive: true });
  const entries = fs.readdirSync(src, { withFileTypes: true });
  for (const entry of entries) {
    const srcPath = path.join(src, entry.name);
    const destPath = path.join(dest, entry.name);
    if (entry.isDirectory()) {
      if (entry.name === 'bin' || entry.name === 'obj' || entry.name === '.git' || entry.name === 'node_modules') {
        continue;
      }
      copyDirRecursive(srcPath, destPath);
    } else {
      fs.copyFileSync(srcPath, destPath);
    }
  }
}

if (!fs.existsSync(path.join(rootDir, 'lib'))) {
  console.log('- Extracting SDK components directly from git branch main...');
  execSync(`git archive main | tar -x -C "${tempDir}"`, { stdio: 'inherit' });
  // Remove .github if present in archive
  if (fs.existsSync(path.join(tempDir, '.github'))) {
    fs.rmSync(path.join(tempDir, '.github'), { recursive: true, force: true });
  }
} else {
  // 1. Copy lib/
  console.log('- Copying lib/ ...');
  copyDirRecursive(path.join(rootDir, 'lib'), path.join(tempDir, 'lib'));

  // 2. Copy sdk/
  console.log('- Copying sdk/ ...');
  copyDirRecursive(path.join(rootDir, 'sdk'), path.join(tempDir, 'sdk'));

  // 3. Copy tools/
  console.log('- Copying tools/ ...');
  copyDirRecursive(path.join(rootDir, 'tools'), path.join(tempDir, 'tools'));

  // 4. Copy examples/
  console.log('- Copying examples/ ...');
  copyDirRecursive(path.join(rootDir, 'examples'), path.join(tempDir, 'examples'));

  // 5. Copy docs and license
  console.log('- Copying documentation and licenses ...');
  const filesToCopy = [
    'LICENSE_HZML.txt',
    'LICENSE',
    'README.md',
    'GETTING_STARTED.md',
    'MOD_STRUCTURE.md',
    'API_REFERENCE.md',
    'MOD_SETTINGS.md',
    'TOOLKIT.md',
    'CHAT_COMMANDS.md',
    'GRAPHICS_MODDING.md',
    'GAMEPLAY_MODDING.md',
    'STEAM_WORKSHOP.md',
    'ACHIEVEMENTS_AND_ELIGIBILITY.md',
    'TROUBLESHOOTING.md',
    'SECURITY.md',
    'CHANGELOG.md'
  ];

  for (const file of filesToCopy) {
    const src = path.join(rootDir, file);
    if (fs.existsSync(src)) {
      fs.copyFileSync(src, path.join(tempDir, file));
    }
  }
}

// 6. Zip the temporary directory
console.log('- Compressing archive...');
if (fs.existsSync(zipFilePath)) {
  fs.unlinkSync(zipFilePath);
}

const stagingParent = path.join(websiteDir, '.tmp_sdk');
const zipFileWithoutExt = zipFilePath.replace(/\.zip$/i, '');

let compressed = false;

// Method 1: Try Python shutil (works universally on Linux, macOS, Windows)
try {
  const pyCmd = `python -c "import shutil; shutil.make_archive(r'${zipFileWithoutExt}', 'zip', r'${tempDir}')"`;
  execSync(pyCmd, { stdio: 'pipe' });
  compressed = true;
} catch (e) {
  // Method 2: Try PowerShell on Windows
  if (process.platform === 'win32') {
    try {
      const psCommand = `powershell -NoProfile -Command "Compress-Archive -Path '${tempDir}\\*' -DestinationPath '${zipFilePath}' -Force"`;
      execSync(psCommand, { stdio: 'pipe' });
      compressed = true;
    } catch (pe) {
      console.warn('PowerShell compression failed, trying zip utility...');
    }
  }
}

// Method 3: Try standard zip command (Linux / macOS)
if (!compressed) {
  try {
    execSync(`cd "${tempDir}" && zip -r -q "${zipFilePath}" .`, { stdio: 'inherit' });
    compressed = true;
  } catch (ze) {
    throw new Error('Failed to compress SDK package: Neither Python, PowerShell, nor zip is available.');
  }
}

// Also copy to dist/downloads if dist exists
if (fs.existsSync(path.join(websiteDir, 'dist'))) {
  if (!fs.existsSync(distDownloadsDir)) {
    fs.mkdirSync(distDownloadsDir, { recursive: true });
  }
  fs.copyFileSync(zipFilePath, path.join(distDownloadsDir, zipFileName));
}

// Clean up temp staging directory
fs.rmSync(stagingParent, { recursive: true, force: true });

const stats = fs.statSync(zipFilePath);
console.log(`Successfully generated ${zipFileName} (${(stats.size / 1024 / 1024).toFixed(2)} MB)!`);
