# CorePolicing

CorePolicing is a modular policing framework for LSPDFR. This repository contains the production installer/distribution foundation and the buildable CorePolicing framework core:

- Manual drag-and-drop installation package.
- Automatic classic Windows installer/configuration utility.
- Manifest-driven file validation and repair.
- Post-install configuration panel that reopens directly when the install is healthy.
- Modular runtime with incident engine, event bus, providers, compatibility scanning, diagnostics, and starter policing modules.

## Quick Start

1. Build the installer:

   ```powershell
   .\build.ps1
   ```

2. Ship the contents of `release\CorePolicing-Automatic` for the automatic installer.
3. Ship the contents of `release\CorePolicing-Manual` for drag-and-drop installation.

## Automatic Installer Behavior

`CorePolicingInstaller.exe` can be placed directly in the GTA V directory or run from anywhere. If it is run from outside the game directory, the user can browse to their GTA V folder and click **Auto Install**.

On every launch, the installer checks the selected or current GTA V directory against `install-manifest.xml`. If every required file exists and passes the manifest validation, the application opens directly to the configuration panel.

## Repository Layout

- `src/CorePolicing.Installer` - WinForms automatic installer and configuration utility.
- `installer/payload` - Files copied into the user's GTA V directory.
- `installer/install-manifest.xml` - Authoritative install manifest.
- `docs` - User-facing installation and configuration documentation.
- `build.ps1` - Local build/package script.

See `docs\CoreFramework.md` for the implemented runtime systems and the LSPDFR adapter boundary.
