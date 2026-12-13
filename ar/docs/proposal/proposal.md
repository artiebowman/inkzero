# InkZero AR

<p class="byline">Arthur Bowman · Solo project<br>HCC 552, AR/VR Design and Research · Fall 2026<br>Updated November 6, 2026</p>

<div class="box" markdown="1">

<p class="boxtitle">Project update</p>

InkZero AR is a display for a passthrough headset. It shows a Disney Lorcana player what has been seen of the opponent's cards and the chance that each card is drawn next. This update follows feedback in class on the October 19 proposal.

Key changes:

- The test is now a small pilot study with four Lorcana players. It measures how quickly and accurately they answer questions about the opponent's cards. The technical checks (correctness, latency and stability) now run as setup checks before the first session.
- I added a third overlay placement, the hybrid, which I suggested in class. It shows the rows on the mat and the panel beside the mat together. The study compares all three placements against no overlay.
- The build loads board states, single moments from recorded championship games, in place of stepping through a game turn by turn.
- I added a sixth pip, in play. Pips are the small marks that show where each copy of a card has gone, so each row now also marks copies on the table.
- Figures 1 and 2 are new photos of Lorcana cards and of a game in play. Figure 5 now shows the hybrid, and Figure 7 shows six pips. Figures 9, 10 and 11 are new: one study session, each participant's order of conditions, and the results table. Figures 1, 2, 5, 9, 10 and 11 answer the request in class for an extra visual. Figure 6 is now a screenshot from Dreamborn, a deck-building site, and Figures 3, 4 and 8 are updated to match.

<p class="boxnote">Key terms are in bold at their first mention in the main text and defined in Appendix A.</p>

</div>

## Background: Disney Lorcana

**Disney Lorcana** is a trading card game made by Ravensburger under a Disney license, usually played one-on-one. Each player brings a deck of 60 or more cards, with at most four copies of any one card. There are six ink colors. Most cards have one color, and a few have two. A deck uses up to two colors, and players name decks by their colors, such as Amber/Steel. A player pays for cards with ink. Once per turn they can reveal a card from their hand and put it face-down into a pile called the **inkwell**. The card usually stays there for the rest of the game. Most cards are characters, which go on the table and can earn **lore**, the score. The first player to 20 lore wins. Other card types are actions, which take effect once, and items and locations, which stay on the table. Used actions and banished characters go face-up into a discard pile. Each player usually lays their cards on a playmat, a rubber mat about the size of a placemat. Figure 1 shows a few cards on a playmat.

<div class="pb"></div>

<div class="pair" markdown="1">

*Figure 1. Lorcana cards on a playmat. (Photo in the PDF.)*

*Figure 2. A casual game. Each card faces its owner. (Photo in the PDF.)*

</div>

<p class="paircredit">Photos: James Bricknell, CNET (Bricknell, 2025).</p>

## Motivation

InkZero AR comes from a problem I see at the table. Players lose track of what they have seen of the opponent's cards.

Each player's hand is hidden from the opponent. In my experience, good players tend to be predictable because they play **meta decks**, the decks that are winning tournaments right now. A player who knows the meta decks can work out much of the hidden information at the table. New players more often lose to **cognitive load** than to strategy. Cognitive load is how much a player has to hold in working memory at once. A new player has to keep track of what is legal, what is under threat, what they were shown and forgot, and what the opponent likely holds. Over a game, a player is shown many of the opponent's cards but has to remember them. If two of the four copies of a card are already in the opponent's inkwell, that card is less likely to come next.

Digital card games can give players trackers for these questions. At a physical table, players have little help. The tournament rules allow no notes during a match other than lore totals (Ravensburger, 2026c, section 5.2). The opponent's cards also face the opponent, so every one of them is upside down from the player's seat (Figure 2). To read one, a player has to picture it the right way up or ask. A player who looks away from the table can miss a card being shown. The help should appear where the player is already looking. The help shows what the player has seen and the chance of each next draw. It makes no guess about what the opponent holds. InkZero AR is a practice tool for casual games, not for tournament play.

I play competitive Lorcana at tournaments and at local game stores in the region. A practice tool that helps a player see the hidden information at the table would be valuable to me. I asked other players if they would try one out, and they said yes. My background is in design, animation and brand management. I use that experience in the overlay design.

I came up with InkZero while applying to the M.S. in Artificial Intelligence at Grand Valley State University, as an idea for a master's project. I named it in my application as work I wanted to do here. It has three parts. The recognition part would read the cards with a camera. The engine part would predict the opponent's plays. The AR part shows the help in a headset. This course is the place to build the AR part. This proposal covers only that part.

<div class="pb"></div>

## AR research question

My question is how a **passthrough headset** should show hidden-information help during live play of a physical card game, so the player can still play a normal game. A passthrough headset is an augmented-reality (AR) headset whose cameras show the room around the player, with graphics drawn on top.

A headset lets the help sit on the table itself, where the player is already looking. A phone or tablet beside the mat would make the player look away. In PokAR (Gamba and Monroy-Hernández, 2023), players looked at the game through a phone, and the two most experienced players rated three of its on-screen features as leaning harmful. Today's headsets are heavy, but the same overlay could move to smart glasses as they improve.

Like most human-computer interaction (HCI) work, this project has a design part, a build part and a test part. The design is three **overlay placements**: rows drawn on the mat under the opponent's cards, a panel beside the mat, and a **hybrid** of the two. The build is the display itself. The test is a small pilot study that compares the placements against no overlay.

Five design considerations follow from the research question:

- The overlay should not change how the game is played.
- The player should be able to keep their eyes on the opponent's side of the table.
- Each overlay should be quick to read.
- The overlay should be passive, so it does not interrupt play.
- The player should not need to touch it after setup.

In the study, players do not play a full game. They answer questions about a still board. The pilot study, described under How I will test it, is built to answer three research questions:

<div class="rqs" markdown="1">

- <span class="rq">RQ1.</span> How much does each overlay placement change answer time and accuracy for a player who joins a game partway through, compared with no overlay?
- <span class="rq">RQ2.</span> How do the three overlay placements compare on answer time and accuracy?
- <span class="rq">RQ3.</span> How do players rate the usability of each overlay placement and of no overlay, and which do they prefer?

</div>

<div class="pb"></div>

## Related work and the research gap

Nobody I found has shown hidden-information help for a physical card game on a passthrough headset. The closest related work is in the table below.

Each of these works covers part of the problem. None combines physical cards, a headset the player wears, and help that tracks hidden information for that player. What the rows show is not new. Digital card games already track seen cards and draw chances for players. The new part is showing that help at a physical table in a headset, and finding where to put it. For that reason I framed the project as a design question about where to show the help.

| Work | Game | Device | For whom | What is missing | What I take |
|---|---|---|---|---|---|
| cARcassonne (Kadish et al., 2022) | Carcassonne, a tile board game | HoloLens 2 headset | Novice players | The board and tiles were virtual, tiles were drawn from a shared stack, and no player held private information | A model that scores likely tile placements for a novice player in a headset. The paper describes cues only for whether a tile placement was legal, and does not report showing the scores to the player |
| PokAR (Gamba and Monroy-Hernández, 2023) | Heads-up Texas hold'em, two-player poker, with physical cards | A phone running a Snapchat lens, a camera filter | The players at the table | Showed live chip counts and action buttons, and left odds as future work | Its two most experienced players rated three of its on-screen features as leaning harmful. So the InkZero overlay is passive and small |
| TCG-AR (Cioppa et al., 2026) | The Pokémon card game, with physical cards | One overhead camera, extra side cameras, and a computer | Stream viewers through broadcast software, not the players | It gives no play advice. It reads face-down cards only as card backs and does not track hidden zones. The operator types in by hand what the camera can't see, such as health | A starting point for card recognition in future work |
| Mah-Jongg in AR (Szalavári et al., 1998) | Mahjong with virtual tiles | See-through headsets | The players | Virtual tiles, no likelihood readout | Help shown only in each player's own view. The InkZero overlay uses the same privacy model |
| Official Lorcana Challenge stream overlay (Ravensburger, 2026a) | Lorcana, physical cards | Overhead camera and a stream graphic | Viewers | Shows lore, player names and ink colors in a fixed graphic beside the mat. It tracks nothing hidden | A fixed panel beside the mat is already how this game is shown to a 2D audience. The panel overlay placement tests whether the same shape works as a 3D object beside a physical mat |

<p class="note">I searched arXiv, Google Scholar, the ACM and IEEE libraries, Google Patents, the app stores and GitHub, and I asked players in the competitive scene.</p>

<div class="pb"></div>

## Proposed solution

My proposed solution is a headset display that shows the help right at the table. It is the AR part of InkZero. The engine part, which would predict the opponent's plays, is future work, so this project uses a simple counting step in its place, called CountingEngine. That keeps the focus on the display.

The rest of this section walks through the display in seven parts, starting below with what the player sees:

1. What the player sees
2. Tracking the mat
3. Three placements
4. Pips and the draw chance
5. Logging each copy
6. Software design
7. The board states

### 1. What the player sees

The player wears a passthrough headset and plays a normal game. The headset shows a row for each card in the opponent's deck. Each row has small marks called **pips**, one per copy, that show where each copy has gone. A number shows how likely that card is to be the next draw (Figure 3).

In a live game, card recognition would update the rows as play goes on. That is future work. In this project, the rows come from **board states** instead. A board state is the table at one moment, saved in a file. It records the opponent's deck list, which card sits where, and where every known copy has gone.

![Figure 3](figures/fig03_row.svg)

*Figure 3. One panel row. Two pips show copies in the inkwell and the discard, and two are blank. The chance is 2 unseen copies out of 44 unseen cards, or 4.5%.*

The labels in the figures are only for the reader. In the headset, a row shows just the icons and the number, plus a thumbnail in the panel. Each of the six pip icons stands for one place a copy can be. They should be clear enough that a player learns them once. If study answers or comments show an icon is hard to remember, I plan to redesign it or add a label.

<div class="pb"></div>

### 2. Tracking the mat

For the proposed solution to work, the headset needs to know where each card is on the table. In the full InkZero project, card recognition would do this. That part is future work, so this project tracks the mat instead. The mat stays still and has a fixed spot for each card, so the headset only has to find it once. Lorcana players tend to lay out their cards the same way. From the player’s seat, the opponent’s inkwell runs along the far edge of their mat, fanned so the cards can be counted. The play area is nearest the player. The deck and discard sit at the opponent’s corner, discard above deck. For this project, I track only the opponent’s side to keep the build manageable. The player’s own side is listed under Positioning and future work.

![Figure 4](figures/fig04_mat.svg)

*Figure 4. The opponent’s mat to scale, 24 by 14 inches (610 by 356 mm), as its owner sees it, with every position named and the four corner markers shown. From the player’s seat it is turned around, as in Figure 5.*

To make mat tracking work, I designed my own mat for the project (Figure 4). Most playmats, including official ones, show only artwork, so players place their cards freely. Some mats do mark card positions, but they can be awkward to use. My mat is a standard-size playmat with a printed position for each card, like blocking marks on a film set. Each board state lists which card sits in which position. Each play position is 91 mm wide, so a sleeved card fits even when it is turned sideways. The mat holds ten inkwell positions, eight play positions, a deck and a discard. For the study, I plan to print a separate mat sheet for each board state, with pre-staged cards, to make setup faster. Every sheet sits in the same fixed frame.

The headset needs to know where the mat is. I plan to design a setup step where I pinch at each of the mat’s four corners to place a marker there. With those four markers, the headset knows where every printed position is. It works like a corner pin in After Effects, which places a flat image by its four corners. During play, the player does not touch anything. I plan to build the overlays in Unity first, on a flat photo of the mat. Once they look right, I move to the headset to check anchoring and glare before running the study.

![Figure 5](figures/fig05_placements.svg)

*Figure 5. The three overlay placements from above: A on the mat, B on a panel beside the mat, and C the hybrid. Not to scale, with sample numbers.*

### 3. Three placements

With the mat tracked, the next question is where to put the overlay. I plan to test two kinds of placement: on the mat and off the mat. Then I combine them into a third, the hybrid. Willett et al. (2017) call help shown near the thing it is about **situated**, and situated help drawn on each thing itself **embedded**. The on-mat rows are embedded, so each row is easy to tie to its card. The off-mat panel is situated. It looks like a heads-up display from a stream or video game, but it stays fixed beside the mat instead of following the player's head. I compare all three with each other and with no overlay. Each placement uses one visual style, my own design. The study compares where the overlay sits, not how it looks.

- *A. On the mat.* Each row is drawn under its card and faces the player, even though the card faces the opponent. The **five counts** (hand, inkwell, deck, discard and lore) sit in a strip on the near edge of the opponent's mat. Only cards in play get a row, so this placement shows less than the others.
- *B. Off the mat, on a panel.* Every card in the deck list gets a row in one fixed panel beside the mat, with the five counts at the top. Nothing is drawn on the cards or the mat.
- *C. Hybrid.* Both together: the on-mat rows and counts strip, plus the full panel. A card in play shows its row in both places.

All three are passive and private to the player wearing the headset, as shown in Figure 5.

### 4. Pips and the draw chance

Every row has two parts: the pips and the number. In the panel, every card in the opponent's deck list gets a row. Any card can matter, and a card's value changes as the game goes on. A low-cost card can be vital on turn two and weak late in the game. On the mat, only cards in play get a row, since those are the only cards there to draw under.

- *The pips.* One small mark per copy in the deck list, up to four, each showing where that copy is. Lorcana players already see decks this way. The deck-building site Dreamborn shows each card with a count, such as 4x, and one row per card in its list view (Dreamborn, n.d.; Figure 6). The pips follow the same idea, one mark per copy.
- *The number.* The chance that card is the opponent's next draw. For example, if 2 copies are still unseen and 44 cards are unseen, the chance is 2 out of 44, or 4.5%. A copy is **unseen** if it has a blank pip or I saw it go back into the deck. The unseen cards are the deck, the unrevealed hand, and any face-down card nobody can name. The hand counts because the player can't tell which unseen cards are in the hand and which are in the deck. The limits of this count are listed under Known limitations.

The overlay also shows five counts: the opponent's hand, inkwell, deck, discard and lore. Players ask each other for these numbers at the table. The rules make the inkwell count public (Ravensburger, 2025a, section 8.5.4), and the rest can be counted by looking. Lore must be announced with each new total (Ravensburger, 2026c, section 5.4). Players usually track it on paper, a counter or the companion app. With the counts in the headset, a player can check them without looking away from the opponent. In this project, all five come from the board state.

Two details apply only to the panel. Each panel row has a small thumbnail of its card, since the card isn't under the row. The panel lists cards the way deck sites like Dreamborn do: by card type, then by ink cost from low to high.

![Figure 6](figures/fig06_dreamborn.png)

*Figure 6. Part of a public 60-card deck in Dreamborn's list view, one row per card with its count, such as 4x. Screenshot from dreamborn.ink, November 2026.*

### 5. Logging each copy

For the pips to be right, I need a record of where every copy has gone at each board state. I build it by watching the recorded game up to that moment, described under The board states, and logging every card I see move. Most cards are easy to follow, because the game shows them to both players. Two facts cover most of it:

- A card put into the inkwell is shown to both players first, and it stays face-up until the end of that turn, unless a card effect inks it face-down (Ravensburger, 2026c, section 5.5).
- Some card effects make a player show their hand, or put a card back into their deck.

Two kinds of effect are the exception. They put a card on the table that nobody can see. One puts a card into the inkwell face-down without showing it. The other is **Boost**, a keyword that puts the top card of the deck face-down under a character (Ravensburger, 2025b). No player may look at those cards, and a face-down card is not in play (Ravensburger, 2025a, section 8.5.3; 2026d, sections 5.1.1.5 and 5.1.1.10). I log such a card as unknown at its position. For the odds, it counts like a card still in the deck, so its copy keeps a blank pip.

Each pip shows where a copy has gone. Figure 7 shows the six icons.

<div class="pb"></div>

![Figure 7](figures/fig07_pips.svg)

*Figure 7. The six pip icons: inkwell, discard, deck, hand, in play and blank.*

A pip shows only what I saw happen:

- *Inkwell.* Seen being revealed and put into the inkwell.
- *Discard.* Seen going to the discard pile.
- *Deck.* Seen going back into the deck by a card effect.
- *Hand.* Seen in a hand reveal, or returned to hand from the table, and not played since.
- *In play.* Seen on the table.
- *Blank.* Not seen yet. The copy is in the opponent's hand or deck, or was placed face-down by an effect, such as Boost.

### 6. Software design

I plan to build the overlay app in Unity, a game engine. One app draws all three placements, and the laptop switches between them. The code is split into scripts, small files that each do one job: five that do the work, and four simple data types they pass between them. The scripts are grouped into four folders by role: reading the board, game data, the engine and the overlay. I planned the code in UML, a standard way to diagram software. The diagrams are in the project repository (github.com/artiebowman/inkzero), and I update them to the names used here in Sprint 1. Appendix B lists the rules I used to name the code.

Everything starts from the board-state file, a text file built into the app. In live play, a camera would read the table. Here the file stands in for it. For each board state, the file holds the opponent's deck list, which card sits in which position on the mat, and where every known copy has gone. The overlay shows that record to the player, and the study's answer key comes from the same record.

![Figure 8](figures/fig08_pipeline.svg)

*Figure 8. The pipeline. Each box is the laptop, the board-state file or one of the five scripts, and the arrows show the main data flow.*

<div class="pb"></div>

The five scripts, in the order the data flows through them (Figure 8), are:

- *BoardStateLoader* (LoadBoardStates). Reads the board-state file into GameState once, when the app starts.
- *GameState* (NextBoardState, PreviousBoardState, LoadBoardState). Holds the current board state. It steps to the next or previous state, or loads one by its number. The other scripts read from it.
- *CountingEngine* (BuildOverlayRows). Works out the pips and the numbers from GameState. For now it only does arithmetic, standing in for the full engine, which is future work. The five counts are read straight from GameState.
- *OverlayDrawer* (DrawOverlay, PinMat, SetOverlayPlacement). Draws the rows and counts in passthrough, anchored to the mat. It takes the four corner markers at setup, and places them again only when I start that from the laptop, so a stray pinch during play can't move the mat. It also switches between on the mat, the panel, the hybrid and none.
- *LaptopController* (OnLaptopCommand). Takes commands from the laptop: set the placement or none, step to the next or previous state, load a state by its number, or place the corner markers again. Then it has CountingEngine rebuild the rows and OverlayDrawer redraw them.

The four data types carry the information between the scripts:

- *Card.* One line of the deck list, with its name, how many copies are in the deck, its type and its ink cost.
- *MatPosition.* A marked spot on the mat, such as play-3 or inkwell-7, with its distance in millimeters from the mat's corner.
- *BoardState.* One board state, with which card sits in which position, where each known copy has gone, and the hand and lore counts.
- *OverlayRow.* What the display draws for one card, with its pips, its number, and where any copies in play sit.

Three short lists of fixed choices go with them. C# calls these enums.

- *CardZone.* The places a copy can be: inkwell, discard, deck, hand, in play, or not seen yet.
- *MatArea.* The four regions of the mat: inkwell, play, deck and discard.
- *OverlayPlacement.* On the mat, on a panel, the hybrid, or none.

During the study, I run everything from a laptop. It sends commands to the headset over a USB cable, so the study does not depend on the room's Wi-Fi. The headset runs Android, so I plan to set up the cable link with adb port forwarding, an Android developer tool.

The design leaves room for the rest of InkZero. In live play, card recognition would replace BoardStateLoader and LaptopController, and GameState and OverlayDrawer would not change. A machine-learning engine would replace CountingEngine alone.

<div class="pb"></div>

### 7. The board states

Every question in the study is about a board state, so how the states are chosen matters. This section covers where they come from, which decks they use, and how each moment is picked.

The states come from recorded games at the North America Championship (Ravensburger, 2026b). Every play in them happened in a real game between strong players. I did not set up any of them, so the boards look like actual play and can't be tailored to the overlay. Each state is captured just before the opponent ends a turn, and I log it as described under Logging each copy, like a continuity log on a film set. Every pip and every number then has a correct answer I can check.

I use five decks from the championship, each with its published list: four for the scored part of the study and one for practice. Four are needed because each **condition**, one of the four ways the help is shown, gets its own opponent deck in a session. That way, a participant never answers questions about a deck whose list they saw in another condition. Decks are named by their two ink colors, as described under Background. Decks A and B, Emerald/Steel and Amber/Amethyst, come from the two players in the **title match**, the last match of the championship. Deck C, Amber/Steel, comes from a quarterfinal, and deck D, Amber/Emerald, from a top-16 match. The practice deck, Amethyst/Emerald, comes from a Saturday feature match shown on the main stream.

Each deck gives two states, an early one and a later one, so there are eight in all. No two come from the same game and seat. A match is several games, and each game has two seats, one per player and deck. The class demos and the study use the same eight.

To keep from choosing states that favor the overlay, I fixed a selection rule before logging any of them. Every state has to fit the mat, since the overlay finds each card by its printed position. That means at most eight play positions and ten inkwell positions on the opponent's side. A stack, such as a character with a card under it, takes one position, and so does each item.

- *Early state.* The first end of an opponent turn, from their fourth turn on, that fits the mat and has no face-down card nobody can name, such as a Boost card. Starting at turn four means the board has enough on it to ask about. Keeping these cards out means every card on the table can be named.
- *Later state.* The first end of an opponent turn, from their seventh turn on, that fits the mat and has two copies of the same card, same name and version, in the discard. The two copies give the discard question something to count. A Boost card is allowed here, since real games have them, and the card under it is logged as unknown.

If no turn in a game fits, I use the next game of the same match not already used from that seat. The practice state follows the early-state rule. I confirm every turn on video before a state goes into the study.

Championship games are my first choice, because the plays are strong and nobody at the table knew about the study. If logging them is too slow, or the broadcast does not show every card, I plan to use the **casual-game fallback**: recording casual games of my own, at least two games for each of four opponent decks, plus one for practice. My opponents agree to be recorded and play meta decks without ink drops, described under Assumptions for the build, so the counting works the same. I write down each opponent's list before the game, film it from overhead, and call out each play. States come only from the opponent's seat, since I'd be playing the other side and could steer my own plays. The same selection rule applies. I plan to choose between the recordings and my own games before the **dry run**, a practice session before the first participant.

<div class="pb"></div>

## How I will test it

This section covers how I test the three overlay placements. The study checks whether they do their job: helping a player read the opponent's cards quickly and correctly. It compares each one with no overlay, and it is built to answer RQ1 to RQ3, listed under AR research question. Following feedback in class, I plan to run it as a small pilot study with Lorcana players. Players answer questions about a still board, not live play. The difference between a still board and live play is listed under Known limitations. The technical checks from my original proposal still run, but as **setup checks** before the first session, not as results.

### Conditions

A condition is one setup the participant answers questions in: one of the three overlay placements, or no overlay at all. Comparing the four conditions answers RQ1 and RQ2. Every participant sees all four. Figure 5 shows the three placements.

- *On the mat.* A row under each of the opponent's cards in play, and the counts strip on the near edge of the opponent's mat. Only cards in play get a row.
- *On a panel.* A row for every card in the deck list, and the counts, in one fixed panel beside the mat.
- *Hybrid.* Both together: the rows and counts strip on the mat, and the full panel beside it.
- *No overlay.* Nothing is drawn. It stands for a player at a normal table who missed the game so far.

The headset stays on during the questions in every condition, so all four are seen through the same passthrough, and the headset itself is not what makes one condition different.

The conditions give the participant different information, so some questions are harder without help. Without an overlay, the participant has only the deck name, what's on the table and what they already know about the meta decks. Some questions can't be answered from that, so the participant can say "don't know." When I score the audio, each answer is marked right, wrong or "don't know," as described under Measurements. The panel and the hybrid add the deck list and what has been seen. The on-mat rows show what has been seen only for cards in play, and no deck list.

Without an overlay, I expect mostly "don't know" on questions 1, 3 and 5, listed under The task, and on the inkwell form of question 2, since cards inked before this turn are face-down. The no-overlay condition mainly gives a baseline for time and a reference point for usability. I do not have an expected result for RQ2, how the three overlay placements compare.

<div class="pb"></div>

### Participants

Participants are volunteers from local game stores. The overlay is meant for any player who wants to get better, including new players. I start with players who know the game, so any trouble comes from the overlay, not the rules. The background questions, described under Session plan, check how much they have played. A study with newer players is future work. Each participant gets a booster pack, a sealed pack of Lorcana cards, as a thank-you, whether or not they finish.

I plan for four participants, one for each of the four condition orders. A player may get faster with practice or tire over a session. These are called **order effects**. To even them out, I counterbalance the order with a **balanced Latin square**, a set of orders where each condition comes in each position once, described under Session plan. That way, no condition gains or loses just from where it falls. If someone stops partway, I note their answers separately, leave them out of the main results table and plan to rerun their order with a new volunteer. If fewer than four take part, I plan to report what I have and say the results are incomplete.

Each session should take under an hour. I check that in a dry run before the first participant and adjust the session if it runs over. In the dry run, I plan to have a Lorcana player who is not one of the four participants take the participant's place.

### The task

The task recreates the moment the overlay is meant for. This part covers why the participant drops in, how the table is staged, the five questions, and how each state is timed.

At a real table, a player can lose track for many reasons: pressure, anxiety, a loud moment at the next table, a weaker memory, or an accessibility need. The participant drops into a game partway through, which stands for that moment, when a player doesn't remember what has happened, for whatever reason. The study asks which placement helps most in that moment. Each board state, described under The board states, is captured just before the opponent ends their turn, so any card inked that turn is still face-up. At the start of each state, I tell the participant the opponent's deck name, which is its two ink colors, such as Amber/Steel. Players can often tell the colors from the cards on the board. I say them anyway so every participant starts with the same information.

Only the opponent's side is staged, since the overlay only covers that side. Each state is staged on its own printed mat sheet, as described under Tracking the mat. Each hidden card is shown as a card back. Any card I don't own is a printed proxy, a paper printout that stands in for the card. The opponent's hand is fanned face-down at a marked spot on the frame, beside the mat, so it can be counted by eye. The discard pile holds the same cards as in the recorded game, since it is public. The participant may look through it. That time counts toward the answer time. The deck stack stays untouched. If the participant needs its count, they ask me for it, as described below.

For each state I ask five questions, and the participant answers out loud:

<div class="rqs qs" markdown="1">

- <span class="rq">Q1.</span> How many copies of [card] are known so far, including any in play?
- <span class="rq">Q2.</span> How many copies of [card] are in their [inkwell or discard]?
- <span class="rq">Q3.</span> What is the chance [card] is their next draw?
- <span class="rq">Q4.</span> How many cards are in their [deck or hand]?
- <span class="rq">Q5.</span> Which card are they most likely to draw next?

</div>

Questions 2 and 4 each have two forms. In each condition, the first state asks about the inkwell and the deck, and the second asks about the discard and the hand. The five questions run in the same order in every state and every condition. Questions 1, 2 and 3 each use a different card, and the card in question 3 is not one of the right answers to question 5. That keeps one answer from giving away another.

On the mat, only cards in play get a row, so which cards the questions ask about matters for a fair comparison. I fixed a rule for the cards in questions 1 to 3 before the study. A card is in play if at least one copy is face-up in a play position. Where the state allows, two of the three are about cards in play and one is not, so every placement is tested on cards the on-mat rows show and on cards they leave out. If the board has only one card in play, one question is about it. I report how many in-play questions each state has. On-mat answers are reported separately for cards in play and cards not in play. Question 5 is also reported on its own, since on the mat it only covers cards in play.

Two sets of questions are compared:

- *RQ1 set.* The discard form of question 2, and question 4. Every condition can answer these, since the discard can be looked through and each count can be counted or asked for.
- *RQ2 set.* Questions 1 to 3 about cards in play, and question 4. Every placement shows these.

Each state starts the same way: the headset goes on and I say the deck name. The participant looks over the board and says "ready" when they want the first question, and I read question 1. There is no time limit before "ready." On the audio, I time the gap from the end of the deck name to "ready" and report it for each condition. This time to ready shows how long the board takes to read in each condition before the first question. A placement that is easier to take in at a glance may get to "ready" sooner.

At a table, a player who asks for the deck count waits while the opponent counts it. Asking me is faster. To match that wait, when a participant asks, I tell them the number right away from my run sheet, my printed session script, then add a standard counting time to that answer, in both answer times, described under Measurements. The added time is my average seconds per card, from counting a deck three times before the study, times the number of cards in the deck. I use my own rate so every participant gets the same added time. I add it once per state, to the answer where the participant first asks.

### Session plan

Every participant follows the same plan, so the sessions can be compared. Figure 9 shows one session from start to finish.

![Figure 9](figures/fig09_session_flow.svg)

*Figure 9. One study session, from the info sheet to the ranking. The gray boxes are the scored board states. The second condition box runs three times, once for each of the other conditions.*

<div class="pb"></div>

1. *Info sheet.* It says InkZero AR is a practice tool for casual games, not for tournament play. It asks participants to tell me what doesn't work, explains what I record, and says they can stop at any time. The participant then agrees out loud at the start of the recording. Then I ask a few background questions:
    - which set, or release of cards, they started playing with
    - how often they play, and whether they have played in a Disney Lorcana Challenge or a Challenge Championship Qualifier, the large official tournaments
    - how well they know each study deck: 1, not at all; 2, played against it or seen the list; 3, played it
    - whether they watched any of the championship games the states come from
    - how they usually keep track of cards or lore
    - whether they wear glasses and whether they have used a headset before
    - that they are 18 or older

    These show how experienced each participant is and how well they know each deck, since both could change their answers. I report the answers by participant number. For each condition, I note how well that participant knew its deck and whether they had seen its games.

2. *Pip walkthrough and practice.* Before the headset goes on, I walk through the six pip icons on a printed sheet, and I tell the participant they can ask for the deck count at any time. Then the participant answers five practice questions on the practice state, one of each type, in their first condition. These are not scored, and I give the right answer after each one so the participant learns the format. For the deck form of practice question 4, every participant asks me for the deck count once, even if the overlay shows it, so every participant has tried asking before any answer counts. The practice also rehearses saying the **finish word**, a word such as "done" that ends an answer, described under Measurements.

3. *Each condition.* Two board states with five questions each, so ten scored questions per condition. Each condition after the first starts with two short practice questions on the practice state, not scored, so the participant sees the new condition before any answer counts.

4. *After each condition.* The usability (**SUS**) sheet, described under Measurements, and one open question, "What helped, and what got in the way?"

5. *Ranking.* At the end, the participant ranks the four conditions from most to least preferred.

The headset comes off while I reset the mat and while the participant fills in each sheet.

Every participant goes through the same board states in the same order, starting with the practice state. Only the order of the four conditions changes. The four orders form the balanced Latin square: across four participants, each condition comes first, second, third and fourth once, and each one comes right before every other one once. Each order is used once, as shown in Figure 10.

Each deck's two states stay together in the same condition, with the early state first. The decks always come in the same order, deck A to deck D. Each participant's first condition gets deck A, the second gets deck B, and so on. Since the condition order rotates, each deck is seen under a different condition by each of the four participants. The later state's questions use no card from the early state's questions, and no card in questions 1 to 3 is in another study deck's list, so a list seen in one condition can't help in another. Some cards share a name but come in different versions, so a card here means its full name and version.

![Figure 10](figures/fig10_order_grid.svg)

*Figure 10. The order of the four conditions for each participant. Each row is one session, read left to right, and each column keeps the same deck. The practice state is not shown.*

During a session, I run everything from the laptop, using the commands described under Software design. If the participant says the overlay is missing or off its card during a question, that answer is voided, meaning it is not scored. I place the corner markers again or reload the state, then ask the question again. Timing starts from the end of the repeat. Voided and repeated answers are flagged and counted.

<div class="pb"></div>

### Measurements

Each measure ties to a research question. Answer time and accuracy answer RQ1 and RQ2. Usability, the ranking and the comments answer RQ3. Time to ready adds context for RQ1 and RQ2.

- *Answer time.* I record two times for each answer, both from the end of the question: one to the start of the answer, and one to the finish word. The time to the start shows how quickly a participant commits. The time to the finish word also covers any checking before they finish. The start is the first number or card name they give as their answer. Working out loud, "um" and a request for the deck count do not count as the start. If they change their answer, the start time uses the first answer, and the finish time still ends at the finish word. If the finish word is missed, the end of the last answer is used. Both times include any added counting time, described under The task.

    I time the answers by hand from the audio waveform. The files are renamed with codes, so I can't tell the condition from the file. The timing is only partly blind, since I run the sessions myself and may remember some of them. Unclear or missed times are flagged. One goal of the pilot is to find which time is more reliable for a larger study, so I plan to re-time the first session about a week later and report the average difference in seconds for each time.

- *Accuracy.* Each answer is scored right, wrong or "don't know" against an answer key. I work out the key by hand for every board state, so it does not depend on the counting script, CountingEngine, then check it against CountingEngine. One state per deck is also rechecked against the recording. If a participant changes their answer before the finish word, the last answer counts, since that is the one they would act on. For each condition, I report the percentage right and the percentage "don't know," out of all forty answers in that condition. Each question type has its own scoring rule:

    - Questions 1, 2 and 4: the answer must be exact. For question 1, a known copy is any copy with a pip other than blank, including a copy with the deck pip.
    - Question 3: a chance, as a percentage or a fraction, counts as right within one percentage point, to allow for rounding in the head, such as 5% for 4.5%.
    - Question 5: any card tied for the top counts. I report how many cards tie in each state, since more ties make a right answer easier. I also report the chance that a card named at random from the deck list would be right.

- *Usability.* The System Usability Scale (SUS) is ten statements, each rated from 1 (strongly disagree) to 5 (strongly agree). The ratings are scored the standard way, from 0 to 100 (Brooke, 1996). I change the word "system" to "layout" so the same sheet works in every condition, and explain that "layout" means how the information was shown. Participants fill in one sheet per condition. The no-overlay SUS score is a reference point, not a direct comparison, since some statements read oddly without an overlay.
- *Time to ready.* Described under The task.
- *Comments and ranking.* I ask the open question out loud after each condition. From the audio, I transcribe the replies and anything the participant says while working out an answer. I group the comments by theme, such as glare or clutter, and report the ones that come from two or more participants, so one person's view is not reported as a shared theme. For the ranking, participants put the four conditions in order with no ties. I report how many ranked each condition first and the average rank of each.

<div class="pb"></div>

I plan to report the results for each condition in one table, Figure 11. The sample is too small for tests of statistical significance, so I do not run them. The pilot can suggest which overlay placement tends to do better and help plan a larger study.

<hr class="div">

| Measure | On the mat | On a panel | Hybrid | No overlay |
|---|---|---|---|---|
| Answer time to the start, all answered questions (s) | | | | |
| Answer time to the finish word, all answered questions (s) | | | | |
| Answer time to the start, RQ1 set: discard form of Q2, and Q4 (s) | | | | |
| Answer time to the start, RQ2 set: Q1–3 on cards in play, and Q4 (s) | | | | |
| Accuracy, all questions (%) | | | | |
| Accuracy, RQ2 set (%) | | | | |
| “Don’t know,” all questions (%) | | | | |
| Time to "ready" (s) | | | | |
| SUS (0–100) | | | | |
| First places and average rank | | | | |

<p class="tcap"><b>Figure 11.</b> <em>The results table, with one column per condition. Time and SUS cells will show the mean and range across participants. Accuracy and “don’t know” cells will show percentages. The final write-up will report the finish-word times for the RQ1 and RQ2 sets, the RQ1 times without the added counting time, accuracy on the RQ1 set, and the on-mat split by cards in play. It will also cover deck-count requests, question 5 and the comments. The table stays blank until the study is run.</em></p>

<div class="pb"></div>

These rules keep the conditions comparable, and they are the same in every condition:

- For answer time, I leave out "don't know" answers, since those can be quick and would make a condition look faster than it is. Right and wrong answers both stay in. Without an overlay, more of the hard questions may be "don't know," so those times may rest on easier questions. I report how many answers each time is based on.
- I take each participant's median time per condition, so one slow answer, like a deck-count request, does not skew it. I report the mean and range of those medians for both answer times. I also report how often each condition needed the deck count, since the median can hide that cost.
- For time to ready, I average each participant's two states per condition, then report the mean and range.

Each research question uses these numbers:

- RQ1 compares answer times on the RQ1 set, described under The task. Without an overlay, the deck form of question 4 usually includes the added counting time, so I also report the RQ1 times without it. For accuracy, RQ1 compares the percentage right on all questions, with "don't know" reported separately. Without an overlay the participant has no deck list, so I expect the panel and the hybrid to score higher on all questions. The on-mat placement may gain less, since it shows only cards in play. I also report accuracy on the RQ1 set.
- RQ2 compares the three placements on time and accuracy for the RQ2 set, described under The task.
- RQ3 uses the SUS mean and range, the ranking as first places and average rank, and the comment themes.

### Setup checks

Before any participant, I need to know the overlay shows the right thing in the right place. These checks run before the first session, and the correctness check runs again before each session. The dry run passes when the correctness check passes for every board state, the session takes under an hour, and each on-mat row stays over its own card through every board state, with the corner markers placed again at each reset, as in the study. Full-session drift is reported but is not part of the pass.

- *Correctness.* Before each session, I check the pips and numbers the overlay shows against my hand-worked answer key for every board state. I also check each printed sheet and its pre-staged cards against its board state. A wrong pip or number can be worse than none, because a player would act on it.
- *Latency.* In the dry run, I log the time from a load command to the overlay first appearing in the headset, in milliseconds. It is not part of the pass, since each new state loads while the headset is off.
- *Stability.* In the dry run, I measure how far the on-mat rows sit off their cards right after the corner markers are placed, and how far they drift within one board state and over a full-length session, including each time the headset comes off. I place the corner markers myself at setup, before the participant puts the headset on, so the dry run also checks that the rows stay in place when I hand the headset over. The dry-run mat sheet has a thin millimeter scale beside each play position, so I can read the drift from a headset screen recording. The study sheets leave the scale off. During the study I can't see what the participant sees, so I place the corner markers again at every reset.

### IRB

GVSU's Institutional Review Board (IRB) approves research with people. Its guidance says a class activity does not need IRB review when it is part of a course and is not designed to add to generalizable knowledge, meaning results meant to apply beyond this class (Grand Valley State University, 2020). As discussed in class, this pilot fits that guidance. It is part of the HCC 552 project, and its results are used only in this course. What I learn about the method may help me plan a later study, but the data would not be used there without IRB approval. I plan to confirm this with the instructor before the first session.

Taking part is voluntary, and participants are 18 or older. Each one reads the info sheet and agrees out loud at the start of the recording, with no signature, so no names are kept. Participants are numbered P1, P2 and so on. Anyone can stop at any time, including if the headset feels uncomfortable. I plan to wipe the headset's face pad and lenses between participants. Only audio is recorded in participant sessions. The recordings are stored privately, used only to time and transcribe answers, and deleted at the end of the semester. If the casual-game fallback is used, its overhead video shows only cards and hands, and is deleted at the end of the semester too.

If a larger InkZero study follows, it would go through GVSU's IRB before any data is collected. I plan to write the info sheet, the questions and the session script so that study could reuse them.

### Checkpoint and final

The class has two due dates, a checkpoint on Nov 11 and the final on Dec 7. Each has a set list of what will be done.

- Checkpoint, Nov 11:
    - deck A's two board states, drafted in Appendix C, confirmed on video
    - one of them loaded on the mat in the headset, with the correctness check passing for that state
    - the five questions written
    - a short demo video, if time allows
- Final, Dec 7:
    - all three overlay placements built
    - all states and answer keys done
    - the study kit printed and a dry run passed
    - the study run with four participants after the checkpoint, aiming to finish by about Nov 30
    - the results table filled in
- **Shorter-study fallback**: if the dry run has not passed by Nov 20, I plan to use only the early board state in each condition, so the study can still finish before the final. I then run the dry run again with only the early states, and it has to pass before the first session. The early state then asks the discard form of question 2 and the hand form of question 4, both in the RQ1 set. The inkwell form of question 2 and the deck form of question 4 are not asked. The early-state rule does not require any copies in the discard, so where the state allows, I pick a card for question 2 with at least one copy in the discard. Each condition then has five scored questions per participant, twenty across four participants, and one time to “ready.”

<div class="pb"></div>

## Scope for this project

This list sets what this project will deliver. Anything not on it, such as card recognition, is future work.

- A passive passthrough overlay for the opponent's side of the table. During play, the player does not touch it.
- A board-state file that holds, for each state, the opponent's deck list, where each card sits and where each known copy has gone. The file is included in the app when it is built, and states are picked from the laptop.
- For each card in the opponent's deck list, the pips and the next-draw chance: unseen copies divided by unseen cards.
- Five counts: hand, inkwell, deck, discard and lore.
- The rows and counts drawn in three overlay placements: on the mat, on a panel, and the hybrid.
- Eight board states from four opponent decks, no two from the same recorded game and seat, plus a practice state from a fifth deck.
- A pilot user study with four participants, comparing the three overlay placements and no overlay.
- Checkpoint, Nov 11, and final, Dec 7, as listed under Checkpoint and final.

## Timeline

The work runs in two sprints, one ending at the checkpoint and one at the final.

- Sprint 1, Oct 20 to Nov 11. Sprint 1 started with putting the UML diagrams in the repo. The four diagrams are:
    - a use case for the demo
    - a class diagram for the scripts and data types
    - a package diagram for how the four folders depend on each other
    - a sequence diagram for loading one board state

    They are drafted, and I update them to the current names before the checkpoint. Deliverable: the checkpoint items under Checkpoint and final.

- Sprint 2, Nov 12 to Dec 7. Sprint 2 has three parts:
    - Build. I build the panel and hybrid placements and the laptop commands, and log the rest of the states and answer keys. Test: the correctness check passes for every state.
    - Study kit and dry run. I print the mat sheets, stage the cards and write the run sheet and info sheet. Test: the dry run passes by Nov 20. If it does not, I use the shorter-study fallback under Checkpoint and final.
    - Study and write-up. I run four sessions, aiming to finish by about Nov 30, then time, score and fill in the results table.

    If the casual-game fallback is needed, the casual games are recorded before the dry run. The study window includes Thanksgiving week, so sessions are planned around it. Deliverable: the final items under Checkpoint and final, written up.

## Assumptions for the build

Each assumption sets a limit on what the build has to handle this semester.

- Decks of 60 or more cards. Sixty is the minimum, and competitive players tend to play exactly 60, because a smaller deck makes each card more likely to be drawn. The counting uses each deck list's own size.
- A card gets as many pips as copies in the deck list, up to four. The panel has one row per distinct card in the deck.
- The opponent decks are the five the board states come from: Emerald/Steel, Amber/Amethyst, Amber/Steel, Amber/Emerald and, for practice, Amethyst/Emerald. Other decks are future work.
- Each deck list is that player's own published list from the North America Championship. The lists for decks A, B and C, all from the top 8, come from TCGplayer's event write-up (Grabher-Meyer, 2026). The lists for deck D and the practice deck come from inkdecks (inkdecks, n.d.). If I use the casual-game fallback, each list is the one I write down before that game. The practice list has 61 cards.
- The opponent's deck list is known. In the build it comes from the board-state file. In the study, the participant is told the deck's name.
- A Meta Quest 3 in passthrough, built in Unity.
- The opponent's hand is not inferred. A copy is marked in hand only when a card effect revealed it or it was returned to hand from the table. Any copy I have not seen is blank.
- Ink drops arrived with the Hyperia City set (Ravensburger, 2026e), which had its prerelease, an early release event, on Oct 16, 2026 (Ravensburger, 2026f). They are temporary ink, tracked with counters, such as printed ink drops or dice. Decks in this project use no cards that make or use them, and ink drops are out of scope.

## Known limitations

<div class="limits" markdown="1">

<p class="lgrp">The counting</p>

- The numbers assume the deck is in random order. Some card effects let a player look at or reorder the top of the deck, and the numbers do not account for them. They also treat the opponent's unrevealed hand as random. It is not random, because the opponent chose what to play and what to ink.
- A copy seen going back into the deck keeps its deck pip and is counted as unseen. The count ignores that this copy is certainly in the deck, and where in the deck it went. The rules say a publicly known card put on the top or bottom of a deck keeps a known order (Ravensburger, 2025a, section 8.2.4). A later engine could use that rule. CountingEngine does not.
- A card placed face-down by an effect, such as a Boost card, is recorded as an unknown card at that position. It stays in the unseen total, since it could be any unseen card, and no pip moves. Only the later states can have such a card.
- The number shows the chance of the next draw, not the chance the opponent already holds the card.

<p class="lgrp">The board states</p>

- The board states come from what the recording shows. A hand reveal or an inked card the camera missed is marked unseen. A player at the table might also have missed it.
- The overlay is shown on board states loaded from a file, not on live tracking of a game as it is played.
- Only games that reach the opponent's seventh turn can give a later state. The fastest games are left out.
- If I use the casual-game fallback, its games may show simpler decisions than championship play. I would also play one side and could influence the plays. States would still be picked afterward by the same selection rule.
- Published deck lists can disagree. The Amber/Steel list, from quarterfinalist Joseph Quigley, appears in two places online: one with 61 cards, one with 60 that differs by one copy of one card. I use the 60-card TCGplayer list, and the cards seen on stream are checked against that list.
- The board states are picked to fit the mat. Boards at a table are messier, and cards can overlap. The eight play positions sit in two rows of four (Figure 4), about 10 mm apart, so an on-mat row may need to sit over its card's near edge.

<p class="lgrp">The study</p>

- Small card text may be hard to read through the passthrough, and glare off sleeves can wash out the overlay. Both should show up in the study comments. The passthrough also affects the no-overlay condition, where the player reads every card through the headset.
- The study tests how readable each overlay placement is on a still board. It does not test whether a player keeps their eyes on the opponent in live play.
- The study is a small pilot. With four participants, the results can suggest a trend but cannot give a firm answer.
- The no-overlay condition stands for a player who saw none of the game. A player who watched the game would remember some of it. That makes the gap between the overlays and no overlay likely larger in the study than at a table.
- The Motivation describes cognitive load, but the study does not measure it directly, for example with a workload questionnaire. Answer time and accuracy are indirect signs of it.
- Each deck always fills the same spot in the session order. The Latin square still pairs every condition with every deck once. The deck order itself is not rotated, so a deck's difficulty can't be told apart from its spot in the session. Participants may also know some decks better than others, and with four participants one well-known deck can still change a result.
- The first state in each condition may run slower while the participant gets used to that condition.
- I built the overlay and run the sessions, so participants may rate it higher to be kind.
- The practice questions reuse one practice state, so a participant may remember its answers by the later conditions. Those questions are not scored.
- The question order is fixed, so later questions may benefit from earlier ones. The order is the same in every condition, but how much it helps may differ by condition.

</div>

<div class="pb"></div>

## Positioning and future work

InkZero AR is a free practice tool for casual play. It is not for sanctioned events, meaning official tournaments. The tournament rules already forbid notes other than lore totals. They allow electronic devices in plain view of both players, and private use only after telling a Lore Guide, a tournament official (Ravensburger, 2026c, sections 5.2 and 5.3). A headset display can only be seen by the player wearing it. Even if a Lore Guide is told, the headset's record of the opponent's cards may count as notes. In casual play the opponent should be told the tool is there.

The card art belongs to Disney and Ravensburger, so the project keeps its use small. Panel rows show a small card thumbnail, fetched from a public card database such as Lorcast (Lorcast, n.d.) and cached on the headset before a session. No card images are stored in the repo, and the rest of the overlay draws only marks and numbers. The project is free and non-commercial, and it follows Ravensburger's Fan Content policy (Ravensburger, n.d.). It will carry the credit line that policy requires:

<p class="fanline">We are expressly prohibited from charging you to use or access this content. InkZero AR is not published, endorsed, or specifically approved by Disney or Ravensburger. For more information about Disney Lorcana TCG, visit disneylorcana.com.</p>

Future work, in the order it would come:

- Card recognition, so the camera builds the board state instead of the file, and the rows update as the game moves.
- Deck-list inference. In live play the opponent's list would be inferred from the first cards played, narrowed against the current meta decks. An inferred card would be shown faded and a confirmed card solid. Every inferred card would be assumed at four copies, the most a deck can hold, so the odds show the worst case.
- A viewer version of the panel, for a stream or for tournament officials, built from the same board state.
- The same rows and counts for the player's own side. The counts strip sits on the opponent's side, so the player's side would get a second strip. The panel would gain a second column, or a second panel on the other side of the mat.
- A setup-time choice of panel order, picked before the first turn so the overlay stays untouched during play: by card type, then ink cost, which is the default, or by next-draw chance, with the most likely next draw at the top.
- A readout for the chance within the next two or three draws, since some effects draw more than one.
- A readout for the chance a card is already in the opponent's hand. For a player, that may matter more than the next draw.
- Testing other visual styles for each placement.
- A machine-learning engine that infers the opponent's likely next plays from their deck and the board. That engine would send its predictions to the overlay built in this project.
- A larger study, if the pilot supports one: more players, newer players as well as experienced ones, live games with recognition working, and review by GVSU's IRB before any data is collected.
- I would like this tool to end up on smart glasses, which could be lighter than a headset over a long session. From what I've tried, today's smart glasses can't show this overlay well yet. Newer models may have world tracking and a wide enough view. World tracking is the ability to pin graphics to the room, as the Quest 3 does. With both, all three placements could work on smart glasses.

<div class="pb"></div>

## References

<div class="refs" markdown="1">

- Bricknell, J. (2025, February 28). I spent 5 hours playing Lorcana's new game mode and it's ridiculously fun. CNET. Syndicated at https://www.yahoo.com/tech/spent-5-hours-playing-lorcanas-203600862.html
- Brooke, J. (1996). SUS: A "quick and dirty" usability scale. In P. W. Jordan, B. Thomas, B. A. Weerdmeester, and I. L. McClelland (Eds.), Usability Evaluation in Industry (pp. 189–194). Taylor and Francis.
- Cioppa, A., Verdonck, A., Henry, M., Van Droogenbroeck, M., and La Rocca, R. (2026). TCG-AR: Real-time multi-view augmented reality for trading card game streaming. University of Liège. arXiv:2607.02090.
- Dreamborn (n.d.). Disney Lorcana deck builder. https://dreamborn.ink
- Gamba, A., and Monroy-Hernández, A. (2023). PokAR: Facilitating poker play through augmented reality. arXiv:2301.00505.
- Grabher-Meyer, J. (2026, September 3). The best decks from Lorcana's North American Championship. TCGplayer. https://www.tcgplayer.com/content/article/The-Best-Decks-From-Lorcana-s-North-American-Championship/a8b8d171-6ea2-44e6-8eb9-7a51f109d1d7/
- Grand Valley State University (2020, May 21). G-3: Guidance on research activities not requiring IRB approval. Institutional Review Board. https://www.gvsu.edu/cms4/asset/F51281F0-00AF-E25A-5BF632E8D4A243C7/g-3__guidance_on_research_activities_not_requiring_irb_approval_5-21-2020.pdf
- inkdecks (n.d.). Disney Lorcana Challenge – North American Championship (DLC – NACC), tournament deck lists. https://inkdecks.com/lorcana-tournaments/disney-lorcana-challenge-north-american-championship-dlc-nacc-tournament-decks-364088
- Kadish, D., Sarkheyli-Hägele, A., Font, J., Niehorster, D. C., and Pederson, T. (2022). Towards situation awareness and attention guidance in a multiplayer environment using augmented reality and Carcassonne. arXiv:2208.09094.
- Lorcast (n.d.). Disney Lorcana card database and open API. https://lorcast.com
- Ravensburger (n.d.). Fan Content. Disney Lorcana Media Guide. https://brand.ravensburger-group.com/d/e1vhRSQ7WeNy/overview#/policies/fan-content
- Ravensburger (2025a). Disney Lorcana Comprehensive Rules, effective August 22, 2025. Sections 8.2.4, 8.5.3 and 8.5.4. Superseded by version 2.2.0, which moved the zone rules to section 7. https://files.disneylorcana.com/Disney-Lorcana-Comprehensive-Rules-082225-EN.pdf
- Ravensburger (2025b). Disney Lorcana TCG set release notes: Whispers in the Well (Boost keyword). https://files.disneylorcana.com/Whispers-in-the-Well_ReleaseNotes_English.pdf
- Ravensburger (2026a). Disney Lorcana Challenge broadcast overlay, as seen in the North America Championship title match, Aug 30, 2026 [video, fan re-upload]. https://www.youtube.com/watch?v=vVLXQfM8Y5A
- Ravensburger (2026b). Disney Lorcana North America Championship, Aug 28–30, 2026, recorded broadcast games [videos, fan re-uploads]. Games from the title match, the Quigley and s4iler quarterfinal, the Mark Landers and s4iler top-16 match, and a Saturday feature match (round 3). Title match: https://www.youtube.com/watch?v=lyZBjI_ur8I; Day 1: https://www.youtube.com/watch?v=VSE-rmeaAu8; Day 2: https://www.youtube.com/watch?v=9EZX9MFN8_c
- Ravensburger (2026c). Disney Lorcana TCG Tournament Rules, 7.14.2026 update. Sections 5.2, 5.3, 5.4 and 5.5. https://files.disneylorcana.com/Tournament-Rules-7.14.2026_Update_EN.pdf
- Ravensburger (2026d). Disney Lorcana Comprehensive Rules, version 2.2.0, effective July 9, 2026. Sections 5.1.1.5 and 5.1.1.10. https://files.disneylorcana.com/Comprehensive-Rules_2.2.0-EN.pdf
- Ravensburger (2026e). Disney Lorcana TCG set release notes: Hyperia City. https://disneylorcana.com/en/news/2026/10/disney-lorcana-tcg-set-release-notes-hyperia-city/
- Ravensburger (2026f). It's almost prerelease (Hyperia City prerelease guide). https://disneylorcana.com/en/news/2026/10/hyperia-city-prerelease-guide/
- Szalavári, Z., Eckstein, E., and Gervautz, M. (1998). Collaborative gaming in augmented reality. Proceedings of VRST ’98, pp. 195–204.
- Willett, W., Jansen, Y., and Dragicevic, P. (2017). Embedded data representations. IEEE Transactions on Visualization and Computer Graphics, 23(1), 461–470.

</div>

<div class="pb"></div>

## Appendix A: Key terms

| Term | What it means |
|---|---|
| Disney Lorcana | A trading card game made by Ravensburger under a Disney license, usually played one-on-one. |
| Inkwell | The face-down pile of cards a player pays with. Once per turn, a player can reveal a card from their hand and add it. |
| Lore | The score in Lorcana. The first player to 20 lore wins. |
| Meta deck | A deck that is winning tournaments at the moment, so its list is widely known. |
| Cognitive load | How much a player has to hold in working memory at once, such as the questions they are keeping track of. |
| Passthrough headset | An AR headset whose cameras show the room, with graphics drawn on top. |
| Overlay placement | Where the rows and counts are drawn: on the mat, on a panel, or both. |
| Hybrid | The overlay placement that shows the on-mat rows and the panel together. |
| Pip | A small mark in a row, one per copy of a card, showing where that copy has gone. |
| Board state | The table at one moment: the opponent's deck list, which card sits where, and where every known copy has gone. |
| Situated | Help shown near the thing it is about (Willett et al., 2017). |
| Embedded | Situated help drawn on each thing it is about (Willett et al., 2017). |
| Five counts | The opponent's hand, inkwell, deck and discard sizes, and their lore. |
| Unseen | A copy or card that could be the opponent's next draw: blank copies, plus copies seen going back into the deck. The unseen cards are the deck, the unrevealed hand and any face-down card nobody can name. |
| Boost | A card keyword that puts the top card of the deck face-down under a character. |
| Condition | One setup the participant answers questions in: one of the three overlay placements (on the mat, on a panel, the hybrid), or no overlay. |
| Title match | The last match of the championship, which decides the winner. |
| Casual-game fallback | Taking board states from casual games I record myself, if the championship recordings don't work out. |
| Dry run | A practice session before the first participant. |
| Setup checks | Correctness, latency and stability, checked before the first session. The correctness check runs again before each session. |
| Order effects | Changes in how a player does over a session, such as getting faster with practice or tiring. |
| Balanced Latin square | A set of condition orders, one per participant, where each condition comes first, second, third and fourth once, and each comes right before every other one once. |
| Finish word | A word such as "done" that the participant says to mark the end of an answer. |
| SUS | The System Usability Scale: ten statements rated 1 to 5, scored from 0 to 100 (Brooke, 1996). |
| Shorter-study fallback | Using only the early board state in each condition, if the dry run has not passed by Nov 20. |

<div class="pb"></div>

## Appendix B: Naming rules

I named every part of the code by a fixed set of rules, so the names stay consistent as the project grows. The examples come from the scripts and data types under Software design.

1. Classes and methods start with a capital letter, such as BoardStateLoader and LoadBoardStates. Fields start with a lowercase letter, such as handCount. This is standard C#.
2. Private fields start with an underscore, such as _laptopPort. This follows Microsoft's style for .NET.
3. Everything lives in a namespace, InkZero plus the folder name, such as InkZero.GameData.GameState. That keeps my names apart from Unity's.
4. A name says what the thing does, not how hard it was or what it may become. The engine folder is Counting, not Simple.
5. A folder is named for its job, and a stand-in sits inside it. The Perception folder reads the board. For now, it holds the board-state loader. Card recognition would replace it later in the same folder.
6. A class carries its folder's name when it is that folder's main class, such as CountingEngine and OverlayDrawer.
7. No short forms. MachineLearning, not ML.
8. Every name is checked against words that Unity, C# and Meta's tools already use, such as Input, Renderer, Scene and Display. It is also checked against the Lorcana rules. A rules word is used only when it means what the rules mean. Zone, turn, deck and inkwell are used. Move and location are not, since both mean something else in Lorcana.
9. One word has one meaning. A zone is where a card is by the rules. An area is a region of the mat. A position is one spot in an area. Counts are tallies.
10. Methods that run when something happens start with On, such as OnLaptopCommand. This is the Unity convention.
11. Each stage of the pipeline has one verb: load, step, build and draw. LoadBoardStates, NextBoardState, BuildOverlayRows and DrawOverlay follow it.
12. A type is singular and a list is plural, such as OverlayRow and overlayRows.

<div class="pb"></div>

## Appendix C: Draft board states

These are the board states I plan to use, picked by the selection rule under The board states. I drafted them from the broadcast captions. None is confirmed on video yet, and a turn number may be off by one. I plan to confirm deck A's states on video by the checkpoint on Nov 11, and the rest before the dry run. Where a row skips a game, that game has no turn that fits the rule, as far as the captions show. Any of them may change.

| State | Deck | Source game | Planned moment, by the opponent's turn | Still to check |
|---|---|---|---|---|
| A, early | Emerald/Steel | Title match, game 1 | End of turn 4 | No face-down card nobody can name |
| A, later | Emerald/Steel | Title match, game 3. Game 2 ends before their turn 7. | First end of turns 7 to 10 with two copies of one card in the discard | Which turn first has the pair |
| B, early | Amber/Amethyst | Title match, game 2 | End of turn 5. Turn 4 has a Boost card on the table. | No face-down card nobody can name |
| B, later | Amber/Amethyst | Title match, game 1 | End of turn 7, or the first later turn that fits, likely turn 10 | Two copies of one card in the discard |
| C, early | Amber/Steel | Quarterfinal, game 2. Game 1 likely has no turn that fits, since a Boost card is on the table from turn 3. | End of turn 4 | No face-down card nobody can name |
| C, later | Amber/Steel | Quarterfinal, game 3. Game 2 ends before their turn 7. | End of turn 7 | Two copies in the discard. The card under any Boost card is logged as unknown. |
| D, early | Amber/Emerald | Top-16 match, game 1 | End of turn 4 | That the player matches the deck D list, since the casters give only a first name |
| D, later | Amber/Emerald | Top-16 match, game 3, or game 4 if game 3 does not fit | End of turn 7 | Two copies of one card in the discard |
| Practice | Amethyst/Emerald | Saturday feature match, game 3 | End of turn 4 | No face-down card nobody can name |
