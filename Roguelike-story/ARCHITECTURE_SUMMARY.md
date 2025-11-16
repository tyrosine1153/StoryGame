# Architecture Summary - Quick Reference

## Three-Layer Architecture

### 1. Story Engine (Core Business Logic)
- **StoryRunner.cs** - State machine controlling story progression
  - `OnNodeEnter` event: Signals when story enters a new node
  - `OnEnd` event: Signals chapter completion
  - Methods: `StartChapter()`, `Next()`, `Choose(index)`, `MoveTo(nodeId)`

- **StoryGraph.cs** - Immutable data structure
  - Dictionary of nodes keyed by ID
  - Entry point node ID
  - Chapter metadata

- **StoryNode.cs** - 6 polymorphic node types
  - DialogueNode: Display text with portrait
  - MultipleChoiceNode: Present choices with conditions
  - SetVariableNode: Modify state (set/add/toggle)
  - IfNode: Conditional branching
  - JumpNode: Unconditional jump
  - EndNode: Story conclusion

### 2. UI Layer (Presentation)
- **StoryUI.cs** - Event observer and UI orchestrator
  - Subscribes to StoryRunner events
  - Handles node type dispatch
  - Manages dialogue line progression
  - Creates choice buttons dynamically
  - Loads backgrounds and assets

- **DialogueLineWidget.cs** - Reusable dialogue display component
  - Shows portrait image
  - Displays text
  - Supports Resources-based asset loading

### 3. Data & State Management
- **GameState.cs** - Scoped variable container
  - SessionVars: Per-chapter temporary state
  - PersistentVars: Multi-chapter progression state
  - Scope-based access: `"session.x"` or `"perm.x"`

- **VariableStore.cs** - Dictionary-based storage
  - String key → VarValue mapping
  - Snapshot/restore for save/load

- **VarValue.cs** - Polymorphic typed value
  - Types: Int, Float, Bool, String
  - Type-aware operations

- **Condition.cs** - Declarative condition
  - varName: Variable to check
  - op: Comparison operator (==, !=, >, >=, <, <=)
  - value: Expected value

## Expression Evaluation (Mini DSL)

### IExpressionEvaluator Interface
```csharp
bool Evaluate(Condition cond, GameState state)           // Condition checking
string Interpolate(string raw, GameState state)          // String substitution
VarValue Resolve(string token, GameState state)          // Token resolution
```

### SimpleExpressionEvaluator Implementation
- **Condition Evaluation**: Type-aware comparison with 6 operators
- **String Interpolation**: `{variable.path}` → actual value
- **Resolve**: Get variable value by path

## Content Loading (Repository Pattern)

### IStoryRepository Interface
- `StoryGraph LoadChapter(chapterId)`

### Two Implementations
1. **JsonStoryRepository** - Load from StreamingAssets/Story/{id}.json
   - Runtime loading from JSON files
   - Supports post-build patching

2. **SOStoryRepository** - Load from Resources/Story/{id} ScriptableObject
   - Editor-friendly creation and editing
   - Built-in Unity serialization

### Serialization
- **Newtonsoft.Json** with `TypeNameHandling.Auto`
- Polymorphic node types stored with `$type` field
- StoryChapterSO provides UI editing interface

## Data Flow in 4 Steps

```
1. LOAD: IStoryRepository.LoadChapter() → StoryGraph
2. ADVANCE: StoryRunner.MoveTo() → OnNodeEnter event
3. RENDER: StoryUI.HandleNode() → Creates UI based on node type
4. INPUT: User interaction → StoryRunner.Next() or Choose()
```

## Key Design Decisions

1. **Separation of Concerns**
   - Engine (logic) independent from UI (presentation)
   - Easy to swap UI without touching story logic

2. **Event-Driven**
   - UI never directly manipulates story state
   - Story engine only emits events
   - Decoupled, testable architecture

3. **Scoped Variables**
   - Session: Reset each chapter for fresh starts
   - Persistent: Carry over for multi-chapter progression
   - Supports complex game states (affinity, flags, counters)

4. **Safe Expression Evaluation**
   - Limited DSL (no arbitrary code execution)
   - Type-aware operations prevent silent failures
   - Regex-based string interpolation

5. **Data-Driven**
   - Story content in data (JSON/SO), not hardcoded
   - Non-programmers can edit story via editor
   - Easy content iteration without recompilation

## Common Patterns

### Adding Conditional Dialogue
```
MultipleChoiceNode with conditions on each choice
→ UI checks IsEnabled(choice)
→ Disabled choices shown grayed out
```

### Player State Tracking
```
SetVariableNode { op: "add", varName: "session.affinity", value: "10" }
→ Later IfNode checks condition { varName: "session.affinity", op: ">=", value: "50" }
→ Branches based on accumulated affinity
```

### Dynamic Text
```
DialogueNode text: "Welcome, {session.playerName}!"
→ Interpolate replaces {session.playerName} with actual value
```

## Missing Implementations (TODOs)

1. Save/Load system - Infrastructure ready, implementation needed
2. Localization - TextId-based system planned
3. Asset loading via Addressables - IAssetResolver prepared
4. Node effects - Animation/audio hooks
5. Editor validation tools - Detect broken references
6. Error handling - Current code has TODO comments for edge cases

## File Organization

```
Assets/Scripts/
├── Story/           # Engine (4 core files + 3 repositories)
├── Data/            # Models (5 files)
├── UI/              # Presentation (2 files)
└── IAssetResolver.cs # Asset loading interface
```

**Total**: 15 core C# files, ~1500 lines of implementation code

## Technologies Used

- **Unity 2022+** (TextMesh Pro, SerializeReference)
- **C# 10** (nullable reference types, records, switch expressions)
- **Newtonsoft.Json 13.0.3** (polymorphic serialization)
- **UniTask 2.5.10** (prepared for async asset loading)
- **R3 1.3.0** (Reactive Extensions, future UI enhancement)

---

**For full documentation, see**: CLAUDE.md (683 lines)
