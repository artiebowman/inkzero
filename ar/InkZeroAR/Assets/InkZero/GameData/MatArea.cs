namespace InkZero.GameData
{
    /// <summary>
    /// MatArea is the list of the four regions of the opponent's mat.
    /// </summary>
    public enum MatArea
    {
        // The far edge, with the cards fanned so they can be counted.
        InkwellArea,

        // Nearest the player, two lines of four.
        PlayArea,

        // Labeled "deck" on the mat sheet.
        DeckArea,

        // Labeled "discard" on the mat sheet.
        DiscardArea
    }
}
