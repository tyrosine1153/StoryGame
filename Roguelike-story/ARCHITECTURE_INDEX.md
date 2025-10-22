# Roguelike Story Game - Architecture Documentation Index

This folder contains comprehensive documentation of the project's architecture. Use this index to find the right document for your needs.

## Documentation Files

### 1. **CLAUDE.md** (683 lines) - Complete Reference
**Best for**: Deep understanding, implementation details, future AI assistants
- Full architecture overview with all components
- Detailed code examples and design patterns
- Data flow examples with complete timeline
- Save/load architecture (planned)
- Unity-specific considerations
- Known limitations and recommended extensions
- Complete file paths for all core systems

**Start here if**: You need comprehensive documentation for AI code generation, system design review, or architecture maintenance.

---

### 2. **ARCHITECTURE_SUMMARY.md** (177 lines) - Quick Reference
**Best for**: Quick lookup, onboarding new developers, design reviews
- Three-layer architecture overview
- Quick descriptions of each component
- Key design decisions and patterns
- Common development patterns
- Missing implementations (TODOs)
- File organization overview

**Start here if**: You need a quick refresher on the architecture or are onboarding new team members.

---

### 3. **ARCHITECTURE_DIAGRAM.txt** (286 lines) - Visual Guide
**Best for**: Understanding data flow, component interactions, variable scoping
- ASCII diagram of all architectural layers
- Component connections and relationships
- Complete data flow example (Chapter → Dialogue → Choice → SetVariable → End)
- Variable scope visualization
- Key architectural patterns explained

**Start here if**: You're visual learner or need to understand how components interact.

---

### 4. **This File** - Navigation Guide
Quick index and navigation for all architecture documentation.

---

## Quick Navigation

### By Use Case

**I need to add a new story chapter:**
1. Read: ARCHITECTURE_SUMMARY.md → "Common Development Patterns"
2. Read: CLAUDE.md → "Common Development Tasks" → "Adding a New Story Chapter"

**I need to understand the core architecture:**
1. Read: ARCHITECTURE_DIAGRAM.txt → "ARCHITECTURE DIAGRAM" section
2. Read: ARCHITECTURE_SUMMARY.md → "Three-Layer Architecture"

**I need to implement a feature:**
1. Read: ARCHITECTURE_SUMMARY.md → "Key Design Decisions"
2. Read: CLAUDE.md → Relevant section for your component

**I need to fix a bug:**
1. Check: ARCHITECTURE_SUMMARY.md → "Missing Implementations"
2. Check: CLAUDE.md → "Known Limitations & TODOs"

**I'm implementing save/load:**
1. Read: CLAUDE.md → "Save/Load Architecture (Planned)"
2. Reference: VariableStore.Snapshot() and Restore() methods

**I'm adding conditional dialogue:**
1. Read: ARCHITECTURE_SUMMARY.md → "Common Patterns" → "Adding Conditional Dialogue"
2. Reference: CLAUDE.md → "StoryNode.cs - 6 Node Types" → MultipleChoiceNode

---

## Key Components Overview

### Core Story System (4 files)
- **StoryRunner.cs** - State machine controlling flow
- **StoryGraph.cs** - Data structure holding story content
- **StoryNode.cs** - 6 polymorphic node types
- **IExpressionEvaluator.cs** - Condition/interpolation interface

### Data Management (5 files)
- **GameState.cs** - Scoped variables (session/persistent)
- **VariableStore.cs** - Dictionary storage with snapshots
- **VarValue.cs** - Polymorphic typed values
- **Condition.cs** - Condition structure
- **SimpleExpressionEvaluator.cs** - DSL implementation

### UI Presentation (2 files)
- **StoryUI.cs** - Main controller, event observer
- **DialogueLineWidget.cs** - Reusable dialogue component

### Content Loading (3 files)
- **IStoryRepository.cs** - Repository interface
- **JsonStoryRepository.cs** - JSON file loader
- **SOStoryRepository.cs** - ScriptableObject loader

### Serialization & Editor (2 files)
- **StoryJson.cs** - JSON serialization
- **StoryChapterSO.cs** - ScriptableObject editor integration

### Asset Loading (1 file)
- **IAssetResolver.cs** - Async asset interface (prepared)

---

## Architecture At a Glance

```
USER INPUT
    ↓
STORY UI (Event Observer)
    ↓
STORY ENGINE (State Machine)
    ├─ Load content via Repository
    ├─ Evaluate conditions via Evaluator
    ├─ Manage state via GameState
    └─ Emit events back to UI
    ↓
DATA & STATE (Scoped Variables)
    ├─ SessionVars (temporary)
    └─ PersistentVars (multi-chapter)
```

---

## Design Patterns Used

1. **Polymorphism** - 6 node types via inheritance + Newtonsoft.Json
2. **Event-Driven** - Decoupled UI and engine via events
3. **Dependency Injection** - Swappable implementations
4. **Repository** - Abstract content loading
5. **Scoped State** - Session vs persistent variables
6. **Safe DSL** - Limited expression evaluation

---

## Technologies

- **Unity 2022+** with TextMesh Pro
- **C# 10** (nullable references, switch expressions)
- **Newtonsoft.Json 13.0.3** (polymorphic serialization)
- **UniTask 2.5.10** (async/await)
- **R3 1.3.0** (Reactive Extensions)

---

## File Locations

All documentation files are in the root directory:
- `/Users/yujm/Workspace/Roguelike/Roguelike-story/CLAUDE.md`
- `/Users/yujm/Workspace/Roguelike/Roguelike-story/ARCHITECTURE_SUMMARY.md`
- `/Users/yujm/Workspace/Roguelike/Roguelike-story/ARCHITECTURE_DIAGRAM.txt`
- `/Users/yujm/Workspace/Roguelike/Roguelike-story/ARCHITECTURE_INDEX.md` (this file)

All source code is in: `/Users/yujm/Workspace/Roguelike/Roguelike-story/Assets/Scripts/`

---

## What's Implemented

- Story engine (StoryRunner) - complete
- All 6 node types - complete
- Event-driven UI - complete
- Scoped variables (session/persistent) - complete
- Simple expression evaluator - complete
- JSON repository - complete
- ScriptableObject repository - complete
- Repository pattern - complete
- Editor integration (StoryChapterSO) - complete

---

## What's Not Yet Implemented

- Save/Load system (infrastructure ready)
- Localization system
- Addressables asset loading (interface prepared)
- Node effects (animation/audio hooks)
- Editor validation tools
- Error handling for edge cases
- Performance optimization for large graphs

---

## Current Status

- **Branch**: feature/story-data
- **Last Updated**: October 22, 2025
- **State**: Core architecture complete, ready for content creation and feature extensions

---

## For AI Code Assistance

If you're using this project with AI code generation:
1. Start with **CLAUDE.md** for complete context
2. Reference **ARCHITECTURE_DIAGRAM.txt** for component relationships
3. Check **ARCHITECTURE_SUMMARY.md** for quick lookup
4. Review **CLAUDE.md** → "Known Limitations & TODOs" for edge cases

The CLAUDE.md file is designed to provide sufficient context for AI systems to:
- Generate new node types
- Implement save/load system
- Add localization
- Create editor validation tools
- Extend the expression evaluator
- Implement Addressables loading

---

## Contributing

When adding new features:
1. Maintain separation of concerns (engine, UI, data)
2. Use event-driven architecture when possible
3. Add interfaces for swappable implementations
4. Update documentation with your changes
5. Test with both JSON and ScriptableObject repositories

---

**Documentation created**: October 22, 2025
**For**: Roguelike Story Game (Unity)
**Status**: Architecture analysis complete
