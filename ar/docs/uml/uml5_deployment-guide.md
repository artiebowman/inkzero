# Deployment diagram: guide

This is the plain-language companion to [uml5_deployment.png](uml5_deployment.png) (also .svg). Every name on it is defined in [naming.md](../naming.md).

**What this shows:** what runs where in the demo build: the Mac, the headset, the controller, the printed mat sheet, and Lorcast, where the card images come from.

## How to read the page

- **Boxes:**
  - A 3D box is a **node**: a device or a physical thing.
  - A thick border marks the headset, where the app runs.
  - A dashed gray box is outside InkZero AR.
  - A plain box marked «execution environment» is software that the parts inside it run in.
  - A box with a tab is a **package**, a group of code.
  - A box with a page icon, marked «artifact», is a file. The app itself is one: InkZeroAR.apk, the file installed on the headset.
  - A box with a folded corner is a **note** about the whole page. Each note starts with "#".
- **Marks:**
  - «device» means a piece of hardware, and «physical» means a printed object.
  - «external» means not part of this project.
  - «stub» means not built. Its function writes a line to the log that says it isn't built.
  - «USB cable» and «passthrough» say what a connection is.
- **Lines and arrows:**
  - A solid line is a connection between nodes.
  - A dashed arrow means "uses." The words beside it say how.
  - A faint dashed arrow happens before the build.

## The nodes, in plain words

- **Mac** *(device)*: the development laptop. Unity Editor runs the same scripts on the Mac, over a flat photo of the mat. The keyboard is the buttons, and `PinMatInEditor`, the editor corner hook, stands in for the four corners in Play mode. adb, Android's developer tool, reads the headset's log over the USB cable (adb logcat). The board-state file, `Assets/BoardStates/board_states.txt` in the Unity project, and the card images, downloaded ahead of time, are built into the app. A test on the Mac sends "next" and "previous".
- **Meta Quest 3** *(device)*: the headset the operator wears. The headset runs Android. Inside Android sits InkZeroAR.apk, which holds:
  - the four packages, Perception/BoardStates, GameData, Engine/Counting and Overlay, with Overlay's prefabs. `OverlayRowView`, `CountsStripView`, `PanelView` and `PanelRowView` sit on the row, counts strip, panel and panel row prefabs.
  - the board-state file, a TextAsset built into the app, which Perception reads. The file is plain text, one line per thing, with the 20 mat positions as `position` lines at the top.
  - the card images, in `Assets/Resources/Thumbnails`, one image per card, each named by the card's full name. `OverlayDrawer`'s `FindThumbnail` reads each one with `Resources.Load`, from the folder named in `_thumbnailFolder`.
  - two outside packages: Unity's Input System, which reads the buttons for Perception, and Meta's XR SDK, whose `OVRHand` and `OVRSkeleton` give Overlay the pinch, and whose `RightControllerAnchor` gives Overlay the controller's tip.
- **Touch controller** *(device)*: the buttons in the headset. Reset, switch state and the guides button are holds. During a pin, the right controller's tip places the corners.
- **Printed mat sheet** *(physical)*: Sheet 10 for calibration, or Sheet 01 for state 1. The sheet has four printed corner markers, numbered 1 to 4, each centered 15 mm in from both edges, and 20 printed positions. In passthrough, the operator places the four corners at the printed markers, with the controller's tip or a pinch, and `PinMat` takes the corners.
- **Lorcast** *(external web service)*: a public card database with the official card images. The images are downloaded ahead of time, on the Mac, and built into the app. The running app doesn't reach Lorcast.

## The notes

- The keyboard works in the editor on the Mac. The headset has no keyboard, so the controller is the buttons there.
- `FindThumbnail` reads each card image by the card's full name with `Resources.Load`. A missing image shows the placeholder, or the panel row's gray tile when no placeholder is set. The card images are git-ignored, so the repo holds no card image files.
- A test script, `AppStatusTextTest`, sends the status text a count, to show a script can change it.
- In live play, a camera would replace the board-state file.
