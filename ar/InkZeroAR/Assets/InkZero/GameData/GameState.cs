using System;
using System.Collections.Generic;
using UnityEngine;

namespace InkZero.GameData
{
    /// <summary>
    /// GameState holds the board states from the file and keeps the number of the board state shown.
    /// </summary>
    public class GameState : MonoBehaviour
    {
        // Other scripts read the fields below. The three functions here change the fields,
        // and BoardStateLoader sets boardStates once, when the app opens.

        // The lists and the Dictionaries are made here, not in Awake or Start, so they exist before BoardStateLoader's Awake fills them.
        // "No board states" means boardStates is empty.
        [NonSerialized] public List<BoardState> boardStates = new List<BoardState>();

        // NonSerialized keeps a field out of the Inspector, so the field can't be typed over there
        // and isn't saved with the scene. BoardStateLoader fills the lists each time the app opens.
        [NonSerialized] public int boardStateNumber;

        [NonSerialized] public List<Card> deckList = new List<Card>();
        [NonSerialized] public Dictionary<string, List<CardZone>> cardZones = new Dictionary<string, List<CardZone>>();
        [NonSerialized] public Dictionary<string, List<MatPosition>> positionOnMat = new Dictionary<string, List<MatPosition>>();
        [NonSerialized] public List<MatPosition> unknownCardPositions = new List<MatPosition>();

        // From the file.
        [NonSerialized] public int handCount;
        [NonSerialized] public int loreCount;

        // Counted from the board state shown.
        [NonSerialized] public int inkwellCount;
        [NonSerialized] public int deckCount;
        [NonSerialized] public int discardCount;

        /// <summary>
        /// LoadBoardState shows a board state by its number.
        /// </summary>
        // Example: load 1 shows state 1.
        public void LoadBoardState(int boardStateNumber)
        {
            // 1. If there are no board states, write a message to the log and stop.
            if (boardStates.Count == 0)
            {
                Debug.LogError("GameState: LoadBoardState found no board states.");
                return;
            }

            // 2. If the number is below the first or past the last, write a message to the log and stop.
            // The first and the last are the lowest and the highest state numbers in the list.
            int lowestNumber = boardStates[0].boardStateNumber;
            int highestNumber = boardStates[0].boardStateNumber;
            foreach (BoardState boardState in boardStates)
            {
                if (boardState.boardStateNumber < lowestNumber)
                {
                    lowestNumber = boardState.boardStateNumber;
                }

                if (boardState.boardStateNumber > highestNumber)
                {
                    highestNumber = boardState.boardStateNumber;
                }
            }

            if (boardStateNumber < lowestNumber || boardStateNumber > highestNumber)
            {
                Debug.LogError("GameState: board state " + boardStateNumber + " is out of range. The states run from "
                    + lowestNumber + " to " + highestNumber + ".");
                return;
            }

            // 3. Find the board state whose own boardStateNumber matches the number asked for,
            // not by counting places in the list.
            BoardState matchingBoardState = null;
            foreach (BoardState boardState in boardStates)
            {
                if (boardState.boardStateNumber == boardStateNumber)
                {
                    matchingBoardState = boardState;
                    break;
                }
            }

            // 4. If none matches, write a message to the log and stop.
            if (matchingBoardState == null)
            {
                Debug.LogError("GameState: no board state is numbered " + boardStateNumber + ".");
                return;
            }

            // 5. Set GameState's own boardStateNumber to the number asked for.
            // The input hides the field of the same name, so the field is written this.boardStateNumber.
            this.boardStateNumber = boardStateNumber;

            // 6 and 7. Copy the fields from the matching state, then count the three counts from the same state.
            CopyAndCountBoardState(matchingBoardState);

            // 8. Write the new number to the log.
            Debug.Log("GameState: showing board state " + this.boardStateNumber + ".");
        }

        /// <summary>
        /// NextBoardState shows the next board state.
        /// </summary>
        // Example: from state 0, next shows state 1.
        public void NextBoardState()
        {
            // 1. If there are no board states, write a message to the log and stop.
            if (boardStates.Count == 0)
            {
                Debug.LogError("GameState: NextBoardState found no board states.");
                return;
            }

            // 2. If the state shown is the last one, write a message to the log and stop.
            // The last one is the state with the highest number in the list.
            int highestNumber = boardStates[0].boardStateNumber;
            foreach (BoardState boardState in boardStates)
            {
                if (boardState.boardStateNumber > highestNumber)
                {
                    highestNumber = boardState.boardStateNumber;
                }
            }

            if (boardStateNumber >= highestNumber)
            {
                Debug.Log("GameState: board state " + boardStateNumber + " is the last one.");
                return;
            }

            // 3. Find the board state whose own boardStateNumber is one more than the current boardStateNumber,
            // not by counting places in the list.
            BoardState matchingBoardState = null;
            foreach (BoardState boardState in boardStates)
            {
                if (boardState.boardStateNumber == boardStateNumber + 1)
                {
                    matchingBoardState = boardState;
                    break;
                }
            }

            // 4. If none matches, write a message to the log and stop.
            if (matchingBoardState == null)
            {
                Debug.LogError("GameState: no board state is numbered " + (boardStateNumber + 1) + ".");
                return;
            }

            // 5. Set boardStateNumber to the matching state's number.
            boardStateNumber = matchingBoardState.boardStateNumber;

            // 6 and 7. Copy the fields from the matching state, then count the three counts from the same state.
            CopyAndCountBoardState(matchingBoardState);

            // 8. Write the new number to the log.
            Debug.Log("GameState: showing board state " + boardStateNumber + ".");
        }

        /// <summary>
        /// PreviousBoardState shows the previous board state.
        /// </summary>
        // Example: from state 1, previous shows state 0.
        public void PreviousBoardState()
        {
            // 1. If there are no board states, write a message to the log and stop.
            if (boardStates.Count == 0)
            {
                Debug.LogError("GameState: PreviousBoardState found no board states.");
                return;
            }

            // 2. If the state shown is the first one, write a message to the log and stop.
            // The first one is the state with the lowest number in the list.
            int lowestNumber = boardStates[0].boardStateNumber;
            foreach (BoardState boardState in boardStates)
            {
                if (boardState.boardStateNumber < lowestNumber)
                {
                    lowestNumber = boardState.boardStateNumber;
                }
            }

            if (boardStateNumber <= lowestNumber)
            {
                Debug.Log("GameState: board state " + boardStateNumber + " is the first one.");
                return;
            }

            // 3. Find the board state whose own boardStateNumber is one less than the current boardStateNumber,
            // not by counting places in the list.
            BoardState matchingBoardState = null;
            foreach (BoardState boardState in boardStates)
            {
                if (boardState.boardStateNumber == boardStateNumber - 1)
                {
                    matchingBoardState = boardState;
                    break;
                }
            }

            // 4. If none matches, write a message to the log and stop.
            if (matchingBoardState == null)
            {
                Debug.LogError("GameState: no board state is numbered " + (boardStateNumber - 1) + ".");
                return;
            }

            // 5. Set boardStateNumber to the matching state's number.
            boardStateNumber = matchingBoardState.boardStateNumber;

            // 6 and 7. Copy the fields from the matching state, then count the three counts from the same state.
            CopyAndCountBoardState(matchingBoardState);

            // 8. Write the new number to the log.
            Debug.Log("GameState: showing board state " + boardStateNumber + ".");
        }

        // CopyAndCountBoardState copies the fields from a board state, then counts the three counts.
        // LoadBoardState, NextBoardState and PreviousBoardState each run CopyAndCountBoardState.
        private void CopyAndCountBoardState(BoardState boardState)
        {
            // 6. Copy deckList, cardZones, positionOnMat, unknownCardPositions, handCount and loreCount
            // from the board state handed in.
            // Each list is a new list, so a change to GameState's lists can't change the BoardState.
            // The Card and MatPosition objects inside the lists are shared, not copied.
            deckList = new List<Card>(boardState.deckList);

            cardZones = new Dictionary<string, List<CardZone>>();
            foreach (KeyValuePair<string, List<CardZone>> entry in boardState.cardZones)
            {
                cardZones.Add(entry.Key, new List<CardZone>(entry.Value));
            }

            positionOnMat = new Dictionary<string, List<MatPosition>>();
            foreach (KeyValuePair<string, List<MatPosition>> entry in boardState.positionOnMat)
            {
                positionOnMat.Add(entry.Key, new List<MatPosition>(entry.Value));
            }

            unknownCardPositions = new List<MatPosition>(boardState.unknownCardPositions);
            handCount = boardState.handCount;
            loreCount = boardState.loreCount;

            // 7. Count inkwellCount, deckCount and discardCount from the board state handed in.
            // The counts come from the positions, not from cardZones, since an unknown card has no zone.
            int deckSize = 0;
            foreach (Card card in deckList)
            {
                deckSize += card.cardCopiesInDeck;
            }

            int namedCopiesInInkwell = 0;
            int namedCopiesInDiscard = 0;
            int namedCopiesInPlay = 0;
            foreach (KeyValuePair<string, List<MatPosition>> entry in positionOnMat)
            {
                foreach (MatPosition matPosition in entry.Value)
                {
                    // An empty slot is a copy off the mat.
                    if (matPosition == null)
                    {
                        continue;
                    }

                    if (matPosition.matArea == MatArea.InkwellArea)
                    {
                        namedCopiesInInkwell += 1;
                    }
                    else if (matPosition.matArea == MatArea.DiscardArea)
                    {
                        namedCopiesInDiscard += 1;
                    }
                    else if (matPosition.matArea == MatArea.PlayArea)
                    {
                        namedCopiesInPlay += 1;
                    }
                }
            }

            int unknownCardsInInkwell = 0;
            int unknownCardsInDiscard = 0;
            foreach (MatPosition matPosition in unknownCardPositions)
            {
                if (matPosition.matArea == MatArea.InkwellArea)
                {
                    unknownCardsInInkwell += 1;
                }
                else if (matPosition.matArea == MatArea.DiscardArea)
                {
                    unknownCardsInDiscard += 1;
                }
            }

            inkwellCount = namedCopiesInInkwell + unknownCardsInInkwell;
            discardCount = namedCopiesInDiscard + unknownCardsInDiscard;
            deckCount = deckSize - handCount - namedCopiesInInkwell - namedCopiesInDiscard - namedCopiesInPlay
                - unknownCardPositions.Count;
        }
    }
}
