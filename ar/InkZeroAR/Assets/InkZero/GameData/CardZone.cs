namespace InkZero.GameData
{
    /// <summary>
    /// CardZone is the list of the six places a copy of a card can be.
    /// </summary>
    public enum CardZone
    {
        // The order here is the order the pips are shown in. The pip sort follows the same order.

        // Seen being revealed and put into the inkwell.
        Inkwell,

        // Seen going to the discard.
        Discard,

        // Seen going back into the deck by a card effect.
        Deck,

        // Seen in a hand reveal, or returned to hand from the table, and not played since.
        Hand,

        // Seen on the table.
        InPlay,

        // Not seen yet.
        Blank
    }
}
