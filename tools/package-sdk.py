#!/usr/bin/env python3
"""
scripts/package-sdk.py
Builds the standalone HOTELZERO Modding Developer SDK zip archive.
Excludes .github, .gitignore, and web-specific artifacts.
Outputs versioned archive (e.g. HOTELZERO_Modding_SDK_v1.2.1.zip) and generic alias (HOTELZERO_Modding_SDK.zip).
"""

import os
import sys
import re
import io
import shutil
import zipfile
import hashlib
import subprocess

def get_script_dir():
    return os.path.dirname(os.path.abspath(__file__))

def get_repo_dir():
    return os.path.abspath(os.path.join(get_script_dir(), '..'))

def get_source_dir(repo_dir):
    docs_dir = os.environ.get("DOCS_DIR")
    if docs_dir and os.path.isdir(docs_dir):
        return os.path.abspath(docs_dir)
    if os.path.isdir(os.path.join(repo_dir, 'sdk', 'HotelZero.ModAPI')):
        return repo_dir
    parent_docs = os.path.abspath(os.path.join(repo_dir, '..'))
    if os.path.exists(os.path.join(parent_docs, 'CHANGELOG.md')):
        return parent_docs
    return repo_dir

def detect_version(source_dir, repo_dir):
    # 1. Environment variable
    env_ver = os.environ.get("SDK_VERSION")
    if env_ver:
        return env_ver.lstrip('v')

    # 2. The current SDK README is the release source of truth. This keeps
    # same-version rebuilt packages correct even when historic release notes
    # are intentionally removed from the repository.
    for search_dir in [source_dir, repo_dir]:
        readme_path = os.path.join(search_dir, 'README.md')
        if os.path.exists(readme_path):
            try:
                with open(readme_path, 'r', encoding='utf-8') as f:
                    match = re.search(r'SDK version:\*\*\s*([0-9]+\.[0-9]+\.[0-9]+)', f.read(), re.I)
                if match:
                    return match.group(1)
            except Exception:
                pass

    # 3. Local CHANGELOG.md in source_dir or repo_dir
    for search_dir in [source_dir, repo_dir]:
        cl_path = os.path.join(search_dir, 'CHANGELOG.md')
        if os.path.exists(cl_path):
            try:
                with open(cl_path, 'r', encoding='utf-8') as f:
                    content = f.read()
                match = re.search(r'##\s*\[v?([0-9]+\.[0-9]+\.[0-9]+)\]', content)
                if match:
                    return match.group(1)
            except Exception:
                pass

    # 3. Git CHANGELOG.md
    for target in ['HEAD:CHANGELOG.md', 'main:CHANGELOG.md']:
        try:
            out = subprocess.check_output(
                ['git', 'show', target],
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

    return '1.2.2'

def package_from_directory(source_dir, target_zip_path):
    included_count = 0
    with zipfile.ZipFile(target_zip_path, 'w', compression=zipfile.ZIP_DEFLATED, compresslevel=9) as zf:
        # Root markdown and license files
        for item in sorted(os.listdir(source_dir)):
            full_path = os.path.join(source_dir, item)
            if os.path.isfile(full_path):
                if item.endswith('.md') or item.startswith('LICENSE'):
                    zf.write(full_path, item)
                    included_count += 1

        # Specific directories to bundle
        examples_dir = os.path.join(source_dir, 'examples')
        if os.path.isdir(examples_dir):
            for filename in sorted(os.listdir(examples_dir)):
                source = os.path.join(examples_dir, filename)
                if filename.lower().endswith('.zip') and os.path.isfile(source):
                    zf.write(source, 'examples/' + filename)
                    included_count += 1
            for name in sorted(os.listdir(examples_dir)):
                folder = os.path.join(examples_dir, name)
                archive_name = 'examples/' + name + '.zip'
                if not os.path.isfile(os.path.join(folder, 'mod.json')) or archive_name in zf.namelist():
                    continue
                buffer = io.BytesIO()
                with zipfile.ZipFile(buffer, 'w', zipfile.ZIP_DEFLATED) as example:
                    for root, dirs, files in os.walk(folder):
                        dirs[:] = [d for d in dirs if d not in ('bin', 'obj', '.git', '.godot', '.vs', 'node_modules')]
                        for filename in sorted(files):
                            if not filename.lower().endswith(('.zip', '.pdb', '.log')) and filename.lower() != 'hotelzero.dll':
                                path = os.path.join(root, filename)
                                example.write(path, os.path.relpath(path, folder))
                zf.writestr(archive_name, buffer.getvalue())
                included_count += 1

        for folder_name in ['lib', 'sdk', 'tools', 'visual_templates']:
            folder_path = os.path.join(source_dir, folder_name)
            if os.path.isdir(folder_path):
                for root, dirs, files in os.walk(folder_path):
                    # Filter out build cache and version control
                    dirs[:] = [d for d in dirs if d not in ('bin', 'obj', '.vs', '.git', '.godot', 'node_modules')]
                    for file in sorted(files):
                        file_path = os.path.join(root, file)
                        arcname = os.path.relpath(file_path, source_dir)
                        if file.lower().endswith(('.pdb', '.uid', '.log', '.import')):
                            continue
                        if file.lower().endswith('.zip'):
                            continue
                        if folder_name == 'lib' and file not in ('GodotSharp.dll', 'HotelZero.ModAPI.dll', 'HotelZero.ModAPI.deps.json'):
                            continue
                        if file.lower() == 'hotelzero.dll':
                            raise ValueError(f"Private game assembly in SDK: {arcname}")
                        zf.write(file_path, arcname)
                        included_count += 1

    return included_count

def build_package():
    repo_dir = get_repo_dir()
    source_dir = get_source_dir(repo_dir)
    version = detect_version(source_dir, repo_dir)
    version_tag = f"v{version}"
    versioned_filename = f"HOTELZERO_Modding_SDK_{version_tag}.zip"
    generic_filename = "HOTELZERO_Modding_SDK.zip"

    print(f"=== HOTELZERO Developer SDK Packager ===")
    print(f"Source Directory: {source_dir}")
    print(f"Target Version:   {version_tag}")
    print(f"Package Name:     {versioned_filename}")

    temp_zip_path = os.path.join(repo_dir, '.tmp_sdk_build.zip')
    if os.path.exists(temp_zip_path):
        os.remove(temp_zip_path)

    # Rebuild from the source tree so same-version updates never reuse stale binaries or docs.
    print(f"Packaging SDK archive from {source_dir}...")
    package_from_directory(source_dir, temp_zip_path)

    size_bytes = os.path.getsize(temp_zip_path)
    size_mb = size_bytes / (1024 * 1024)

    # Calculate SHA-256
    sha256 = hashlib.sha256()
    with open(temp_zip_path, 'rb') as f:
        while chunk := f.read(65536):
            sha256.update(chunk)
    digest = sha256.hexdigest()

    # Destination directories to populate
    destinations = [
        os.path.join(repo_dir, 'downloads'),
        os.path.join(repo_dir, 'dist', 'downloads')
    ]
    if source_dir != repo_dir:
        destinations.append(os.path.join(source_dir, 'downloads'))
        destinations.append(os.path.join(source_dir, 'dist', 'downloads'))

    for d in destinations:
        os.makedirs(d, exist_ok=True)
        shutil.copy2(temp_zip_path, os.path.join(d, versioned_filename))
        shutil.copy2(temp_zip_path, os.path.join(d, generic_filename))

    # Keep archives inside download directories; do not duplicate them in the game checkout.
    for d in destinations:
        with open(os.path.join(d, versioned_filename + '.sha256'), 'w', encoding='ascii') as checksum:
            checksum.write(f'{digest}  {versioned_filename}\n')

    # Clean up temp build zip
    os.remove(temp_zip_path)

    print(f"Archive successfully distributed:")
    print(f" - Archive Size:   {size_mb:.2f} MB ({size_bytes:,} bytes)")
    print(f" - SHA-256:        {digest}")
    print(f" - Versioned File: {versioned_filename}")
    print(f" - Generic Alias:  {generic_filename}")

if __name__ == '__main__':
    build_package()
