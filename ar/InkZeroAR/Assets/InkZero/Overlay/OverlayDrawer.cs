using System.Collections.Generic;
using InkZero.GameData;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InkZero.Overlay
{
    /// <summary>
    /// OverlayDrawer draws the overlay for each condition.
    /// </summary>
    // The conditions are OnMat, OnPanel, Hybrid and NoOverlay.
    // OnMat draws the rows and the counts strip. OnPanel draws the side panel. Hybrid draws both. NoOverlay draws nothing.
    // OverlayDrawer includes PinMat, which takes the four corner markers and anchors the overlay to the mat.
    public class OverlayDrawer : MonoBehaviour
    {
        // Whether placing the corner markers has started.
        // Other scripts can read isPinning. ResetMatCorners turns isPinning on, and PinMat turns isPinning off.
        public bool isPinning { get; private set; }

        // The current condition. Other scripts can read placement. SetOverlayPlacement changes placement.
        // The first value in OverlayPlacement is OnMat, so the starting value NoOverlay is written out here.
        public OverlayPlacement placement { get; private set; } = OverlayPlacement.NoOverlay;

        // Each marker's center sits this many millimeters in from both edges.
        private const float MarkerInsetMillimeters = 15f;

        // Millimeters between marker centers: 1 to 2, 1 to 4, and 1 to 3.
        private const float LongEdgeMillimeters = 579.6f;
        private const float ShortEdgeMillimeters = 325.6f;
        private const float DiagonalMillimeters = 664.8f;

        // The mat sheet's width in millimeters, edge to edge. The counts strip is centered across the sheet.
        private const float SheetWidthMillimeters = 609.6f;

        // One pip icon for each CardZone.
        private const int PipIconCount = 6;

        [Header("Looks")]
        // Each prefab carries the look. LayOnMat and StandBesideMat set the size from the Layout settings.
        [SerializeField] private OverlayRowView _overlayRowPrefab;
        // 1 is a solid background and 0 is no background.
        [Range(0f, 1f)]
        [SerializeField] private float _rowBackgroundOpacity = 1f;
        // The six pip icons, in CardZone order: Inkwell, Discard, Deck, Hand, InPlay, Blank.
        [SerializeField] private Sprite[] _pipIcons;
        [SerializeField] private CountsStripView _countsStripPrefab;
        // The panel prefab carries the counts at the top and the row column under them.
        [SerializeField] private PanelView _panelPrefab;
        // The panel row prefab is a wider copy of the row prefab, with the card's name and version added.
        [SerializeField] private PanelRowView _panelRowPrefab;
        // The panel heading prefab is one TextMeshPro text. DrawPanel writes a card type's name in the text.
        // Example: "Characters".
        [SerializeField] private TextMeshProUGUI _panelHeadingPrefab;
        // The folder that holds the card images. The folder sits inside a folder named Resources.
        // Each image is named the card's full name. Example: "Darkwing Duck - Crime Fighter".
        [SerializeField] private string _thumbnailFolder = "Thumbnails";
        // The image a panel row shows when a card's image is missing.
        // When the slot is empty, the panel row's own gray tile shows.
        [SerializeField] private Sprite _thumbnailPlaceholder;

        [Header("Layout")]
        // How far a row sits from its card's near edge, toward the player.
        [SerializeField] private float _rowGapMillimeters = 5.5f;
        // A play position is 91 by 91 mm on the mat sheet. A row is centered across its position.
        [SerializeField] private Vector2 _playPositionSizeMillimeters = new Vector2(91f, 91f);
        // A row's width and height.
        [SerializeField] private Vector2 _rowSizeMillimeters = new Vector2(55f, 9f);
        // 0 lies flat on the mat. A higher number leans the row's face toward the player.
        [SerializeField] private float _rowTiltDegrees = 0f;
        // The strip's width and height.
        [SerializeField] private Vector2 _countsStripSizeMillimeters = new Vector2(360f, 30f);
        // How far the strip sits in front of the sheet's near edge, toward the player.
        [SerializeField] private float _countsStripGapMillimeters = 3f;
        // The strip has its own tilt, separate from the rows.
        [SerializeField] private float _countsStripTiltDegrees = 0f;
        // How far the rows and the strip are drawn above the mat, so the rows and the strip don't flicker against the mat image.
        [SerializeField] private float _drawLiftMillimeters = 1f;
        // The panel's width, and the tallest the panel should get before DrawPanel writes a line to the log.
        // 104.4 mm is the panel's width in the mock-up. 355.6 mm is the mat sheet's depth.
        [SerializeField] private Vector2 _panelSizeMillimeters = new Vector2(104.4f, 355.6f);
        // The mat point under the middle of the panel's bottom edge, across and down from the sheet's top-left corner.
        // Across is below 0 on the player's right. The starting point puts the panel beside the middle of the sheet.
        [SerializeField] private Vector2 _panelOffsetMillimeters = new Vector2(-83f, 177.8f);
        // How high the panel's bottom edge sits above the mat, so the panel floats a little above the table.
        [SerializeField] private float _panelBottomHeightMillimeters = 30f;

        [Header("Nudge")]
        // The Inspector can't set the slide step below 0.1 mm, so a typed 0 can't make a slide press do nothing.
        [Min(0.1f)]
        [SerializeField] private float _slideStepMillimeters = 1f;
        // The Inspector can't set the turn step below 0.01 degrees, so a typed 0 can't make a turn press do nothing.
        [Min(0.01f)]
        [SerializeField] private float _turnStepDegrees = 0.1f;

        [Header("Panel slide, turn and scale")]
        // How far one panel-slide press moves the panel, across the table or up and down.
        // The Inspector can't set the panel slide step below 0.1 mm, so a typed 0 can't make a panel-slide press do nothing.
        [Min(0.1f)]
        [SerializeField] private float _panelSlideStepMillimeters = 10f;
        // How far one panel-turn press turns the panel.
        // The Inspector can't set the panel turn step below 0.1 degrees, so a typed 0 can't make a panel-turn press do nothing.
        [Min(0.1f)]
        [SerializeField] private float _panelTurnStepDegrees = 5f;
        // How far one panel-scale press grows or shrinks the panel, as a percent of the width in Panel Size.
        // The Inspector can't set the panel scale step below 1 percent, so a typed 0 can't make a panel-scale press do nothing.
        [Min(1f)]
        [SerializeField] private float _panelScaleStepPercent = 5f;

        [Header("Corner spheres and marker marks")]
        [SerializeField] private GameObject _cornerSpherePrefab;
        [SerializeField] private GameObject _markerMarkPrefab;
        // Marker mark 1 is drawn in this color, so mark 1 looks different from marks 2, 3 and 4.
        [SerializeField] private Color _markOneColor = Color.blue;
        // The Inspector can't set the size below 0.1 mm, so a typed 0 can't shrink the spheres and marks to nothing.
        [Min(0.1f)]
        [SerializeField] private float _sphereAndMarkSizeMillimeters = 4f;
        [SerializeField] private bool _showSpheresAndMarks = true;

        [Header("Links")]
        [SerializeField] private CornerCollector _cornerCollector;
        [SerializeField] private AppStatusText _appStatusText;

#if UNITY_EDITOR
        [Header("Editor test")]
        // Four objects placed by hand on the mat image's corner markers, in the order 1, 2, 3, 4.
        // The headset build leaves these four slots out.
        [SerializeField] private Transform[] _editorCorners = new Transform[4];
#endif

        // The four corner markers, at their average height. No code reads _matCorners.
        // The list is kept for a corner pin, which isn't built for the demo.
        private List<Vector3> _matCorners = new List<Vector3>();
        private bool _isMatAnchored;
        private Vector3 _matOrigin;
        private Vector3 _longEdgeDirection;
        private Vector3 _shortEdgeDirection;
        private Vector3 _roomUpDirection;
        // The rows, the counts strip and the panel that DrawOverlay drew last time.
        private List<GameObject> _drawnObjects = new List<GameObject>();
        // The rows and counts DrawOverlay was last given. Both are empty until the first DrawOverlay.
        private List<OverlayRow> _keptOverlayRows;
        private GameCounts _keptGameCounts;
        private List<Vector3> _collectedCorners = new List<Vector3>();
        private List<GameObject> _drawnSpheresAndMarks = new List<GameObject>();
        private int _slidePressCount;
        private int _turnPressCount;
        private int _pinCount;
        // How far the panel is turned, in degrees, clockwise seen from above. TurnPanel changes the angle.
        // ResetMatCorners leaves the angle as it is, since the angle belongs to the panel and not to the pin.
        // ResetPanel sets the angle back to zero.
        private float _panelTurnDegrees;
        // How far the panel has been slid from _panelOffsetMillimeters, in millimeters: across and down the sheet.
        // SlidePanel changes the slide. ResetPanel sets the slide back to zero.
        private Vector2 _panelSlideMillimeters;
        // How far the panel has been slid up from _panelBottomHeightMillimeters, in millimeters.
        // SlidePanel changes the slide up. ResetPanel sets the slide up back to zero.
        private float _panelSlideUpMillimeters;
        // How big the panel is drawn, as a percent of the width in _panelSizeMillimeters. 100 is the width as set.
        // ScalePanel changes the percent. ResetPanel sets the percent back to 100.
        private float _panelScalePercent = 100f;

        /// <summary>
        /// Start checks that OverlayDrawer's links, prefabs, pip icons and thumbnail settings are set when the app opens.
        /// </summary>
        // Start also writes the SETTINGS line to the log.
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

            // 3. Check the prefab slots, the pip icons and the thumbnail settings under "Looks":
            // 3a. For the row prefab slot and the counts strip prefab slot, write a message to the log that names each one
            // that's empty.
            // The drawing helpers stop with no log line when a slot is empty, so the empty slot is named here.
            if (_overlayRowPrefab == null)
            {
                Debug.LogError("OverlayDrawer: the overlay row prefab isn't set.");
            }

            if (_countsStripPrefab == null)
            {
                Debug.LogError("OverlayDrawer: the counts strip prefab isn't set.");
            }

            // 3b. If _pipIcons doesn't hold six icons, write a message to the log. Otherwise, for each icon that's empty,
            // write a message to the log that names the icon's number and its CardZone.
            if (_pipIcons == null || _pipIcons.Length != PipIconCount)
            {
                Debug.LogError("OverlayDrawer: the pip icons need " + PipIconCount + " slots, one for each CardZone.");
            }
            else
            {
                for (int iconIndex = 0; iconIndex < _pipIcons.Length; iconIndex++)
                {
                    if (_pipIcons[iconIndex] == null)
                    {
                        Debug.LogError("OverlayDrawer: pip icon " + iconIndex + " (" + (CardZone)iconIndex + ") isn't set.");
                    }
                }
            }

            // 3c. For each of the three panel slots (_panelPrefab, _panelRowPrefab and _panelHeadingPrefab) that's empty,
            // write a message to the log that names that slot.
            // DrawPanel stops with no log line when the panel or panel row slot is empty, so the empty slot is named here.
            if (_panelPrefab == null)
            {
                Debug.LogError("OverlayDrawer: the panel prefab isn't set.");
            }

            if (_panelRowPrefab == null)
            {
                Debug.LogError("OverlayDrawer: the panel row prefab isn't set.");
            }

            // DrawPanel leaves out the headings when the panel heading slot is empty, so the empty slot is named here.
            if (_panelHeadingPrefab == null)
            {
                Debug.LogError("OverlayDrawer: the panel heading prefab isn't set.");
            }

            // 3d. If the thumbnail placeholder slot (_thumbnailPlaceholder) is empty, write a plain log line.
            // When the placeholder slot is empty, FindThumbnail gives back nothing for a missing image,
            // and the panel row's own gray tile shows.
            // The message isn't an error, since the gray tile is a look the panel can keep.
            if (_thumbnailPlaceholder == null)
            {
                Debug.Log("OverlayDrawer: the thumbnail placeholder isn't set, so a missing image shows the panel row's gray tile.");
            }

            // 3e. If the thumbnail folder setting (_thumbnailFolder) is empty, write a message to the log.
            // FindThumbnail gives back the placeholder for every card when the setting is empty, with no log line of its own.
            if (string.IsNullOrEmpty(_thumbnailFolder))
            {
                Debug.LogError("OverlayDrawer: the thumbnail folder isn't set.");
            }

            // 4. Write the SETTINGS line.
            string showWord = "off";
            if (_showSpheresAndMarks)
            {
                showWord = "on";
            }

            Debug.Log("SETTINGS row " + _rowSizeMillimeters.x + " x " + _rowSizeMillimeters.y + " mm"
                + " | gap " + _rowGapMillimeters
                + " | tilt " + _rowTiltDegrees
                + " | strip " + _countsStripSizeMillimeters.x + " x " + _countsStripSizeMillimeters.y
                + ", " + _countsStripGapMillimeters + " mm, tilt " + _countsStripTiltDegrees
                + " | lift " + _drawLiftMillimeters
                + " | background " + _rowBackgroundOpacity
                + " | slide " + _slideStepMillimeters + " mm | turn " + _turnStepDegrees
                + " | marks " + _sphereAndMarkSizeMillimeters + " mm, " + showWord
                + " | panel " + _panelSizeMillimeters.x + " x " + _panelSizeMillimeters.y
                + " at " + _panelOffsetMillimeters.x + ", " + _panelOffsetMillimeters.y
                + ", bottom " + _panelBottomHeightMillimeters
                + ", panel turn step " + _panelTurnStepDegrees
                + ", panel slide step " + _panelSlideStepMillimeters
                + ", panel scale step " + _panelScaleStepPercent);
        }

        /// <summary>
        /// ResetMatCorners clears the corner markers and the drawing.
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

            // 7. Show the guides again: turn _showSpheresAndMarks on, and tell AppStatusText to run ShowStatusText.
            // A pin needs the "Place marker" lines, and the marker marks show how well the pin sits.
            _showSpheresAndMarks = true;
            _appStatusText.ShowStatusText();

            // 8. Tell CornerCollector to run ClearCorners, so the corner collector empties the corners
            // it had taken.
            _cornerCollector.ClearCorners();

            // 9. Mark placing the corner markers as started.
            // The function finishes at once. The corner collector reads isPinning each frame.
            isPinning = true;

            // 10. Tell AppStatusText to run ShowStatusLine with "Place marker 1 of 4."
            string line = "Place marker 1 of 4.";
            _appStatusText.ShowStatusLine(line);

            // 11. Write a message to the log.
            Debug.Log("OverlayDrawer: corners reset. " + line);
        }

        /// <summary>
        /// PinMat takes the four corner markers and anchors the mat.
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
                Debug.LogError("OverlayDrawer: PinMat ran before ResetMatCorners started the pin.");
                return;
            }

            // 2. If there aren't four corners, write a message to the log and stop.
            if (corners == null || corners.Count != 4)
            {
                Debug.LogError("OverlayDrawer: PinMat needs four corners.");
                return;
            }

            // 3. Keep a copy of the four corners as pinched, in _collectedCorners, for the corner spheres.
            // The kept list is a copy, so the corner collector emptying its own list can't change the kept list.
            _collectedCorners = new List<Vector3>(corners);

            // 4. Measure the three distances on the corners: marker 1 to 2, 1 to 4 and 1 to 3 (the diagonal).
            // Unity measures in meters, so times 1000 gives millimeters.
            float longEdgeBefore = Vector3.Distance(corners[0], corners[1]) * 1000f;
            float shortEdgeBefore = Vector3.Distance(corners[0], corners[3]) * 1000f;
            float diagonalBefore = Vector3.Distance(corners[0], corners[2]) * 1000f;

            // 5. Run AverageCornerHeights with the corners.
            // AverageCornerHeights gives back the corners at their average height, and hands the height offsets back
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
            // Crossing the room's straight up with the long edge gives a level direction at a right angle to the long edge.
            _shortEdgeDirection = Vector3.Cross(Vector3.up, _longEdgeDirection).normalized;

            // The dot product is below zero when the short-edge direction points to the other side from the pinched marker 4,
            // and then the short-edge direction is turned around.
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
            if (_keptOverlayRows != null && _keptGameCounts != null)
            {
                DrawOverlay(_keptOverlayRows, _keptGameCounts);
            }
        }

        /// <summary>
        /// NudgeMat slides or turns the whole anchored mat by one small step.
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

            // 2. If the direction isn't one of the eight, write a message to the log and stop.
            bool isSlide = direction == "slide left" || direction == "slide right"
                || direction == "slide away" || direction == "slide closer"
                || direction == "slide up" || direction == "slide down";
            bool isTurn = direction == "turn clockwise" || direction == "turn counterclockwise";
            if (!isSlide && !isTurn)
            {
                Debug.LogError("OverlayDrawer: NudgeMat doesn't know the direction \"" + direction + "\".");
                return;
            }

            // 3. Slide or turn, by the direction:
            if (isSlide)
            {
                // 3a. If the direction is a slide: move the origin by _slideStepMillimeters (divided by 1000, for meters)
                // along the long-edge, short-edge or straight-up direction, whichever way the direction says.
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
                else if (direction == "slide closer")
                {
                    _matOrigin -= _shortEdgeDirection * slideStepMeters;
                }
                else if (direction == "slide up")
                {
                    // Slide up moves the mat straight up, off the table. The pinches can land a little above the sheet,
                    // so the mat may sit a few millimeters high until the mat is slid down.
                    _matOrigin += _roomUpDirection * slideStepMeters;
                }
                else
                {
                    // Slide down.
                    _matOrigin -= _roomUpDirection * slideStepMeters;
                }

                _slidePressCount += 1;
            }
            else
            {
                // 3b. If the direction is a turn: turn both edge directions by _turnStepDegrees about the straight-up line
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

            // 4. Tell AppStatusText to run ShowStatusLine with the press counts, such as "Nudge: 4 slides, 1 turn."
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

            string line = "Nudge: " + _slidePressCount + " " + slideWord + ", " + _turnPressCount + " " + turnWord + ".";
            _appStatusText.ShowStatusLine(line);

            // 5. Write the NUDGE log line: the pin count, the direction, and both press counts.
            Debug.Log("NUDGE pin " + _pinCount + " | " + direction
                + " | slides " + _slidePressCount + " | turns " + _turnPressCount);

            // 6. Run DrawSpheresAndMarks again.
            // The corner spheres are drawn again in the same places. The marker marks are the ones that move.
            DrawSpheresAndMarks();

            // 7. If rows and counts are kept from the last DrawOverlay, run DrawOverlay with them,
            // so the rows follow the mat at once.
            if (_keptOverlayRows != null && _keptGameCounts != null)
            {
                DrawOverlay(_keptOverlayRows, _keptGameCounts);
            }
        }

        /// <summary>
        /// TurnPanel turns the panel one step clockwise or counterclockwise.
        /// </summary>
        // Example: one clockwise press turns the panel from 0 to 5 degrees.
        public void TurnPanel(string direction)
        {
            // 1. If the status text isn't linked, write a message to the log and stop.
            if (_appStatusText == null)
            {
                Debug.LogError("OverlayDrawer: TurnPanel needs the status text linked.");
                return;
            }

            // 2. If the direction isn't one of the two, write a message to the log and stop.
            bool isClockwise = direction == "turn panel clockwise";
            bool isCounterclockwise = direction == "turn panel counterclockwise";
            if (!isClockwise && !isCounterclockwise)
            {
                Debug.LogError("OverlayDrawer: TurnPanel doesn't know the direction \"" + direction + "\".");
                return;
            }

            // 3. If the panel isn't showing, tell AppStatusText to run ShowStatusLine with "The panel isn't showing.",
            // write a message to the log and stop.
            // The panel shows when the mat is anchored and the condition is OnPanel or Hybrid.
            // The message is white, since a stray press isn't a fault.
            bool isPanelShowing = _isMatAnchored
                && (placement == OverlayPlacement.OnPanel || placement == OverlayPlacement.Hybrid);
            if (!isPanelShowing)
            {
                _appStatusText.ShowStatusLine("The panel isn't showing.");
                Debug.Log("OverlayDrawer: TurnPanel did nothing, since the panel isn't showing.");
                return;
            }

            // 4. Add _panelTurnStepDegrees to _panelTurnDegrees for clockwise, or take it away for counterclockwise.
            // Clockwise, seen from above, turns the panel's face toward the player's left, which is toward the seat.
            string turnDirectionWord = "clockwise";
            if (isClockwise)
            {
                _panelTurnDegrees += _panelTurnStepDegrees;
            }
            else
            {
                _panelTurnDegrees -= _panelTurnStepDegrees;
                turnDirectionWord = "counterclockwise";
            }

            // 5. Tell AppStatusText to run ShowStatusLine with how far the panel is turned, such as "Panel turn: 10 degrees."
            string line = "Panel turn: " + _panelTurnDegrees + " degrees.";
            _appStatusText.ShowStatusLine(line);

            // 6. Write the PANEL TURN log line: the direction and the panel's new angle, in degrees.
            Debug.Log("PANEL TURN " + turnDirectionWord + " | angle " + _panelTurnDegrees);

            // 7. If rows and counts are kept from the last DrawOverlay, run DrawOverlay with them,
            // so the panel shows its new angle at once.
            if (_keptOverlayRows != null && _keptGameCounts != null)
            {
                DrawOverlay(_keptOverlayRows, _keptGameCounts);
            }
        }

        /// <summary>
        /// SlidePanel slides the panel one step across the table, or one step up or down.
        /// </summary>
        // Example: one "slide panel left" press moves the panel 10 mm to the player's left.
        public void SlidePanel(string direction)
        {
            // 1. If the status text isn't linked, write a message to the log and stop.
            if (_appStatusText == null)
            {
                Debug.LogError("OverlayDrawer: SlidePanel needs the status text linked.");
                return;
            }

            // 2. If the direction isn't one of the six, write a message to the log and stop.
            bool isDirection = direction == "slide panel left" || direction == "slide panel right"
                || direction == "slide panel away" || direction == "slide panel closer"
                || direction == "slide panel up" || direction == "slide panel down";
            if (!isDirection)
            {
                Debug.LogError("OverlayDrawer: SlidePanel doesn't know the direction \"" + direction + "\".");
                return;
            }

            // 3. If the panel isn't showing, tell AppStatusText to run ShowStatusLine with "The panel isn't showing.",
            // write a message to the log and stop.
            // The panel shows when the mat is anchored and the condition is OnPanel or Hybrid.
            // The message is white, since a stray press isn't a fault.
            bool isPanelShowing = _isMatAnchored
                && (placement == OverlayPlacement.OnPanel || placement == OverlayPlacement.Hybrid);
            if (!isPanelShowing)
            {
                _appStatusText.ShowStatusLine("The panel isn't showing.");
                Debug.Log("OverlayDrawer: SlidePanel did nothing, since the panel isn't showing.");
                return;
            }

            // 4. Add _panelSlideStepMillimeters to the panel's slide, or take it away, whichever way the direction says.
            // The directions match NudgeMat's: left is toward marker 2, along the long edge, and away is toward marker 4,
            // along the short edge.
            if (direction == "slide panel left")
            {
                _panelSlideMillimeters.x += _panelSlideStepMillimeters;
            }
            else if (direction == "slide panel right")
            {
                _panelSlideMillimeters.x -= _panelSlideStepMillimeters;
            }
            else if (direction == "slide panel away")
            {
                _panelSlideMillimeters.y += _panelSlideStepMillimeters;
            }
            else if (direction == "slide panel closer")
            {
                _panelSlideMillimeters.y -= _panelSlideStepMillimeters;
            }
            else if (direction == "slide panel up")
            {
                _panelSlideUpMillimeters += _panelSlideStepMillimeters;
            }
            else
            {
                // Slide panel down.
                _panelSlideUpMillimeters -= _panelSlideStepMillimeters;
            }

            // 5. Tell AppStatusText to run ShowStatusLine with where the panel is now, such as "Panel at -73, 177.8, bottom 30."
            // The three numbers are the values to type into Panel Offset and Panel Bottom Height to keep this place.
            Vector2 panelPlaceMillimeters = _panelOffsetMillimeters + _panelSlideMillimeters;
            float panelBottomMillimeters = _panelBottomHeightMillimeters + _panelSlideUpMillimeters;
            string line = "Panel at " + panelPlaceMillimeters.x + ", " + panelPlaceMillimeters.y
                + ", bottom " + panelBottomMillimeters + ".";
            _appStatusText.ShowStatusLine(line);

            // 6. Write the PANEL SLIDE log line: the direction and where the panel is now, in millimeters.
            // "slide panel " is twelve characters, so the direction starts at place 12.
            Debug.Log("PANEL SLIDE " + direction.Substring(12)
                + " | at " + panelPlaceMillimeters.x + ", " + panelPlaceMillimeters.y
                + " | bottom " + panelBottomMillimeters);

            // 7. If rows and counts are kept from the last DrawOverlay, run DrawOverlay with them,
            // so the panel shows in its new place at once.
            if (_keptOverlayRows != null && _keptGameCounts != null)
            {
                DrawOverlay(_keptOverlayRows, _keptGameCounts);
            }
        }

        /// <summary>
        /// ScalePanel makes the whole panel one step bigger or one step smaller.
        /// </summary>
        // Example: one "scale panel bigger" press grows a 104.4 mm wide panel to 109.6 mm, which is 105 percent.
        public void ScalePanel(string direction)
        {
            // 1. If the status text isn't linked, write a message to the log and stop.
            if (_appStatusText == null)
            {
                Debug.LogError("OverlayDrawer: ScalePanel needs the status text linked.");
                return;
            }

            // 2. If the direction isn't one of the two, write a message to the log and stop.
            bool isBigger = direction == "scale panel bigger";
            bool isSmaller = direction == "scale panel smaller";
            if (!isBigger && !isSmaller)
            {
                Debug.LogError("OverlayDrawer: ScalePanel doesn't know the direction \"" + direction + "\".");
                return;
            }

            // 3. If the panel isn't showing, tell AppStatusText to run ShowStatusLine with "The panel isn't showing.",
            // write a message to the log and stop.
            // The panel shows when the mat is anchored and the condition is OnPanel or Hybrid.
            // The message is white, since a stray press isn't a fault.
            bool isPanelShowing = _isMatAnchored
                && (placement == OverlayPlacement.OnPanel || placement == OverlayPlacement.Hybrid);
            if (!isPanelShowing)
            {
                _appStatusText.ShowStatusLine("The panel isn't showing.");
                Debug.Log("OverlayDrawer: ScalePanel did nothing, since the panel isn't showing.");
                return;
            }

            // 4. Add _panelScaleStepPercent to _panelScalePercent for bigger, or take it away for smaller.
            // ScalePanel doesn't check for a largest size.
            // If a smaller press would leave less than one step, tell AppStatusText to run ShowStatusLine
            // with "The panel can't get smaller.", write a message to the log and stop.
            string scaleDirectionWord = "bigger";
            if (isBigger)
            {
                _panelScalePercent += _panelScaleStepPercent;
            }
            else
            {
                if (_panelScalePercent - _panelScaleStepPercent < _panelScaleStepPercent)
                {
                    _appStatusText.ShowStatusLine("The panel can't get smaller.");
                    Debug.Log("OverlayDrawer: ScalePanel did nothing, since the panel is at its smallest size.");
                    return;
                }

                _panelScalePercent -= _panelScaleStepPercent;
                scaleDirectionWord = "smaller";
            }

            // 5. Tell AppStatusText to run ShowStatusLine with the panel's new width, such as "Panel width 109.6 mm, 105 percent."
            // The width is the value to type into Panel Size's X to keep this size. F1 shows one decimal place.
            float panelWidthMillimeters = _panelSizeMillimeters.x * _panelScalePercent / 100f;
            string line = "Panel width " + panelWidthMillimeters.ToString("F1") + " mm, " + _panelScalePercent + " percent.";
            _appStatusText.ShowStatusLine(line);

            // 6. Write the PANEL SCALE log line: the direction, the panel's new width in millimeters, and the percent.
            Debug.Log("PANEL SCALE " + scaleDirectionWord
                + " | width " + panelWidthMillimeters.ToString("F1")
                + " | percent " + _panelScalePercent);

            // 7. If rows and counts are kept from the last DrawOverlay, run DrawOverlay with them,
            // so the panel shows at its new size at once.
            if (_keptOverlayRows != null && _keptGameCounts != null)
            {
                DrawOverlay(_keptOverlayRows, _keptGameCounts);
            }
        }

        /// <summary>
        /// ResetPanel moves the panel back to its Layout settings, with no slide, no turn and no scaling.
        /// </summary>
        // Example: a panel slid 30 mm left, turned 25 degrees and scaled to 110 percent goes back to Panel Offset,
        // Panel Bottom Height, Panel Size and 0 degrees.
        public void ResetPanel()
        {
            // 1. If the status text isn't linked, write a message to the log and stop.
            if (_appStatusText == null)
            {
                Debug.LogError("OverlayDrawer: ResetPanel needs the status text linked.");
                return;
            }

            // 2. Set the panel's slide, its slide up and its turn back to zero, and its scale back to 100 percent.
            _panelSlideMillimeters = Vector2.zero;
            _panelSlideUpMillimeters = 0f;
            _panelTurnDegrees = 0f;
            _panelScalePercent = 100f;

            // 3. Tell AppStatusText to run ShowStatusLine with "Panel reset."
            _appStatusText.ShowStatusLine("Panel reset.");

            // 4. Write the PANEL RESET log line.
            Debug.Log("PANEL RESET | at " + _panelOffsetMillimeters.x + ", " + _panelOffsetMillimeters.y
                + " | bottom " + _panelBottomHeightMillimeters + " | angle 0"
                + " | width " + _panelSizeMillimeters.x);

            // 5. If rows and counts are kept from the last DrawOverlay, run DrawOverlay with them,
            // so the panel shows in its starting place at once.
            if (_keptOverlayRows != null && _keptGameCounts != null)
            {
                DrawOverlay(_keptOverlayRows, _keptGameCounts);
            }
        }

        /// <summary>
        /// SwitchGuides hides the corner spheres, the marker marks and the status text, or shows them again.
        /// </summary>
        // Example: the first press hides the four spheres, the four marks and the status text. The next press shows the guides again.
        // "Guides" is the word for these three together, as in Photoshop and After Effects.
        public void SwitchGuides()
        {
            // 1. If the status text isn't linked, write a message to the log and stop.
            if (_appStatusText == null)
            {
                Debug.LogError("OverlayDrawer: SwitchGuides needs the status text linked.");
                return;
            }

            // 2. Turn _showSpheresAndMarks off when it's on, and on when it's off.
            _showSpheresAndMarks = !_showSpheresAndMarks;

            // 3. Tell AppStatusText to run ShowStatusLine with "Guides: hidden." or "Guides: showing."
            string showWord = "hidden";
            if (_showSpheresAndMarks)
            {
                showWord = "showing";
            }

            _appStatusText.ShowStatusLine("Guides: " + showWord + ".");

            // 4. Tell AppStatusText to run ShowStatusText when the guides are showing, or HideStatusText when the guides are hidden.
            if (_showSpheresAndMarks)
            {
                _appStatusText.ShowStatusText();
            }
            else
            {
                _appStatusText.HideStatusText();
            }

            // 5. Write the GUIDES log line.
            Debug.Log("GUIDES " + showWord);

            // 6. Run DrawSpheresAndMarks, which clears the spheres and marks and draws them again when the setting is on.
            DrawSpheresAndMarks();
        }

        /// <summary>
        /// SetOverlayPlacement switches the condition to OnMat, OnPanel, Hybrid or NoOverlay.
        /// </summary>
        // The next DrawOverlay uses the new condition.
        public void SetOverlayPlacement(OverlayPlacement newPlacement)
        {
            // 1. If the condition isn't one of the four, write a message to the log and stop.
            // A number with no name in OverlayPlacement can be handed in, so the value is checked.
            if (!System.Enum.IsDefined(typeof(OverlayPlacement), newPlacement))
            {
                Debug.LogError("OverlayDrawer: SetOverlayPlacement doesn't know the condition " + (int)newPlacement + ".");
                return;
            }

            // 2. If the new condition is the same as the current one, write a message to the log and stop.
            if (newPlacement == placement)
            {
                Debug.Log("OverlayDrawer: the condition is already " + placement + ".");
                return;
            }

            // 3. Store the new condition.
            OverlayPlacement previousPlacement = placement;
            placement = newPlacement;

            // 4. Write the CONDITION line to the log, with the time.
            // Time.time is the seconds since the app opened. F1 shows one decimal place.
            Debug.Log("CONDITION changed from " + previousPlacement + " to " + placement
                + " | at " + Time.time.ToString("F1") + " seconds");
        }

        /// <summary>
        /// DrawOverlay clears the last drawing and draws the rows and the five counts for the current condition.
        /// </summary>
        public void DrawOverlay(List<OverlayRow> overlayRows, GameCounts gameCounts)
        {
            // 1. If the rows or the counts are missing, write a message to the log and stop.
            // The rows and counts kept from the last DrawOverlay stay as they were.
            if (overlayRows == null || gameCounts == null)
            {
                Debug.LogError("OverlayDrawer: DrawOverlay needs the rows and the counts.");
                return;
            }

            // 2. Keep a copy of the rows, and keep the counts, in _keptOverlayRows and _keptGameCounts,
            // so the rows and counts can be drawn again after the corner markers are placed, or after a nudge.
            // Step 2 comes before the anchor check, so a state loaded before the pin shows after the pin.
            _keptOverlayRows = new List<OverlayRow>(overlayRows);
            _keptGameCounts = gameCounts;

            // 3. If the mat isn't anchored, write a message to the log and stop.
            // The message is white, since a draw before the pin is expected.
            if (!_isMatAnchored)
            {
                Debug.Log("OverlayDrawer: the mat isn't anchored yet. The rows and counts are kept for the pin.");
                return;
            }

            // 4. Clear the objects drawn last time.
            foreach (GameObject drawnObject in _drawnObjects)
            {
                Destroy(drawnObject);
            }

            _drawnObjects.Clear();

            // 5. If the condition is OnMat or Hybrid:
            int matRowCount = 0;
            if (placement == OverlayPlacement.OnMat || placement == OverlayPlacement.Hybrid)
            {
                // 5a. Run DrawCountsStrip with the counts.
                DrawCountsStrip(gameCounts);

                // 5b. For each row, run DrawRowInFrontOfCard once for each copy of the card in play.
                // A row with no copy in play has an empty list, so the row is skipped.
                foreach (OverlayRow overlayRow in overlayRows)
                {
                    foreach (MatPosition matPosition in overlayRow.matPositionsInPlay)
                    {
                        bool isDrawn = DrawRowInFrontOfCard(overlayRow, matPosition);
                        if (isDrawn)
                        {
                            matRowCount += 1;
                        }
                    }
                }
            }

            // 6. If the condition is OnPanel or Hybrid:
            int panelRowCount = 0;
            if (placement == OverlayPlacement.OnPanel || placement == OverlayPlacement.Hybrid)
            {
                // 6a. Run DrawPanel with the rows and the counts.
                // 6b. Keep the number DrawPanel gives back as the rows in the panel, for the DRAW line.
                panelRowCount = DrawPanel(overlayRows, gameCounts);
            }

            // 7. Write one DRAW line to the log: the condition, how many rows went on the mat, how many went in the panel,
            // and the five counts.
            Debug.Log("DRAW for " + placement + ": " + matRowCount + " rows on the mat, "
                + panelRowCount + " rows in the panel"
                + " | counts: hand " + gameCounts.handCount
                + ", inkwell " + gameCounts.inkwellCount
                + ", deck " + gameCounts.deckCount
                + ", discard " + gameCounts.discardCount
                + ", lore " + gameCounts.loreCount);
        }

#if UNITY_EDITOR
        /// <summary>
        /// PinMatInEditor pins the mat in the editor from the four objects in the "Editor test" slots.
        /// </summary>
        // The four objects stand in for the four pinches.
        // To run PinMatInEditor: press Play, right-click OverlayDrawer in the Inspector and pick "Pin Mat In Editor".
        [ContextMenu("Pin Mat In Editor")]
        private void PinMatInEditor()
        {
            // 1. If the app isn't playing, write a message to the log and stop.
            // The menu item also shows when the editor is stopped.
            if (!Application.isPlaying)
            {
                Debug.LogError("OverlayDrawer: press Play before Pin Mat In Editor.");
                return;
            }

            // 2. If the four editor corner slots aren't filled, write a message to the log and stop.
            if (_editorCorners == null || _editorCorners.Length != 4)
            {
                Debug.LogError("OverlayDrawer: Pin Mat In Editor needs four editor corners.");
                return;
            }

            foreach (Transform editorCorner in _editorCorners)
            {
                if (editorCorner == null)
                {
                    Debug.LogError("OverlayDrawer: Pin Mat In Editor needs four editor corners, and one slot is empty.");
                    return;
                }
            }

            // 3. Run ResetMatCorners, the same as the reset button.
            ResetMatCorners();

            // 4. If ResetMatCorners didn't start placing, stop. ResetMatCorners has written the reason to the log.
            if (!isPinning)
            {
                return;
            }

            // 5. Run PinMat with the positions of the four objects, in the order 1, 2, 3, 4.
            List<Vector3> corners = new List<Vector3>();
            foreach (Transform editorCorner in _editorCorners)
            {
                corners.Add(editorCorner.position);
            }

            PinMat(corners);
        }
#endif

        /// <summary>
        /// AverageCornerHeights sets the four corners to their average height, so the mat lies level.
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

                // 3b. Add the corner to a new list, at the average height.
                cornersAtAverageHeight.Add(new Vector3(corner.x, averageHeight, corner.z));
            }

            // 4. Give back the new list of corners, at the average height, and the four height offsets.
            return cornersAtAverageHeight;
        }

        /// <summary>
        /// DrawSpheresAndMarks clears the last spheres and marks and draws them again.
        /// </summary>
        private void DrawSpheresAndMarks()
        {
            // 1. Clear the spheres and marks drawn last time.
            // Step 1 comes before the guards, so the old spheres and marks are cleared even when nothing new is drawn.
            foreach (GameObject sphereOrMark in _drawnSpheresAndMarks)
            {
                Destroy(sphereOrMark);
            }

            _drawnSpheresAndMarks.Clear();

            // 2. If the show setting is off, or the mat isn't anchored, stop.
            // No log line, since a show setting that's off is expected, and SwitchGuides can run DrawSpheresAndMarks
            // before the mat is anchored.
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
                // 5a. Run TryConvertMatToRoom with the marker position.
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
        /// TryConvertMatToRoom turns a point on the mat, in millimeters, into a point in the room.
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

        /// <summary>
        /// DrawCountsStrip draws the counts strip in front of the mat.
        /// </summary>
        private void DrawCountsStrip(GameCounts gameCounts)
        {
            // 1. If the counts strip prefab slot is empty, stop.
            // No log line, since Start has already named the empty slot.
            if (_countsStripPrefab == null)
            {
                return;
            }

            // 2. Find the strip's center on the mat, in millimeters.
            // Across is half the sheet's width. Down is negative, since the strip sits off the sheet,
            // toward the player: the strip gap plus half the strip's height.
            Vector2 centerMillimeters = new Vector2(
                SheetWidthMillimeters / 2f,
                -(_countsStripGapMillimeters + _countsStripSizeMillimeters.y / 2f));

            // 3. Make a strip from the prefab.
            CountsStripView countsStrip = Instantiate(_countsStripPrefab);

            // 4. Run LayOnMat with the strip, its center, its size and its tilt.
            // If LayOnMat gives back no, remove the strip and stop.
            bool isLaidOnMat = LayOnMat(countsStrip.transform, centerMillimeters,
                _countsStripSizeMillimeters, _countsStripTiltDegrees);
            if (!isLaidOnMat)
            {
                Destroy(countsStrip.gameObject);
                return;
            }

            // 5. Tell CountsStripView to run ShowCounts with the counts.
            countsStrip.ShowCounts(gameCounts);

            // 6. Add the strip to _drawnObjects, so the next draw can clear it.
            _drawnObjects.Add(countsStrip.gameObject);
        }

        /// <summary>
        /// DrawRowInFrontOfCard draws one row in front of one card in play.
        /// </summary>
        // DrawRowInFrontOfCard gives back yes when the row was drawn.
        private bool DrawRowInFrontOfCard(OverlayRow overlayRow, MatPosition matPosition)
        {
            // 1. If the row prefab slot is empty, the pip icons aren't set or the position is missing, give back no.
            // No log line for the prefab and the icons, since Start has already named them.
            if (_overlayRowPrefab == null || _pipIcons == null || _pipIcons.Length != PipIconCount)
            {
                return false;
            }

            if (matPosition == null)
            {
                Debug.LogError("OverlayDrawer: " + overlayRow.card.cardName + " has a copy in play with no mat position.");
                return false;
            }

            // 2. Find the row's center on the mat, in millimeters.
            // Across is the position's corner plus half the position's width.
            // Down is the position's corner minus the row gap and half the row's height,
            // which puts the row in front of the card, toward the player.
            Vector2 centerMillimeters = new Vector2(
                matPosition.matPositionMillimeters.x + _playPositionSizeMillimeters.x / 2f,
                matPosition.matPositionMillimeters.y - (_rowGapMillimeters + _rowSizeMillimeters.y / 2f));

            // 3. Make a row from the prefab.
            OverlayRowView overlayRowView = Instantiate(_overlayRowPrefab);

            // 4. Run LayOnMat with the row, its center, its size and its tilt.
            // If LayOnMat gives back no, remove the row, write the card's name to the log and give back no.
            bool isLaidOnMat = LayOnMat(overlayRowView.transform, centerMillimeters,
                _rowSizeMillimeters, _rowTiltDegrees);
            if (!isLaidOnMat)
            {
                Destroy(overlayRowView.gameObject);
                Debug.LogError("OverlayDrawer: no row drawn for " + overlayRow.card.cardName
                    + " at " + matPosition.matPositionName + ".");
                return false;
            }

            // 5. Tell OverlayRowView to run ShowRow with the row, the pip icons and the background opacity.
            overlayRowView.ShowRow(overlayRow, _pipIcons, _rowBackgroundOpacity);

            // 6. Add the row to _drawnObjects, so the next draw can clear it, and give back yes.
            _drawnObjects.Add(overlayRowView.gameObject);
            return true;
        }

        /// <summary>
        /// LayOnMat moves, turns and sizes one drawn object so it lies on the mat.
        /// </summary>
        // LayOnMat gives back yes when the object was laid on the mat.
        // The rows and the counts strip both use LayOnMat, so the rows and the strip lie and face the same way.
        private bool LayOnMat(Transform drawnTransform, Vector2 centerMillimeters, Vector2 sizeMillimeters, float tiltDegrees)
        {
            // 1. If the object has no RectTransform, or its prefab has no width, write a message to the log and give back no.
            // A RectTransform is the transform a canvas object has. A RectTransform adds a width and a height.
            RectTransform rectTransform = drawnTransform as RectTransform;
            if (rectTransform == null || rectTransform.sizeDelta.x <= 0f)
            {
                Debug.LogError("OverlayDrawer: LayOnMat needs a canvas prefab with a width.");
                return false;
            }

            // 2. Run TryConvertMatToRoom with the center. If TryConvertMatToRoom gives back no, give back no.
            Vector3 roomPoint;
            bool isConverted = TryConvertMatToRoom(centerMillimeters, out roomPoint);
            if (!isConverted)
            {
                return false;
            }

            // 3. Move the object to the room point, lifted by _drawLiftMillimeters (divided by 1000, for meters)
            // along _roomUpDirection.
            rectTransform.position = roomPoint + _roomUpDirection * (_drawLiftMillimeters / 1000f);

            // 4. Turn the object so it lies on the mat and its text reads left to right for the player.
            // LookRotation builds a turn from two directions. The object's back points down into the mat.
            // The top of the object's text points along the short edge, away from the player.
            // The stored short edge is used, so the object turns with the mat after a nudge.
            // The tilt then leans the object's face toward the player, about the object's own long middle line.
            Quaternion flatTurn = Quaternion.LookRotation(-_roomUpDirection, _shortEdgeDirection);
            rectTransform.rotation = flatTurn * Quaternion.AngleAxis(-tiltDegrees, Vector3.right);

            // 5. Size the object from the Layout setting.
            // The prefab's own width, in canvas units, is scaled to the setting's width,
            // so the text and the pips grow and shrink with the object. The height is then set to match.
            float prefabWidth = rectTransform.sizeDelta.x;
            float metersPerCanvasUnit = (sizeMillimeters.x / 1000f) / prefabWidth;
            float heightInCanvasUnits = (sizeMillimeters.y / 1000f) / metersPerCanvasUnit;
            rectTransform.sizeDelta = new Vector2(prefabWidth, heightInCanvasUnits);
            rectTransform.localScale = Vector3.one * metersPerCanvasUnit;

            // 6. Give back yes.
            return true;
        }

        /// <summary>
        /// DrawPanel draws the panel beside the mat, with the five counts at the top and one row for each card in the deck list,
        /// grouped under card type headings.
        /// </summary>
        // Example: state 1 draws 18 rows under three headings, Characters, Actions and Songs.
        // DrawPanel gives back how many rows DrawPanel drew in the panel.
        private int DrawPanel(List<OverlayRow> overlayRows, GameCounts gameCounts)
        {
            // 1. If the panel prefab slot or the panel row prefab slot is empty, or the pip icons aren't set, give back zero.
            // No log line, since Start has already named them.
            if (_panelPrefab == null || _panelRowPrefab == null
                || _pipIcons == null || _pipIcons.Length != PipIconCount)
            {
                return 0;
            }

            // 2. Make a panel from the panel prefab.
            PanelView panelView = Instantiate(_panelPrefab);

            // 3. If the panel's row column isn't linked, write a message to the log, remove the panel and give back zero.
            if (panelView.rowColumn == null)
            {
                Debug.LogError("OverlayDrawer: the panel prefab has no row column linked.");
                Destroy(panelView.gameObject);
                return 0;
            }

            // 4. Run StandBesideMat with the panel, its bottom center and its width.
            // The bottom center is _panelOffsetMillimeters plus _panelSlideMillimeters, the slide from SlidePanel.
            // The width is the width in _panelSizeMillimeters times _panelScalePercent divided by 100, the scale from ScalePanel.
            // If StandBesideMat gives back no, remove the panel and give back zero.
            bool isStoodBesideMat = StandBesideMat(panelView.transform, _panelOffsetMillimeters + _panelSlideMillimeters,
                _panelSizeMillimeters.x * _panelScalePercent / 100f);
            if (!isStoodBesideMat)
            {
                Destroy(panelView.gameObject);
                return 0;
            }

            // 5. Tell PanelView to run ShowCounts with the counts.
            panelView.ShowCounts(gameCounts);

            // 6. Add the panel to _drawnObjects, so the next draw can clear it.
            // The headings and rows are made inside the panel, so the headings and rows clear with the panel.
            _drawnObjects.Add(panelView.gameObject);

            // 7. For each row, in the order CountingEngine gave the rows:
            int panelRowCount = 0;

            // The card type of the last heading made. The question mark lets lastHeadingCardType hold nothing,
            // for the time before the first heading is made.
            CardType? lastHeadingCardType = null;
            foreach (OverlayRow overlayRow in overlayRows)
            {
                // 7a. If the heading slot is filled, the row has a card and the row's card type is new, make a heading
                // from the heading prefab at the bottom of the panel's row column, and write the card type's name with an "s" added.
                // Example: "Characters".
                // A card type is new when no heading has been made yet, or when the card type differs from the last heading's type.
                if (_panelHeadingPrefab != null && overlayRow != null && overlayRow.card != null)
                {
                    CardType cardType = overlayRow.card.cardType;
                    if (lastHeadingCardType == null || cardType != lastHeadingCardType)
                    {
                        TextMeshProUGUI panelHeading = Instantiate(_panelHeadingPrefab, panelView.rowColumn);
                        panelHeading.text = cardType + "s";
                        lastHeadingCardType = cardType;
                    }
                }

                // 7b. Make a panel row from the panel row prefab, at the bottom of the panel's row column.
                // Instantiate with the row column makes the new row the row column's last child.
                // The layout group on the row column stacks the rows from top to bottom.
                PanelRowView panelRowView = Instantiate(_panelRowPrefab, panelView.rowColumn);

                // 7c. Tell PanelRowView to run ShowPanelRow with the row, the pip icons and the background opacity.
                panelRowView.ShowPanelRow(overlayRow, _pipIcons, _rowBackgroundOpacity);

                // 7d. If the row has a card, run FindThumbnail with the card's full name.
                // ShowPanelRow has already named a row with no card in the log, so DrawPanel skips that row
                // and the row keeps its gray tile.
                if (overlayRow != null && overlayRow.card != null)
                {
                    Sprite thumbnail = FindThumbnail(overlayRow.card.cardName);

                    // 7e. If the row has a card, tell PanelRowView to run ShowThumbnail with the image FindThumbnail gives back.
                    panelRowView.ShowThumbnail(thumbnail);
                }

                // 7f. Add one to the panel row count.
                panelRowCount += 1;
            }

            // 8. If the panel is taller than the height in _panelSizeMillimeters, scaled by _panelScalePercent the same as the width,
            // write a message to the log with both heights, in millimeters. The panel still draws.
            // The limit is scaled with the panel, so a panel scaled up is allowed to be taller before the log line is written.
            // The height is read only after Unity has laid out the rows, so the layout is rebuilt first.
            // The panel's height in millimeters is its height in canvas units, times its scale, times 1000.
            RectTransform panelRectTransform = panelView.transform as RectTransform;
            LayoutRebuilder.ForceRebuildLayoutImmediate(panelRectTransform);
            float panelHeightMillimeters = panelRectTransform.rect.height * panelRectTransform.localScale.y * 1000f;
            float panelHeightLimitMillimeters = _panelSizeMillimeters.y * _panelScalePercent / 100f;
            if (panelHeightMillimeters > panelHeightLimitMillimeters)
            {
                Debug.Log("OverlayDrawer: the panel is " + panelHeightMillimeters + " mm tall, taller than "
                    + panelHeightLimitMillimeters + " mm.");
            }

            // 9. Give back the panel row count.
            return panelRowCount;
        }

        /// <summary>
        /// StandBesideMat stands the panel upright beside the mat, facing the player's seat.
        /// </summary>
        // Example: the panel stands on the player's right, 30 mm above the table.
        // StandBesideMat gives back yes when the panel was stood beside the mat.
        private bool StandBesideMat(Transform drawnTransform, Vector2 bottomCenterMillimeters, float panelWidthMillimeters)
        {
            // 1. If the panel has no RectTransform, or its prefab has no width, write a message to the log and give back no.
            RectTransform rectTransform = drawnTransform as RectTransform;
            if (rectTransform == null || rectTransform.sizeDelta.x <= 0f)
            {
                Debug.LogError("OverlayDrawer: StandBesideMat needs a canvas prefab with a width.");
                return false;
            }

            // 2. Run TryConvertMatToRoom with the bottom center. If TryConvertMatToRoom gives back no, give back no.
            Vector3 roomPoint;
            bool isConverted = TryConvertMatToRoom(bottomCenterMillimeters, out roomPoint);
            if (!isConverted)
            {
                return false;
            }

            // 3. Move the panel to the room point, raised by _panelBottomHeightMillimeters plus _panelSlideUpMillimeters
            // (divided by 1000, for meters) along _roomUpDirection.
            // The panel's pivot is the middle of its bottom edge, so its bottom edge sits at that height
            // and the panel grows upward.
            rectTransform.position = roomPoint
                + _roomUpDirection * ((_panelBottomHeightMillimeters + _panelSlideUpMillimeters) / 1000f);

            // 4. Turn the panel:
            // 4a. Turn the panel so it stands upright and faces the player's seat.
            // The panel's back points along the short edge, away from the player.
            // The top of its text points along the room's up direction.
            // The stored short edge is used, so the panel turns with the mat after a nudge. There's no tilt.
            // 4b. Then turn the panel by _panelTurnDegrees about the room's up direction. At 0 nothing changes.
            // The turn is applied after the look rotation, and the panel's pivot is the middle of its bottom edge,
            // so the panel turns in place.
            Quaternion facingTurn = Quaternion.LookRotation(_shortEdgeDirection, _roomUpDirection);
            rectTransform.rotation = Quaternion.AngleAxis(_panelTurnDegrees, _roomUpDirection) * facingTurn;

            // 5. Size the panel from the width.
            // The prefab's own width, in canvas units, is scaled to the width handed in,
            // so everything in the panel grows and shrinks together.
            // The height is left to the prefab's layout, which grows with its rows.
            float prefabWidth = rectTransform.sizeDelta.x;
            float metersPerCanvasUnit = (panelWidthMillimeters / 1000f) / prefabWidth;
            rectTransform.localScale = Vector3.one * metersPerCanvasUnit;

            // 6. Give back yes.
            return true;
        }

        /// <summary>
        /// FindThumbnail gives back a card's image from the thumbnail folder, or the placeholder when the card's image is missing.
        /// </summary>
        // Example: "Darkwing Duck - Crime Fighter" gives back the image named "Darkwing Duck - Crime Fighter".
        // FindThumbnail gives back nothing when the image is missing and the placeholder slot is empty.
        private Sprite FindThumbnail(string cardName)
        {
            // 1. If the card's full name is empty, write a message to the log, give back the placeholder and stop.
            if (string.IsNullOrEmpty(cardName))
            {
                Debug.LogError("OverlayDrawer: FindThumbnail needs the card's full name.");
                return _thumbnailPlaceholder;
            }

            // 2. If the thumbnail folder setting is empty, give back the placeholder and stop.
            // No log line, since Start has already named the empty setting, and FindThumbnail runs once for each row.
            if (string.IsNullOrEmpty(_thumbnailFolder))
            {
                return _thumbnailPlaceholder;
            }

            // 3. Look in the thumbnail folder for an image named the card's full name.
            // Resources.Load reads an image from a folder named Resources.
            // The path is the folder's name, a slash and the card's full name, with no file extension.
            Sprite thumbnail = Resources.Load<Sprite>(_thumbnailFolder + "/" + cardName);

            // 4. If there's no image named the card's full name, write a message to the log that names the card, in brackets,
            // give back the placeholder and stop.
            // The brackets make a stray space at either end of the name easy to see.
            if (thumbnail == null)
            {
                Debug.Log("OverlayDrawer: no thumbnail for [" + cardName + "], so the placeholder or gray tile shows.");
                return _thumbnailPlaceholder;
            }

            // 5. Give back the image.
            return thumbnail;
        }

        /// <summary>
        /// CornerPinMat stands in for the corner pin, which isn't built.
        /// </summary>
        // The corner pin would place each MatPosition from all four corner markers at their average height,
        // so marker 3 is pinned too. Nothing runs CornerPinMat in this build.
        private void CornerPinMat()
        {
            // 1. Write a line to the log that says CornerPinMat isn't built for the demo.
            Debug.Log("OverlayDrawer: CornerPinMat isn't built for the demo.");
        }

        /// <summary>
        /// DownloadThumbnails stands in for the thumbnail download, which isn't built.
        /// </summary>
        // The thumbnail download would fetch each card's image from Lorcast by card name while the app runs.
        // In this build the card images are downloaded ahead of time and built in. Nothing runs DownloadThumbnails in this build.
        private void DownloadThumbnails()
        {
            // 1. Write a line to the log that says DownloadThumbnails isn't built for the demo.
            Debug.Log("OverlayDrawer: DownloadThumbnails isn't built for the demo.");
        }
    }
}
