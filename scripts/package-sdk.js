// scripts/package-sdk.js
// Invokes package-sdk.py to package the standalone developer SDK bundle.

const { execSync } = require('child_process');
const path = require('path');
const fs = require('fs');

const pyScript = path.join(__dirname, 'package-sdk.py');

console.log('Running HOTELZERO SDK packaging suite...');
try {
  execSync(`python "${pyScript}"`, { stdio: 'inherit' });
} catch (err) {
  try {
    execSync(`python3 "${pyScript}"`, { stdio: 'inherit' });
  } catch (err2) {
    console.error('Failed to run package-sdk.py:', err2.message);
    process.exit(1);
  }
}
