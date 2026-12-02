using System.Collections.Generic;

namespace InkZero.GameData
{
    /// <summary>
    /// OverlayRow holds the data drawn for one card.
    /// </summary>
    public class OverlayRow
    {
        public Card card;

        // One CardZone per copy in the deck list.
        public List<CardZone> pips = new List<CardZone>();

        // Unseen copies divided by unseen cards.
        // float? is a number that can be empty. The value is empty when the chance can't be calculated.
        public float? nextDrawChance;

        // The mat positions of the copies in play. The list is empty if no copy is in play.
        public List<MatPosition> matPositionsInPlay = new List<MatPosition>();
    }
}
