using InkZero.GameData;
using TMPro;
using UnityEngine;

namespace InkZero.Overlay
{
    /// <summary>
    /// CountsStripView sits on the counts strip prefab and fills its five count texts.
    /// </summary>
    public class CountsStripView : MonoBehaviour
    {
        // The small gray "lore" in front of the lore number, as TextMeshPro rich text.
        // 45 percent is the label's size against the number's: 7.2 against 16.
        // The lift of 2.75 raises the small word so it sits level with "Opponent" (set by eye, Dec 3).
        private const string LoreLabel = "<voffset=2.75><size=45%><color=#5E5E5E>lore</color></size></voffset> ";

        [Header("Links")]
        // The texts are listed in the order the strip shows them: lore, then hand, inkwell, discard and deck.
        // "Opponent" and the divider are part of the prefab and don't change.
        [SerializeField] private TextMeshProUGUI _loreText;
        [SerializeField] private TextMeshProUGUI _handText;
        [SerializeField] private TextMeshProUGUI _inkwellText;
        [SerializeField] private TextMeshProUGUI _discardText;
        [SerializeField] private TextMeshProUGUI _deckText;

        /// <summary>
        /// ShowCounts fills the strip from the five counts.
        /// </summary>
        // Example: a small gray "lore" and a bold 12, then "hand: 4", "inkwell: 10", "discard: 5" and "deck: 32".
        public void ShowCounts(GameCounts gameCounts)
        {
            // 1. If the counts or one of the five links is missing, write a message to the log and stop.
            if (gameCounts == null)
            {
                Debug.LogError("CountsStripView: ShowCounts needs the five counts.");
                return;
            }

            if (_loreText == null || _handText == null || _inkwellText == null
                || _discardText == null || _deckText == null)
            {
                Debug.LogError("CountsStripView: one of the five count texts isn't linked.");
                return;
            }

            // 2. Write each count with its label first.
            // 2a. Lore shows the small gray "lore" and its number in bold, with no colon.
            _loreText.text = LoreLabel + "<b>" + gameCounts.loreCount + "</b>";

            // 2b. The other four show the label, a colon and the number, such as "hand: 4".
            _handText.text = "hand: " + gameCounts.handCount;
            _inkwellText.text = "inkwell: " + gameCounts.inkwellCount;
            _discardText.text = "discard: " + gameCounts.discardCount;
            _deckText.text = "deck: " + gameCounts.deckCount;
        }
    }
}
