namespace InkZero.GameData
{
    /// <summary>
    /// OverlayPlacement is the list of the four conditions.
    /// </summary>
    // Example: OnPanel shows the panel beside the mat.
    // A condition is one way the overlay is shown.
    public enum OverlayPlacement
    {
        // The order here is the order the switch-condition button steps through.

        // A row in front of each card in play, and the counts strip in front of the mat.
        OnMat,

        // A row for each card in the deck list, in one panel beside the mat.
        OnPanel,

        // OnMat and OnPanel together.
        Hybrid,

        // No overlay.
        NoOverlay
    }
}
