# Sequence diagram 3b, reset and pin the mat: guide

This is the plain-language companion to [uml3b_seq_reset_and_pin.png](uml3b_seq_reset_and_pin.png) (also .svg). Every name on it is defined in [naming.md](../naming.md).

**What this shows:** what happens when the operator holds the reset button, then places the four corner markers on the printed mat, with the controller's tip and the right trigger or with a pinch. The page ends with the mat pinned and the overlay drawn from the kept rows and counts.

## How to read the page

The boxes, bars, arrows and notes read the same as on page 3a. This page adds:

- **A stick figure** is an **actor**, a person. Here the actor is the operator.
- **Dashed gray boxes** are outside InkZero AR. These boxes are Meta's code: `OVRHand`, which says whether the operator's index finger is pinching, `OVRSkeleton`, which says where the fingertip is, and `RightControllerAnchor`, the right controller's place in Meta's camera rig.
- **An "alt" frame** holds two or more parts. One part runs, picked by the square brackets.
- **An "opt" frame** runs if its square brackets hold.

## The steps, in plain words

1. With the buttons switched to the mat and unlocked, the operator holds the reset button, the right thumbstick click, for `_holdSeconds`, about 1 second. `LaptopController`'s `Update` sends the word "reset", once per hold.
2. `OnLaptopCommand` checks and logs the word, then tells `OverlayDrawer` to run `ResetMatCorners`.
3. If the corner collector or the status text isn't linked, `ResetMatCorners` logs and stops. Otherwise `ResetMatCorners` clears the corner markers, both `_matCorners` and `_collectedCorners`, then the drawing, and the corner spheres and marker marks. `ResetMatCorners` sets `_isMatAnchored` to no and the press counts to zero.
4. `ResetMatCorners` shows the guides again: `_showSpheresAndMarks` goes back on, and `AppStatusText`'s `ShowStatusText` shows the status text. A pin needs the "Place marker" lines.
5. `ResetMatCorners` tells `CornerCollector` to run `ClearCorners`, sets `isPinning` to yes, and sends "Place marker 1 of 4." to the status text. The log gets "OverlayDrawer: corners reset. Place marker 1 of 4."
6. `OnLaptopCommand` stops there. A reset runs no refresh block.
7. For markers 1, 2 and 3, the operator places each corner one of two ways. The alt frame shows both.
   - **The right trigger.** The operator holds the tip sphere on printed marker N and pulls the right trigger. `LaptopController`'s `Update` reads `OverlayDrawer`'s `isPinning`. With a pin under way, the switch-condition button sends "add corner" in place of a condition word. `OnLaptopCommand`'s step 12a tells `CornerCollector` to run `AddCornerFromController`. `AddCornerFromController` checks `isPinning`, then runs `FindControllerTip`, which turns `_controllerTipOffsetMillimeters` into a point in the room through the controller's `TransformPoint`. `AddCornerFromController` hands that point to `AddCorner`.
   - **A pinch.** The operator pinches at printed marker N. Every frame, `CornerCollector`'s `Update` checks its links, that `isPinning` is yes and that the hand tracking is good. Then `Update` reads the index fingertip from the OpenXR hand skeleton. A different skeleton is logged, the tip sphere hides, and the corner collector switches itself off. When a new pinch comes in, `Update` averages the recent fingertip points and runs `AddCorner`.
8. `AddCorner` works the same for either path. A point within `_samePointDistanceMillimeters` of a corner already taken is ignored, and the status text asks for the same marker, N, again. The log gets "CornerCollector: point ignored, the same point as marker K." A new corner moves the status text on to the next marker, "Place marker N + 1 of 4."
9. On the fourth corner, from either path, `AddCorner` hands the four corners to `PinMat`.
10. `PinMat` keeps a copy of the four corners, in `_collectedCorners`, and measures three distances. `AverageCornerHeights` gives back the four corners at their average height. `PinMat` measures the distances again and sends them to the status text as three lines, beside the printed spacings: 579.6, 325.6 and 664.8 mm.
11. `PinMat` accepts the corners and anchors the mat. Marker 1 is the origin. The long edge runs from marker 1 toward marker 2. The short edge is drawn square to the long edge, on the side where marker 4 was placed. The up direction is the room's straight up. `isPinning` goes back to no, and `_pinCount` goes up by one. With `isPinning` at no, `CornerCollector`'s `LateUpdate` hides the tip sphere.
12. `PinMat` runs `DrawSpheresAndMarks`. `DrawSpheresAndMarks` clears the last spheres and marks, then draws them again: the four corner spheres at the corners taken, and a marker mark wherever `TryConvertMatToRoom` gives back yes. Then `PinMat` writes the CORNERS line to the log. If rows and counts have been kept from the last `DrawOverlay`, in `_keptOverlayRows` and `_keptGameCounts`, `PinMat` runs `DrawOverlay` with them.
13. `PinMat` gives nothing back, so no answer arrow returns from `PinMat`. Once `PinMat` ends, `AddCorner` empties `_cornersSoFar`.

## The notes

- Reset takes the short path, with no refresh block. `OverlayDrawer`'s kept rows and counts stay, so the overlay can show as soon as the fourth marker is in.
- The right trigger is the switch-condition button. During a pin, `LaptopController`'s `Update` sends "add corner" in place of a condition word, so the trigger places a corner and leaves the condition unchanged.
- During a pin, `CornerCollector`'s `LateUpdate` keeps a small tip sphere at the point `FindControllerTip` gives back, so the operator can see where the next corner lands.
- `PinMat` accepts every set of four corners for now, so a wrong order still pins the mat. At least one of the three distances reads wrong in 20 of the 23 wrong orders, such as 3 and 4 swapped, or 1, 4, 3, 2. The other three orders pin the mat half a turn around or mirrored, with the distances right. For those, mark 1 looks different from marks 2, 3 and 4, so a wrong corner order shows up as mark 1 sitting on the wrong printed marker.
- In the editor, in Play mode, the menu item Pin Mat In Editor runs `OverlayDrawer`'s `PinMatInEditor`. `PinMatInEditor` runs `ResetMatCorners`, then hands `PinMat` four objects placed by hand on the mat photo's corner markers, in place of the four corners.
- `CornerCollector`'s `Update` stops at its step 1 while `_overlayDrawer`, `_appStatusText`, `_pinchHand` or `_pinchHandSkeleton` is empty, with no log line. Its `Start` has already named the empty link (page 3a).
- A dashed answer arrow means the call gives something back. A call with no answer arrow returns nothing.
