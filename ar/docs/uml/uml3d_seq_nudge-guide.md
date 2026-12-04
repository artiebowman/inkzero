# Sequence diagram 3d, one nudge press: guide

This is the plain-language companion to [uml3d_seq_nudge.png](uml3d_seq_nudge.png) (also .svg). Every name on it is defined in [naming.md](../naming.md).

**What this shows:** what happens when the operator presses one of the eight nudge buttons after the mat is pinned. A nudge is a small slide or turn of the whole mat, so the operator can line the overlay up by eye. Four slides go along the mat's edges, two slide up and down, and two turn. This page uses slide left, with the buttons switched to the mat.

## How to read the page

The boxes, bars, arrows and notes read the same as on pages 3a to 3c. The "opt" frame near the top runs only when the buttons are locked.

## The steps, in plain words

1. The operator presses slide left, the right thumbstick pushed left. `LaptopController`'s `Update` counts the press once and takes "slide left", the command word for that button.
2. If the buttons are locked, `Update`'s step 2e sends "Buttons locked." to the status text and goes on to the next button. The word doesn't reach `OnLaptopCommand`.
3. `OnLaptopCommand` checks and logs the word, then tells `OverlayDrawer` to run `NudgeMat` with that direction.
4. If the status text isn't linked, or the mat isn't anchored, `NudgeMat` logs and stops. If the direction isn't one of the eight, `NudgeMat` logs and stops too.
5. Otherwise, a slide moves the mat's origin by `_slideStepMillimeters`, 1 mm, along the long or short edge, or straight up or down along the room's up (slide up and slide down). A turn turns both edge directions by `_turnStepDegrees`, 0.1 degree, about the straight-up line through the origin. The matching press count goes up by one.
6. `NudgeMat` sends the press counts to the status text, such as "Nudge: 4 slides, 1 turn.", and writes the NUDGE line to the log.
7. `NudgeMat` runs `DrawSpheresAndMarks` again. `DrawSpheresAndMarks` clears the last spheres and marks, then draws them again: the corner spheres at the same corners taken, and a marker mark wherever `TryConvertMatToRoom` gives back yes. Only the marker marks move, with the mat.
8. If rows and counts have been kept from the last `DrawOverlay`, in `_keptOverlayRows` and `_keptGameCounts`, `NudgeMat` runs `DrawOverlay` with them, so the rows follow the mat. `DrawOverlay`'s step 2 copies the kept rows and counts onto themselves, which is expected.
9. The nudge gives nothing back, so no answer arrow returns from `NudgeMat`. `OnLaptopCommand` stops at its step 8f. A nudge runs no refresh block.

## The notes

- If the refresh block ran after a nudge too, the rows would draw twice.
- The nudge slides along the mat's edges, not the room's, except slide up and slide down, which follow the room's up. `_matCorners` keeps the corners at their average height. The nudge moves only the origin and the directions.
- The nudge is one function with a direction input, `NudgeMat`, not eight.
- A held nudge button moves the mat one step.
- With the buttons switched to the panel (the right grip), `Update`'s step 2d turns "slide left" into "slide panel left", and `OnLaptopCommand`'s step 8b runs `SlidePanel` in place of `NudgeMat`. `SlidePanel` moves the panel `_panelSlideStepMillimeters`, 10 mm, sends a line such as "Panel at -180, 177.8, bottom 30." to the status text, and redraws from the kept rows and counts. The turn buttons run `TurnPanel`, 5 degrees a press, the left thumbstick's left and right run `ScalePanel`, 5 percent a press, and a held reset runs `ResetPanel`. If the panel isn't showing, `SlidePanel`, `TurnPanel` and `ScalePanel` send "The panel isn't showing." and stop. `ResetPanel` has no such check.
- On the mat, a scale press stops at `Update`'s step 2f with "Switch to the panel to scale the panel."
- The left grip locks the reset, slide, turn and scale buttons. A second press unlocks them.
- A dashed answer arrow means the call gives something back. A call with no answer arrow returns nothing.
