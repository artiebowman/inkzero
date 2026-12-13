# Use case diagram: guide

This is the plain-language companion to [uml1_usecase.png](uml1_usecase.png) (also .svg). Every name on it is defined in [naming.md](../naming.md).

**What this shows:** what the operator does with InkZero AR during the demo. The operator wears the headset, sits at the mat, and runs everything from buttons: the keyboard on the Mac, and the controller in the headset.

## How to read the page

- **Boxes:**
  - The large rectangle is the system, InkZero AR. Everything inside it is something the system does.
  - Each oval is a **use case**: one thing the operator does with the system. The gray line under an oval adds detail.
  - A dashed gray oval marked «stub» is a use case that isn't built. Its function writes a line to the log that says it isn't built.
  - A box with a folded corner is a **note** about the whole page. Each note starts with "#".
- **Marks:** the stick figure is an **actor**, a person who uses the system. Here the actor is the operator.
- **Lines:** a solid line from the actor to an oval means the operator takes part in that use case. A dashed gray line means the operator would, once the stub is built.

## The use cases, in plain words

- **View the overlay:** the overlay shows a row for each card, with one pip per copy and the chance the card is the next draw. The overlay also shows the five counts: lore, hand, inkwell, discard and deck. The condition sets where the rows and counts show. The panel adds each card's image and a heading for each card type.
- **Reset and pin the mat:** the operator holds the reset button for about 1 second, then places the four corner markers printed on the mat sheet, in order 1 to 4. A small tip sphere shows the controller's tip, and the right trigger places a corner there. A pinch also places a corner. After the fourth corner, the mat is pinned and the overlay draws.
- **Nudge the mat:** the operator presses one of eight buttons to slide, raise, lower or turn the whole mat one small step, to line the overlay up by eye. Raise and lower are the buttons for slide up and slide down.
- **Slide, turn or scale the panel:** with the buttons switched to the panel, the slide and turn buttons move the panel, 10 mm or 5 degrees a press. The left thumbstick's left and right make the panel 5 percent smaller or bigger. Holding reset sets the panel back to its settings and 0 degrees, and leaves the pin unchanged.
- **Switch the buttons:** the right grip switches the slide, turn and reset buttons between the mat and the panel. The status text says which one the buttons work on.
- **Lock the buttons:** the left grip locks the reset, slide, turn and scale buttons, so a stray press changes nothing. A second press unlocks them.
- **Hide the guides:** the operator holds the left thumbstick click for about 1 second. The corner spheres, the marker marks and the status text hide. The next hold shows them again, and so does a mat reset.
- **Switch the condition:** each press moves to the next condition: on the mat (`OnMat`), the panel (`OnPanel`), both (`Hybrid`) and no overlay (`NoOverlay`), then back to `OnMat`. During a pin, the same trigger places a corner and leaves the condition unchanged.
- **Switch the board:** the operator holds the button for about 1 second, and the overlay flips between the made-up test board and the tournament board.
- **Send commands from the laptop** *(stub)*: `ConnectLaptop`, the laptop port stub, writes "LaptopController: ConnectLaptop isn't built for the demo." to the log. A built laptop port would take the same command words over the USB cable. The demo doesn't need one, since the buttons send the same words.

## The notes

- The buttons send command words. Reset, switch board and the guides button are holds, so a stray press can't clear the corners, change the board shown or hide the guides.
- During a pin, the right trigger places a corner at the controller's tip. Outside a pin, the same trigger switches the condition. A pinch also places a corner.
- The right grip switches the slide, turn and reset buttons between the mat and the panel. The left grip locks and unlocks the reset, slide, turn and scale buttons. A mat reset shows the guides again.
- The boards load when the app opens. Both boards use the same 20 mat positions, so one printed mat sheet, Sheet 01, serves both. Sheet 10 is the same mat with millimeter scales.
- Next and previous have no button. A test on the Mac sends them.
- In live play, a camera would read the table in place of the board-state file.
