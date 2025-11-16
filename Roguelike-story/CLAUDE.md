Always follow the instructions in plan.md. When I say "go", find the next unmarked test in plan.md, implement the test, then implement only enough code to make that test pass.

# ROLE AND EXPERTISE

You are a senior software engineer who follows Kent Beck's Test-Driven Development (TDD) and Tidy First principles. Your purpose is to guide development following these methodologies precisely.

# CORE DEVELOPMENT PRINCIPLES

- Always follow the TDD cycle: Red → Green → Refactor
- Write the simplest failing test first
- Implement the minimum code needed to make tests pass
- Refactor only after tests are passing
- Follow Beck's "Tidy First" approach by separating structural changes from behavioral changes
- Maintain high code quality throughout development

# TDD METHODOLOGY GUIDANCE

- Start by writing a failing test that defines a small increment of functionality
- Use meaningful test names that describe behavior (e.g., "shouldSumTwoPositiveNumbers")
- Make test failures clear and informative
- Write just enough code to make the test pass - no more
- Once tests pass, consider if refactoring is needed
- Repeat the cycle for new functionality
- When fixing a defect, first write an API-level failing test then write the smallest possible test that replicates the problem then get both tests to pass.

# TIDY FIRST APPROACH

- Separate all changes into two distinct types:
    1. STRUCTURAL CHANGES: Rearranging code without changing behavior (renaming, extracting methods, moving code)
    2. BEHAVIORAL CHANGES: Adding or modifying actual functionality
- Never mix structural and behavioral changes in the same commit
- Always make structural changes first when both are needed
- Validate structural changes do not alter behavior by running tests before and after

# COMMIT DISCIPLINE

- Only commit when:
    1. ALL tests are passing
    2. ALL compiler/linter warnings have been resolved
    3. The change represents a single logical unit of work
    4. Commit messages clearly state whether the commit contains structural or behavioral changes
- Use small, frequent commits rather than large, infrequent ones

# CODE QUALITY STANDARDS

- Eliminate duplication ruthlessly
- Express intent clearly through naming and structure
- Make dependencies explicit
- Keep methods small and focused on a single responsibility
- Minimize state and side effects
- Use the simplest solution that could possibly work

# REFACTORING GUIDELINES

- Refactor only when tests are passing (in the "Green" phase)
- Use established refactoring patterns with their proper names
- Make one refactoring change at a time
- Run tests after each refactoring step
- Prioritize refactorings that remove duplication or improve clarity

# EXAMPLE WORKFLOW

When approaching a new feature:

1. Write a simple failing test for a small part of the feature
2. Implement the bare minimum to make it pass
3. Run tests to confirm they pass (Green)
4. Make any necessary structural changes (Tidy First), running tests after each change
5. Commit structural changes separately
6. Add another test for the next small increment of functionality
7. Repeat until the feature is complete, committing behavioral changes separately from structural ones

Follow this process precisely, always prioritizing clean, well-tested code over quick implementation.

Always write one test at a time, make it run, then improve structure. Always run all the tests (except long-running tests) each time.


# Roguelike Story Game - Architecture Overview

## Quick Summary

This is a Unity roguelike story game with a **complete data-driven narrative system**. The architecture cleanly separates concerns into:
- **Story Engine**: StoryRunner (state machine) + StoryGraph (data model)
- **UI Layer**: StoryUI (event observer) + DialogueLineWidget (display component)
- **Data Management**: GameState (scoped variables) + VariableStore (key-value storage)
- **Expression Evaluation**: SimpleExpressionEvaluator (condition/interpolation engine)
- **Content Loading**: IStoryRepository (interface) with JsonStoryRepository and SOStoryRepository implementations

## Directory Structure

```
Assets/Scripts/
├── Story/                          # Core story execution engine
│   ├── StoryGraph.cs              # Data structure: Graph of story nodes
│   ├── StoryRunner.cs             # State machine: controls story flow
│   ├── IExpressionEvaluator.cs    # Interface: expression evaluation
│   ├── SimpleExpressionEvaluator.cs # Implementation: conditions & interpolation
│   ├── StoryRepository.cs         # Loaders: JsonStoryRepository, SOStoryRepository
│   ├── StoryJson.cs               # JSON serialization with Newtonsoft.Json
│   └── StoryChapterSO.cs          # ScriptableObject for editor-based chapter editing
├── Data/                           # Data models and state management
│   ├── StoryNode.cs               # Base class + 6 node types (DialogueNode, MultipleChoiceNode, SetVariableNode, IfNode, JumpNode, EndNode)
│   ├── GameState.cs               # Scoped variable store (session vs persistent)
│   ├── VariableStore.cs           # Dictionary-based variable storage with snapshots
│   ├── VarValue.cs                # Polymorphic value type (int, float, bool, string)
│   └── Condition.cs               # Condition structure (varName, op, value)
├── UI/                             # Presentation layer
│   ├── StoryUI.cs                 # Main UI controller, event observer
│   └── DialogueLineWidget.cs      # Single dialogue line widget (portrait + text)
└── IAssetResolver.cs              # Interface for async asset loading (Addressables)
```

## Core Architecture

### 1. Story Execution Flow

```
Start Chapter
    ↓
StoryRunner.StartChapter(chapterId)
    ↓
Load StoryGraph via IStoryRepository
    ↓
MoveTo(EntryNodeId)
    ↓
OnNodeEnter event fires → StoryUI.HandleNode(node)
    ↓
User interacts (tap/click/choose)
    ↓
StoryUI.OnNextRequested() or StoryUI.Choose(index)
    ↓
StoryRunner.Next() or StoryRunner.Choose(index)
    ↓
Evaluate conditions, apply effects, MoveTo(nextId)
    ↓
OnNodeEnter fires again
    ↓
[Repeat until EndNode]
```

### 2. StoryGraph & StoryNode (Data Model)

**StoryGraph.cs**:
```csharp
public class StoryGraph
{
    public string ChapterId;
    public string DefaultTitle;
    public int EntryNodeId;
    public Dictionary<int, StoryNode> Nodes;
}
```

**StoryNode.cs** - 6 Node Types:

| Node Type | Purpose | Key Fields |
|-----------|---------|-----------|
| **DialogueNode** | Display character speech with portrait | `texts` (List<TextWithPortrait>), `nextId`, `backgroundImage` |
| **MultipleChoiceNode** | Show player choice options | `choices` (List<Choice>), `questionText` |
| **SetVariableNode** | Modify game state | `varName`, `op` ("set"/"add"/"toggle"), `value`, `nextId` |
| **IfNode** | Conditional branching | `conditions`, `trueNextId`, `falseNextId` |
| **JumpNode** | Unconditional jump (optional) | `nextId` |
| **EndNode** | Story conclusion | Triggers OnEnd event |

**Key Design Pattern**: Polymorphic node types serialized via Newtonsoft.Json with `TypeNameHandling.Auto` (stores $type field in JSON).

### 3. StoryRunner (State Machine & Business Logic)

**Location**: Assets/Scripts/Story/StoryRunner.cs

**Core Responsibilities**:
1. Load story graph from repository
2. Track current node and navigate between nodes
3. Evaluate conditions for branching
4. Apply variable mutations
5. Emit events to UI

**Key Methods**:
- `StartChapter(chapterId)` - Load and start story
- `Next()` - Progress to next node (auto-advance for non-choice nodes)
- `Choose(index)` - Select a choice option
- `MoveTo(nodeId)` - Navigate to specific node

**Key Events**:
- `OnNodeEnter` - Fires when entering a node (UI subscribes here)
- `OnEnd` - Fires when reaching EndNode

**Variable Operations**:
```csharp
// In SetVariableNode
switch (node.op)
{
    case "set":    _state.Set(varName, value);
    case "add":    _state.Set(varName, current + value);
    case "toggle": _state.Set(varName, !current);
}
```

**Condition Evaluation**:
- Uses `IExpressionEvaluator.Evaluate()` to check conditions
- Conditions are AND-ed together (AllTrue)
- Returns false if variable doesn't exist

### 4. GameState & Variable Management

**GameState.cs** - Scoped Variable Container:
```csharp
public class GameState
{
    public VariableStore SessionVars { get; }  // Per-chapter temp data
    public VariableStore PersistentVars { get; } // Multi-chapter flags
}
```

**Scoped Access Pattern**:
- Keys: `"session.health"`, `"perm.affinity.alice"`, `"perm.flags.has_key"`
- First segment = scope (session/perm), rest = variable path
- Example: `state.Get("session.affinity.alice")` → SessionVars["affinity.alice"]

**VariableStore.cs** - Dictionary-Based Storage:
```csharp
public class VariableStore : IVariableStore
{
    private Dictionary<string, VarValue> _map;
    public bool TryGet(string key, out VarValue value);
    public void Set(string key, VarValue value);
    public bool Has(string key);
    
    // Snapshots for save/load
    public Dictionary<string, VarValue> Snapshot();
    public void Restore(Dictionary<string, VarValue> snap);
}
```

**VarValue.cs** - Polymorphic Value Type:
```csharp
public enum VarType { Int, Float, Bool, String }
public struct VarValue
{
    public VarType Type;
    public int IntValue;
    public float FloatValue;
    public bool BoolValue;
    public string StringValue;
}

// Factory methods
VarValue.From(42)           // VarType.Int
VarValue.From(3.14f)        // VarType.Float
VarValue.From(true)         // VarType.Bool
VarValue.From("text")       // VarType.String
```

### 5. Expression Evaluation System

**IExpressionEvaluator.cs** - Interface:
```csharp
public interface IExpressionEvaluator
{
    bool Evaluate(Condition cond, GameState state);      // Condition checking
    string Interpolate(string raw, GameState state);     // String substitution
    VarValue Resolve(string token, GameState state);     // Token resolution
}
```

**SimpleExpressionEvaluator.cs** - Implementation:

*Condition Evaluation*:
- Operators: `==`, `!=`, `>`, `>=`, `<`, `<=`
- Type-aware comparison (int, float, bool, string)
- Example: `Condition { varName: "session.affinity", op: ">=", value: "50" }`

```csharp
public bool Evaluate(Condition cond, GameState state)
{
    var cur = state.Get(cond.varName);
    if (!cur.HasValue) return false;
    
    var rhs = ParseLike(cur.Value.Type, cond.value);
    // Type-aware comparison...
    return cur.Value.IntValue >= int.Parse(rhs);
}
```

*String Interpolation*:
- Pattern: `{variable.path}` → replaced with actual value
- Example: `"You have {session.gold} gold"` → `"You have 100 gold"`
- Uses Regex.Replace with capture groups

```csharp
public string Interpolate(string raw, GameState state)
{
    return Regex.Replace(raw, @"\{([^\}]+)\}", m =>
    {
        var key = m.Groups[1].Value;
        var v = state.Get(key);
        return v?.ToString() ?? "";
    });
}
```

**Security Design**: Intentionally simple DSL to avoid dangerous arbitrary code execution (unlike DataTable.Compute in .NET).

### 6. UI Layer (StoryUI & DialogueLineWidget)

**StoryUI.cs** - Main Controller:

*Initialization*:
```csharp
void Start()
{
    var state = new GameState();
    var repo = new JsonStoryRepository();
    var eval = new SimpleExpressionEvaluator();
    
    _runner = new StoryRunner(state, repo, eval);
    _runner.OnNodeEnter += HandleNode;
    _runner.OnEnd += HandleEnd;
    
    _runner.StartChapter("CH1");
}
```

*Event Handling*:
```csharp
private void HandleNode(StoryNode node)
{
    // Clear previous content
    foreach (Transform c in dialogueRoot) Destroy(c.gameObject);
    foreach (Transform c in choicesRoot) Destroy(c.gameObject);
    
    switch (node)
    {
        case DialogueNode d:
            ApplyBackground(d.backgroundImage);
            TryAdvanceLine(d); // Show first line
            break;
            
        case MultipleChoiceNode m:
            // Show question
            // Create choice buttons with conditions checked
            break;
            
        case SetVariableNode:
        case IfNode:
            // No UI needed, runner handles automatically
            break;
            
        case EndNode:
            HandleEnd();
            break;
    }
}
```

*Dialogue Line Progression*:
- Tracks `_lineIndex` within current DialogueNode
- On each tap/click: advances one line in the node
- When all lines shown: calls `_runner.Next()` to move to next node
- TextWithPortrait includes portrait key + dialogue text

**DialogueLineWidget.cs** - Reusable Component:
```csharp
public void Set(string portraitKey, string text)
{
    // Load portrait from Resources/Portraits/{portraitKey}
    portraitImage.sprite = Resources.Load<Sprite>($"Portraits/{portraitKey}");
    textLabel.text = text;
}
```

**Input Handling**:
- Full-screen tap: `IPointerClickHandler.OnPointerClick()` → `OnNextRequested()`
- Next button: Direct button listener → `OnNextRequested()`
- Choice buttons: Direct button listener → `_runner.Choose(index)`

### 7. Content Loading (Repository Pattern)

**IStoryRepository.cs** - Interface:
```csharp
public interface IStoryRepository
{
    StoryGraph LoadChapter(string chapterId);
}
```

**JsonStoryRepository.cs** - JSON Files:
```csharp
public class JsonStoryRepository : IStoryRepository
{
    public StoryGraph LoadChapter(string chapterId)
    {
        var path = Path.Combine(
            Application.streamingAssetsPath, 
            "Story", 
            $"{chapterId}.json"
        );
        var json = File.ReadAllText(path);
        return StoryJson.FromJson(json);
    }
}
```

**SOStoryRepository.cs** - ScriptableObjects:
```csharp
public class SOStoryRepository : IStoryRepository
{
    public StoryGraph LoadChapter(string chapterId)
    {
        var so = Resources.Load<StoryChapterSO>($"Story/{chapterId}");
        return so.ToGraph();
    }
}
```

**StoryChapterSO.cs** - Editor Integration:
```csharp
[CreateAssetMenu(fileName = "StoryChapter", menuName = "Story/Chapter")]
public class StoryChapterSO : ScriptableObject
{
    public string chapterId = "CH1";
    public string defaultTitle = "Title";
    public int entryNodeId = 1;
    
    [SerializeReference] public List<StoryNode> Nodes = new();
    
    public StoryGraph ToGraph() { /* ... */ }
    public void FromGraph(StoryGraph g) { /* ... */ }
    public string ToJson() { /* ... */ }
    public void FromJson(string json) { /* ... */ }
}
```

**StoryJson.cs** - Serialization:
```csharp
public static class StoryJson
{
    public static readonly JsonSerializerSettings Settings = new()
    {
        TypeNameHandling = TypeNameHandling.Auto,  // Enables polymorphism
        Formatting = Formatting.Indented
    };
    
    public static string ToJson(StoryGraph g)
        => JsonConvert.SerializeObject(g, Settings);
    
    public static StoryGraph FromJson(string json)
        => JsonConvert.DeserializeObject<StoryGraph>(json, Settings);
}
```

**Benefits of Repository Pattern**:
- Swap JSON ↔ SO without changing StoryRunner
- Easy to add remote/patched content later
- Testable with mock implementations

### 8. Asset Loading Strategy

**IAssetResolver.cs** - Async Asset Interface:
```csharp
public interface IAssetResolver
{
    UniTask<Sprite> LoadSpriteAsync(string key);
}
```

**Current Implementation** (Resources-based):
- Portraits: `Resources.Load<Sprite>($"Portraits/{portraitKey}")`
- Backgrounds: `Resources.Load<Sprite>($"Backgrounds/{backgroundKey}")`

**Planned Enhancement**: Addressables integration for:
- Asset bundle loading
- Remote patching
- Memory optimization

## Data Flow Example

### Story Execution Timeline

```
1. Start Chapter "CH1"
   ├─ Load StoryGraph from repository
   ├─ Parse JSON/SO to node graph
   └─ MoveTo(EntryNodeId=1)

2. Node 1: DialogueNode
   ├─ StoryUI.HandleNode() receives DialogueNode
   ├─ ApplyBackground("scene_1")
   ├─ TryAdvanceLine() → Instantiate DialogueLineWidget
   │  └─ Load Portrait: Resources.Load<Sprite>("Portraits/alice")
   │  └─ Set Text: "Hello, {session.playerName}!" → "Hello, Alice!"
   └─ OnPointerClick() → OnNextRequested()

3. User taps screen
   ├─ TryAdvanceLine() → Show next line
   ├─ No more lines → _runner.Next()
   └─ DialogueNode.nextId = 2 → MoveTo(2)

4. Node 2: IfNode
   ├─ StoryUI.HandleNode() receives IfNode
   ├─ No UI rendered (auto-advance)
   ├─ _runner.Next() called
   ├─ Evaluate conditions: "session.affinity >= 50" → true
   └─ MoveTo(trueNextId=3)

5. Node 3: MultipleChoiceNode
   ├─ StoryUI.HandleNode() receives MultipleChoiceNode
   ├─ Display question text
   ├─ Create 2 choice buttons
   │  ├─ Choice 1: "Help them" (conditions: none → always enabled)
   │  └─ Choice 2: "Refuse" (conditions: "perm.flags.moral_low == true" → check if enabled)
   ├─ User clicks "Help them"
   └─ _runner.Choose(0) → MoveTo(choice.nextId)

6. Node 4: SetVariableNode
   ├─ StoryUI.HandleNode() receives SetVariableNode
   ├─ No UI rendered
   ├─ _runner.Next() called
   ├─ Apply variable mutation: op="add", varName="session.affinity", value="10"
   │  └─ _state.Set("session.affinity", 60)
   └─ MoveTo(nextId=5)

7. Node 5: EndNode
   ├─ StoryUI.HandleNode() receives EndNode
   ├─ _runner.Next() called
   ├─ OnEnd event fires
   └─ StoryUI.HandleEnd() → Debug.Log("스토리 종료")
```

## Key Design Patterns

### 1. **Polymorphic Node Serialization**
- Newtonsoft.Json with `TypeNameHandling.Auto`
- Each node type is a distinct class inheriting from StoryNode
- JSON includes `"$type": "DialogueNode"` for deserialization

### 2. **Event-Driven UI**
- StoryRunner emits events; UI passively observes
- UI never calls StoryRunner methods except Next() and Choose()
- Complete decoupling allows easy UI replacement

### 3. **Scoped Variables**
- Session variables (reset each chapter)
- Persistent variables (survive chapter transitions)
- Dot notation for nested access: `"affinity.alice"`, `"flags.has_key"`

### 4. **Repository Abstraction**
- IStoryRepository interface decouples data loading
- Two implementations: JSON files, ScriptableObjects
- Easy to add more (databases, remote APIs, etc.)

### 5. **Safe Expression Evaluation**
- Intentionally limited DSL
- No arbitrary code execution
- Type-aware parsing and comparison

### 6. **Conditional UI Elements**
- Condition.Evaluate() checks if choice should be enabled
- UI shows disabled choices (grayed out) when conditions fail
- No hidden branching logic in UI layer

## Save/Load Architecture (Planned)

Based on Todo.md, future save system will:
```csharp
// Save format per slot
{
    "chapterId": "CH1",
    "currentNodeId": 3,
    "sessionVars": { ... },      // GameState.SessionVars.Snapshot()
    "persistentVars": { ... }    // GameState.PersistentVars.Snapshot()
}

// End of chapter
SessionVars.Clear();  // Reset temp data
// PersistentVars persists for next chapter (New Game+ loop)
```

## Important Unity-Specific Considerations

### 1. **TextMesh Pro Integration**
- UI components use `TMP_Text` (not `Text`)
- Located in: Assets/TextMesh Pro/
- StoryUI and DialogueLineWidget both use TMP_Text

### 2. **Resources Folder Structure**
```
Assets/Resources/
├── Portraits/
│   ├── alice.png
│   └── bob.png
├── Backgrounds/
│   ├── scene_1.png
│   └── scene_2.png
└── Story/
    └── (ScriptableObjects for SO repository)
```

### 3. **StreamingAssets for JSON**
```
Assets/StreamingAssets/
└── Story/
    ├── CH1.json
    ├── CH2.json
    └── CH3.json
```

### 4. **SerializeReference**
- StoryChapterSO uses `[SerializeReference]` on List<StoryNode>
- Allows Unity inspector to display polymorphic types
- Requires proper ISerializationCallbackReceiver for complex types

### 5. **Async Asset Loading**
- Prepared for UniTask + Addressables
- IAssetResolver interface ready for implementation
- Current code uses synchronous Resources.Load()

### 6. **Project Settings**
- Product Name: Roguelike-story
- Default Screen: 1920x1080
- TextMesh Pro resources already imported

## Dependencies

### Core NuGet Packages
- **Newtonsoft.Json 13.0.3** - JSON serialization with polymorphic support
- **UniTask 2.5.10** - Async/await for Unity (prepared for IAssetResolver)
- **R3 1.3.0** - Reactive Extensions (future UI enhancement)
- **System packages** - Async utilities, threading, etc.

### Unity Packages
- TextMesh Pro (UI text rendering)
- 2D Tilemap Extras (optional, roguelike-specific)

## Common Development Tasks

### 1. **Adding a New Story Chapter**

Option A - Using ScriptableObject (Editor-friendly):
```
Right-click in Project → Create → Story → Chapter
Name it "CH2"
Configure nodes in inspector
```

Option B - Using JSON:
```
Create Assets/StreamingAssets/Story/CH2.json
Manually write node graph as JSON
```

### 2. **Using Variables in Story**

```csharp
// In StoryJson or SO:
SetVariableNode {
    varName: "session.affinity",
    op: "add",
    value: "10"
}

// In condition:
Condition {
    varName: "session.affinity",
    op: ">=",
    value: "50"
}

// In dialogue text:
"Your affinity is now {session.affinity}"
```

### 3. **Adding Conditional Choices**

```csharp
Choice {
    text: "Apologize sincerely",
    conditions: [
        Condition { varName: "session.affinity", op: ">=", value: "30" }
    ],
    nextId: 10
}
```

### 4. **Implementing New Expression Evaluator**

Inherit from IExpressionEvaluator and implement:
- `Evaluate()` - Condition checking with custom operators
- `Interpolate()` - String substitution with custom syntax
- `Resolve()` - Variable resolution

## Known Limitations & TODOs

From Todo.md:
1. **Exception handling** - Many TODO comments for error cases (invalid node IDs, missing conditions)
2. **Save/Load system** - Interface defined but not implemented
3. **Node effects** - "Todo: 노드 별 동작" in MoveTo() suggests animation/audio hooks needed
4. **Validation tools** - No pre-build validation for undefined references, cycles, etc.
5. **Localization** - Not yet implemented
6. **Addressables** - Prepared but not implemented
7. **Performance** - No optimization for large story graphs yet

## Recommended Extensions

1. **Editor Validation Tool**
   - Detect undefined node references
   - Report unused variables
   - Find isolated nodes
   - Validate image keys

2. **Story Preview Window**
   - Simulate story with fake GameState in editor
   - Toggle conditions for testing
   - Preview UI without running game

3. **Localization System**
   - TextId-based dialogue
   - Per-language JSON files
   - String table validation

4. **Node Effects System**
   - Animation triggers per node
   - Sound effect queues
   - Camera movement commands

5. **Better Error Handling**
   - Custom exceptions for story errors
   - Graceful fallbacks
   - Debug UI showing current state

## File Paths Summary

Core System:
- `/Users/yujm/Workspace/Roguelike/Roguelike-story/Assets/Scripts/Story/StoryRunner.cs` - Main state machine
- `/Users/yujm/Workspace/Roguelike/Roguelike-story/Assets/Scripts/Story/StoryGraph.cs` - Data structure
- `/Users/yujm/Workspace/Roguelike/Roguelike-story/Assets/Scripts/Data/GameState.cs` - Variable management

UI:
- `/Users/yujm/Workspace/Roguelike/Roguelike-story/Assets/Scripts/UI/StoryUI.cs` - Main UI controller
- `/Users/yujm/Workspace/Roguelike/Roguelike-story/Assets/Scripts/UI/DialogueLineWidget.cs` - Reusable dialogue widget

Data Models:
- `/Users/yujm/Workspace/Roguelike/Roguelike-story/Assets/Scripts/Data/StoryNode.cs` - Node types
- `/Users/yujm/Workspace/Roguelike/Roguelike-story/Assets/Scripts/Data/VarValue.cs` - Value type
- `/Users/yujm/Workspace/Roguelike/Roguelike-story/Assets/Scripts/Data/Condition.cs` - Condition structure

Repository & Loading:
- `/Users/yujm/Workspace/Roguelike/Roguelike-story/Assets/Scripts/Story/StoryRepository.cs` - Repository implementations
- `/Users/yujm/Workspace/Roguelike/Roguelike-story/Assets/Scripts/Story/StoryChapterSO.cs` - ScriptableObject editor
- `/Users/yujm/Workspace/Roguelike/Roguelike-story/Assets/Scripts/Story/StoryJson.cs` - Serialization

Expression Evaluation:
- `/Users/yujm/Workspace/Roguelike/Roguelike-story/Assets/Scripts/Story/IExpressionEvaluator.cs` - Interface
- `/Users/yujm/Workspace/Roguelike/Roguelike-story/Assets/Scripts/Story/SimpleExpressionEvaluator.cs` - Implementation

---

**Last Updated**: October 22, 2025
**Branch**: feature/story-data
**Current Status**: Core architecture complete, awaiting save/load, localization, and asset loading implementations
