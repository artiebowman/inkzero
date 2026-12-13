# Sequence diagram 3c, switch the board or the condition: guide

This is the plain-language companion to [uml3c_seq_switch_and_refresh.png](uml3c_seq_switch_and_refresh.png) (also .svg). Every name on it is defined in [naming.md](../naming.md).

**What this shows:** what happens when the operator holds the switch-board button or presses the switch-condition button. Both end in the refresh block, `RefreshOverlay`, which rebuilds the rows, reads the five counts and redraws the overlay. Then `OnLaptopCommand` sends one line to the status text that says what is showing.

## How to read the page

The boxes, bars, arrows and notes read the same as on pages 3a and 3b. Four more boxes sit on the right: `:CountsStripView`, `:PanelView`, `:PanelRowView` and `:OverlayRowView`, the scripts on the counts strip, panel, panel row and row prefabs. The top "alt" frame has two parts, one per button. Inside `DrawOverlay`, the first "opt" frame runs only in `OnMat` and `Hybrid`, with a "loop" frame that runs once for each copy in play. The second "opt" frame runs only in `OnPanel` and `Hybrid`, with a "loop" frame that runs once for each row. The refresh block and the status line under the frame run after either one. A dashed answer arrow means the call gives something back. A call with no answer arrow, such as `LoadBoardState` or `SetOverlayPlacement`, returns nothing.

## The steps, in plain words

Switch board:

1. The operator holds the switch-board button, the left trigger. Once the hold is long enough, `LaptopController`'s `Update` reads `GameState`'s `boardStateNumber`. The made-up test board, number 0, is shown, so the word is "load 1".
2. `OnLaptopCommand` checks and logs the word, then tells `GameState` to run `LoadBoardState(1)`. `GameState` copies the tournament board's `deckList`, `cardZones`, `positionOnMat`, `unknownCardPositions`, `handCount` and `loreCount`, and counts the inkwell, deck and discard.

Switch condition:

1. The operator presses the switch-condition button, the right trigger, outside a pin. `LaptopController`'s `Update` reads `OverlayDrawer`'s `placement`. The condition is `OnMat`, so the word is "placement OnPanel", the next in the order `OnMat`, `OnPanel`, `Hybrid`, `NoOverlay`. During a pin, the same press sends "add corner" (page 3b).
2. `OnLaptopCommand` checks and logs the word, then tells `OverlayDrawer` to run `SetOverlayPlacement(OnPanel)`. `SetOverlayPlacement` stores the condition and logs the change.

The refresh block, `OnLaptopCommand`'s step 13, after either word:

1. `CountingEngine`'s `BuildOverlayRows` reads the board shown from `GameState`: `boardStates`, `deckList`, `cardZones`, `positionOnMat` and `boardStateNumber`. If there's no board, or the deck list is empty, `BuildOverlayRows` writes which one to the log, gives back an empty list and stops (its step 1). Otherwise `BuildOverlayRows` builds one row per card, in panel order, writes a ROW line for each, and gives back the rows.
2. The refresh block reads the five counts from `GameState`: hand, inkwell, deck, discard and lore. These are `gameCounts`, of type `GameCounts`. The refresh block writes the COUNTS line to the log.
3. If no boards are loaded, the refresh block writes a white log line and stops. `DrawOverlay` doesn't run, and the status line still does.
4. Otherwise the refresh block tells `OverlayDrawer` to run `DrawOverlay` with the rows and counts. If the rows or counts are missing, `DrawOverlay` logs and stops. Otherwise `DrawOverlay` keeps them, in `_keptOverlayRows` and `_keptGameCounts`.
5. If the mat isn't anchored yet, `DrawOverlay` writes a white log line and stops. `PinMat` draws the kept rows and counts after the fourth marker.
6. If the mat is anchored, `DrawOverlay` clears the last drawing. In `OnMat` and `Hybrid`, `DrawCountsStrip` makes the counts strip and `LayOnMat` lays it on the mat, then `CountsStripView`'s `ShowCounts` fills it. For each copy in play, `DrawRowInFrontOfCard` makes a row and `LayOnMat` lays it in front of the card, then `OverlayRowView`'s `ShowRow` fills it. Each mat point goes through `TryConvertMatToRoom`.
7. In `OnPanel` and `Hybrid`, `DrawOverlay` runs `DrawPanel`. `DrawPanel` makes the panel from its prefab, and `StandBesideMat` stands the panel upright beside the mat. The panel's bottom center is `_panelOffsetMillimeters` plus the slide from `SlidePanel`, its width is the Panel Size width scaled by `_panelScalePercent`, and the panel is turned by `_panelTurnDegrees`. `PanelView`'s `ShowCounts` fills the five counts at the top.
8. For each row, in the order `CountingEngine` gave them, `DrawPanel` makes a heading when the card type is new, such as "Characters", then a panel row in the panel's row column. `PanelRowView`'s `ShowPanelRow` runs `OverlayRowView`'s `ShowRow` for the pips, the chance and the background, then writes the card's name and its version. `FindThumbnail` finds the card's image in the thumbnail folder, or gives back the placeholder, and `PanelRowView`'s `ShowThumbnail` shows the image.
9. If the panel comes out taller than the Panel Size height, scaled the same way, `DrawPanel` writes a log line, and the panel still draws. `DrawPanel` gives back the row count. In `NoOverlay`, neither opt frame runs. `DrawOverlay` writes one DRAW line to the log, with the rows on the mat and the rows in the panel.

The status line, after the refresh block (`OnLaptopCommand`, step 14):

1. `OnLaptopCommand` reads `GameState`'s `boardStateNumber`, and whether `boardStates` is empty, then `OverlayDrawer`'s `placement`.
2. `OnLaptopCommand` runs `AppStatusText`'s `ShowStatusLine` with one line, such as "State 1, OnPanel" after both presses, and writes the same line to the log. With no boards loaded, the line says "No states loaded."

## The notes

- "next" and "previous" work like "load", with `NextBoardState` and `PreviousBoardState`. No button sends them. A test on the Mac sends them straight to `OnLaptopCommand`.
- The rows come from `CountingEngine`, and the counts come straight from `GameState`. `DrawOverlay` keeps a copy, so a pin or a nudge can draw again without calling back to Perception.
- A bad word, such as "load" with no number, is logged at `OnLaptopCommand`'s step 1, and nothing else happens.
- A word that changes nothing, such as "load 7" with no board 7, or the condition already set, still runs the refresh block and step 14. The drawing comes out the same, and the status line says what's still showing.
- In `NoOverlay`, before the mat is pinned, or with no boards loaded, nothing is drawn. The status line is how the operator sees the press worked.
- The headings and panel rows are made inside the panel's row column, so the headings and rows clear with the panel. `PanelRowView` hands the pips, the chance and the background to the `OverlayRowView` on the same prefab.
