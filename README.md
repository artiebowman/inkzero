# InkZero AR

InkZero AR is a mixed reality overlay for the Meta Quest 3. It shows a [Disney Lorcana](https://www.disneylorcana.com) player where each copy of the opponent's cards has gone and the chance that each card is drawn next. The overlay sits in passthrough over the card table, so the game is played with physical cards.

I designed and built it in Unity. The project asks where card information should go on a physical card table. It offers four display conditions to compare: on the mat, on a panel beside the mat, a hybrid of the two, and no overlay as the baseline.

InkZero AR is meant as a free practice tool for casual play. It is not meant for tournament play.

![The four display conditions seen through the headset: no overlay, on the mat, on a panel beside the mat, and the hybrid](ar/docs/paper/figures/fig01_conditions.jpg)

*The four display conditions on a board from the 2026 North America Championship, seen through the headset from the player's seat: no overlay, on the mat, on a panel beside the mat, and a hybrid of the mat and the panel.*

**Demo video** · [download the MP4 (1080p)](ar/docs/video/Bowman_InkZeroAR_demo.mp4)

https://github.com/user-attachments/assets/8bf5687e-7bee-4f38-9178-6bd6523ee42f

## Contributions

- Four display conditions for card information at a physical card table, and the passthrough build that shows them
- Self-run checks of correctness, alignment and readability that show the build is ready for a study
- A planned pilot study with four players to compare the conditions

## Display conditions

| Condition | What the player sees |
| --- | --- |
| On the mat | A row in front of each of the opponent's cards in play, and a counts strip along the front of the mat, with the opponent's lore and their hand, inkwell, discard and deck counts. |
| On a panel | Every card in the opponent's deck as a row on a panel beside the mat, grouped by card type, with each card's image and name. The counts sit at the top. |
| Hybrid | The mat rows and the panel at the same time, each in full. |
| No overlay | The table through the headset with nothing added. This is the baseline. |

## How it works

- **The mat.** A printed 24 × 14 in mat sheet lies on the table. It has a crosshair marker at each of its four corners.
- **Corner pin.** The player sets the orange dot in front of the right controller on each crosshair and pulls the trigger, much like a corner pin in video compositing. Two touches place the overlay on the mat, and all four set its height.
- **Nudge.** If the overlay sits a little off, nudge controls slide, turn, raise and lower it on the mat or the panel. The panel can also scale.
- **Boards.** Each board is the table at one moment, typed by hand into a board file. One is the tournament board, from a recorded championship game, and one is a made-up test board. Typing the boards in ahead of time works as a Wizard of Oz–style stand-in for a future card-recognition system. The app loads the file at start, and controller buttons switch the board and the condition.
- **Rows.** A counting engine tracks where each copy of a card is. Each card gets a row with one pip per copy, up to four, and the chance that the card is drawn next.

![The controller map for the left and right Meta Quest 3 controllers](ar/docs/paper/figures/fig10_controllers.jpg)

*The controller map for the left and right Meta Quest 3 controllers.*

## Self-run checks

Before any study with players, I ran three checks on the build myself.

| Check | Result |
| --- | --- |
| Correctness | On the tournament board, every value matched a count by hand: 18 of 18 panel rows, 3 of 3 mat rows and 5 of 5 counts. |
| Alignment | After a nudge, the mat rows sat within 5 mm of their cards by eye. |
| Readability | The overlay text stayed easy to read under window light, a pendant light and a low studio light. |

## Documents

- Paper: [*InkZero AR: Where to Show Card Information on a Physical Card Table in Mixed Reality*](ar/docs/paper/Bowman_InkZeroAR.pdf) (PDF, 8 pages)
- Demo video: [*InkZero AR* demo](ar/docs/video/Bowman_InkZeroAR_demo.mp4) (MP4, 1080p)
- Slides: [class presentation](ar/docs/slides/Bowman_InkZeroAR_Slides.pdf) (PDF, 39 slides)
- Proposal, November 2026: [PDF](ar/docs/proposal/proposal.pdf) and [Markdown](ar/docs/proposal/proposal.md). The plan changed after it, and the paper describes the final build.
- UML diagrams and their guides: [ar/docs/uml](ar/docs/uml)
- Names of every package, class, field and method: [ar/docs/naming.md](ar/docs/naming.md)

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

## Running it

1. Open `ar/InkZeroAR` in Unity 6000.6.0f1. The Meta XR SDK and the other packages come in through `Packages/manifest.json`.
2. Add the card images. The panel uses 20 card images, and they are not in this repo. Put them in `ar/InkZeroAR/Assets/Resources/Thumbnails/`. Git ignores this folder. Name each image with the card's full name as the board file writes it (for example `Darkwing Duck - Crime Fighter`). Set its Texture Type to Sprite (2D and UI). A card with no image keeps a gray tile, and the app writes its name to the log.
3. Open `Assets/Scenes/DemoScene.unity`. Use the Meta Quest build profile and build to a Quest 3 in developer mode.
4. Print the mat sheet ([ar/tools/mat_sheet.pdf](ar/tools/mat_sheet.pdf)) at actual size, 24 × 14 in, and lay it on the table. Pin the four corners, then nudge if needed.

## Course project

InkZero AR began as my course project for HCC 552, AR/VR Design and Research, at Grand Valley State University, Fall 2026. I used AI tools to help draft and edit the documents. The design and the judgment are mine.

## Author

Artie Bowman, [M.S. in Artificial Intelligence](https://www.gvsu.edu/computing/artificial-intelligence-ms-106), Grand Valley State University. [artiebowman.com](https://artiebowman.com)

## License

| Part | License |
| --- | --- |
| Code: the Unity project and its scripts | MIT ([LICENSE](LICENSE)) |
| Documents: the paper, slides, figures, video, UML diagrams and the rest of `ar/docs/` | CC BY 4.0 ([ar/docs/LICENSE.md](ar/docs/LICENSE.md)) |
| IBM Plex Sans fonts | SIL Open Font License ([OFL.txt](ar/InkZeroAR/Assets/Fonts/OFL.txt)) |

Not covered by any of these:

- Disney Lorcana card data, card images and card art, including where they appear in photos, figures, slides or the video
- Third-party photos and screenshots, each credited where it appears

Panel images come from the [Lorcast](https://lorcast.com) card database and are not stored here. Deck lists come from published tournament lists.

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

## Fan Content Notice

> [!IMPORTANT]
> **Fan Content Notice.** Required by Ravensburger's [Fan Content policy](https://brand.ravensburger-group.com/d/e1vhRSQ7WeNy/overview#/policies/fan-content). We are expressly prohibited from charging you to use or access this content. InkZero AR is not published, endorsed, or specifically approved by Disney or Ravensburger. For more information about Disney Lorcana TCG, visit [disneylorcana.com](https://disneylorcana.com).
