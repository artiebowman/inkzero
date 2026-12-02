namespace InkZero.GameData
{
    /// <summary>
    /// CardType is the list of the five card types.
    /// </summary>
    public enum CardType
    {
        // The order here is the order the card types are listed in the panel.
        // The sort of the rows follows the same order.
        Character,
        Action,

        // A song is kept as a type of its own, since players sort songs apart from actions.
        Song,
        Item,
        Location
    }
}
