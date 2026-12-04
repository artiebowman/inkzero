using InkZero.GameData;
using TMPro;
using UnityEngine;

namespace InkZero.Overlay
{
    /// <summary>
    /// PanelView fills the five counts at the top of the panel and holds the row column, where the card rows stack.
    /// </summary>
    // Example: lore 0, hand 2, inkwell 4, discard 2, deck 49, with the card rows stacked under them.
    public class PanelView : MonoBehaviour
    {
        // The row column is the part of the panel under the counts, where the headings and rows stack.
        // DrawPanel reads rowColumn to make each heading and row inside the row column. No function changes rowColumn.
        public RectTransform rowColumn
        {
            get { return _rowColumn; }
        }

        // The small gray "lore" in front of the lore number, as TextMeshPro rich text.
        // 38 percent is the label's size against the number's: 4.6 against 12 in the panel mock-up.
        // The lift of 2.4 raises the small word so it sits level with the middle of the number (set by eye, Dec 3).
        // CountsStripView keeps a LoreLabel of its own, at 45 percent, from the strip's mock-up.
        private const string LoreLabel = "<voffset=2.4><size=38%><color=#5E5E5E>lore</color></size></voffset> ";

        [Header("Links")]
        // The lore text holds the small gray "lore" and the bold number.
        [SerializeField] private TextMeshProUGUI _loreText;
        // The four number texts are listed in the order the quarters read: hand and inkwell, then discard and deck.
        // Each number text holds a number alone. The label beside each number is part of the prefab.
        [SerializeField] private TextMeshProUGUI _handNumberText;
        [SerializeField] private TextMeshProUGUI _inkwellNumberText;
        [SerializeField] private TextMeshProUGUI _discardNumberText;
        [SerializeField] private TextMeshProUGUI _deckNumberText;
        // The row column carries the layout group that stacks the headings and rows.
        [SerializeField] private RectTransform _rowColumn;

        /// <summary>
        /// ShowCounts writes the five counts into the panel's lore text and its four number texts.
        /// </summary>
        // Example: "lore 0", then 2, 4, 2 and 49.
        public void ShowCounts(GameCounts gameCounts)
        {
            // 1. If the counts or one of the five texts is missing, write a message to the log and stop.
            if (gameCounts == null)
            {
                Debug.LogError("PanelView: ShowCounts needs the five counts.");
                return;
            }

            if (_loreText == null || _handNumberText == null || _inkwellNumberText == null
                || _discardNumberText == null || _deckNumberText == null)
            {
                Debug.LogError("PanelView: one of the five count texts isn't linked.");
                return;
            }

            // 2. Write the lore text: the small gray "lore", then the lore count in bold, with no colon.
            _loreText.text = LoreLabel + "<b>" + gameCounts.loreCount + "</b>";

            // 3. Write each of the other four counts as its number alone, with no label and no colon.
            // ToString turns a number into text.
            _handNumberText.text = gameCounts.handCount.ToString();
            _inkwellNumberText.text = gameCounts.inkwellCount.ToString();
            _discardNumberText.text = gameCounts.discardCount.ToString();
            _deckNumberText.text = gameCounts.deckCount.ToString();
        }
    }
}
