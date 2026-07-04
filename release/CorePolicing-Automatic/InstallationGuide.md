# CorePolicing Installation Guide

CorePolicing ships with two installation methods.

## Method 1: Automatic Installer

1. Open `CorePolicingInstaller.exe`.
2. Either:
   - Place the `.exe` in your GTA V directory before opening it, or
   - Click **Browse** and select your GTA V directory.
3. Click **Auto Install**.
4. When installation completes, the configuration panel opens automatically.

On future launches, `CorePolicingInstaller.exe` checks the GTA V directory for all required CorePolicing files. If the installation is healthy, it opens directly to the configuration panel. If files are missing or corrupted, it shows the installer status and lets you repair the installation.

## Method 2: Manual Drag-and-Drop

1. Open the `CorePolicing-Manual` package.
2. Drag the package contents into your GTA V directory.
3. Allow folders to merge when Windows asks.
4. Start GTA V through your normal LSPDFR workflow.

## GTA V Directory Check

The GTA V directory is the folder containing `GTA5.exe`. Typical locations include:

- `C:\Program Files\Epic Games\GTAV`
- `C:\Program Files (x86)\Steam\steamapps\common\Grand Theft Auto V`
- `C:\Program Files\Rockstar Games\Grand Theft Auto V`

## Installed File Layout

CorePolicing installs under:

```text
GTA V Directory
|-- plugins
|   `-- LSPDFR
|       |-- CorePolicing.dll
|       `-- CorePolicing
|           |-- CorePolicing.ini
|           |-- modules.json
|           |-- Localization
|           |   `-- en-US.json
|           `-- Logs
`-- CorePolicingInstaller.exe
```

The automatic installer uses `install-manifest.xml` to validate and repair the installation.
