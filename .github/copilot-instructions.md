# .github/copilot-instructions.md

## Mod Overview and Purpose

**Mod Name:** Real Faction Guest (Continued)

**Mod Description:**  
The Real Faction Guest mod is a continuation and update of the original mod by YAYO. Its primary aim is to address an issue present in RimWorld where pawns that appear during events or quests are incorrectly reverted to vanilla pawn types, despite belonging to modded factions. This mod enhances the diversity of faction pawns, allowing players to encounter pawns from various mods, including human and non-human factions, expanded vanilla factions, and races added through human alien races and garam races.

The purpose of the mod is to enrich players' experiences by maintaining the integrity of modded faction pawns throughout gameplay, avoiding the vanilla game from overriding these elements during specified events. This ensures that players can interact with authentic faction pawns brought by other mods.

## Key Features and Systems

- **Real Faction Diversity:** Ensures that pawns from mod factions remain authentic during events and quests, rather than reverting to vanilla types.
- **Compatibility:** The mod is compatible with saved games, but it will only affect new events or quests that occur after activation.
- **Known Incompatibility:** The mod is not compatible with the Empire mod.

## Coding Patterns and Conventions

- Follow C# standard naming conventions for classes, methods, and members.
- Use clear and consistent naming for both classes and methods to enhance readability.
- Utilize comments to document key blocks of code, explaining the purpose and functionality.
- Maintain organization by grouping related functions and methods.

## XML Integration

- **XML Files:** The mod includes XML files (`About.xml` and `WorkGivers.xml`) which define dependencies and work giver definitions necessary for the mod’s integration.
- Ensure XML structure is correct to avoid runtime errors. Each XML entry should follow the schema used by RimWorld for mod definitions and integration.

## Harmony Patching

- **Dependency:** This mod depends on `brrainz.harmony` for runtime modifications.
- *Harmony Patching:* The mod uses Harmony to apply patches to existing RimWorld methods. For instance, `PawnGenerator_GeneratePawn.cs` might contain Harmony patches that alter pawn generation logic.
- Create pre-fixes or post-fixes as needed to modify or extend existing game methods without directly altering original source files.

## Suggestions for Copilot

- **Code Generation:** Use Copilot to suggest boilerplate code for implementing Harmony patches and standard RimWorld mod structures.
- **XML Schema:** Leverage Copilot to ensure XML entries are correctly structured and complete.
- **Debugging:** Utilize Copilot to provide suggestions during debugging, especially for common issues encountered with Harmony patching.
- **Documentation:** Employ Copilot-generated comments to ensure all code is well-documented for future modification or collaboration.
- **Innovation Encouragement:** Inspire creativity by experimenting with variations suggested by Copilot for further enhancing the mod’s functionality.

Developers are encouraged to take this mod as a base and expand upon it with their own solutions and enhancements. For support, join the RimWorld Discord community and make use of provided error reporting tools. If a developer finds a solution to a problem, contributing back to the GitHub repository is highly recommended. Use RimSort for optimal mod sorting. 

**Tags:** faction diversity


This file aims to provide comprehensive instructions for mod developers utilizing GitHub Copilot in their development of the Real Faction Guest mod for RimWorld. It outlines all necessary components and instructions to aid developers in modifying and enhancing the mod while maintaining code quality and functionality.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

