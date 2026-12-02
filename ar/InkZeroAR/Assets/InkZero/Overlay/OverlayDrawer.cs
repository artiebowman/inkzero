using System.Collections.Generic;
using UnityEngine;

namespace InkZero.Overlay
{
    /// <summary>
    /// OverlayDrawer draws the overlay and pins it to the mat.
    /// </summary>
    public class OverlayDrawer : MonoBehaviour
    {
        // Whether placing the corner markers has started.
        // Other scripts can read isPinning. ResetMatCorners turns isPinning on, and PinMat turns isPinning off.
        public bool isPinning { get; private set; }

        // Each marker's center sits this many millimeters in from both edges.
        private const float MarkerInsetMillimeters = 15f;

        // Millimeters between marker centers: 1 to 2, 1 to 4, and 1 to 3.
        private const float LongEdgeMillimeters = 579.6f;
        private const float ShortEdgeMillimeters = 325.6f;
        private const float DiagonalMillimeters = 664.8f;

        [Header("Nudge")]
        // The Inspector can't set this below 0.1 mm, so a typed 0 can't make a slide press do nothing.
        [Min(0.1f)]
        [SerializeField] private float _slideStepMillimeters = 1f;
        // The Inspector can't set this below 0.01 degrees, so a typed 0 can't make a turn press do nothing.
        [Min(0.01f)]
        [SerializeField] private float _turnStepDegrees = 0.1f;

        [Header("Corner spheres and marker marks")]
        [SerializeField] private GameObject _cornerSpherePrefab;
        [SerializeField] private GameObject _markerMarkPrefab;
        // Marker mark 1 is drawn in this color, so it looks different from marks 2, 3 and 4.
        [SerializeField] private Color _markOneColor = Color.blue;
        // The Inspector can't set this below 0.1 mm, so a typed 0 can't shrink the spheres and marks to nothing.
        [Min(0.1f)]
        [SerializeField] private float _sphereAndMarkSizeMillimeters = 4f;
        [SerializeField] private bool _showSpheresAndMarks = true;

        [Header("Links")]
        [SerializeField] private CornerCollector _cornerCollector;
        [SerializeField] private AppStatusText _appStatusText;

        // The four corner markers, at their average height. No code reads this list.
        // The list is kept for a corner pin, not built, which would use the four corners.
        private List<Vector3> _matCorners = new List<Vector3>();
        private bool _isMatAnchored;
        private Vector3 _matOrigin;
        private Vector3 _longEdgeDirection;
        private Vector3 _shortEdgeDirection;
        private Vector3 _roomUpDirection;
        // No code fills this list. The row drawing, not built, will fill it.
        private List<GameObject> _drawnObjects = new List<GameObject>();
        private List<Vector3> _collectedCorners = new List<Vector3>();
        private List<GameObject> _drawnSpheresAndMarks = new List<GameObject>();
        private int _slidePressCount;
        private int _turnPressCount;
        private int _pinCount;

        /// <summary>
        /// Gets the overlay drawer ready when the app opens.
        /// </summary>
        // Start checks the two links and the two prefab slots, and writes the SETTINGS line to the log.
        private void Start()
        {
            // 1. Check each link under "Links".
            if (_cornerCollector == null)
            {
                Debug.LogError("OverlayDrawer: the corner collector isn't linked.");
            }

            if (_appStatusText == null)
            {
                Debug.LogError("OverlayDrawer: the status text isn't linked.");
            }

            // 2. Check the two prefab slots under "Corner spheres and marker marks".
            // DrawSpheresAndMarks stops with no log line when a slot is empty, so the empty slot is named here,
            // when the app opens.
            if (_cornerSpherePrefab == null)
            {
                Debug.LogError("OverlayDrawer: the corner sphere prefab isn't set.");
            }

            if (_markerMarkPrefab == null)
            {
                Debug.LogError("OverlayDrawer: the marker mark prefab isn't set.");
            }

            // 3. Write the SETTINGS line.
            // The row, strip and panel settings join this line when the row drawing is built.
            string showWord = "off";
            if (_showSpheresAndMarks)
            {
                showWord = "on";
            }

            Debug.Log("SETTINGS slide " + _slideStepMillimeters + " mm | turn " + _turnStepDegrees
                + " | marks " + _sphereAndMarkSizeMillimeters + " mm, " + showWord);
        }

        /// <summary>
        /// Clears the corner markers and the drawing.
        /// </summary>
        // OverlayDrawer then waits for four new markers.
        public void ResetMatCorners()
        {
            // 1. If the corner collector or the status text isn't linked, write a message to the log and stop.
            // Start has already named the empty link. Stopping here keeps a reset from ending halfway.
            if (_cornerCollector == null || _appStatusText == null)
            {
                Debug.LogError("OverlayDrawer: ResetMatCorners needs the corner collector and the status text linked.");
                return;
            }

            // 2. Clear the corner markers: _matCorners and _collectedCorners.
            _matCorners.Clear();
            _collectedCorners.Clear();

            // 3. Clear the objects drawn last time.
            foreach (GameObject drawnObject in _drawnObjects)
            {
                Destroy(drawnObject);
            }

            _drawnObjects.Clear();

            // 4. Clear the corner spheres and marker marks.
            foreach (GameObject sphereOrMark in _drawnSpheresAndMarks)
            {
                Destroy(sphereOrMark);
            }

            _drawnSpheresAndMarks.Clear();

            // 5. Mark the mat as not anchored, so nothing draws on the old markers.
            _isMatAnchored = false;

            // 6. Set the nudge press counts back to zero.
            _slidePressCount = 0;
            _turnPressCount = 0;

            // 7. Tell CornerCollector to run ClearCorners, so the corner collector empties the corners
            // it had taken.
            _cornerCollector.ClearCorners();

            // 8. Mark placing the corner markers as started.
            // The function finishes at once. The corner collector reads isPinning each frame.
            isPinning = true;

            // 9. Tell AppStatusText to run ShowStatusLine with "Pinch marker 1 of 4."
            string line = "Pinch marker 1 of 4.";
            _appStatusText.ShowStatusLine(line);

            // 10. Write a message to the log.
            Debug.Log("OverlayDrawer: corners reset. " + line);
        }

        /// <summary>
        /// Takes the four corner markers and anchors the mat.
        /// </summary>
        public void PinMat(List<Vector3> corners)
        {
            // 1. If the status text isn't linked, or placing the corner markers wasn't started, write a message to the log and stop.
            if (_appStatusText == null)
            {
                Debug.LogError("OverlayDrawer: PinMat needs the status text linked.");
                return;
            }

            if (!isPinning)
            {
                Debug.LogError("OverlayDrawer: PinMat ran before ResetMatCorners started placing.");
                return;
            }

            // 2. If there aren't four corners, write a message to the log and stop.
            if (corners == null || corners.Count != 4)
            {
                Debug.LogError("OverlayDrawer: PinMat needs four corners.");
                return;
            }

            // 3. Keep a copy of the four corners as pinched, in _collectedCorners, for the corner spheres.
            // It's a copy, so the corner collector emptying its list can't change _collectedCorners.
            _collectedCorners = new List<Vector3>(corners);

            // 4. Measure the three distances on the corners: marker 1 to 2, 1 to 4 and 1 to 3 (the diagonal).
            // Unity measures in meters, so times 1000 gives millimeters.
            float longEdgeBefore = Vector3.Distance(corners[0], corners[1]) * 1000f;
            float shortEdgeBefore = Vector3.Distance(corners[0], corners[3]) * 1000f;
            float diagonalBefore = Vector3.Distance(corners[0], corners[2]) * 1000f;

            // 5. Run AverageCornerHeights with the corners.
            // The function gives back the corners at their average height, and hands the height offsets back
            // through the out value.
            List<float> heightOffsetsMillimeters;
            List<Vector3> cornersAtAverageHeight = AverageCornerHeights(corners, out heightOffsetsMillimeters);

            // 6. Measure the same three distances on the corners at their average height.
            float longEdgeAfter = Vector3.Distance(cornersAtAverageHeight[0], cornersAtAverageHeight[1]) * 1000f;
            float shortEdgeAfter = Vector3.Distance(cornersAtAverageHeight[0], cornersAtAverageHeight[3]) * 1000f;
            float diagonalAfter = Vector3.Distance(cornersAtAverageHeight[0], cornersAtAverageHeight[2]) * 1000f;

            // 7. Tell AppStatusText to run ShowStatusLine with the "after" set, as three lines, one per distance,
            // beside 579.6 and 325.6 mm and 664.8 mm (the diagonal: the square root of 579.6² + 325.6²).
            // F1 shows one decimal place.
            string longEdgeLine = "1 to 2: " + longEdgeAfter.ToString("F1") + " mm (printed " + LongEdgeMillimeters.ToString("F1") + ")";
            string shortEdgeLine = "1 to 4: " + shortEdgeAfter.ToString("F1") + " mm (printed " + ShortEdgeMillimeters.ToString("F1") + ")";
            string diagonalLine = "1 to 3: " + diagonalAfter.ToString("F1") + " mm (printed " + DiagonalMillimeters.ToString("F1") + ")";
            _appStatusText.ShowStatusLine(longEdgeLine);
            _appStatusText.ShowStatusLine(shortEdgeLine);
            _appStatusText.ShowStatusLine(diagonalLine);
            Debug.Log(longEdgeLine + " | " + shortEdgeLine + " | " + diagonalLine);

            // 8. Accept the corners.
            // For now, the four corners are accepted whatever their spacing.

            // 9. Store the corners at their average height in _matCorners.
            _matCorners = cornersAtAverageHeight;

            // 10. Take marker 1 as the origin.
            _matOrigin = cornersAtAverageHeight[0];

            // 11. Find the two edge directions from the corners at their average height:
            // 11a. The long edge runs from marker 1 toward marker 2, made one meter long.
            _longEdgeDirection = (cornersAtAverageHeight[1] - cornersAtAverageHeight[0]).normalized;

            // 11b. Keep the direction from marker 1 toward the pinched marker 4, made one meter long,
            // for the angle in the CORNERS line.
            Vector3 pinchedShortEdgeDirection = (cornersAtAverageHeight[3] - cornersAtAverageHeight[0]).normalized;

            // 11c. Draw the short edge square to the long edge: level, at a right angle to it,
            // on the side where marker 4 was pinched, made one meter long.
            // Crossing the room's straight up with the long edge gives a level direction at a right angle to it.
            _shortEdgeDirection = Vector3.Cross(Vector3.up, _longEdgeDirection).normalized;

            // The dot product is below zero when that direction points to the other side from the pinched marker 4,
            // and then it's turned around.
            if (Vector3.Dot(_shortEdgeDirection, pinchedShortEdgeDirection) < 0f)
            {
                _shortEdgeDirection = -_shortEdgeDirection;
            }

            // 12. Take the room's straight up (Unity's y axis, Vector3.up) as the mat's up direction,
            // and store it in _roomUpDirection.
            _roomUpDirection = Vector3.up;

            // 13. Mark the mat as anchored.
            _isMatAnchored = true;

            // 14. Mark placing the corner markers as finished.
            isPinning = false;

            // 15. Add one to the pin count.
            _pinCount += 1;

            // 16. Run DrawSpheresAndMarks.
            DrawSpheresAndMarks();

            // 17. Write the CORNERS log line.
            // In the format, the part before the ; is for positive numbers and the part after is for negative ones,
            // so each height shows its + or - sign.
            // The angle is between the long edge and the line to the pinched marker 4, since the mat itself is drawn square.
            float edgeAngleDegrees = Vector3.Angle(_longEdgeDirection, pinchedShortEdgeDirection);
            string heights = "";
            foreach (float heightOffsetMillimeters in heightOffsetsMillimeters)
            {
                heights += " " + heightOffsetMillimeters.ToString("+0.0;-0.0");
            }

            Debug.Log("CORNERS pin " + _pinCount
                + " | after " + longEdgeAfter.ToString("F1") + " " + shortEdgeAfter.ToString("F1") + " " + diagonalAfter.ToString("F1")
                + " | before " + longEdgeBefore.ToString("F1") + " " + shortEdgeBefore.ToString("F1") + " " + diagonalBefore.ToString("F1")
                + " | height" + heights
                + " | angle " + edgeAngleDegrees.ToString("F1"));

            // 18. If rows and counts are kept from the last DrawOverlay, run DrawOverlay with them,
            // so the overlay shows with no extra command.
            Debug.Log("redraw after a pin: not built");
        }

        /// <summary>
        /// Slides or turns the whole anchored mat by one small step.
        /// </summary>
        public void NudgeMat(string direction)
        {
            // 1. If the status text isn't linked, or the mat isn't anchored, write a message to the log and stop.
            if (_appStatusText == null)
            {
                Debug.LogError("OverlayDrawer: NudgeMat needs the status text linked.");
                return;
            }

            if (!_isMatAnchored)
            {
                Debug.LogError("OverlayDrawer: NudgeMat ran before the mat was anchored.");
                return;
            }

            // 2. If the direction isn't one of the six, write a message to the log and stop.
            bool isSlide = direction == "slide left" || direction == "slide right"
                || direction == "slide away" || direction == "slide closer";
            bool isTurn = direction == "turn clockwise" || direction == "turn counterclockwise";
            if (!isSlide && !isTurn)
            {
                Debug.LogError("OverlayDrawer: NudgeMat doesn't know the direction \"" + direction + "\".");
                return;
            }

            // 3. Slide or turn, by the direction:
            if (isSlide)
            {
                // 3a. If it's a slide: move the origin by _slideStepMillimeters (divided by 1000, for meters)
                // along the long-edge or short-edge direction, whichever way the direction says.
                float slideStepMeters = _slideStepMillimeters / 1000f;
                if (direction == "slide left")
                {
                    // Left is toward marker 2, along the long edge.
                    _matOrigin += _longEdgeDirection * slideStepMeters;
                }
                else if (direction == "slide right")
                {
                    _matOrigin -= _longEdgeDirection * slideStepMeters;
                }
                else if (direction == "slide away")
                {
                    // Away is toward marker 4, along the short edge.
                    _matOrigin += _shortEdgeDirection * slideStepMeters;
                }
                else
                {
                    // Slide closer.
                    _matOrigin -= _shortEdgeDirection * slideStepMeters;
                }

                _slidePressCount += 1;
            }
            else
            {
                // 3b. If it's a turn: turn both edge directions by _turnStepDegrees about the straight-up line
                // through the origin.
                // A positive angle about the room's up direction is clockwise, seen from above.
                // Multiplying a direction by a turn gives the turned direction.
                float turnDegrees = _turnStepDegrees;
                if (direction == "turn counterclockwise")
                {
                    turnDegrees = -_turnStepDegrees;
                }

                Quaternion turn = Quaternion.AngleAxis(turnDegrees, _roomUpDirection);
                _longEdgeDirection = turn * _longEdgeDirection;
                _shortEdgeDirection = turn * _shortEdgeDirection;
                _turnPressCount += 1;
            }

            // 4. Tell AppStatusText to run ShowStatusLine with the press counts, such as "nudge: 4 slides, 1 turn."
            string slideWord = "slides";
            if (_slidePressCount == 1)
            {
                slideWord = "slide";
            }

            string turnWord = "turns";
            if (_turnPressCount == 1)
            {
                turnWord = "turn";
            }

            string line = "nudge: " + _slidePressCount + " " + slideWord + ", " + _turnPressCount + " " + turnWord + ".";
            _appStatusText.ShowStatusLine(line);

            // 5. Write the NUDGE log line: the pin count, the direction, and both press counts.
            Debug.Log("NUDGE pin " + _pinCount + " | " + direction
                + " | slides " + _slidePressCount + " | turns " + _turnPressCount);

            // 6. Run DrawSpheresAndMarks again.
            // The corner spheres are drawn again in the same places. The marker marks are the ones that move.
            DrawSpheresAndMarks();

            // 7. If rows and counts are kept from the last DrawOverlay, run DrawOverlay with them,
            // so the rows follow the mat at once.
            Debug.Log("redraw after a nudge: not built");
        }

        /// <summary>
        /// Sets the four corners to their average height, so the mat lies level.
        /// </summary>
        private List<Vector3> AverageCornerHeights(List<Vector3> corners, out List<float> heightOffsetsMillimeters)
        {
            // C# needs an out value set before any return, so the list is made before the guard.
            heightOffsetsMillimeters = new List<float>();

            // 1. If there aren't four corners, write a message to the log, give them back unchanged, and stop.
            if (corners == null || corners.Count != 4)
            {
                Debug.LogError("OverlayDrawer: AverageCornerHeights needs four corners.");
                return corners;
            }

            // 2. Find the average of the four heights (Unity's y).
            float averageHeight = (corners[0].y + corners[1].y + corners[2].y + corners[3].y) / 4f;

            // 3. For each corner:
            List<Vector3> cornersAtAverageHeight = new List<Vector3>();
            foreach (Vector3 corner in corners)
            {
                // 3a. Note the corner's height minus the average, in millimeters (times 1000).
                heightOffsetsMillimeters.Add((corner.y - averageHeight) * 1000f);

                // 3b. Add it to a new list, at the average height.
                cornersAtAverageHeight.Add(new Vector3(corner.x, averageHeight, corner.z));
            }

            // 4. Give back the new list of corners, at the average height, and the four height offsets.
            return cornersAtAverageHeight;
        }

        /// <summary>
        /// Clears the last spheres and marks and draws them again.
        /// </summary>
        private void DrawSpheresAndMarks()
        {
            // 1. Clear the spheres and marks drawn last time.
            // This comes before the guard, so the old ones are cleared even when nothing new is drawn.
            foreach (GameObject sphereOrMark in _drawnSpheresAndMarks)
            {
                Destroy(sphereOrMark);
            }

            _drawnSpheresAndMarks.Clear();

            // 2. If the show setting is off, or the mat isn't anchored, stop.
            // No log line, since a show setting that's off is expected.
            if (!_showSpheresAndMarks || !_isMatAnchored)
            {
                return;
            }

            // 3. If either prefab slot is empty, stop.
            // No log line, since Start has already named the empty slot. The rest of the pin still runs.
            if (_cornerSpherePrefab == null || _markerMarkPrefab == null)
            {
                return;
            }

            float sizeMeters = _sphereAndMarkSizeMillimeters / 1000f;

            // 4. For each of the four corners as pinched:
            foreach (Vector3 corner in _collectedCorners)
            {
                // 4a. Draw a corner sphere there.
                GameObject cornerSphere = Instantiate(_cornerSpherePrefab, corner, Quaternion.identity);
                cornerSphere.transform.localScale = Vector3.one * sizeMeters;
                _drawnSpheresAndMarks.Add(cornerSphere);
            }

            // 5. For each of the four marker positions:
            // The positions are in millimeters from the sheet's top-left corner, in the order 1, 2, 3, 4.
            float farAcross = MarkerInsetMillimeters + LongEdgeMillimeters;
            float farDown = MarkerInsetMillimeters + ShortEdgeMillimeters;
            Vector2[] markerPositionsMillimeters =
            {
                new Vector2(MarkerInsetMillimeters, MarkerInsetMillimeters),
                new Vector2(farAcross, MarkerInsetMillimeters),
                new Vector2(farAcross, farDown),
                new Vector2(MarkerInsetMillimeters, farDown)
            };

            for (int markerIndex = 0; markerIndex < markerPositionsMillimeters.Length; markerIndex++)
            {
                // 5a. Run TryConvertMatToRoom with that position.
                Vector3 roomPoint;
                bool isConverted = TryConvertMatToRoom(markerPositionsMillimeters[markerIndex], out roomPoint);

                // 5b. If TryConvertMatToRoom gives back yes, draw a marker mark at the room point.
                if (isConverted)
                {
                    GameObject markerMark = Instantiate(_markerMarkPrefab, roomPoint, Quaternion.identity);
                    markerMark.transform.localScale = Vector3.one * sizeMeters;

                    // Mark 1 gets its own color, so the player can tell which mark sits on printed marker 1.
                    // A prefab with no renderer keeps its own look, with no log line.
                    if (markerIndex == 0)
                    {
                        Renderer markRenderer = markerMark.GetComponentInChildren<Renderer>();
                        if (markRenderer != null)
                        {
                            markRenderer.material.color = _markOneColor;
                        }
                    }

                    _drawnSpheresAndMarks.Add(markerMark);
                }
            }
        }

        /// <summary>
        /// Turns a point on the mat, in millimeters, into a point in the room.
        /// </summary>
        // out means the function hands back a second value, roomPoint, along with its yes or no.
        private bool TryConvertMatToRoom(Vector2 matPointMillimeters, out Vector3 roomPoint)
        {
            // 1. If the mat isn't anchored, write a message to the log, give back no, plus Vector3.zero
            // (a Vector3 can't be empty), and stop.
            if (!_isMatAnchored)
            {
                Debug.LogError("OverlayDrawer: TryConvertMatToRoom ran before the mat was anchored.");
                roomPoint = Vector3.zero;
                return false;
            }

            // 2. Take 15 mm away from across and from down.
            // Marker 1 is the origin, and its center sits 15 mm in from both edges.
            float acrossMillimeters = matPointMillimeters.x - MarkerInsetMillimeters;
            float downMillimeters = matPointMillimeters.y - MarkerInsetMillimeters;

            // 3. Divide both by 1000, for meters.
            float acrossMeters = acrossMillimeters / 1000f;
            float downMeters = downMillimeters / 1000f;

            // 4. Find the room point: the origin (marker 1), plus across times the long-edge direction,
            // plus down times the short-edge direction.
            roomPoint = _matOrigin + _longEdgeDirection * acrossMeters + _shortEdgeDirection * downMeters;

            // 5. Give back yes, plus the point.
            return true;
        }
    }
}
