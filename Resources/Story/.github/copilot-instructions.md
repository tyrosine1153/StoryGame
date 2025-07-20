# Copilot Instructions for Roguelike Story Workspace

## Project Overview
This workspace is a narrative design document for a roguelike game, focusing on a zombie office worker's week. The files are markdown-based and contain flowcharts, tables, and scenario breakdowns. There is no code or build system; all logic and structure are described in text and diagrams.

## Key Files & Structure
- `1st Flow.md`: Main scenario flow, game systems, daily event breakdowns, and all major mechanics. Contains mermaid diagrams for flowcharts and tables for choices/results.
- `Character.md`, `location.md`, `idea.md`, `WorkProgress.md`: Supplementary worldbuilding, character, and progress notes.

## Essential Knowledge for AI Agents
- **Game Logic is Markdown-Based**: All mechanics, choices, and outcomes are described in markdown tables and mermaid diagrams. There is no executable code.
- **Flowcharts & Tables**: Use mermaid syntax and markdown tables to represent branching logic, state changes, and event outcomes. Maintain consistency with existing formatting.
- **State Variables**: Key game states (e.g., 컨디션, 약물, 굶기 카운트) are tracked in tables and referenced throughout scenario breakdowns. When updating or adding scenarios, ensure these variables are integrated and outcomes are clear.
- **Branching & Endings**: Major branches (e.g., 약국 루트, 굶기 루트) and endings (일반, 특별, 진실, 탈출 등) are documented in flowcharts. New content should fit into this structure.
- **Language**: Content is primarily in Korean, with some English for headings and technical terms. Preserve language consistency.
- **No Code, No Build/Test Workflow**: There are no scripts, tests, or build commands. All work is content editing and diagram maintenance.

## Project-Specific Patterns
- **Mermaid Diagrams**: Use for all flowchart/branching logic. Follow the style and node naming conventions in `1st Flow.md`.
- **Tables for Choices/Results**: Each day and event uses markdown tables for choices, results, and hidden truths. Add new events in this format.
- **Progression & Looping**: The game is structured around weekly loops and progression through multiple playthroughs. Reference and update the progression charts when adding new mechanics or endings.
- **Hidden/True Events**: Many events have a '진짜 상황' (true situation) column. Always include this for new events.

## Examples
- To add a new daily event, follow the table format in `1st Flow.md` under each weekday section.
- To update game logic, edit or add mermaid diagrams to reflect new branches or endings.
- When introducing new state variables, update the relevant tables and ensure they are referenced in outcomes.

## Integration Points
- No external dependencies or integrations. All content is self-contained markdown.

---
For questions or unclear conventions, review `1st Flow.md` for examples or ask for clarification.
