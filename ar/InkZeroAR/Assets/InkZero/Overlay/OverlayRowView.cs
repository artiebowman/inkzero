using System.Collections.Generic;
using System.Globalization;
using InkZero.GameData;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InkZero.Overlay
{
    /// <summary>
    /// OverlayRowView sits on the row prefab and fills one row's background, chance text and pips.
    /// </summary>
    public class OverlayRowView : MonoBehaviour
    {
        // The words a row shows when the chance is empty.
        private const string NoCardsLeftText = "no cards left to draw";

        [Header("Links")]
        [SerializeField] private Image _background;
        [SerializeField] private TextMeshProUGUI _chanceText;
        // One slot per copy of a card. A card has at most four copies, so the prefab has four slots.
        [SerializeField] private Image[] _pipSlots;

        /// <summary>
        /// ShowRow fills the row from one OverlayRow.
        /// </summary>
        // Example: three pips and "4.5%".
        public void ShowRow(OverlayRow overlayRow, Sprite[] pipIcons, float backgroundOpacity)
        {
            // 1. If the row, the pip icons or one of the three links is missing, write a message to the log and stop.
            if (overlayRow == null || pipIcons == null)
            {
                Debug.LogError("OverlayRowView: ShowRow needs a row and the pip icons.");
                return;
            }

            // An unfilled list in the Inspector is empty, not missing, so the pip slots are checked both ways.
            if (_background == null || _chanceText == null || _pipSlots == null || _pipSlots.Length == 0)
            {
                Debug.LogError("OverlayRowView: the background, the chance text or the pip slots aren't linked.");
                return;
            }

            // 2. Set the background's opacity.
            // The background keeps its own color. Opacity is the color's alpha, from 0 to 1.
            Color backgroundColor = _background.color;
            backgroundColor.a = backgroundOpacity;
            _background.color = backgroundColor;

            // 3. Write the chance as a percent with one decimal place, such as "4.5%" or "0.0%".
            // An empty chance shows "no cards left to draw" in place of a number.
            // InvariantCulture keeps the decimal mark a period on a device set to another language.
            if (overlayRow.nextDrawChance.HasValue)
            {
                float chancePercent = overlayRow.nextDrawChance.Value * 100f;
                _chanceText.text = chancePercent.ToString("F1", CultureInfo.InvariantCulture) + "%";
            }
            else
            {
                _chanceText.text = NoCardsLeftText;
            }

            // 4. For each pip slot:
            List<CardZone> pips = overlayRow.pips;
            for (int slotIndex = 0; slotIndex < _pipSlots.Length; slotIndex++)
            {
                Image pipSlot = _pipSlots[slotIndex];
                if (pipSlot == null)
                {
                    // continue moves on to the next slot.
                    continue;
                }

                // 4a. If the card has a copy for this slot, show that copy's pip icon.
                // The icons are in CardZone order, so a copy's CardZone number picks its icon.
                bool hasCopy = pips != null && slotIndex < pips.Count;
                int iconIndex = 0;
                if (hasCopy)
                {
                    iconIndex = (int)pips[slotIndex];
                }

                if (hasCopy && iconIndex < pipIcons.Length && pipIcons[iconIndex] != null)
                {
                    pipSlot.sprite = pipIcons[iconIndex];
                    pipSlot.gameObject.SetActive(true);
                }
                else
                {
                    // 4b. Otherwise, hide the slot.
                    pipSlot.gameObject.SetActive(false);
                }
            }
        }
    }
}
