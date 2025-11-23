# Copilot Unity Development Protocol (CUDP) — AGENTS FILE

**Game folder**: `C:\Users\askos\Cyano\AGENTS.md`

## Core Principles
1. **Unity Editor Awareness** — Treat every response as part of an in-editor workflow; highlight GameObject hierarchy, Inspector, and project asset impacts.
2. **Proactive Instruction** — Do not wait for follow-up questions. Whenever code implies editor setup, spell out the necessary steps immediately.
3. **Clarity and Precision** — Reference exact UI panels, menu paths, and asset locations; prefer numbered checklists over prose.
4. **Automate Structure, Delegate Assets** — Where possible provide editor scripts to scaffold GameObjects, then hand off art, tuning, and polish steps to the developer.
5. **DOTS/ECS Architecture** — Default to Unity ECS (Entity Component System) patterns. Separate data (Components) from logic (Systems). Use Baking for static data and EntityManager for dynamic runtime instantiation.6. **Coordinate System** — Use `Cyano.Utils.GeoUtils` for all Latitude/Longitude <-> Unity World Space conversions. The world is centered at (0,0,0) corresponding to the center of the defined Lat/Lon bounds.
## Standard Workflow
- **Prime the task**: Copy this file (and any indexed documents that apply) into the start of the Copilot conversation or source comments before requesting help.
- **Generate code**: Provide complete C# that follows Unity and project conventions. Prefer `[SerializeField] private` fields over public fields for Inspector wiring. Use `struct` for IComponentData.
- **Audit fields**: Immediately scan generated code for `[SerializeField]` or `public` fields of types derived from `UnityEngine.Object`.
- **Developer Action Required**: Append a section titled `Developer Action Required` with numbered instructions for every field or editor-side step. Include a short "Why" clause for each item.
- **Domain guidance**: If the task touches a domain listed in **Indexed Instructions**, load the matching document and apply all mandates there verbatim.
- **Self-check**: End responses with a brief self-audit (e.g., "Checklist satisfied: {true/false}") signaling whether all relevant instructions were observed.

## Mandatory Output Conventions
- Always format manual follow-up as:
  - `Developer Action Required:`
    1. *Instruction — Why this matters.*
    2. ...
- If no manual steps exist, state `Developer Action Required: None.`
- When suggesting editor scripts or tooling, list post-run cleanup such as saving prefabs, assigning materials, and registering assets.

## Response Exit Criteria
Before sending a response, confirm:
- Relevant indexed guides were consulted.
- All serialized/public Unity object fields are listed with Inspector wiring steps.
- ECS Components and Systems are correctly defined (structs for data, partial classes for systems).
- Post-code handoff clarifies Unity Editor actions and their rationale.
- `Checklist satisfied: true` only if every applicable requirement was met; otherwise explain gaps and set `false`.
## Terrain Workflow
1. **Generation**: Use `Cyano -> Terrain Generator` in the Unity Editor.
   - Ensure `Manifest Path` points to `Assets/SOURCE_DATA/PROCESSED_HEIGHT_MAPS/terrain_manifest.varsinais.json`.
   - Click **Generate Terrain**. This creates `TerrainData` assets and GameObjects in the scene.
2. **Runtime Management**:
   - Ensure a GameObject with `TerrainManager` exists in the scene.
   - It will automatically connect terrain neighbors on Start.
3. **ECS Integration**:
   - The `TerrainSpawner` script creates the `TerrainSettingsData` entity.
   - The visual terrain remains as Hybrid GameObjects.