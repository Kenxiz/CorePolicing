# CorePolicing Framework Core

`CorePolicing.dll` contains the buildable framework core. It is intentionally separated from the RAGE/LSPDFR adapter so the core systems can be tested without game SDK assemblies.

## Implemented Systems

- Runtime lifecycle: `CorePolicingRuntime.Start`, `Tick`, `Stop`.
- Central event bus: typed publish/subscribe for framework events.
- Incident engine: creates incidents, advances lifecycle stages, tracks subjects, evidence, backup requests, threat level, and disposition.
- Provider system: dispatch provider selection for CorePolicing Dispatch, Nexus Dispatch bridge mode, or Disabled.
- Compatibility manager: scans known companion/redundant plugins and reports integration recommendations.
- Performance manager: frame timing and warning events.
- Diagnostics: structured log output under `plugins\LSPDFR\CorePolicing\Logs`.
- Unified interaction system: context-sensitive command registry with searchable commands and priorities.
- AI behavior engine: deterministic personality traits and compliance/flee/resist/deceive/negotiation decisions.
- Starter modules: compatibility, dispatch, interaction system, AI behavior, traffic stop, search/evidence, backup coordination, pursuit management, and records.
- Public API: `CorePolicing.Framework.Api.ICorePolicingApi`.

## Adapter Boundary

The next game-specific layer should reference the LSPDFR/RAGE assemblies and call into this core:

1. Create `CorePolicingRuntime` with the GTA V directory.
2. Call `Start` when LSPDFR loads the plugin.
3. Call `Tick` from the game fiber/update loop.
4. Translate player actions, entities, callouts, pursuits, and UI inputs into core incident/API calls.
5. Call `Stop` during plugin unload.

Keeping the adapter thin prevents game SDK details from leaking into incident logic, provider routing, records, compatibility analysis, and third-party API contracts.
