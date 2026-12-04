using System.Collections.Generic;
using System.Globalization;
using InkZero.GameData;
using UnityEngine;

namespace InkZero.Engine.Counting
{
    /// <summary>
    /// CountingEngine builds an overlay row for each card in the deck list.
    /// </summary>
    // A row holds the card's pips and its next-draw chance.
    public class CountingEngine : MonoBehaviour
    {
        /// <summary>
        /// BuildOverlayRows builds the overlay rows for the board state shown.
        /// </summary>
        // The rows are sorted by card type, then ink cost, then name.
        public List<OverlayRow> BuildOverlayRows(GameState gameState)
        {
            // The most pips a card can have. A deck holds at most four copies of a card.
            const int MaximumPipsPerCard = 4;

            // The list of rows is a new list, separate from GameState's lists.
            List<OverlayRow> overlayRows = new List<OverlayRow>();

            // 1. If there's no board state (boardStates is empty), or the deck list is empty,
            // write a message to the log that says which, give back an empty list and stop.
            if (gameState.boardStates.Count == 0)
            {
                Debug.LogError("CountingEngine: BuildOverlayRows found no board state.");
                return overlayRows;
            }

            if (gameState.deckList.Count == 0)
            {
                Debug.LogError("CountingEngine: BuildOverlayRows found an empty deck list.");
                return overlayRows;
            }

            // 2. Add up the deck size (deckSize) from the deck list.
            int deckSize = 0;
            foreach (Card card in gameState.deckList)
            {
                deckSize += card.cardCopiesInDeck;
            }

            // 3. Count the unseen cards for the whole state, once:
            // 3a. Take the deck size minus the copies known to be in the inkwell, discard, in play or in hand.
            // An unknown card has no entry in cardZones, so it stays in unseen cards.
            int knownCopies = 0;
            foreach (KeyValuePair<string, List<CardZone>> entry in gameState.cardZones)
            {
                foreach (CardZone cardZone in entry.Value)
                {
                    if (cardZone == CardZone.Inkwell || cardZone == CardZone.Discard
                        || cardZone == CardZone.InPlay || cardZone == CardZone.Hand)
                    {
                        knownCopies += 1;
                    }
                }
            }

            int unseenCards = deckSize - knownCopies;

            // 3b. If unseen cards is zero or below, write a message to the log, and continue with step 4.
            if (unseenCards <= 0)
            {
                Debug.LogError("CountingEngine: unseen cards is " + unseenCards + " for board state "
                    + gameState.boardStateNumber + ", so the chances are left empty.");
            }

            // 4. For each card in the deck list:
            foreach (Card card in gameState.deckList)
            {
                // 4a. Start a new row for the card.
                OverlayRow overlayRow = new OverlayRow();
                overlayRow.card = card;

                // 4b. Check whether cardZones has an entry for the card's name (cardName).
                // TryGetValue gives back false for a missing name. cardZones[cardName] would stop with an error.
                List<CardZone> zonesOfCopies;
                if (!gameState.cardZones.TryGetValue(card.cardName, out zonesOfCopies))
                {
                    Debug.LogError("CountingEngine: no zones for [" + card.cardName + "], so the card gets no row.");
                    continue;
                }

                // The pips are a copy of the zones, so sorting the pips can't change GameState.
                overlayRow.pips = new List<CardZone>(zonesOfCopies);

                // 4c. Sort the row's pips into the CardZone order.
                // A plain Sort compares the values by their place in CardZone.
                overlayRow.pips.Sort();

                // 4d. Cap the row's pips at the smaller of two numbers: the card's copy count in the deck list,
                // or four (MaximumPipsPerCard).
                int pipLimit = card.cardCopiesInDeck;
                if (pipLimit > MaximumPipsPerCard)
                {
                    pipLimit = MaximumPipsPerCard;
                }

                // 4e. If the cap removed any pips, write a message to the log with the card's name.
                if (overlayRow.pips.Count > pipLimit)
                {
                    overlayRow.pips.RemoveRange(pipLimit, overlayRow.pips.Count - pipLimit);
                    Debug.LogError("CountingEngine: [" + card.cardName + "] had more pips than the limit of "
                        + pipLimit + ", so the extra pips were removed.");
                }

                // 4f. Count the card's unseen copies: the row's Blank pips plus the row's Deck pips.
                int unseenCopies = 0;
                foreach (CardZone pip in overlayRow.pips)
                {
                    if (pip == CardZone.Blank || pip == CardZone.Deck)
                    {
                        unseenCopies += 1;
                    }
                }

                // 4g. For the row's chance, check whether unseen cards is zero or below.
                // If unseen cards is zero or below, the chance stays empty. Step 3b has already logged the zero once for the state.
                if (unseenCards > 0)
                {
                    // (float) makes one side a decimal first. Two whole numbers divided give a whole number,
                    // so 2 / 44 would be 0.
                    overlayRow.nextDrawChance = (float)unseenCopies / unseenCards;
                }

                // 4h. Collect the mat positions where the card's InPlay copies sit, from cardZones and positionOnMat,
                // into a new list.
                // Step 4h reads GameState's own zones, not the sorted pips,
                // so each copy's zone lines up with its position.
                List<MatPosition> positionsOfCopies;
                bool hasPositions = gameState.positionOnMat.TryGetValue(card.cardName, out positionsOfCopies);
                for (int copyIndex = 0; copyIndex < zonesOfCopies.Count; copyIndex++)
                {
                    if (zonesOfCopies[copyIndex] != CardZone.InPlay)
                    {
                        continue;
                    }

                    // 4i. If an InPlay copy has no position in positionOnMat, write a message to the log
                    // with the card's name. The copy's InPlay pip stays.
                    if (!hasPositions || copyIndex >= positionsOfCopies.Count || positionsOfCopies[copyIndex] == null)
                    {
                        Debug.LogError("CountingEngine: a copy of [" + card.cardName
                            + "] is in play with no mat position.");
                        continue;
                    }

                    overlayRow.matPositionsInPlay.Add(positionsOfCopies[copyIndex]);
                }

                // 4j. Add the row to the list of rows.
                overlayRows.Add(overlayRow);
            }

            // 5. Sort the rows by card type, in CardType's order, then by ink cost from low to high,
            // then by the card's name.
            // Sort doesn't promise to keep tied rows in their order, so the comparison ends with the card's name.
            overlayRows.Sort(ComparePanelOrder);

            // 6. For each row, in the sorted order:
            foreach (OverlayRow overlayRow in overlayRows)
            {
                // 6a. Write one ROW line to the log.
                // The row doesn't keep its unseen copies, so the unseen copies are counted again from the row's pips.
                int unseenCopies = 0;
                foreach (CardZone pip in overlayRow.pips)
                {
                    if (pip == CardZone.Blank || pip == CardZone.Deck)
                    {
                        unseenCopies += 1;
                    }
                }

                // InvariantCulture keeps the decimal mark a point, whatever the computer's region settings.
                string chanceText = "empty";
                if (overlayRow.nextDrawChance.HasValue)
                {
                    chanceText = overlayRow.nextDrawChance.Value.ToString(CultureInfo.InvariantCulture);
                }

                List<string> positionNames = new List<string>();
                foreach (MatPosition matPosition in overlayRow.matPositionsInPlay)
                {
                    positionNames.Add(matPosition.matPositionName);
                }

                string inPlayText = "none";
                if (positionNames.Count > 0)
                {
                    inPlayText = string.Join(",", positionNames);
                }

                Debug.Log("ROW state=" + gameState.boardStateNumber
                    + " card=[" + overlayRow.card.cardName + "]"
                    + " pips=" + string.Join(",", overlayRow.pips)
                    + " unseenCopies=" + unseenCopies
                    + " unseenCards=" + unseenCards
                    + " chance=" + chanceText
                    + " inPlay=" + inPlayText);
            }

            // 7. Give back the rows.
            return overlayRows;
        }

        // ComparePanelOrder compares two rows in the panel's order: card type, then ink cost, then the card's name.
        // ComparePanelOrder gives back a number below zero when the first row comes first,
        // and above zero when the second row comes first.
        private int ComparePanelOrder(OverlayRow firstRow, OverlayRow secondRow)
        {
            if (firstRow.card.cardType != secondRow.card.cardType)
            {
                return firstRow.card.cardType.CompareTo(secondRow.card.cardType);
            }

            if (firstRow.card.inkCost != secondRow.card.inkCost)
            {
                return firstRow.card.inkCost.CompareTo(secondRow.card.inkCost);
            }

            // CompareOrdinal compares the names letter by letter, whatever the computer's region settings.
            return string.CompareOrdinal(firstRow.card.cardName, secondRow.card.cardName);
        }
    }
}
