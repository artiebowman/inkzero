# InkZero AR: Names

This file covers the demo build.

Artie chose every name below on Oct 17, 2026, and updated them on Nov 6 to match the final proposal, on Nov 7 after his review, on Nov 28 after the demo design was revised, and on Nov 30, when the last open names were picked. This file is the source of truth for names. The diagrams and the code follow it, and names go here first, apart from a few local values and inputs, such as `deckSize`, that are still to be listed. On Dec 2, Artie named the four helpers and the three constants. Later on Dec 2, Artie added the names for drawing the rows and the counts strip, and at the C5 review Artie picked the last ones.

## Naming rules (reuse on the next project)

1. **Classes and functions start with a capital** (`BoardStateLoader`, `LoadBoardStates()`). **Fields start lowercase** (`handCount`). Classes and functions follow Microsoft's C# naming page. Lowercase fields are this project's choice, likely closer to Unity's own scripting API, whose members are written that way (`Transform.position`, `Transform.childCount`; https://docs.unity3d.com/6000.2/Documentation/ScriptReference/Transform.html). Microsoft's naming page and Unity's style tips both use PascalCase for public fields (https://learn.microsoft.com/dotnet/csharp/fundamentals/coding-style/identifier-names and https://unity.com/how-to/naming-and-code-style-tips-c-scripting-unity).
2. **Private fields get a leading underscore** (`_boardStateFile`). Microsoft's .NET style; marks "mine, internal."
3. **Everything is in a namespace**: `InkZero.<Package>`. Hover in the editor and it should say `InkZero.GameData.GameState` vs `UnityEngine.Transform`. That is how to tell InkZero's names from Unity's.
4. **A name says what the thing does**, not how hard it was (`Counting`, not `Simple`) and not what it will become.
5. **Name the package for its job; nest the stand-in inside it** (`Perception/BoardStates` now, `Perception/Recognition` later).
6. **A class carries its folder's name when it is that folder's main thing** (`BoardStateLoader`, `CountingEngine`, `OverlayDrawer`).
7. **No shortening** (`MachineLearning`, not `ML`; `cardCopy`, never bare `copy`).
8. **Collision checks, every name**: Unity/C# words (`Input`, `Renderer`, `Scene`, `Script`, `Display`, `Model`), Meta words (`Link`), ML words (`Model`), and the **Lorcana rulebook**. A rulebook word is allowed only when it means the same thing the rules mean (`zone`, `turn`, `deck`, `draw`, `inkwell` yes; `move`, `location`, `card state` no).
9. **One word, one meaning**: zone = where a card is by the rules; area = a region of the mat; position = one place in an area; counts = tallies; the percentage is the only statistic.
10. **Functions that run when something happens start with `On`** (`OnLaptopCommand`). Unity convention.
11. **One verb per pipeline stage**: load → step → build → draw (`LoadBoardStates`, `NextBoardState`, `BuildOverlayRows`, `DrawOverlay`).
12. **Type singular, list plural** (`BoardState` / `boardStates`, `OverlayRow` / `overlayRows`).
13. **Reading a function call**: `DrawOverlay(overlayRows, gameCounts)` is two separate inputs handed over, not one (x, y) point. The parentheses list deliveries; they do not pair the inputs together.

&#32;

---

## Namespace and folder layout

```
InkZero/
  Perception/          sense: turn what is on the table into a board state
    BoardStates/         demo stand-in: board states from a file, picked with buttons (the laptop port is a stub)
    Recognition/         future: camera does the same job
  GameData/            the data every other package uses
  Engine/              think: estimate what is hidden
    Counting/            now: count what was seen, divide
    MachineLearning/     future: learned from data, method not yet chosen
  Overlay/             act: draw rows and counts in passthrough
```

&#32;

---

## Perception / BoardStates

**`BoardStateLoader`**: runs once, from its `Awake`, when the app opens; checks its two links, reads the board-state file and fills `GameState`.
- `MatPositionCount`: a private constant, 20: the number of printed positions on the mat. `LoadBoardStates` checks the `position` lines against `MatPositionCount`. Like `MaximumPipsPerCard`, the three loader constants start with a capital and take no leading underscore. The name says what the constant counts, as `handCount` does for cards.
- `MaximumCopiesPerCard`: a private constant, 4: the most copies of one card a deck can hold. A loader check uses `MaximumCopiesPerCard`. The name pairs with `MaximumPipsPerCard`.
- `MinimumDeckSize`: a private constant, 60: the fewest cards a legal deck has. A loader check uses `MinimumDeckSize`. The name pairs with the deck size (`deckSize`) it limits.
- `_boardStateFile: TextAsset`: the board-state file inside the build. `ar/board_states/` is the source copy; it is copied into `ar/InkZeroAR/Assets/BoardStates/` before a build and read as a `TextAsset` (not StreamingAssets).
- `_gameState`: the Inspector link to `GameState`, so the loader has a `GameState` to hand to `LoadBoardStates`.
- `_appStatusText`: the Inspector link to `AppStatusText`, so the loader can show the card names it reads and one summary line. If the link is empty, the loader skips those lines.
- `LoadBoardStates(gameState)`: reads the board states from the board-state file into the `GameState` it is handed: each state's deck list, mat positions, card zones, hand and lore counts.
- `ReadBoardStateBlock(block, matPositions, notes, cardLineCount)`: a private helper. It turns one block of lines from the board-state file into a `BoardState`. `LoadBoardStates` runs `ReadBoardStateBlock` for each block. The name uses "read", the word used for the file, and "block" for the lines from one `state` line to the next.
- `CheckBoardState(boardState, notes)`: a private helper. It runs the loader checks on one `BoardState` and writes one log line, with the state's number, for each check that fails. `LoadBoardStates` runs `CheckBoardState` after each block is read. The name uses "check", the word used for these tests.

**`LaptopController`**: reads the controller and keyboard buttons and acts on each press as a command word, with `Start`, `Update`, `OnLaptopCommand` and `RefreshOverlay`; takes command words from the buttons now, and from the laptop port if it's ever built. The buttons send the same words the laptop would have sent. `Start` checks its four links, runs `ConnectLaptop`, the laptop port stub, finds each button's action by its name, and switches each one on.
- `_gameState`, `_countingEngine`, `_overlayDrawer`, `_appStatusText`: its four Inspector links, to `GameState`, `CountingEngine`, `OverlayDrawer` and `AppStatusText`.
- "Buttons": the Inspector header for its button settings. It holds `_holdSeconds`.
- `_holdSeconds`: how long the reset and switch-state buttons must be held before their word is sent. Start at about 1 second (an estimate to tune).
- `_buttonMap`: private; the button map, one `MapButton` for each button. `Update` goes through it every frame. The name keeps "map" and isn't a plural, since "the button map" is the project's term for this list.
- `MapButton`: a private class inside `LaptopController`, one button on the button map. It holds `actionName` (the name of the button's Input System action), `key` (its keyboard key), `commandWord` (the word it sends) and `isHold` (whether it must be held for `_holdSeconds`). `Start` fills `action`, the action found by that name. For a hold button it also keeps `isDownLastFrame` (whether it was down last frame), `timeWentDown` (when it went down) and `isWordSent` (whether its word has gone for this hold). Its fields take no leading underscore, since `LaptopController` reads them from outside `MapButton`.
- `_laptopListener: TcpListener`: the USB connection to the laptop. Not built: `ConnectLaptop` stands in its place, and the field keeps its name for later.
- `ConnectLaptop()`: the laptop port stub. It writes `LaptopController: ConnectLaptop isn't built for the demo.` to the log. It stands where the USB laptop port would go: a `TcpListener` on localhost, with adb forwarding the port over the USB cable (not Quest Link), and a thread-safe queue handing each command to Unity's `Update`. If it's ever built, Player Settings needs Internet Access = Require.
- `OnLaptopCommand(command)`: runs for each command word, from the button reader now (or the laptop port later): "reset" (`ResetMatCorners()`), the eight nudge words (slide left, slide right, slide away, slide closer, slide up, slide down, turn clockwise, turn counterclockwise), the four placement words, load N, next and previous (six kinds). Next and previous have no button; a test on the Mac sends them. The switch-condition and switch-state buttons send a placement word and a load word (see `Update`, below). The four placement words are "placement OnMat", "placement OnPanel", "placement Hybrid" and "placement None", and the load word is "load N", such as "load 0" or "load 1". A word that's empty, isn't one of the six kinds, or has a bad value (a "load" with no whole number, a placement word that isn't one of the four conditions, or a nudge word whose direction isn't one of the eight) fails the guard: one log line, nothing else. After a state or condition word it runs `RefreshOverlay` and sends one line to the status text, such as "State 1, OnPanel" (with no board states, "No states loaded."). After a reset it stops. A nudge word tells `OverlayDrawer` to run `NudgeMat` with that direction, then stops, like the reset, and `RefreshOverlay` doesn't run. It's built in full, not as a stub, so a test on the Mac can send it words.
- `RefreshOverlay()`: refreshes the overlay after the board state or the condition changes. It builds the rows (`BuildOverlayRows(gameState)`), reads the five counts from `GameState`, and has `OverlayDrawer` draw both (`DrawOverlay(overlayRows, gameCounts)`). If no board states are loaded, it writes a white log line and stops before the draw. Shared by every command that changes the state or the condition. It's here, in Perception, so Overlay never uses Perception.
- `Update`: the button reader. It reads the controller and keyboard buttons and sends each one's command word to `OnLaptopCommand`. The reset and switch-state buttons count once they've been held for `_holdSeconds`, once per hold; the rest count on the press. It finds the two switch buttons by their action names, `SwitchCondition` and `SwitchBoardState`. For switch condition, it reads `OverlayDrawer`'s current condition (`placement`), picks the next one (`nextPlacement`) in the order `OnMat`, `OnPanel`, `Hybrid`, `None`, then back to `OnMat`, and sends that placement word. For switch state, it reads `GameState`'s `boardStateNumber` and sends "load 0" or "load 1", whichever isn't shown. It's here, in Perception. Whether it moves into its own script is still open. On the keyboard, V is switch condition and B, held, is switch state. Which controller button does what is still being decided.
- `ResetMatCorners`, `SwitchBoardState`, `SwitchCondition`, `SlideLeft`, `SlideRight`, `SlideAway`, `SlideCloser`, `SlideUp`, `SlideDown`, `TurnClockwise` and `TurnCounterclockwise`: the project-wide Input System actions the button reader finds by name with `InputSystem.actions.FindAction`. The eight slide and turn actions are one per nudge direction, and each reads the same as the command word it sends. The reset action has the same name as the function it ends up running, `ResetMatCorners()`. The two don't clash, since one is a name in the actions asset and the other is a function. If a command word changes, its action name changes with it.
- `slide up`, `slide down`: two of the nudge command words. `slide up` moves the mat's origin straight up by `_slideStepMillimeters`, and `slide down` moves it straight down. They count as slide presses, like the other four slide words.
- `SlideUp`, `SlideDown`: the Input System actions for those two words, named the same as the words they send. On the keyboard, W is slide up and S is slide down.

&#32;

---

## Perception / Recognition (future, empty)
The camera version of `Perception/BoardStates`: video in, a board state out. It would replace `BoardStateLoader` and `LaptopController`; `GameState` and `OverlayDrawer` would not change.

&#32;

---

## GameData

**`GameState`**: the board state shown, as the player saw it. The only GameData class that changes during play. (The judge's word.)
- `boardStates`: the `BoardState`s from the file.
- `boardStateNumber`: which board state is shown. The calibration state is 0 and tournament state 1 is 1.
- `deckList`: the deck list of the board state shown, a list of `Card`. Copied from the current `BoardState` each time a state is shown, so a deck A state and a deck B state each bring their own list.
- `cardZones[cardName][cardCopy]`: a `CardZone` for each copy of each card, from the current board state. It and `positionOnMat` are Dictionaries keyed by `cardName`, so a lookup works from the name in the file.
- `positionOnMat[cardName][cardCopy]`: which `MatPosition` a copy sits in. One slot per copy, in the same order as `cardZones`, and empty for a copy off the mat.
- `unknownCardPositions`: the positions that hold an unknown card, from the current board state. One `MatPosition` for each face-down card nobody can name. Only the inkwell count and the deck count read it.
- `handCount`, `loreCount`: from the board state; the mat cannot tell you these.
- `inkwellCount`, `deckCount`, `discardCount`: counted from the board state.
- `LoadBoardState(boardStateNumber)`: shows a board state by its number. Showing a state copies its deck list, card zones, positions, unknown card positions, and hand and lore counts into `GameState`.
- `NextBoardState()`: shows the next board state; `boardStateNumber` + 1.
- `PreviousBoardState()`: shows the previous one; `boardStateNumber` − 1.
- `CopyAndCountBoardState(boardState)`: a private helper. It copies the fields from a board state into `GameState`, then counts `inkwellCount`, `deckCount` and `discardCount`. `LoadBoardState`, `NextBoardState` and `PreviousBoardState` each run `CopyAndCountBoardState`. The name lists its two jobs, as `DrawSpheresAndMarks` does.

**`BoardState`**: the state of the board at one moment. A tournament state is taken just before the opponent ends their turn. State 0 is a calibration state and doesn't follow that: it is made up, to check the counting code, and labeled as made up.
- `boardStateNumber`, `deckList` (the opponent's deck list, a list of `Card`), `cardZones[cardName][cardCopy]`, `positionOnMat[cardName][cardCopy]`, `unknownCardPositions`, `handCount`, `loreCount`.

**`Card`**: one line of the opponent's deck list. A card means its full name and version.
- `cardName`, `cardCopiesInDeck` (1 to 4), `cardType` (enum `CardType`: `Character`, `Action`, `Song`, `Item`, `Location`, in that order: Dreamborn's order, and the panel's. `Song` stays its own type, as Dreamborn and players sort it, though by the rules a song is a type of action (Comprehensive Rules 2.2.0, 5.4.4.1). `Action` is also the name of .NET's `System.Action` delegate, but inside `CardType` it's always written `CardType.Action`, so the two don't clash), `inkCost`.
- Design note: in the demo `cardCopiesInDeck` is known from the board-state file. In real use nobody hands you the list, so it is either the worst-case assumption (4) or an inference the engine makes. The field name stays true either way: how many copies the system believes are in the deck.

**`CardZone`** (enum: a fixed list of allowed values): the six places a copy of a card can be. Five are zones where a copy was last seen, and `Blank` is for a copy not seen yet. The rulebook's zones plus one.
- `Inkwell`, `Discard`, `Deck`, `Hand`, `InPlay`, `Blank` (the pip order in the proposal's Figure 7; the same order everywhere).
- These are the rulebook's physical zones (Comprehensive Rules 2.2.0, effective July 9, 2026, 7.2 to 7.6: https://files.disneylorcana.com/Comprehensive-Rules_2.2.0-EN.pdf) plus `Blank`. The sixth rulebook zone, the bag (7.7), is where triggered abilities wait; it is not a place on the mat and has no pip. `Hand` covers a card seen by a reveal or returned to hand from the table.
- All six are pips. `InPlay` = seen on the table; in `OnMat` and `Hybrid` its row is also drawn in front of the card. `Blank` = not seen yet: in the opponent's hand, in their deck, or placed face-down by an effect such as Boost. (A normal ink is revealed: Comprehensive Rules 2.2.0, 4.2.1.1, and Tournament Rules 5.5. Unknown cards on the table can come from effects that put a card straight into the inkwell without revealing it first (Comprehensive Rules 2.2.0, 4.2.3.2), and from Boost (8.4.1), which puts the top card of the deck face-down under another card.) An unknown card is written in the board-state file as `unknown`; it fills a position, stays in the unseen total, and moves no pip. A face-down card is not in play. An unknown card's position is kept in `unknownCardPositions`.

**`MatPosition`**: one marked place on the printed mat.
- `matPositionName`: printed on the mat and used in the board-state file: `play-3`, `inkwell-7`, `deck`, `discard`.
- `matArea`: which region of the mat: `InkwellArea`, `PlayArea`, `DeckArea`, `DiscardArea` (enum `MatArea`).
- `matPositionMillimeters`: across and down from the sheet's top-left corner, in mm, to the top-left corner of the position's outline, both as the owner sees it; only the eight play positions are squares (91 by 91 mm), and the inkwell positions, the deck and the discard are 66 by 91 mm; the corner markers are each centered 15 mm in from both edges, so the overlay subtracts 15 mm on each axis, in the mat-to-room helper only.

**`OverlayRow`**: everything drawn for one card.
- `card`, `pips` (one `CardZone` per copy), `nextDrawChance: float?` (empty when it can't be calculated; unseen copies ÷ unseen cards; unseen copies = `Blank` + `Deck` copies of that card; unseen cards = the deck, the unrevealed hand and any face-down card nobody can name), `matPositionsInPlay` (where to draw the row in front of copies on the table).

**`OverlayPlacement`** (enum): the four conditions, the ways the overlay is shown. It's in GameData, with the other data types; `OverlayDrawer` holds one value of it.
- `OnMat`, `OnPanel`, `Hybrid`, `None`. `None` is the no-overlay condition. The order is the order the switch-condition button steps through. `OverlayDrawer`'s `placement` starts at `None`, which isn't the first value.

**`GameCounts`**: the five counts handed to `DrawOverlay` as `gameCounts`: hand, inkwell, deck, discard and lore. It's in GameData, so Overlay never uses Perception.
- One set of five counts, not a list. The plural name matches the value `gameCounts`, an exception to rule 12.
- It's a small data class that holds five whole numbers: `handCount`, `inkwellCount`, `deckCount`, `discardCount` and `loreCount`, the same names as `GameState`'s counts.

&#32;

---

## Engine / Counting

**`CountingEngine`**: turns `GameState` into `OverlayRow`s by counting. It holds no fields.
- `BuildOverlayRows(gameState)`: builds the overlay rows for the board state shown, one `OverlayRow` per card in the deck list, sorted by card type, then ink cost, then the card's name. Deterministic: same `GameState` in, same rows out. The deck size (60 or more) is worked out inside it from `gameState.deckList`, as a local value, not a field. A card with no entry in `cardZones` gets no row, with a log line.
- `MaximumPipsPerCard`: the most pips a card can have, 4, written as a constant inside `BuildOverlayRows`, not a field, so `CountingEngine` still holds no fields.
- `ComparePanelOrder(firstRow, secondRow)`: a private helper. It compares two `OverlayRow`s for the sort in `BuildOverlayRows`: card type first, then ink cost, then the card's name. It gives back a number below zero when the first row comes first, and above zero when the second does. The name says the helper compares, as .NET's own comparison methods are named `Compare`.

&#32;

---

## Engine / MachineLearning (future, empty)
`MachineLearningEngine`: `GameState` → likely deck list and likely plays. Method chosen when it is built. It would replace `CountingEngine` alone.

&#32;

---

## Overlay

**`OverlayDrawer`**: draws the rows and the counts in passthrough, anchored to the mat. The contribution. Its `Start` checks its two links, its four prefab slots and its pip icons, and writes one SETTINGS line to the log, with the settings in force.
- `placement`: one `OverlayPlacement` value (the enum is in GameData): the current condition. The switch-condition button moves it on to the next condition. It starts at `None`. In C#, it's a read-only property, like `isPinning`: other scripts can read it, and only `SetOverlayPlacement` changes it. Since the first value of `OverlayPlacement` is `OnMat`, the script writes the start out.
- `_matCorners`: the four corner markers, at their average height. Private, since nothing outside `OverlayDrawer` reads it.
- `isPinning`: whether placing the corner markers has been started. It's a read-only property in C#, not a plain field, so the Inspector can't change it. Other scripts can read it, since the corner collector checks it every frame. Only `ResetMatCorners()` starts it, and only `PinMat` finishes it.
- `_keptOverlayRows`, `_keptGameCounts`: private; the last rows and the last counts it was given, kept so it can draw them again after the corner markers are placed, or after a nudge. `_keptOverlayRows` is a copy of the list. Both are empty until the first `DrawOverlay`.
- `_isMatAnchored`: private; whether the mat is anchored. `PinMat` sets it, `ResetMatCorners()` clears it, and `DrawOverlay`, `NudgeMat`, `TryConvertMatToRoom` and `DrawSpheresAndMarks` check it.
- `_matOrigin`, `_longEdgeDirection`, `_shortEdgeDirection`, `_roomUpDirection`: private; the mat's origin, which is marker 1, its two edge directions, and the room's straight up, which the mat uses as its up direction. The origin and the edge directions are worked out from the corners at their average height. The short edge is drawn square to the long edge. The nudge slides the origin and turns the edge directions.
- `MarkerInsetMillimeters`, `LongEdgeMillimeters`, `ShortEdgeMillimeters`, `DiagonalMillimeters`: constants, written into the script, not Inspector settings. Like `MaximumPipsPerCard`, they start with a capital and take no leading underscore. The inset is the 15 mm each marker center sits in from both edges of the sheet. The three lengths are the distances between the marker centers: 579.6 mm from marker 1 to 2 and 325.6 mm from 1 to 4, and 664.8 mm from 1 to 3, the diagonal, worked out from the other two. They share the edge words with `_longEdgeDirection` and `_shortEdgeDirection`: those are directions, these are lengths. `PinMat` shows the three lengths beside the measured distances. `DrawSpheresAndMarks` works out the four marker positions from the inset and the two edge lengths, and `TryConvertMatToRoom` takes the inset away.
- `SheetWidthMillimeters`: a constant, 609.6 mm, written into the script, not an Inspector setting. It's the width of the mat sheet, edge to edge. The counts strip is centered across it. Like `MarkerInsetMillimeters`, it starts with a capital and takes no leading underscore. The name says what it measures and its unit, as `LongEdgeMillimeters` does.
- `PipIconCount`: a constant, 6, one for each `CardZone`. `Start` and `DrawRowInFrontOfCard` check `_pipIcons` against it. Like `MaximumPipsPerCard`, it starts with a capital and takes no leading underscore.
- `_drawnObjects`: private; everything `DrawOverlay` drew last time (the rows, the counts strip and the panel), so it can be cleared. `DrawOverlay` and `ResetMatCorners()` clear it. The corner spheres and marker marks are in `_drawnSpheresAndMarks`.
- `_collectedCorners`: private; the four corners as the corner collector handed them over (as pinched), before their heights are averaged, for the corner spheres.
- `_drawnSpheresAndMarks`: private; the corner spheres and marker marks drawn last time, kept apart from everything else drawn.
- `_cornerCollector`, `_appStatusText`: its two Inspector links, to `CornerCollector` and `AppStatusText`. `ResetMatCorners()` uses both; `PinMat` and the nudge send lines to the status text.
- `ResetMatCorners()`: clears the corner markers and the drawing, marks the mat as not anchored, and waits for four pinches. A comment above it says it also waits. `OnLaptopCommand` runs it for the "reset" word, from the reset button; nothing runs it when the app opens.
- `PinMat(corners)`: takes the four corner markers, one near each corner of the sheet, each centered 15 mm in from both edges. Placed only after `ResetMatCorners()`, the first time included, so a stray pinch can't move the mat. It sets the four corners to their average height, draws the short edge square to the long edge, shows the three distances (1 to 2, 1 to 4, 1 to 3) on the status text, and refuses nothing for now. After the fourth marker, the overlay redraws on its own with the rows and counts `OverlayDrawer` was last given. Pinning is the gesture; anchoring is what it produces.
- `SetOverlayPlacement(newPlacement)`: switches between the four conditions: on the mat, the panel, the hybrid and none. `newPlacement` is the condition to switch to. It writes one CONDITION line to the log for each change, with the old condition, the new one and the time, such as `CONDITION changed from None to OnMat | at 12.3 seconds`. The log lines say "condition", not "placement".
- `DrawOverlay(overlayRows, gameCounts)`: each time it's called (through `RefreshOverlay` after a state or condition command, and from `OverlayDrawer`'s kept rows and counts after the fourth corner marker and after each nudge): draws the per-card rows and the five counts. `gameCounts` = hand, inkwell, deck, discard and lore, read from `GameState` by `RefreshOverlay` and handed over. Its type is `GameCounts`. They are shown in a different order: lore first, then hand, inkwell, discard and deck. Rows come from the engine, counts from `GameState`; they are drawn side by side, not derived from each other. It writes one DRAW line to the log for each draw, with the condition, the two row counts (`matRowCount` and `panelRowCount`) and the five counts, such as `DRAW for OnMat: 8 rows on the mat, 0 rows in the panel | counts: hand 4, inkwell 10, deck 32, discard 5, lore 12`.
- `DrawCountsStrip(gameCounts)`: private; draws the counts strip in front of the mat and fills it with the five counts. `DrawOverlay` runs it for `OnMat` and `Hybrid`. It runs `LayOnMat`.
- `DrawRowInFrontOfCard(overlayRow, matPosition)`: private; draws one row in front of one copy of a card in play, and gives back yes if the row was drawn. `DrawOverlay` runs it once for each copy in play. "In front of" means toward the player's seat. "Under" is kept for a face-down card under another card. It runs `LayOnMat`.
- `LayOnMat(drawnTransform, centerMillimeters, sizeMillimeters, tiltDegrees)`: private; moves, turns and sizes one drawn object so it lies on the mat, and gives back yes if it did. `DrawCountsStrip` and `DrawRowInFrontOfCard` both run it, so the rows and the strip lie and face the same way. It runs `TryConvertMatToRoom`. The name says "lay", not "place", since "placement" is the code word for the condition (rule 9). The four inputs are the object's transform (`drawnTransform`), its center on the mat in mm (`centerMillimeters`), its width and height in mm (`sizeMillimeters`) and its tilt in degrees (`tiltDegrees`).
- `isLaidOnMat`: a local in `DrawCountsStrip` and `DrawRowInFrontOfCard`; the yes or no that `LayOnMat` gave back. It starts with "is", like `isPinning`.
- `matRowCount`, `panelRowCount`: locals in `DrawOverlay`; how many rows were drawn on the mat, and how many in the panel, for the DRAW line. They count drawings, not cards, so a card with two copies in play counts twice on the mat. `panelRowCount` stays 0 until the panel is built.
- `TryConvertMatToRoom(matPointMillimeters)`: the mat-to-room helper. It turns a point on the mat, in mm from the sheet's top-left (trim) corner, into a point in the room. The only place the 15 mm inset is subtracted. It gives back yes and the room point, or no if the mat isn't anchored. `DrawSpheresAndMarks` runs it, and so does `LayOnMat`, which lays each row and the counts strip on the mat.
- `matPointMillimeters`: `TryConvertMatToRoom`'s input, a point on the mat in millimeters across and down from the sheet's top-left (trim) corner.
- `roomPoint`: `TryConvertMatToRoom`'s output, one point in the room, in meters, handed back through `out` along with the yes or no. With a no, it is `Vector3.zero`. `DrawSpheresAndMarks` runs the helper once for each of the four marker positions, and after a yes, places a marker mark at that room point.
- `AverageCornerHeights(corners)`: gives back the four pinched corners at their average height, and how far each one sat above or below that average, before `PinMat` works out the directions.
- `cornersAtAverageHeight`, `heightOffsetsMillimeters`: what `AverageCornerHeights` gives back. `cornersAtAverageHeight` is a new list of the four corners, each moved straight up or down to their average height. `PinMat` measures the "after" distances on them, stores them in `_matCorners`, and works out the origin and the edge directions from them. `heightOffsetsMillimeters` is how far each corner sat above or below that average, in mm, for the CORNERS log line. `AverageCornerHeights` hands it back through `out`, a second value given back along with the list.
- `NudgeMat(direction)`: the eight nudge moves: slide left, slide right, slide away and slide closer along the mat's own edges, slide up and slide down along the room's straight up, and turn either way about the straight-up line through marker 1. One function with a direction input. Its settings, actions and command words use **slide** and **turn**, not "move," which is a rulebook word (rule 8). Here "turn" means turning the mat, never a player's turn.
- `_slideStepMillimeters`, `_turnStepDegrees`: the two nudge settings, starting at 1 mm and about 0.1 degree.
- `_slidePressCount`, `_turnPressCount`: private; how many slide presses and turn presses since the last `ResetMatCorners()`.
- `_rowBackgroundOpacity`: the solid background behind each row, from 0 to 1, starting at 1, solid.
- `_overlayRowPrefab`, `_pipIcons`, `_countsStripPrefab`, `_panelPrefab`, `_thumbnailFolder`, `_thumbnailPlaceholder`: its other "Looks" settings: the row prefab, the six pip icons (one per `CardZone`), the counts strip's prefab, the panel's prefab, the card images built into the headset build, and the plain tile shown when an image is missing. All of the app's prefabs are kept in `Assets/Prefabs`: the row, counts strip and panel prefabs here, and the corner sphere and marker mark prefabs. `_overlayRowPrefab` takes an `OverlayRowView` and `_countsStripPrefab` takes a `CountsStripView`, so Unity won't take a prefab that lacks its script. The panel and thumbnail settings are added when the panel is built.
- Its "Layout" settings: `_rowGapMillimeters`, how far in front of a card a row sits; `_playPositionSizeMillimeters`, 91 by 91 mm, for centering a row across its position; `_rowSizeMillimeters` and `_rowTiltDegrees`, each row's width, height and tilt toward the player's seat; `_countsStripSizeMillimeters`, `_countsStripGapMillimeters` and `_countsStripTiltDegrees`, the strip's size, how far in front of the mat it sits and its own tilt, separate from the rows' tilt; `_drawLiftMillimeters`, how far the rows and the strip are drawn above the mat, 1 mm to start, so they don't flicker against the mat image; `_panelSizeMillimeters` and `_panelOffsetMillimeters`, the panel's size and where it sits beside the mat; `_markerSpacingToleranceMillimeters`, how far off the marker spacings can be before the corners are refused, not used yet. `DrawOverlay` and its helpers should read all but the panel ones and the last, and the SETTINGS line prints the row, gap, tilt, strip and lift ones. The panel ones join the line when the panel is built.
- `DrawSpheresAndMarks()`: draws the corner spheres and the marker marks. `PinMat` and the nudge run it. Corner spheres stay where each pinch was recorded; marker marks sit at the four marker positions and move with the nudge.
- `_markOneColor`: a color setting on `OverlayDrawer`, under the "Corner spheres and marker marks" header. Marker mark 1 is drawn in this color, so it looks different from marks 2, 3 and 4. It starts blue.
- `_cornerSpherePrefab`, `_markerMarkPrefab`, `_sphereAndMarkSizeMillimeters`: the "Corner spheres and marker marks" settings: two prefabs that look different, so the two can't be mixed up, with marker mark 1 changed to look different from marks 2, 3 and 4, and their size, starting at 4 mm across (an estimate).
- `_pinCount`: private; how many times the mat has been pinned since the app opened, for the CORNERS log line. Not "placement," since that's the code word for the condition (rule 9).
- `_showSpheresAndMarks`: the setting that shows or hides the corner spheres and marker marks, on or off, starting on. The setting is there so the stills and video for the write-up can be taken with the spheres and marks hidden. It starts with "show", not "is", so it reads like the label on a checkbox.
- `CornerPinMat()`: a stub. It would place each `MatPosition` from all four corners at their average height, so marker 3 is pinned too. `DownloadThumbnails()`: a stub. It would fetch each card's image from Lorcast by card name while the app runs, and keep it on the headset. Both log "not built", and nothing runs them.
- `PinMatInEditor()`: the editor corner hook. Editor only: runs `ResetMatCorners()`, then hands `PinMat` the positions of four objects placed by hand on the mat photo's corner markers, in order 1 to 4. The photo must be at true size (1 Unity unit = 1 m). It runs from a right-click menu item on the `OverlayDrawer` component ("Pin Mat In Editor"), in Play mode. Outside Play mode, it writes a message to the log and stops.
- `_editorCorners`: the four objects placed by hand on the mat photo's corner markers, in order 1 to 4, under an "Editor test" header in the Inspector. They exist in the editor only, inside `#if UNITY_EDITOR`, and `PinMatInEditor` reads them. With fewer than four set, `PinMatInEditor` writes a message to the log and stops. The name says what the objects stand in for, and it's plural, since it's a list of four (rule 12).

**`CornerCollector`**: detects pinches after `ResetMatCorners()` and hands four corners to `PinMat`, from its `Update`. Its `Start` checks its four links and writes one CORNER SETTINGS line to the log, with its two settings. It reads Meta's `OVRHand` (is it pinching) and `OVRSkeleton` (the index tip bone), and records the tip averaged over the moment just before the pinch is detected. It's in Overlay.
- `IndexTipBoneId`: a constant, written into the script, not an Inspector setting. It holds `XRHand_IndexTip`, the Id name of the index tip bone in Meta's OpenXR hand skeleton. The OVR hand skeleton uses the same Id numbers for different bones, so `Update` first checks that the skeleton is the OpenXR one. If it isn't, `Update` writes one line to the log and switches the corner collector off. The name ends in Id since it holds the bone's Id, not the bone. Like `MaximumPipsPerCard`, it starts with a capital and takes no leading underscore.
- `_overlayDrawer`, `_appStatusText`: its Inspector links to `OverlayDrawer` and `AppStatusText`.
- `_pinchHand`, `_pinchHandSkeleton`: its Inspector links to Meta's `OVRHand` and `OVRSkeleton` for the pinching hand.
- `_samePointDistanceMillimeters`: a pinch this close to a corner already taken for the same pin is ignored, and the status text keeps asking for the same marker. Starting value 50 mm, an estimate.
- `_fingertipAveragingSeconds`: how far back to average the fingertip before a pinch is detected, starting at 0.2 seconds, an estimate.
- `_cornersSoFar`, `_recentFingertipPoints`, `_isPinchReleased`: private; the corners taken so far for this pin (zero to three), the recent index-tip points with the time each was read, and whether the pinch has been let go since the last corner.
- `AddCorner(point)`: `Update` hands it each averaged pinch point; it ignores one within the same-point distance of a corner already taken, and after the fourth corner tells `OverlayDrawer` to run `PinMat`. `ClearCorners()`: drops the corners taken and the recent tip points, and marks the pinch not let go; `ResetMatCorners()` runs it.
- `AddCornerFromController()`: a stub. It would take each corner from the controller's tip instead of a pinch. `SnapCornersToMarkers()`: a stub. It would find the printed corner markers in the camera view and snap each corner onto its printed marker. Both log "not built", and nothing runs them.

**`AppStatusText`**: the status text, the text panel that follows the player's head, low and off to the side. One job: take a line and show it. It's in Overlay; Perception scripts may send it lines, since Perception uses Overlay.
- `_textComponent`: its Inspector link to the text component on the canvas.
- `_maximumLines`: how many lines it keeps, starting at 6 (an estimate).
- `_linesShown`: private; the lines shown now.
- `ShowStatusLine(line)`: its one function: adds a line at the bottom and drops the oldest past `_maximumLines`. `ResetMatCorners()`, `PinMat`, the nudge, the corner collector, `BoardStateLoader` and `LaptopController` send it lines, and so does a test script, `AppStatusTextTest`.

**`OverlayRowView`**: sits on the row prefab and fills one row from one `OverlayRow`: the background's opacity, the chance text and the pips. `OverlayDrawer` runs it once for each row drawn. It's in Overlay. The name keeps `OverlayRow`, the data it shows, and adds "View" for the script that shows one.
- `ShowRow(overlayRow, pipIcons, backgroundOpacity)`: its one function; fills the row from one `OverlayRow`, the six pip icons and the background opacity. `DrawRowInFrontOfCard` runs it once for each row drawn.
- `_background`, `_chanceText`, `_pipSlots`: its three links; the background image, the chance text (a TextMeshPro text) and the four pip slots, one for each copy a card can have, at most four.
- `NoCardsLeftText`: a private constant, the words a row shows when the chance is empty, "no cards left to draw".

**`CountsStripView`**: sits on the counts strip prefab and fills its five count texts from `GameCounts`. `OverlayDrawer` runs it once for each strip drawn. It's in Overlay. The name keeps "counts strip", the project's term, and adds "View" as `OverlayRowView` does.
- `ShowCounts(gameCounts)`: its one function; writes each count with its label first, such as "hand: 5". `DrawCountsStrip` runs it once for each strip drawn.
- `_loreText`, `_handText`, `_inkwellText`, `_discardText`, `_deckText`: its five links; one text for each count, in the order the strip shows them. "Opponent" and the divider are part of the prefab and don't change.

&#32;

---

## Words that are NOT class names, used in prose
- **board state**: the state of the board at one moment, taken from a recorded game. In code it is `BoardState`. ("Scene" is no longer used; it collides with Unity's `Scene`.)
- **overlay**: rows plus counts, whichever condition.
- **status text**: the text panel that follows the player's head. In code it is `AppStatusText`. A line on it is a status line (`ShowStatusLine`). ("Readout" is no longer used.)
- **corner collector**: the script that takes the four corners for `PinMat`. In code it is `CornerCollector`.
- **RefreshOverlay**: the function that redraws the overlay after a state or condition word. It is a function, not a class.
- **button reader**: the part of `LaptopController` that reads the buttons and sends command words. In code it is `LaptopController`'s `Update`.
- **pin**: one round of four corner pinches, started by the reset button. After the fourth corner is taken, the corner collector runs `PinMat`, which pins the mat. The corner test pins the mat ten times. A reset in the middle of a pin clears the corners taken so far, and the next pin starts at marker 1.
- **placement**: kept only for the placement words the switch-condition button sends (such as "placement OnPanel"), and for the code names `placement`, `OverlayPlacement`, `SetOverlayPlacement` and `newPlacement`. All of these are about the condition. One round of corner pinches is a pin.
- **condition**: the prose word for the four setups: on the mat, on a panel, the hybrid (both), or no overlay. In code, the four are the values of `OverlayPlacement`.
- **pip**: one icon per copy, drawn from a `CardZone`. Display labels use the short player words ("ink", "disc"); code uses the rulebook zone names (`Inkwell`, `Discard`).
- **figure notes**: one # at the start of each note; wrapped lines indent under it with no #; panel captions get no #.
- **corner sphere**: drawn where a pinch was recorded, at its raw height; never moves. **marker mark**: drawn at a marker position through the mat-to-room helper; moves with the nudge. Mark 1 looks different from the other three, to show which printed marker is under mark 1.
- **nudge**: one small slide or turn of the whole mat, by button. **slide** and **turn** are its two kinds.
- **calibration state**: state 0, made up to check the counting code; labeled as made up.
- **tournament state 1**: state 1, Deck A, from a recorded game; the demo state.
- **stub**: a named function that writes a line saying it isn't built, and does nothing else.
