# HOTELZERO Modding — Official Documentation Website

This branch (`website`) contains the source code, styles, assets, and static site generator for the official HOTELZERO Modding documentation portal.

## Architecture

- **Documentation Source of Truth**: The official documentation markdown files and developer SDK are maintained exclusively in the [`main`](https://github.com/Dollengo/HOTELZERO-Modding/tree/main) branch.
- **Automated Deployment**: GitHub Actions compiles this site using the markdown documentation from `main` and publishes directly to GitHub Pages.

## Local Development

```bash
# Install dependencies
npm install

# Run preview server
npm run dev
```

© Dollengo. All rights reserved.
