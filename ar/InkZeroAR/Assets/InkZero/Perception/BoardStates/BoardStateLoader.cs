using System;
using System.Collections.Generic;
using System.Globalization;
using InkZero.GameData;
using InkZero.Overlay;
using UnityEngine;

namespace InkZero.Perception.BoardStates
{
    /// <summary>
    /// BoardStateLoader reads the board-state file into GameState.
    /// </summary>
    // In live play, card recognition would replace BoardStateLoader.
    public class BoardStateLoader : MonoBehaviour
    {
        // The number of printed positions on the mat.
        private const int MatPositionCount = 20;

        // The most copies of one card a deck can hold.
        private const int MaximumCopiesPerCard = 4;

        // The fewest cards a legal deck has.
        private const int MinimumDeckSize = 60;

        [Header("Board-state file")]
        [SerializeField] private TextAsset _boardStateFile;

        [Header("Links")]
        [SerializeField] private GameState _gameState;
        [SerializeField] private AppStatusText _appStatusText;

        /// <summary>
        /// Awake loads the board states when the app opens.
        /// </summary>
        // Awake checks the two links first.
        private void Awake()
        {
            // 1. Check each link under "Links".
            if (_gameState == null)
            {
                Debug.LogError("BoardStateLoader: the game state isn't linked.");
            }

            if (_appStatusText == null)
            {
                Debug.LogError("BoardStateLoader: the status text isn't linked.");
            }

            // 2. Run LoadBoardStates with the GameState from _gameState.
            LoadBoardStates(_gameState);
        }

        /// <summary>
        /// LoadBoardStates reads the board states from the board-state file into GameState.
        /// </summary>
        public void LoadBoardStates(GameState gameState)
        {
            // 1. If no file is attached, or no gameState was handed in:
            if (_boardStateFile == null || gameState == null)
            {
                // 1a. Write a message to the log.
                Debug.LogError("BoardStateLoader: LoadBoardStates needs the board-state file and a game state.");

                // 1b. If the status text link is set, tell AppStatusText to run ShowStatusLine
                // with "Load failed: see the log."
                if (_appStatusText != null)
                {
                    _appStatusText.ShowStatusLine("Load failed: see the log.");
                }

                // 1c. Stop.
                return;
            }

            // 2. Read the file's text and clean it, in this order:
            // 2a. Read the text out of the file.
            string text = _boardStateFile.text;

            // 2b. Strip the hidden mark at the start of the file, if there is one.
            // Some text editors put an invisible character first, a byte-order mark.
            if (text.Length > 0 && text[0] == '\uFEFF')
            {
                text = text.Substring(1);
            }

            // 2c. Change Windows line endings (\r\n) to plain ones (\n), so no line ends with a hidden \r.
            text = text.Replace("\r\n", "\n");

            // 2d. Split the text into lines.
            string[] rawLines = text.Split('\n');

            List<string> lines = new List<string>();
            foreach (string rawLine in rawLines)
            {
                // 2e. Trim each line (take the spaces and tabs off both ends).
                string line = rawLine.Trim();

                // 2f. Skip blank lines, and comment lines (lines that start with #).
                if (line.Length == 0 || line[0] == '#')
                {
                    continue;
                }

                // 2g. Change curly apostrophes to the straight one, so a card name typed with either one
                // matches the deck list.
                line = line.Replace('\u2019', '\'').Replace('\u2018', '\'');
                lines.Add(line);
            }

            // 3. Check the lines that are left:
            // 3a. If no lines are left, write a message to the log, then do steps 1b and 1c.
            if (lines.Count == 0)
            {
                Debug.LogError("BoardStateLoader: the board-state file has no lines to read.");
                if (_appStatusText != null)
                {
                    _appStatusText.ShowStatusLine("Load failed: see the log.");
                }

                return;
            }

            // 3b. If the first line starts with {\rtf, the file was likely saved as rich text
            // instead of plain text. Write a message to the log that says so, then do steps 1b and 1c.
            if (lines[0].StartsWith("{\\rtf", StringComparison.Ordinal))
            {
                Debug.LogError("BoardStateLoader: the board-state file looks like rich text. Save it as plain text.");
                if (_appStatusText != null)
                {
                    _appStatusText.ShowStatusLine("Load failed: see the log.");
                }

                return;
            }

            // 4. Sort the lines into two groups, and skip lines that are out of place:
            // The loader keeps the positions in a Dictionary while the file loads,
            // so each position can be looked up by name, such as play-3.
            Dictionary<string, MatPosition> matPositions = new Dictionary<string, MatPosition>();
            List<List<string>> blocks = new List<List<string>>();
            foreach (string line in lines)
            {
                // Ordinal compares the characters as they are, so a hidden character at the start of a line
                // can't be skipped over.
                bool isPositionLine = line.StartsWith("position ", StringComparison.Ordinal);
                bool isStateLine = line.StartsWith("state ", StringComparison.Ordinal);

                // 4a. Turn each position line before the first state line into one MatPosition.
                if (isPositionLine && blocks.Count == 0)
                {
                    string[] parts = line.Substring("position ".Length).Split(new string[] { " | " }, StringSplitOptions.None);
                    MatArea matArea = MatArea.InkwellArea;
                    float millimetersAcross = 0f;
                    float millimetersDown = 0f;

                    // A number alone, such as "7", passes Enum.TryParse, so Enum.IsDefined checks the area too.
                    bool isReadable = parts.Length == 4
                        && Enum.TryParse(parts[1], out matArea)
                        && Enum.IsDefined(typeof(MatArea), matArea)
                        && float.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out millimetersAcross)
                        && float.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out millimetersDown);
                    if (!isReadable || matPositions.ContainsKey(parts[0]))
                    {
                        Debug.LogError("BoardStateLoader: can't read the line \"" + line + "\".");
                        continue;
                    }

                    MatPosition matPosition = new MatPosition();
                    matPosition.matPositionName = parts[0];
                    matPosition.matArea = matArea;
                    matPosition.matPositionMillimeters = new Vector2(millimetersAcross, millimetersDown);
                    matPositions.Add(matPosition.matPositionName, matPosition);
                    continue;
                }

                // 4b. Split the rest into one block per board state.
                // A block starts at a state line and runs to the next state line.
                if (isStateLine)
                {
                    blocks.Add(new List<string>());
                }

                // 4c. A position line after the first state line is a mistake, and so is any other line
                // before the first state line. Write a message to the log with the line, and skip the line.
                if (isPositionLine || blocks.Count == 0)
                {
                    Debug.LogError("BoardStateLoader: the line \"" + line + "\" is out of place, so the line was skipped.");
                    continue;
                }

                blocks[blocks.Count - 1].Add(line);
            }

            // 4a, continued. If there aren't 20 position lines (MatPositionCount), write a message to the log.
            if (matPositions.Count != MatPositionCount)
            {
                Debug.LogError("BoardStateLoader: the file has " + matPositions.Count + " position lines, not " + MatPositionCount + ".");
            }

            // 5. For each block, make a BoardState from the block's lines.
            List<BoardState> boardStates = new List<BoardState>();
            int cardLineCount = 0;
            foreach (List<string> block in blocks)
            {
                List<string> notes = new List<string>();
                BoardState boardState = ReadBoardStateBlock(block, matPositions, notes, ref cardLineCount);

                // 6a. Run the loader checks on each state. For a state that fails a check, write a message
                // to the log with the state's number.
                // CheckBoardState runs here, right after the state's block is read, while the block's notes are at hand.
                CheckBoardState(boardState, notes);
                boardStates.Add(boardState);
            }

            // 6b. If two states share a number, write a message to the log with the shared number.
            for (int firstIndex = 0; firstIndex < boardStates.Count; firstIndex++)
            {
                for (int secondIndex = firstIndex + 1; secondIndex < boardStates.Count; secondIndex++)
                {
                    if (boardStates[firstIndex].boardStateNumber == boardStates[secondIndex].boardStateNumber)
                    {
                        Debug.LogError("BoardStateLoader: two states share the number "
                            + boardStates[firstIndex].boardStateNumber + ".");
                    }
                }
            }

            // 7. Fill gameState and show the first state:
            // 7a. Put the new list of states into gameState's boardStates.
            gameState.boardStates = boardStates;

            // 7b. Tell GameState to run LoadBoardState with the first state's own number (boardStateNumber),
            // not the state's place in the list.
            // A file with no state line has no first state, so there is nothing to show.
            if (boardStates.Count > 0)
            {
                gameState.LoadBoardState(boardStates[0].boardStateNumber);
            }
            else
            {
                Debug.LogError("BoardStateLoader: the board-state file has no state line, so no state is shown.");
            }

            // 7c. If the status text link is set, tell AppStatusText to run ShowStatusLine with one summary line:
            // how many states were loaded and how many card lines were read. The line is also logged.
            string summaryLine = "States loaded: " + boardStates.Count + ". Card lines: " + cardLineCount + ".";
            if (_appStatusText != null)
            {
                _appStatusText.ShowStatusLine(summaryLine);
            }

            Debug.Log("BoardStateLoader: " + summaryLine);
        }

        // ReadBoardStateBlock turns one block of lines into a BoardState. LoadBoardStates runs ReadBoardStateBlock for each block.
        // A line that can't be read is added to notes, and each line that names a card adds one to cardLineCount.
        private BoardState ReadBoardStateBlock(List<string> block, Dictionary<string, MatPosition> matPositions,
            List<string> notes, ref int cardLineCount)
        {
            BoardState boardState = new BoardState();
            foreach (string line in block)
            {
                // 5a. Fill the part the line holds.
                // The first word says the kind of line. The parts after the first word are split by a bar
                // with a space on each side, so a space or a hyphen inside a card name splits nothing.
                int firstSpace = line.IndexOf(' ');
                if (firstSpace < 0)
                {
                    notes.Add("can't read the line \"" + line + "\"");
                    continue;
                }

                string kind = line.Substring(0, firstSpace);
                string[] parts = line.Substring(firstSpace + 1).Split(new string[] { " | " }, StringSplitOptions.None);

                if (kind == "state" && parts.Length == 1)
                {
                    // A state line: boardStateNumber.
                    if (!int.TryParse(parts[0], out boardState.boardStateNumber))
                    {
                        notes.Add("can't read the line \"" + line + "\"");
                    }
                }
                else if (kind == "hand" && parts.Length == 1)
                {
                    // A hand line: handCount.
                    if (!int.TryParse(parts[0], out boardState.handCount))
                    {
                        notes.Add("can't read the line \"" + line + "\"");
                    }
                }
                else if (kind == "lore" && parts.Length == 1)
                {
                    // A lore line: loreCount.
                    if (!int.TryParse(parts[0], out boardState.loreCount))
                    {
                        notes.Add("can't read the line \"" + line + "\"");
                    }
                }
                else if (kind == "deck" && parts.Length == 4)
                {
                    // A deck line: one Card in deckList (name, copies, type, ink cost).
                    Card card = new Card();
                    card.cardName = parts[0];
                    bool isReadable = int.TryParse(parts[1], out card.cardCopiesInDeck)
                        && Enum.TryParse(parts[2], out card.cardType)
                        && Enum.IsDefined(typeof(CardType), card.cardType)
                        && int.TryParse(parts[3], out card.inkCost);
                    if (!isReadable)
                    {
                        notes.Add("can't read the line \"" + line + "\"");
                        continue;
                    }

                    boardState.deckList.Add(card);
                }
                else if (kind == "copy" && (parts.Length == 2 || parts.Length == 3))
                {
                    // A copy line: the card's next copy gets its zone in cardZones and,
                    // at the same place in positionOnMat, its position.
                    CardZone cardZone;
                    if (!Enum.TryParse(parts[1], out cardZone) || !Enum.IsDefined(typeof(CardZone), cardZone))
                    {
                        notes.Add("can't read the line \"" + line + "\"");
                        continue;
                    }

                    // If the line has no position, or names a position that isn't one of the position lines,
                    // the copy's slot in positionOnMat stays empty.
                    MatPosition matPosition = null;
                    if (parts.Length == 3 && !matPositions.TryGetValue(parts[2], out matPosition))
                    {
                        notes.Add("no mat position is named " + parts[2] + ", in the line \"" + line + "\"");
                    }

                    if (!boardState.cardZones.ContainsKey(parts[0]))
                    {
                        boardState.cardZones.Add(parts[0], new List<CardZone>());
                        boardState.positionOnMat.Add(parts[0], new List<MatPosition>());
                    }

                    boardState.cardZones[parts[0]].Add(cardZone);
                    boardState.positionOnMat[parts[0]].Add(matPosition);
                }
                else if (kind == "unknown" && parts.Length == 1)
                {
                    // An unknown line: its position is added to unknownCardPositions.
                    MatPosition matPosition;
                    if (!matPositions.TryGetValue(parts[0], out matPosition))
                    {
                        notes.Add("no mat position is named " + parts[0] + ", in the line \"" + line + "\"");
                        continue;
                    }

                    boardState.unknownCardPositions.Add(matPosition);
                }
                else
                {
                    // The line's first word isn't one of the kinds, or the line has the wrong number of parts.
                    notes.Add("can't read the line \"" + line + "\"");
                    continue;
                }

                // 5b. For each card name read, if the status text link is set, tell AppStatusText
                // to run ShowStatusLine with the name in brackets.
                // The brackets make a hidden character appear as a gap or an extra mark.
                if (kind == "deck" || kind == "copy")
                {
                    cardLineCount += 1;
                    if (_appStatusText != null)
                    {
                        _appStatusText.ShowStatusLine("[" + parts[0] + "]");
                    }

                    Debug.Log("BoardStateLoader: read [" + parts[0] + "]");
                }
            }

            // 5c. Once the block's lines are read, add a Blank entry to cardZones for each copy in the state's deck list
            // that no line gave a zone. Add an empty slot to positionOnMat for each of those copies too,
            // so the two lists stay the same length.
            foreach (Card card in boardState.deckList)
            {
                if (!boardState.cardZones.ContainsKey(card.cardName))
                {
                    boardState.cardZones.Add(card.cardName, new List<CardZone>());
                    boardState.positionOnMat.Add(card.cardName, new List<MatPosition>());
                }

                while (boardState.cardZones[card.cardName].Count < card.cardCopiesInDeck)
                {
                    boardState.cardZones[card.cardName].Add(CardZone.Blank);
                    boardState.positionOnMat[card.cardName].Add(null);
                }
            }

            return boardState;
        }

        // CheckBoardState runs the loader checks on one board state. LoadBoardStates runs CheckBoardState after each block is read.
        // Each check that fails writes one line to the log, with the state's number. The state stays in the list.
        private void CheckBoardState(BoardState boardState, List<string> notes)
        {
            string label = "BoardStateLoader: state " + boardState.boardStateNumber + ": ";

            // A line that couldn't be read, or a position name that isn't one of the position lines.
            foreach (string note in notes)
            {
                Debug.LogError(label + note + ".");
            }

            int deckSize = 0;
            foreach (Card card in boardState.deckList)
            {
                deckSize += card.cardCopiesInDeck;

                // A deck-list line says more than four copies (MaximumCopiesPerCard).
                if (card.cardCopiesInDeck > MaximumCopiesPerCard)
                {
                    Debug.LogError(label + "[" + card.cardName + "] has more than " + MaximumCopiesPerCard
                        + " copies in the deck list.");
                }

                // A card has more copies with a zone than copies in its deck-list line.
                if (boardState.cardZones[card.cardName].Count > card.cardCopiesInDeck)
                {
                    Debug.LogError(label + "[" + card.cardName + "] has more copy lines than copies.");
                }
            }

            // The deck list adds up to fewer than 60 cards (MinimumDeckSize).
            if (deckSize < MinimumDeckSize)
            {
                Debug.LogError(label + "the deck list adds up to " + deckSize + " cards, fewer than "
                    + MinimumDeckSize + ".");
            }

            int copiesInHand = 0;
            int namedCopiesOnMat = 0;
            foreach (KeyValuePair<string, List<CardZone>> entry in boardState.cardZones)
            {
                // A copy line names a card that isn't in the state's deck list.
                bool isInDeckList = false;
                foreach (Card card in boardState.deckList)
                {
                    if (card.cardName == entry.Key)
                    {
                        isInDeckList = true;
                    }
                }

                if (!isInDeckList)
                {
                    Debug.LogError(label + "a copy line names [" + entry.Key + "], which isn't in the deck list.");
                }

                List<MatPosition> positionsOfCopies = boardState.positionOnMat[entry.Key];
                int copiesInPlay = 0;
                int copiesInPlayPositions = 0;
                for (int copyIndex = 0; copyIndex < entry.Value.Count; copyIndex++)
                {
                    CardZone cardZone = entry.Value[copyIndex];
                    MatPosition matPosition = positionsOfCopies[copyIndex];
                    bool isInInkwellPosition = matPosition != null && matPosition.matArea == MatArea.InkwellArea;
                    bool isInDiscardPosition = matPosition != null && matPosition.matArea == MatArea.DiscardArea;
                    bool isInPlayPosition = matPosition != null && matPosition.matArea == MatArea.PlayArea;

                    if (cardZone == CardZone.Hand)
                    {
                        copiesInHand += 1;
                    }

                    if (cardZone == CardZone.InPlay)
                    {
                        copiesInPlay += 1;
                    }

                    if (isInPlayPosition)
                    {
                        copiesInPlayPositions += 1;
                    }

                    if (isInInkwellPosition || isInDiscardPosition || isInPlayPosition)
                    {
                        namedCopiesOnMat += 1;
                    }

                    // The zones and the positions disagree about the inkwell or the discard, checked both ways.
                    if ((cardZone == CardZone.Inkwell) != isInInkwellPosition)
                    {
                        Debug.LogError(label + "a copy of [" + entry.Key
                            + "] has a zone and a position that disagree about the inkwell.");
                    }

                    if ((cardZone == CardZone.Discard) != isInDiscardPosition)
                    {
                        Debug.LogError(label + "a copy of [" + entry.Key
                            + "] has a zone and a position that disagree about the discard.");
                    }
                }

                // The number of copies marked InPlay doesn't match how many play positions the card sits in.
                if (copiesInPlay != copiesInPlayPositions)
                {
                    Debug.LogError(label + "[" + entry.Key + "] has " + copiesInPlay + " copies marked InPlay and sits in "
                        + copiesInPlayPositions + " play positions.");
                }
            }

            // More copies are in the Hand zone than the hand count.
            if (copiesInHand > boardState.handCount)
            {
                Debug.LogError(label + copiesInHand + " copies are in the Hand zone, more than the hand count of "
                    + boardState.handCount + ".");
            }

            // An unknown line names the deck or the discard.
            foreach (MatPosition matPosition in boardState.unknownCardPositions)
            {
                if (matPosition.matArea == MatArea.DeckArea || matPosition.matArea == MatArea.DiscardArea)
                {
                    Debug.LogError(label + "an unknown line names " + matPosition.matPositionName + ".");
                }
            }

            // The deck count comes out below zero. The count uses GameState's formula.
            int deckCount = deckSize - boardState.handCount - namedCopiesOnMat - boardState.unknownCardPositions.Count;
            if (deckCount < 0)
            {
                Debug.LogError(label + "the deck count comes out at " + deckCount + ", below zero.");
            }
        }
    }
}
