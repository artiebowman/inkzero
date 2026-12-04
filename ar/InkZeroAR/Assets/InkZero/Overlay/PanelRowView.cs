using System;
using InkZero.GameData;
using TMPro;
using UnityEngine;

namespace InkZero.Overlay
{
    /// <summary>
    /// PanelRowView fills a panel row's card name and version.
    /// </summary>
    // Example: "Darkwing Duck" over "Crime Fighter".
    // The card name PanelRowView shows is the name without its version.
    // The OverlayRowView on the same prefab fills the pips, the chance and the background.
    public class PanelRowView : MonoBehaviour
    {
        // The words between a card's name and its version in the board-state file: a space, a hyphen and a space.
        // Example: "Darkwing Duck - Crime Fighter".
        private const string CardNameSeparator = " - ";

        [Header("Links")]
        // The row view on the same prefab. OverlayRowView fills the background, the chance and the pips.
        [SerializeField] private OverlayRowView _overlayRowView;
        // The name text shows the card's name without its version, such as "Darkwing Duck".
        [SerializeField] private TextMeshProUGUI _cardNameText;
        // The version text shows the version alone, such as "Crime Fighter".
        [SerializeField] private TextMeshProUGUI _cardVersionText;

        /// <summary>
        /// ShowPanelRow fills one panel row with a card's name, version, pips and chance.
        /// </summary>
        // Example: "Darkwing Duck" over "Crime Fighter", four blank pips and "7.3%".
        public void ShowPanelRow(OverlayRow overlayRow, Sprite[] pipIcons, float backgroundOpacity)
        {
            // 1. If the row, its card, the card's full name or one of the three links is missing, write a message to the log and stop.
            if (overlayRow == null || overlayRow.card == null || overlayRow.card.cardName == null)
            {
                Debug.LogError("PanelRowView: ShowPanelRow needs a row with a card and the card's full name.");
                return;
            }

            if (_overlayRowView == null || _cardNameText == null || _cardVersionText == null)
            {
                Debug.LogError("PanelRowView: the row view, the name text or the version text isn't linked.");
                return;
            }

            // 2. Tell OverlayRowView to run ShowRow with the row, the pip icons and the background opacity.
            _overlayRowView.ShowRow(overlayRow, pipIcons, backgroundOpacity);

            // 3. Find the first CardNameSeparator in the card's full name.
            // IndexOf gives back where the separator starts, counting from 0, or -1 when the name has no separator.
            // Ordinal compares the characters as written. CountingEngine compares card names the same way.
            string cardName = overlayRow.card.cardName;
            int separatorIndex = cardName.IndexOf(CardNameSeparator, StringComparison.Ordinal);

            // 4. Check whether the full name has a version.
            // The full name has a version when the separator is found with text before it and after it.
            int versionStartIndex = separatorIndex + CardNameSeparator.Length;
            bool hasVersion = separatorIndex > 0 && versionStartIndex < cardName.Length;
            if (hasVersion)
            {
                // 4a. Write the part before the separator in the name text, and the part after it in the version text.
                // Substring cuts a piece out of a text.
                _cardNameText.text = cardName.Substring(0, separatorIndex);
                _cardVersionText.text = cardName.Substring(versionStartIndex);
            }
            else
            {
                // 4b. Otherwise, write the full name in the name text and leave the version text empty.
                // An action or a song, such as "You Broke My Smolder", has no version.
                _cardNameText.text = cardName;
                _cardVersionText.text = "";
            }
        }
    }
}
