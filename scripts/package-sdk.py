#!/usr/bin/env python3
"""
scripts/package-sdk.py
Builds the standalone HOTELZERO Modding Developer SDK zip archive from the main branch.
Excludes .github, .gitignore, and web-specific artifacts.
Outputs versioned archive (e.g. HOTELZERO_Modding_SDK_v1.1.0.zip) and generic alias (HOTELZERO_Modding_SDK.zip).
"""

import os
import sys
import re
import io
import shutil
import zipfile
import tarfile
import hashlib
import subprocess

def get_script_dir():
    return os.path.dirname(os.path.abspath(__file__))

def get_repo_dir():
    return os.path.abspath(os.path.join(get_script_dir(), '..'))

def detect_version(repo_dir):
    # 1. Environment variable
    env_ver = os.environ.get("SDK_VERSION")
    if env_ver:
        return env_ver.lstrip('v')

    # 2. CHANGELOG.md in main branch
    try:
        out = subprocess.check_output(
            ['git', 'show', 'main:CHANGELOG.md'],
            cwd=repo_dir,
            text=True,
            encoding='utf-8',
            stderr=subprocess.DEVNULL
        )
        match = re.search(r'##\s*\[v?([0-9]+\.[0-9]+\.[0-9]+)\]', out)
        if match:
            return match.group(1)
    except Exception:
        pass

    # 3. Local CHANGELOG.md
    local_cl = os.path.join(repo_dir, 'CHANGELOG.md')
    if os.path.exists(local_cl):
        try:
            with open(local_cl, 'r', encoding='utf-8') as f:
                content = f.read()
            match = re.search(r'##\s*\[v?([0-9]+\.[0-9]+\.[0-9]+)\]', content)
            if match:
                return match.group(1)
        except Exception:
            pass

    # 4. Fallback
    return '1.1.0'

def should_exclude(name):
    parts = name.replace('\\', '/').split('/')
    if any(p.startswith('.github') or p == '.gitignore' or p == '.git' for p in parts):
        return True
    if any(p in ('node_modules', 'bin', 'obj', '.nojekyll') for p in parts):
        return True
    return False

def build_package():
    repo_dir = get_repo_dir()
    version = detect_version(repo_dir)
    version_tag = f"v{version}"
    versioned_filename = f"HOTELZERO_Modding_SDK_{version_tag}.zip"
    generic_filename = "HOTELZERO_Modding_SDK.zip"

    print(f"=== HOTELZERO Developer SDK Packager ===")
    print(f"Target Version: {version_tag}")
    print(f"Package Name:   {versioned_filename}")

    # Export tree from git branch main
    try:
        tar_bytes = subprocess.check_output(
            ['git', 'archive', '--format=tar', 'main'],
            cwd=repo_dir
        )
    except Exception as e:
        print(f"Error running 'git archive main': {e}", file=sys.stderr)
        sys.exit(1)

    tar_stream = io.BytesIO(tar_bytes)
    tar = tarfile.open(fileobj=tar_stream)

    # In-memory buffer or temp file for zip
    temp_zip_path = os.path.join(repo_dir, '.tmp_sdk_build.zip')
    if os.path.exists(temp_zip_path):
        os.remove(temp_zip_path)

    included_count = 0
    with zipfile.ZipFile(temp_zip_path, 'w', compression=zipfile.ZIP_DEFLATED, compresslevel=9) as zf:
        for member in tar.getmembers():
            if should_exclude(member.name):
                continue
            if member.isdir():
                continue
            f = tar.extractfile(member)
            if f is not None:
                data = f.read()
                zf.writestr(member.name, data)
                included_count += 1

    tar.close()

    size_bytes = os.path.getsize(temp_zip_path)
    size_mb = size_bytes / (1024 * 1024)

    # Calculate SHA-256
    sha256 = hashlib.sha256()
    with open(temp_zip_path, 'rb') as f:
        while chunk := f.read(65536):
            sha256.update(chunk)
    digest = sha256.hexdigest()

    # Save to HOTELZERO_Modding/downloads/ as requested by user
    downloads_dir = os.path.join(repo_dir, 'downloads')
    os.makedirs(downloads_dir, exist_ok=True)
    downloads_output_path = os.path.join(downloads_dir, versioned_filename)
    shutil.copy2(temp_zip_path, downloads_output_path)

    # Determine workspace output location
    workspace_root = os.path.abspath(os.path.join(repo_dir, '..'))
    if os.path.isdir(workspace_root) and os.path.exists(os.path.join(workspace_root, 'project.godot')):
        single_output_path = os.path.join(workspace_root, versioned_filename)
        shutil.copy2(temp_zip_path, single_output_path)
    else:
        single_output_path = downloads_output_path

    # For CI build verification only, if dist exists
    dist_dir = os.path.join(repo_dir, 'dist', 'downloads')
    if os.path.exists(os.path.join(repo_dir, 'dist')):
        os.makedirs(dist_dir, exist_ok=True)
        shutil.copy2(temp_zip_path, os.path.join(dist_dir, generic_filename))
        shutil.copy2(temp_zip_path, os.path.join(dist_dir, versioned_filename))

    # Clean up temp build zip
    os.remove(temp_zip_path)

    print(f"Archive successfully generated:")
    print(f" - Included Files: {included_count}")
    print(f" - Archive Size:   {size_mb:.2f} MB ({size_bytes:,} bytes)")
    print(f" - SHA-256:        {digest}")
    print(f" - Output Location: {downloads_output_path}")
    if single_output_path != downloads_output_path:
        print(f" - Workspace Copy:  {single_output_path}")

if __name__ == '__main__':
    build_package()
