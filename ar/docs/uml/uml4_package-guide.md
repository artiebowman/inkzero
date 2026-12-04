# Package diagram: guide

This is the plain-language companion to [uml4_package.png](uml4_package.png) (also .svg). Each package, and the folder layout behind it, is in [naming.md](../naming.md), under "Namespace and folder layout."

**What this shows:** the demo build of InkZero AR, split into packages. A package is a group of code with one job. In the code, each package is a folder and a namespace, such as `InkZero.GameData`. The page also shows the two packages planned for later, and the two outside packages the build uses.

## How to read the page

- **Boxes:**
  - A box with a tab is a **package**. The name is on the tab. A package drawn inside another is part of it.
  - A thick border marks GameData. Every other InkZero package uses it.
  - A dashed border, marked {Future}, is planned for later and isn't in this build.
  - A dashed gray box, marked «external», is outside InkZero AR: Meta's XR SDK and Unity's Input System.
  - A box with a folded corner is a **note**. A note explains what its dashed line touches. A note with no line is about the whole page. Each note starts with "#".
- **Marks:**
  - «enumeration» means a fixed list of allowed values.
  - Gray text says what the package does.
- **Arrows:** a dashed arrow means "uses" (UML calls this a dependency). The words beside it say how, often with the function that is called, like `BuildOverlayRows`.

## One trip through the packages

1. When the app opens, **Perception** loads the board states and fills GameData.
2. On each button press, Perception reads the button through Unity's Input System and turns the press into a command word.
3. For a state word, Perception has GameData show another board state. For a condition word, Perception has the Overlay switch the condition.
4. Perception has the **Engine** build the overlay rows. The Engine reads GameData.
5. Perception reads the five counts from GameData and has the **Overlay** draw the rows and counts. The Overlay uses `OverlayRow`, `OverlayPlacement`, `MatPosition`, `GameCounts`, `CardZone`, `CardType` and `Card` from GameData.
6. For a reset, a nudge, a panel slide, turn, scale or reset, or the guides switch, Perception calls the Overlay directly. A reset clears the drawing. During a pin, the right trigger's "add corner" goes from Perception to the Overlay's `CornerCollector`. After the fourth corner, or after a nudge or a panel change, the Overlay redraws from the rows and counts it kept.

## The packages, in plain words

- **Perception:** sense. Perception turns what is on the table into a board state.
  - **BoardStates:** what the demo uses now. `BoardStateLoader` reads the board-state file, and `LaptopController` takes the operator's button presses. Together they stand in for a camera. The laptop port, `ConnectLaptop`, is a stub.
  - **Recognition** *(future)*: a camera would do the same job, with no file.
- **GameData:** the data every other package uses: `GameState`; `Card`, `BoardState`, `MatPosition`, `OverlayRow` and `GameCounts`; and the enumerations `CardZone`, `MatArea`, `CardType` and `OverlayPlacement`.
- **Engine:** think. The Engine works out the pips and the draw chance from what was seen.
  - **Counting:** what the demo uses now. `CountingEngine` counts what was seen and divides.
  - **MachineLearning** *(future)*: `MachineLearningEngine` would learn from data. The method isn't chosen yet.
- **Overlay:** act. `OverlayDrawer` draws the rows and counts in passthrough, in the four conditions: on the mat, the panel, the hybrid and no overlay. `CornerCollector` takes the operator's four corners, from the controller's tip or from a pinch, through Meta's XR SDK. `AppStatusText`, the status text, is the text box that follows the operator's head. `CountsStripView`, `OverlayRowView`, `PanelView` and `PanelRowView` sit on the counts strip, row, panel and panel row prefabs and fill in their text, pips and card images. The Overlay is the part this project studies.
- **Meta XR SDK** *(external)*: `OVRHand` says whether the operator's index finger is pinching, `OVRSkeleton` says where the fingertip is, and `RightControllerAnchor`, in Meta's camera rig, gives the right controller's place in the room.
- **Unity Input System** *(external)*: reads the keyboard and controller buttons for Perception.

## The notes

- Overlay doesn't use Perception, so the Overlay can't tell a board-state file from a live game. The buttons are read in Perception, and reach Overlay only through `OnLaptopCommand`.
- Dashed {Future} boxes are future swaps. Recognition would replace BoardStates, and MachineLearning would replace Counting.
- A package "uses" another when its code calls that package's code.
- Engine doesn't use Perception or Overlay. GameData uses no other package.
