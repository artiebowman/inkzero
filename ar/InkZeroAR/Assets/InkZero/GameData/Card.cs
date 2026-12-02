namespace InkZero.GameData
{
    /// <summary>
    /// Card is one line of the opponent's deck list.
    /// </summary>
    public class Card
    {
        // The card's full name, version included.
        public string cardName;

        // How many copies are in the deck, one to four.
        public int cardCopiesInDeck;

        public CardType cardType;
        public int inkCost;
    }
}
