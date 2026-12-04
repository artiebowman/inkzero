# InkZero AR

InkZero AR is a passive overlay on a passthrough headset. It shows a Disney Lorcana player where each copy of the opponent's cards has gone, and the chance of each card being drawn next.

Lorcana is a two-player trading card game with decks of 60 or more cards and hidden hands. A lot of what decides a game is information the player has already seen and has to hold in their head: which cards the opponent inked, discarded or revealed. InkZero AR keeps that information in view while the player plays the game the way it is always played. The overlay can sit on the mat under the cards, on a panel beside the mat, or both (the hybrid).

![The three overlay placements: on the mat, on a panel, and the hybrid](ar/docs/proposal/figures/fig05_placements.svg)

It is designed as a free practice tool for casual play. It is not for tournament play. Panel thumbnails come from Lorcast, a public card database, and are built into the app. No card image files are stored in this repo. The proposal PDF includes two credited photos of Lorcana cards on a table. Deck lists come from published tournament lists.

## Course project

InkZero AR is a course project for HCC 552, AR/VR Design and Research, at Grand Valley State University, Fall 2026. The proposal is the place to start: [PDF](ar/docs/proposal/proposal.pdf), [Markdown](ar/docs/proposal/proposal.md).

## Layout

```
ar/docs/proposal/    the proposal, its figures, and the slides once presented
ar/docs/uml/         use case, class, sequence, package and deployment diagrams, each with a guide
ar/docs/naming.md    every package, class, field and method name, and the naming rules
ar/board_states/     the board-state file: the table at one moment, from recorded games
ar/tools/            small scripts that are not the app
ar/InkZeroAR/        the Unity project, from Sprint 1
```

The panel's 20 card images are not in this repo. A fresh clone needs them in `ar/InkZeroAR/Assets/Resources/Thumbnails/`, a folder git ignores. Each image is named the card's full name as the board-state file writes it, such as `Darkwing Duck - Crime Fighter`, and has Texture Type set to Sprite (2D and UI) in Unity's import settings. The demo's images also have Generate Mipmaps on, with Trilinear filtering and Aniso Level 4. When a card's image is missing, the app writes the card's name to the log, and that card's panel row keeps its gray tile while OverlayDrawer's Thumbnail Placeholder slot is empty.

## Author and license

Arthur Bowman, M.S. in Artificial Intelligence, Grand Valley State University.

[MIT License](LICENSE) for the code and documents. Card data, card images, and third-party photos and screenshots are not covered by it. The two photos in the proposal are credited there to the photographer.

We are expressly prohibited from charging you to use or access this content. InkZero AR is not published, endorsed, or specifically approved by Disney or Ravensburger. For more information about Disney Lorcana TCG, visit disneylorcana.com.

## AI use

I used Claude, an AI assistant, as a tool to help draft and edit the documents in this repo. The design and the judgment behind it are mine.
