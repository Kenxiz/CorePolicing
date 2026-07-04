# CorePolicing Configuration Reference

The automatic installer manages `plugins\LSPDFR\CorePolicing\CorePolicing.ini`.

## Installer Settings

- `DispatchProvider`: `CorePolicing`, `NexusDispatch`, or `Disabled`.
- `VoiceCommandProvider`: `GrammarPolice` or `Disabled`.
- `AIConversationProvider`: `NPCI` or `Disabled`.
- `UiTheme`: `Classic`, `Light`, `Dark`, or `HighContrast`.
- `UiScale`: Decimal scale value from `0.75` to `1.50`.
- `LogLevel`: `Error`, `Warning`, `Info`, `Debug`, or `Trace`.
- `DeveloperMode`: `true` or `false`.
- `CompatibilityScanning`: `true` or `false`.
- `AutomaticBackups`: `true` or `false`.

## Included Modules

- `compatibility-manager`
- `dispatch`
- `interaction-system`
- `ai-behavior`
- `traffic-stop`
- `search-evidence`
- `backup-coordination`
- `pursuit-management`
- `records`

The configuration panel validates values before saving and writes missing keys with safe defaults.
