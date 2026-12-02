using UnityEngine;

namespace InkZero.Overlay
{
    /// <summary>
    /// A throwaway test that proves a script can change the status text.
    /// </summary>
    public class AppStatusTextTest : MonoBehaviour
    {
        [Header("Links")]
        [SerializeField] private AppStatusText _appStatusText;

        [Header("Timing")]
        // The Inspector can't set this below 0.1 seconds, so a typed 0 can't send a line each frame.
        [Min(0.1f)]
        [SerializeField] private float _secondsBetweenCounts = 1f;

        private int _countSoFar;
        private float _secondsSinceLastCount;

        /// <summary>
        /// Adds one to the count each time a second has passed and sends it to the status text.
        /// </summary>
        private void Update()
        {
            // 1. If the status text field is empty, write a message to the log and stop.
            // Switching the script off stops Update, so the message shows one time.
            if (_appStatusText == null)
            {
                Debug.LogError("AppStatusTextTest: the status text isn't linked.");
                enabled = false;
                return;
            }

            // 2. Add this frame's time to the time since the last count.
            _secondsSinceLastCount += Time.deltaTime;

            // 3. If the time since the last count is less than the seconds between counts, stop.
            // This is an if, not a while, so the script sends at most one count per frame.
            if (_secondsSinceLastCount < _secondsBetweenCounts)
            {
                return;
            }

            // 4. Take the seconds between counts off the time since the last count.
            _secondsSinceLastCount -= _secondsBetweenCounts;

            // 5. Add one to the count.
            _countSoFar += 1;

            // 6. Hand "count " plus the count to AppStatusText's ShowStatusLine.
            string line = "count " + _countSoFar;
            _appStatusText.ShowStatusLine(line);

            // 7. Log the same line, so the line shows in bug code too.
            Debug.Log(line);
        }
    }
}
