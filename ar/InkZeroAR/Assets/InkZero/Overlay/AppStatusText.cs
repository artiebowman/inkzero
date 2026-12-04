using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace InkZero.Overlay
{
    /// <summary>
    /// The status text is a small text box that follows the player's head.
    /// AppStatusText shows the app's status in the text box as the player works,
    /// so the player can read the status without looking away from the mat.
    /// </summary>
    // Example: "Place marker 1 of 4."
    public class AppStatusText : MonoBehaviour
    {
        [Header("Links")]
        [SerializeField] private TextMeshProUGUI _textComponent;

        [Header("Layout")]
        // The Inspector can't set the limit below 1, so the text box keeps at least one line.
        [Min(1)]
        [SerializeField] private int _maximumLines = 6;

        // The list is made here, not in Awake or Start, so the list is ready
        // if another script's Awake sends a line first.
        private List<string> _linesShown = new List<string>();

        /// <summary>
        /// ShowStatusLine adds one line of text to the bottom of the text box.
        /// </summary>
        public void ShowStatusLine(string line)
        {
            // 1. If the text component isn't linked, write a message to the log and stop.
            if (_textComponent == null)
            {
                Debug.LogError("AppStatusText: the text component isn't linked.");
                return;
            }

            // 2. If the line is empty, stop, with no log line, since there's nothing to show.
            if (string.IsNullOrEmpty(line))
            {
                return;
            }

            // 3. Add the line at the bottom.
            _linesShown.Add(line);

            // 4. While there are more lines than the text box keeps, drop the oldest.
            // The loop is a while, not an if, so the list shrinks to the limit
            // when the limit is lowered while the app runs.
            while (_linesShown.Count > _maximumLines)
            {
                _linesShown.RemoveAt(0);
            }

            // 5. Show the lines.
            _textComponent.text = string.Join("\n", _linesShown);
        }

        /// <summary>
        /// HideStatusText hides the text box.
        /// </summary>
        // Example: the text box leaves the player's view for a demo video.
        // ShowStatusLine still adds each new line while the text box is hidden.
        public void HideStatusText()
        {
            // 1. If the text component isn't linked, write a message to the log and stop.
            if (_textComponent == null)
            {
                Debug.LogError("AppStatusText: the text component isn't linked.");
                return;
            }

            // 2. Switch the text component off, so the text isn't drawn.
            _textComponent.enabled = false;
        }

        /// <summary>
        /// ShowStatusText shows the text box again after HideStatusText hid it.
        /// </summary>
        // Example: the text box comes back with the lines added while it was hidden.
        public void ShowStatusText()
        {
            // 1. If the text component isn't linked, write a message to the log and stop.
            if (_textComponent == null)
            {
                Debug.LogError("AppStatusText: the text component isn't linked.");
                return;
            }

            // 2. Switch the text component on, so the text is drawn.
            _textComponent.enabled = true;
        }
    }
}
