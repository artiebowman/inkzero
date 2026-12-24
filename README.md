# InkZero AR

A mixed reality project on where to show card information on a real card table, built for [Disney Lorcana](https://www.disneylorcana.com).

- **Role:** Designer and Developer
- **Context:** Course Project, HCC 552, AR/VR Design and Research, Grand Valley State University, Fall 2026
- **Tools:** Unity, C#, Meta Quest 3
- **Status:** The build works and was tested in three kinds of light. A pilot study with four players is next and hasn't been run yet.

[Paper](ar/docs/paper/Bowman_InkZeroAR.pdf) · [Demo Video](ar/docs/video/Bowman_InkZeroAR_demo.mp4) (MP4, 1080p) · [System Diagrams](ar/docs/uml)

https://github.com/user-attachments/assets/9c4aba72-854c-4a7b-a2ef-23e5ff74d997

<br>

## The problem

In trading card games such as Disney Lorcana, players have to remember every opponent card they have seen. Under the pressure of a match, a player can go blank or forget their lines of play, and some players need help for accessibility reasons.

Earlier AR work on card games mostly used virtual cards. I found no study of where card information should appear when the cards are physical.

<br>

## Contributions

This project is pre-production for a study. It asks where card information should go when each piece belongs to a real card on the table. It adds three things:

- Four display conditions for card information at a physical card table, and the passthrough build that shows them.
- Self-run checks of correctness, alignment, and readability that show the build is ready for a study.
- A planned pilot study with four players to compare the conditions.

<br>

## What I built

InkZero AR aims to take the cognitive load off the player, so they can focus on the best next play. I built it in Unity as a prototype overlay for the Meta Quest 3. It uses passthrough, the headset's live camera view of the room, so the player sees the real table with the overlay on top. For each of the opponent's cards, it shows how many copies have been seen, where they went, and the chance the card is drawn next. The game is still played with physical cards. It is meant as a free practice tool for casual and competitive players, not for official tournaments. Before writing any code, I designed the system in UML and system diagrams.

To find where that information works best, it offers four display conditions to compare:

| Condition | What the player sees |
| --- | --- |
| No overlay | The table through the headset with nothing added. This is the baseline. |
| On the mat | A row in front of each of the opponent's cards in play, and a counts strip along the front of the mat, with the opponent's lore and their hand, inkwell, discard, and deck counts. |
| Panel beside the mat | Every card in the opponent's deck as a row on a panel beside the mat, grouped by card type, with each card's image and name. The counts sit at the top. |
| Hybrid | The mat rows and the panel at the same time, each in full. |

<br>

<p align="center"><img src="ar/docs/paper/figures/fig01_conditions.jpg" width="100%" alt="The four display conditions seen through the headset: no overlay, on the mat, on a panel beside the mat, and the hybrid"><br>
<sub>Figure 1. The four display conditions on a board from the 2026 North America Championship, seen through the headset from the player's seat.</sub></p>

<br>

## How it works

- **The mat.** A printed 24 × 14 in mat sheet lies on the table. It has a crosshair marker at each of its four corners.
- **Corner pin.** The player sets the orange dot in front of the right controller on each crosshair and pulls the trigger, much like a corner pin in video compositing. Two touches place the overlay on the mat, and all four set its height.
- **Nudge.** If the overlay sits a little off, nudge controls slide, turn, raise, and lower it on the mat or the panel. The panel can also scale.
- **Boards.** Each board is the table at one moment, typed by hand into a board file. One is the tournament board, from a recorded championship game, and one is a made-up test board. Typing the boards in ahead of time works as a Wizard of Oz–style stand-in, where a person quietly does the job a future card-recognition system would do. The app loads the file at start, and controller buttons switch the board and the condition.
- **Rows.** A counting engine tracks where each copy of a card is. Each card gets a row with one pip, a small icon, for each copy, up to four. The row ends with the chance that the card is drawn next.

<br>

<p align="center"><img src="ar/docs/uml/uml4_package_notitle.png" width="100%" alt="The UML package diagram for InkZero AR"><br>
<sub>Figure 2. The UML package diagram: how the code splits into parts, and which part uses which.</sub></p>

<p align="center"><a href="ar/docs/uml">See all system diagrams</a></p>

<br>

<p align="center"><img src="ar/docs/proposal/figures/fig05_placements_A.svg" width="32%" alt="Placement A, on the mat"> <img src="ar/docs/proposal/figures/fig05_placements_B.svg" width="32%" alt="Placement B, on a panel"> <img src="ar/docs/proposal/figures/fig05_placements_C.svg" width="32%" alt="Placement C, hybrid"></p>
<p align="center"><sub>Figure 3. Pre-production sketch from my November proposal: the three placements, on the mat, on a panel, and both together.</sub></p>

<br>

<p align="center"><img src="ar/docs/proposal/figures/fig03_row_padded.svg" width="80%" alt="Pre-production sketch of the parts of one row"><br>
<sub>Figure 4. Pre-production sketch from my November proposal: the parts of one row.</sub></p>

<br>

<p align="center"><img src="ar/docs/paper/figures/fig10_controllers.jpg" width="100%" alt="The controller map for the left and right Meta Quest 3 controllers"><br>
<sub>Figure 5. The controller map for the left and right Meta Quest 3 controllers.</sub></p>

<br>

## What I changed after testing

My first plan used hand tracking: the player would pinch on each corner. Pinching turned out to be fiddly. Some corners didn't register, the hand could hide the fingertips from the cameras, and reaching the back corners meant leaning over a full board.

The player was already holding the controllers, so I moved the pin to them and added a small orange dot out in front, so the hand no longer blocks the crosshair. Setup went faster and felt steadier.

<br>

## Checks before a study

Before any study with players, I ran three checks on the build myself.

| Check | Result |
| --- | --- |
| Correctness | On a board from a recorded championship game, the engine worked out the pips, draw chances, and card counts from where each card sat. Every value matched my hand count: 18 of 18 panel rows, 3 of 3 mat rows, and 5 of 5 counts. |
| Alignment | The corner pin alone landed rows about 5 to 13 mm off. After a nudge, the mat rows sat within 5 mm of their cards by eye. |
| Readability | The overlay text stayed easy to read under window light, a pendant light, and a low studio light. Glare was lower than I expected, even when I tried to cause it. |

Two things came up outside the checks.

- **Drift.** The overlay shifted a little when the headset came off and on, or as I moved. A controller nudge fixed it.
- **Flicker.** The kitchen's LED lights flickered in passthrough once the pendant light was on.

These checks have limits: I ran them alone, from one seat, and already knew the values.

<br>

## What's next

The build is ready for a four-player pilot study that compares the four conditions.

Later, a vision system could replace the typed boards and find the mat on its own. Lighter smart glasses may also suit a full game better than a headset.

<br>

## Documents

- Paper: [*InkZero AR: Where to Show Card Information on a Physical Card Table in Mixed Reality*](ar/docs/paper/Bowman_InkZeroAR.pdf) (PDF, 8 pages)
- Demo video: [*InkZero AR* demo](ar/docs/video/Bowman_InkZeroAR_demo.mp4) (MP4, 1080p)
- Slides: [class presentation](ar/docs/slides/Bowman_InkZeroAR_Slides.pdf) (PDF, 39 slides)
- Proposal, November 2026, the pre-production plan: [PDF](ar/docs/proposal/proposal.pdf) and [Markdown](ar/docs/proposal/proposal.md). The plan changed after it, and the paper describes the final build.
- UML diagrams and their guides: [ar/docs/uml](ar/docs/uml)
- Names of every package, class, field, and method: [ar/docs/naming.md](ar/docs/naming.md)

<br>

## Repo layout

```
ar/InkZeroAR/        the Unity project
ar/board_states/     the board file, source copy
ar/docs/paper/       the paper and its figures
ar/docs/proposal/    the proposal and its figures
ar/docs/slides/      the class presentation
ar/docs/uml/         ten UML diagrams and their guides
ar/docs/video/       the demo video
ar/docs/naming.md    the names and the naming rules
ar/tools/            the printable mat sheets
```

<br>

## Running it

1. Open `ar/InkZeroAR` in Unity 6000.6.0f1. The Meta XR SDK and the other packages come in through `Packages/manifest.json`.
2. Add the card images. The panel uses 20 card images, and they are not in this repo. Put them in `ar/InkZeroAR/Assets/Resources/Thumbnails/`. Git ignores this folder. Name each image with the card's full name as the board file writes it (for example `Darkwing Duck - Crime Fighter`). Set its Texture Type to Sprite (2D and UI). A card with no image keeps a gray tile, and the app writes its name to the log.
3. Open `Assets/Scenes/DemoScene.unity`. Use the Meta Quest build profile and build to a Quest 3 in developer mode.
4. Print the mat sheet ([ar/tools/mat_sheet.pdf](ar/tools/mat_sheet.pdf)) at actual size, 24 × 14 in, and lay it on the table. Pin the four corners, then nudge if needed.

<br>

## Course project

InkZero AR began as my course project for HCC 552, AR/VR Design and Research, at Grand Valley State University, Fall 2026. I used AI tools to help draft and edit the documents. The design and the judgment are mine.

<br>

## Author

Artie Bowman, [M.S. in Artificial Intelligence](https://www.gvsu.edu/computing/artificial-intelligence-ms-106), Grand Valley State University. [artiebowman.com](https://artiebowman.com)

<br>

## License

| Part | License |
| --- | --- |
| Code: the Unity project and its scripts | MIT ([LICENSE](LICENSE)) |
| Documents: the paper, slides, figures, video, UML diagrams, and the rest of `ar/docs/` | CC BY 4.0 ([ar/docs/LICENSE.md](ar/docs/LICENSE.md)) |
| IBM Plex Sans fonts | SIL Open Font License ([OFL.txt](ar/InkZeroAR/Assets/Fonts/OFL.txt)) |

Not covered by any of these:

- Disney Lorcana card data, card images, and card art, including where they appear in photos, figures, slides, or the video
- Third-party photos and screenshots, each credited where it appears

Panel images come from the [Lorcast](https://lorcast.com) card database and are not stored here. Deck lists come from published tournament lists.

<br>

## Citation

Artie Bowman. 2026. *InkZero AR: Where to Show Card Information on a Physical Card Table in Mixed Reality.* Course paper, HCC 552, AR/VR Design and Research, Grand Valley State University.

<details>
<summary>BibTeX</summary>

```bibtex
@misc{bowman2026inkzeroar,
  author = {Artie Bowman},
  title  = {InkZero AR: Where to Show Card Information
            on a Physical Card Table in Mixed Reality},
  year   = {2026},
  note   = {Course paper, HCC 552, AR/VR Design and Research,
            Grand Valley State University},
  url    = {https://github.com/artiebowman/inkzero}
}
```

</details>

<br>

## Fan Content Notice

> [!IMPORTANT]
> **Fan Content Notice.** Required by Ravensburger's [Fan Content policy](https://brand.ravensburger-group.com/d/e1vhRSQ7WeNy/overview#/policies/fan-content). We are expressly prohibited from charging you to use or access this content. InkZero AR is not published, endorsed, or specifically approved by Disney or Ravensburger. For more information about Disney Lorcana TCG, visit [disneylorcana.com](https://disneylorcana.com).
