using System.Collections.Generic;

namespace InkZero.GameData
{
    /// <summary>
    /// BoardState is the state of the board at one moment.
    /// </summary>
    public class BoardState
    {
        // A tournament state is taken just before the opponent ends their turn.
        // State 0 is a calibration state and isn't taken just before the opponent ends their turn.

        // 0 for the calibration state, 1 for tournament state 1.
        public int boardStateNumber;

        // The two lists and the two Dictionaries are made here, so a state with nothing on the mat
        // can still be copied.
        public List<Card> deckList = new List<Card>();

        // Both Dictionaries are looked up by the card's name. Each holds one entry per copy, in the same order.
        // A copy off the mat has an empty slot in positionOnMat.
        public Dictionary<string, List<CardZone>> cardZones = new Dictionary<string, List<CardZone>>();
        public Dictionary<string, List<MatPosition>> positionOnMat = new Dictionary<string, List<MatPosition>>();

        // One MatPosition for each face-down card nobody can name.
        public List<MatPosition> unknownCardPositions = new List<MatPosition>();

        // The hand count and the lore come from the file, since neither one is visible on the mat.
        public int handCount;
        public int loreCount;
    }
}
