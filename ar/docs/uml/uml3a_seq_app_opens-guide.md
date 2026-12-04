# Sequence diagram 3a, the app opens: guide

This is the plain-language companion to [uml3a_seq_app_opens.png](uml3a_seq_app_opens.png) (also .svg). Every name on it is defined in [naming.md](../naming.md).

**What this shows:** what runs when the app opens, before the operator presses any button. The board states load, each script with links checks them, and the settings go to the log. Nothing is drawn yet.

## How to read the page

- **Time runs down the page.** The first message is at the top.
- **Boxes:**
  - Each box at the top is one script while the app runs. The colon in front of the name, as in `:GameState`, means the one copy of that script that is running. The dashed line under the box is its **lifeline**.
  - A thick border marks `GameState`. The other scripts read from it.
  - A narrow bar on a lifeline means that script is busy. A short bar beside it means the script is running one of its functions.
  - A box with a folded corner is a **note**. A note with no line is about the whole page.
- **Marks:**
  - A box with a "loop" tab is a **loop frame**. What's inside it runs again for each case in the square brackets. The loop for each card name sits inside the loop for each block.
  - A box with a "break" tab is a **break frame**. If the square brackets hold, what's inside the frame runs, and then the function stops.
- **Arrows:**
  - A solid arrow with a filled head is a call: one script asks another to do something.
  - A dashed arrow with an open head is the answer the call gives back.
  - An arrow that loops back to the same lifeline is a script running one of its functions.
  - An arrow that starts at a dot is one Unity runs by itself: `Awake`, `Start`, `Update` or `LateUpdate`.

## The steps, in plain words

1. Unity runs `BoardStateLoader`'s `Awake`. `Awake` checks the loader's two links, `_gameState` and `_appStatusText`, and writes a log line for each empty one.
2. `Awake` runs `LoadBoardStates`. `LoadBoardStates` checks that it has a file and a `GameState`, then reads and cleans the file's text. Blank lines and comment lines, which start with #, are skipped.
3. The load fails if there's no file or no `GameState`, if no lines are left, or if the file was saved as rich text. The loader writes to the log, sends "Load failed: see the log." to the status text if `_appStatusText` is set, and stops. This is the break frame.
4. Otherwise, the loader sorts the lines into two groups. Each `position` line before the first `state` line becomes one `MatPosition`, kept while the loader runs. If there aren't 20, the loader writes a log line. The rest split into one block per `state` line. A line out of place is logged and skipped.
5. For each block, the loader fills one `BoardState`, a line at a time. `state`, `deck`, `hand` and `lore` lines fill their parts. A `copy` line gives the card's next copy its zone and its position. An `unknown` line adds its position to `unknownCardPositions`. For each card name read, the loader runs `AppStatusText`'s `ShowStatusLine` with the name in brackets, such as "[Card A]". The name goes to the log too. Once the block is read, each copy with no `copy` line gets a `Blank` zone and an empty position slot.
6. The loader checks the states and writes each failed state to the log. Then the loader sets `GameState`'s `boardStates` to the new list.
7. The loader tells `GameState` to run `LoadBoardState` with the first state's number. `GameState` copies that state's `deckList`, `cardZones`, `positionOnMat`, `unknownCardPositions`, `handCount` and `loreCount`, and counts the inkwell, deck and discard. `LoadBoardState` gives nothing back, so no answer arrow returns from it.
8. The loader sends one summary line to the status text, such as "States loaded: 2. Card lines: 71." for the board-state file in the build
9. Unity runs `LaptopController`'s `Start`. `Start` checks the five links, `_cornerCollector` included, then runs `ConnectLaptop`, the laptop port stub, which logs "LaptopController: ConnectLaptop isn't built for the demo." Then `Start` finds each button's Input System action by its name and switches the action on. A name with no action is logged.
10. Unity runs `OverlayDrawer`'s `Start`. `Start` checks the two links, `_cornerCollector` and `_appStatusText`. Then `Start` checks the seven prefab slots (the corner sphere, marker mark, row, counts strip, panel, panel row and panel heading prefabs) and the six pip icons, and writes an error line for each empty one. An empty thumbnail placeholder slot gets a plain log line, since the panel rows can keep their gray tile. An empty thumbnail folder setting gets an error line. Last, `Start` writes the SETTINGS line to the log, with the row, strip, nudge, mark and panel settings in use.
11. Unity runs `CornerCollector`'s `Start`. `Start` checks the five links, `_pinController` included. Then `Start` makes the tip sphere from `_tipSpherePrefab` and hides the tip sphere. An empty prefab slot gets a plain log line, since a pin still works with no tip sphere. Last, `Start` writes the CORNER SETTINGS line with the same-point distance, the averaging time and the controller tip offset. With the script defaults, the line reads "CORNER SETTINGS same point 50 mm | averaging 0.2 s | tip offset 0, 0, 50 mm".
12. From then on, every frame, `LaptopController`'s `Update` finds no button that counts yet. `CornerCollector`'s `Update` stops at its step 1: a link is empty, or `OverlayDrawer`'s `isPinning` is "no". `CornerCollector`'s `LateUpdate` runs after every `Update`, reads `isPinning`, and keeps the tip sphere hidden while `isPinning` is "no".

## The notes

- Unity runs every `Awake` before any `Start`, so the board states are loaded before the other scripts start. The three `Start` runs can come in any order.
- Nothing is drawn when the app opens. The condition starts at `NoOverlay`, and placing the corner markers starts with the reset button (page 3b). No rows or counts show until the mat is pinned and the condition is one other than `NoOverlay`. A switch-condition press sets the condition and runs the refresh block (page 3c). If a switch-condition press comes before the pin, `PinMat` draws the rows and counts after the fourth marker (page 3b).
- A state that fails a loader check stays in the list. A file that can't be read at all ends the load in the break frame.
- Each `Start` names an empty link once in the log. `CornerCollector`'s `Update` also stops on an empty link, with no log line, since `Update` runs every frame.
- The log gets two settings lines: SETTINGS from `OverlayDrawer`, and CORNER SETTINGS from `CornerCollector`, with its three settings.
- `isPinning` is a read-only property on `OverlayDrawer`. `CornerCollector` reads `isPinning` every frame, in `Update` and `LateUpdate`. `LaptopController` reads `isPinning` when the right trigger is pressed (page 3b).
- A dashed answer arrow means the call gives something back. A call with no answer arrow, such as `LoadBoardState`, returns nothing.
