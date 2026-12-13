# Class diagram: guide

This is the plain-language companion to the three class pages. Every name on them is defined in [naming.md](../naming.md).

- [uml2_class.png](uml2_class.png) (also .svg) is the overview: every class on one page.
- [uml2a_class_perception_gamedata.png](uml2a_class_perception_gamedata.png) is a close-up of Perception / BoardStates and GameData.
- [uml2b_class_engine_overlay.png](uml2b_class_engine_overlay.png) is a close-up of Engine / Counting and Overlay, with the four view scripts and Meta's hand and controller tracking.

The close-ups are cut along the package frames, so each class box stays whole and reads the same as on the overview.

**What this shows:** every class in the demo build of InkZero AR, grouped by the package (folder) it is in. The pages show what each class holds, what it can do, and which classes use each other.

## How to read a box

Every class box has three parts:

1. **The name at the top:** what the thing is.
2. **The middle:** what it holds. These are its fields.
3. **The bottom:** what it can do. These are its functions, and they end in `()`. Anything inside the parentheses is what the function is handed, like `LoadBoardState(boardStateNumber)`.

An empty part is normal. Some classes hold information and do nothing else.

A field written `name: Type` says what kind of value it holds. `List<Card>` is a list of cards. `Dictionary<string, List<CardZone>>` looks up a card by its name and gives back one `CardZone` per copy.

A field that starts with `_`, or sits under the gray "private:" line, is used inside its class. A function under the gray "private:" line is used inside its class too. Every other field and function is public. A class's constants are listed in gray. `isPinning {readOnly}` and `placement {readOnly}` are read-only properties: other classes can read them, and only `OverlayDrawer` changes them.

## How to read the pages

- **Boxes:**
  - A box with three parts is a class.
  - A thick border marks `GameState`. The other scripts read from it.
  - A light gray frame with a tab is a **package**. The four here are Perception / BoardStates, GameData, Engine / Counting and Overlay.
  - A dashed gray box is outside InkZero AR. Here the box is Meta's XR SDK: hand tracking and the controller's place in the room.
  - A box with a folded corner is a **note**. A note explains what its dashed line touches. A note with no line is about the whole page. Each note starts with "#".
- **Marks:**
  - «enumeration» above a name means a fixed list of allowed values. C# calls these enums.
  - «stub» in front of a function means the function writes a line to the log that says it isn't built, and does nothing else.
  - Gray text inside a box is a short explanation, not code.
  - `{readOnly}` after a field means a property other classes can read but not change.
- **Lines:**
  - A hollow diamond means "holds." The diamond sits on the class that does the holding. The numbers at each end say how many: `1` is one, `1..*` is one or more, `0..*` is any number, including none.
  - A solid line with an open head means a field of that type. `Card`'s `cardType` points at `CardType`.
  - A dashed arrow means "uses." The words beside it say how.
  - A small bump means one line crosses another without joining it.
  - On a close-up, a dashed arrow that runs to or from the page edge connects to a class on the other close-up. Its label names that class, as in "to OverlayDrawer, on uml2b".

## One update, in five steps

1. When the app opens, `BoardStateLoader` fills `GameState` from the board-state file and shows the first state.
2. The operator holds reset, then places the four corner markers with the controller's tip and the right trigger, or with a pinch. `CornerCollector` hands the four corners to `OverlayDrawer`'s `PinMat`, which anchors the mat.
3. The operator presses a button. `LaptopController`'s `Update`, the button reader, turns the press into a command word and runs `OnLaptopCommand`.
4. For a state or condition word, `OnLaptopCommand` changes `GameState` or the condition, then runs the refresh block, `RefreshOverlay`. `CountingEngine` builds the rows, and `RefreshOverlay` reads the five counts from `GameState`.
5. `OverlayDrawer` draws the rows and counts, and `OnLaptopCommand` sends one line to `AppStatusText`, the status text, such as "State 1, OnPanel". After the fourth corner, a nudge, or a panel slide, turn, scale or reset, `OverlayDrawer` redraws from the rows and counts it kept, with no refresh block.

## The classes, in plain words

**Perception / BoardStates** (overview and close-up A)
- **BoardStateLoader:** runs once, from its `Awake`, when the app opens. The loader checks its two links, reads the board-state file into `GameState`, shows the first board, and sends the card names and a summary line to the status text.
- **LaptopController:** reads the controller and keyboard buttons and acts on each press as a command word. Its `Start` checks its five links, runs `ConnectLaptop`, the laptop port stub, then finds each button's Input System action by its name and switches the action on. The 16 buttons are listed in `_buttonMap`. Its `Update` is the button reader. Reset, switch board and switch guides count after a hold of `_holdSeconds`. The four switch buttons make their word at the press: the condition, the board, the mat or the panel, and the lock. During a pin, the switch-condition button sends "add corner". When `_isSwitchedToPanel` is on, `Update` turns a reset, slide or turn word into its panel word, such as "slide panel left". When `_areButtonsLocked` is on, a reset, slide, turn or scale word stops in `Update`, and the status text shows "Buttons locked.". `OnLaptopCommand` acts on fourteen kinds of command word. After a board or condition word, `RefreshOverlay` redraws, and `OnLaptopCommand` sends the status text one line that says which board and condition are showing. With no boards loaded, `RefreshOverlay` writes a log line and stops before `DrawOverlay`. "add corner" goes to `CornerCollector`'s `AddCornerFromController`, the line from Perception into `CornerCollector`.

**GameData** (overview and close-up A)
- **GameState:** the board shown. `GameState` holds every board from the file and which one is shown. `positionOnMat` has one slot per copy, in the same order as `cardZones`, and the slot is empty for a copy off the mat. `unknownCardPositions` holds one `MatPosition` for each face-down card nobody can name. No other class changes its game data.
- **BoardState:** the table at one moment, with the same fields as the board shown, `unknownCardPositions` included. The file holds two: the tournament board, from a recorded game, and a made-up test board.
- **Card:** one line of the opponent's deck list: its name, its copies in the deck, its type and its ink cost.
- **MatPosition:** one marked place on the printed mat, such as play-3. Its two numbers are the top-left corner of its outline, in mm from the sheet's trim corner. The two numbers are a `Vector2`. All of a position's fields come from the 20 `position` lines at the top of the board-state file.
- **OverlayRow:** everything drawn for one card: its pips, its next-draw chance, and where any copies in play sit.
- **GameCounts:** the five counts handed to `DrawOverlay`: hand, inkwell, deck, discard and lore. `GameCounts` is one set of five, not a list. Each count is an `int`.
- **CardZone, MatArea, CardType and OverlayPlacement** *(enumerations)*: where a copy went, the four regions of the mat, the five card types, and the four conditions.

**Engine / Counting** (overview and close-up B)
- **CountingEngine:** turns `GameState` into one `OverlayRow` per card, by counting. `CountingEngine` holds no fields.

**Overlay** (overview and close-up B)
- **OverlayDrawer:** draws the overlay for each condition, anchored to the mat. Its `Start` checks its two links, its seven prefab slots, its six pip icons and its two thumbnail settings, then writes the SETTINGS line. Its 32 Inspector settings, plus one editor-only slot, are summed up by header in gray, to keep the box readable. `DrawCountsStrip` and `DrawRowInFrontOfCard` each make one object from its prefab, and `LayOnMat` lays that object on the mat. `DrawPanel` makes the panel, stands the panel beside the mat with `StandBesideMat`, and fills the panel with a heading for each card type and a row for each card. `FindThumbnail` finds each card's image in the thumbnail folder. `SlidePanel`, `TurnPanel`, `ScalePanel` and `ResetPanel` change the panel's place, angle and size, kept in four private fields, and redraw. `SwitchGuides` hides or shows the corner spheres, the marker marks and the status text. The private fields are listed by name: the mat frame, the kept rows and counts, what was drawn last, the corners taken, the press counts, the pin count and the panel's slide, turn and scale. Each function gets a line, including `PinMatInEditor`, which runs in the editor and is left out of the headset build.
- **CornerCollector:** takes the four corners after a reset. Its `Start` checks its five links, makes the tip sphere and writes the CORNER SETTINGS line. Its `Update` stops while a link is empty or `isPinning` is no. `Update` reads Meta's `OVRHand` and `OVRSkeleton` and takes one corner per pinch. `AddCornerFromController` takes one corner at the controller's tip, the point `FindControllerTip` gives back from `_pinController` and `_controllerTipOffsetMillimeters`. `LateUpdate` keeps the tip sphere at that point during a pin. After the fourth corner, `AddCorner` hands the four corners to `PinMat`.
- **CountsStripView:** sits on the counts strip prefab. Its `ShowCounts` writes each of the five counts with its label first, such as "hand: 4".
- **PanelView:** sits on the panel prefab. Its `ShowCounts` writes the five counts at the top of the panel, each number alone, with lore in front of its small gray label. `rowColumn` is the part of the panel where `DrawPanel` stacks the headings and rows.
- **PanelRowView:** sits on the panel row prefab. Its `ShowPanelRow` runs `ShowRow` on the `OverlayRowView` on the same prefab, then writes the card's name and its version, split at the first " - ". Its `ShowThumbnail` shows the card's image. With no image handed in, the row keeps its gray tile.
- **OverlayRowView:** sits on the row prefab. Its `ShowRow` sets the background's opacity, writes the chance as a percent, or "no cards left to draw", and shows one pip icon per copy.
- **AppStatusText:** the status text, the text box that follows the operator's head. Its `ShowStatusLine` takes a line and shows it, and drops the oldest line past `_maximumLines`. `HideStatusText` and `ShowStatusText` switch the text box off and on. Lines sent while the text box is hidden still add.

## The notes

- `GameState` holds the board shown. During play, no other class changes its game data.
- `InPlay` gets a pip, and in `OnMat` and `Hybrid` its row is also drawn in front of the card.
- `PinMat` takes the four corner markers, each centered 15 mm in from both edges. `PinMat` runs only after `ResetMatCorners`, the first time included, and accepts every set of four corners for now. A wrong corner order shows in the three distances or in where mark 1 lands. `gameCounts`, a `GameCounts`, is the five counts, read from `GameState` by `RefreshOverlay`.
- The `OverlayRow.card` link is left off to keep the page readable.
- `Awake`, `Start`, `Update` and `LateUpdate` are drawn as functions. Unity runs them.
- A private field starts with `_` or sits under the gray private: line, and a private function sits under the gray private: line. Every other field and function is public. Each class's constants are in gray.
- `CornerPinMat` and `DownloadThumbnails`, in `OverlayDrawer`, and `SnapCornersToMarkers`, in `CornerCollector`, are stubs. Nothing runs them in this build. A laptop listener behind `ConnectLaptop` is planned and isn't in the scripts.
- Each close-up has a note that says which part of the overview it shows, and where the rest is.
