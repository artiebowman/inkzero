using System.Collections.Generic;
using UnityEngine;

namespace InkZero.Overlay
{
    /// <summary>
    /// CornerCollector detects the player's pinches after ResetMatCorners and hands four corners to PinMat.
    /// </summary>
    // A corner can also come from the controller's tip, through AddCornerFromController.
    public class CornerCollector : MonoBehaviour
    {
        // The index tip bone's Id name in the OpenXR hand skeleton. The name comes from Meta's OVRSkeleton.BoneId.
        private const OVRSkeleton.BoneId IndexTipBoneId = OVRSkeleton.BoneId.XRHand_IndexTip;

        [Header("Links")]
        [SerializeField] private OverlayDrawer _overlayDrawer;
        [SerializeField] private AppStatusText _appStatusText;
        [SerializeField] private OVRHand _pinchHand;
        [SerializeField] private OVRSkeleton _pinchHandSkeleton;
        // The controller the player pins with. In the camera rig, the object is RightControllerAnchor.
        [SerializeField] private Transform _pinController;

        [Header("Pinch")]
        // The Inspector can't set _samePointDistanceMillimeters below 1 mm, so a typed 0 can't switch the same-point check off.
        [Min(1f)]
        [SerializeField] private float _samePointDistanceMillimeters = 50f;
        // The Inspector can't set _fingertipAveragingSeconds below 0.01 seconds, so a typed 0 can't leave the list
        // of recent points empty.
        [Min(0.01f)]
        [SerializeField] private float _fingertipAveragingSeconds = 0.2f;

        [Header("Controller tip")]
        // From the controller's tracked point to the controller's tip, in millimeters: to the right, up and forward.
        // The tip is the point farthest forward on the black circle on top of the controller, at its center line.
        // Meta doesn't publish a tip point for the controller, so the offset is set by eye in the headset.
        [SerializeField] private Vector3 _controllerTipOffsetMillimeters = new Vector3(0f, 0f, 50f);
        // The tip sphere shows where the next corner lands. The corner sphere prefab fits the tip sphere prefab slot.
        [SerializeField] private GameObject _tipSpherePrefab;
        // The Inspector can't set _tipSphereSizeMillimeters below 0.1 mm, so a typed 0 can't shrink the tip sphere to nothing.
        [Min(0.1f)]
        [SerializeField] private float _tipSphereSizeMillimeters = 6f;

        private List<Vector3> _cornersSoFar = new List<Vector3>();
        // Each recent index-tip point is kept with the time it was read.
        private List<(Vector3 point, float time)> _recentFingertipPoints = new List<(Vector3 point, float time)>();
        private bool _isPinchReleased;
        // The tip sphere made from _tipSpherePrefab. Start makes the tip sphere, and LateUpdate shows and hides the tip sphere.
        private GameObject _tipSphere;

        /// <summary>
        /// Start checks that CornerCollector's links are set when the app opens.
        /// </summary>
        // Start also makes the tip sphere and writes the CORNER SETTINGS line to the log.
        private void Start()
        {
            // 1. Check each of the five links under "Links".
            if (_overlayDrawer == null)
            {
                Debug.LogError("CornerCollector: the overlay drawer isn't linked.");
            }

            if (_appStatusText == null)
            {
                Debug.LogError("CornerCollector: the status text isn't linked.");
            }

            if (_pinchHand == null)
            {
                Debug.LogError("CornerCollector: the pinch hand isn't linked.");
            }

            if (_pinchHandSkeleton == null)
            {
                Debug.LogError("CornerCollector: the pinch hand skeleton isn't linked.");
            }

            if (_pinController == null)
            {
                Debug.LogError("CornerCollector: the pin controller isn't linked.");
            }

            // 2. Make the tip sphere from the tip sphere prefab, at _tipSphereSizeMillimeters, and hide the tip sphere.
            // If the prefab slot is empty, write a message to the log. A pin still works with no tip sphere,
            // so the message is white.
            if (_tipSpherePrefab == null)
            {
                Debug.Log("CornerCollector: the tip sphere prefab isn't set, so no tip sphere shows.");
            }
            else
            {
                _tipSphere = Instantiate(_tipSpherePrefab);
                _tipSphere.transform.localScale = Vector3.one * (_tipSphereSizeMillimeters / 1000f);
                _tipSphere.SetActive(false);
            }

            // 3. Write the CORNER SETTINGS line.
            Debug.Log("CORNER SETTINGS same point " + _samePointDistanceMillimeters
                + " mm | averaging " + _fingertipAveragingSeconds + " s"
                + " | tip offset " + _controllerTipOffsetMillimeters.x + ", " + _controllerTipOffsetMillimeters.y
                + ", " + _controllerTipOffsetMillimeters.z + " mm");
        }

        /// <summary>
        /// Update watches the hand for a new pinch.
        /// </summary>
        // On a new pinch, the pinched point is the average of the recent fingertip points.
        private void Update()
        {
            // 1. If the overlay drawer, the status text, the pinch hand or the pinch hand skeleton isn't linked,
            // or placing the corner markers isn't started in OverlayDrawer, stop.
            // No log line, since Update runs each frame. Start has already named an empty link.
            if (_overlayDrawer == null || _appStatusText == null || _pinchHand == null || _pinchHandSkeleton == null)
            {
                return;
            }

            if (!_overlayDrawer.isPinning)
            {
                return;
            }

            // 2. If the hand's tracking confidence isn't high, or a system gesture is under way,
            // skip this frame and stop.
            // No log line, since Update runs each frame.
            if (!_pinchHand.IsDataHighConfidence || _pinchHand.IsSystemGestureInProgress)
            {
                return;
            }

            // 3. If the skeleton isn't initialized or its data isn't valid (IsInitialized, IsDataValid),
            // skip this frame and stop.
            // No log line, since Update runs each frame.
            if (!_pinchHandSkeleton.IsInitialized || !_pinchHandSkeleton.IsDataValid)
            {
                return;
            }

            // 4. Check whether the skeleton is the OpenXR hand skeleton:
            // The two hand skeletons use the same Id numbers for different bones, so the skeleton type is checked before the bone is read.
            Vector3 tipPoint = Vector3.zero;
            if (_pinchHandSkeleton.GetSkeletonType().IsOpenXRHandSkeleton())
            {
                // 4a. If the skeleton is the OpenXR hand skeleton: read the index tip point from OVRSkeleton, from the bone whose Id is IndexTipBoneId.
                bool isTipFound = false;
                foreach (OVRBone bone in _pinchHandSkeleton.Bones)
                {
                    if (bone.Id == IndexTipBoneId)
                    {
                        tipPoint = bone.Transform.position;
                        isTipFound = true;
                    }
                }

                // If no bone has the Id IndexTipBoneId, write a message to the log, hide the tip sphere,
                // switch the corner collector off, and stop.
                // Without the index tip check, the corner would land at the room's zero point with no message.
                if (!isTipFound)
                {
                    // The name is typed out, since several bones share the index tip's Id number and C# could print another bone's name.
                    Debug.LogError("CornerCollector: the skeleton has no XRHand_IndexTip bone.");

                    // LateUpdate stops when the script is switched off, so the tip sphere is hidden here.
                    if (_tipSphere != null)
                    {
                        _tipSphere.SetActive(false);
                    }

                    enabled = false;
                    return;
                }
            }
            else
            {
                // 4b. Otherwise: write a message to the log that names the Hand Skeleton Version setting, hide the tip sphere,
                // switch the corner collector off, and stop.
                // Switching the script off stops Update, so the message shows one time.
                Debug.LogError("CornerCollector: the hand skeleton isn't the OpenXR Hand Skeleton. "
                    + "Set the Hand Skeleton Version on OVRManager to OpenXR Hand Skeleton.");

                // LateUpdate stops when the script is switched off, so the tip sphere is hidden here.
                if (_tipSphere != null)
                {
                    _tipSphere.SetActive(false);
                }

                enabled = false;
                return;
            }

            // 5. If OVRHand says the index isn't pinching:
            // Points are kept while the finger is open, so the average comes from before the pinch closes.
            if (!_pinchHand.GetFingerIsPinching(OVRHand.HandFinger.Index))
            {
                // 5a. Mark the pinch as let go.
                _isPinchReleased = true;

                // 5b. Add the tip point and the time to the recent points.
                _recentFingertipPoints.Add((tipPoint, Time.time));

                // 5c. Drop points older than the averaging time.
                while (_recentFingertipPoints.Count > 0
                    && Time.time - _recentFingertipPoints[0].time > _fingertipAveragingSeconds)
                {
                    _recentFingertipPoints.RemoveAt(0);
                }

                // 5d. Stop.
                // No log line, since Update runs each frame.
                return;
            }

            // 6. If the pinch hasn't been let go since the last corner, stop.
            // One pinch gives one corner. No log line, since the check repeats each frame while the pinch is held.
            if (!_isPinchReleased)
            {
                return;
            }

            // 7. Mark the pinch as not let go.
            _isPinchReleased = false;

            // 8. Drop recent tip points older than the averaging time.
            while (_recentFingertipPoints.Count > 0
                && Time.time - _recentFingertipPoints[0].time > _fingertipAveragingSeconds)
            {
                _recentFingertipPoints.RemoveAt(0);
            }

            // 9. If no recent tip points are left, write a message to the log and stop.
            if (_recentFingertipPoints.Count == 0)
            {
                Debug.LogError("CornerCollector: pinch ignored, since no recent tip points were kept.");
                return;
            }

            // 10. Average the recent tip points. The kept points are from just before the pinch was detected.
            Vector3 sumOfPoints = Vector3.zero;
            for (int pointIndex = 0; pointIndex < _recentFingertipPoints.Count; pointIndex++)
            {
                sumOfPoints += _recentFingertipPoints[pointIndex].point;
            }

            Vector3 averagedPoint = sumOfPoints / _recentFingertipPoints.Count;

            // 11. Run AddCorner with the averaged point.
            AddCorner(averagedPoint);
        }

        /// <summary>
        /// LateUpdate keeps the tip sphere at the controller's tip while the corner markers are being placed.
        /// </summary>
        // Example: after a reset, the tip sphere follows the right controller. After the fourth corner, the tip sphere hides.
        // LateUpdate is Unity's function that runs each frame, after every script's Update.
        private void LateUpdate()
        {
            // 1. If there's no tip sphere, stop.
            // No log line, since LateUpdate runs each frame. Start has already named an empty prefab slot.
            if (_tipSphere == null)
            {
                return;
            }

            // 2. Show the tip sphere while OverlayDrawer is placing the corner markers and the pin controller is linked.
            // Hide the tip sphere the rest of the time.
            bool isTipSphereShowing = _overlayDrawer != null && _overlayDrawer.isPinning && _pinController != null;
            _tipSphere.SetActive(isTipSphereShowing);

            // 3. If the tip sphere is showing, put the tip sphere at the point FindControllerTip gives back.
            if (isTipSphereShowing)
            {
                _tipSphere.transform.position = FindControllerTip();
            }
        }

        /// <summary>
        /// AddCornerFromController adds the point at the controller's tip to the corners.
        /// </summary>
        // Example: the player holds the tip sphere on marker 1 and pulls the right trigger, and marker 1 is taken.
        public void AddCornerFromController()
        {
            // 1. If the overlay drawer, the status text or the pin controller isn't linked, write a message to the log and stop.
            if (_overlayDrawer == null || _appStatusText == null || _pinController == null)
            {
                Debug.LogError("CornerCollector: AddCornerFromController needs the overlay drawer, the status text "
                    + "and the pin controller linked.");
                return;
            }

            // 2. If placing the corner markers isn't started in OverlayDrawer, write a message to the log and stop.
            // The message is white, since a stray press isn't a fault.
            if (!_overlayDrawer.isPinning)
            {
                Debug.Log("CornerCollector: AddCornerFromController did nothing, since no pin is under way.");
                return;
            }

            // 3. Run FindControllerTip.
            Vector3 tipPoint = FindControllerTip();

            // 4. Run AddCorner with the tip point.
            AddCorner(tipPoint);
        }

        /// <summary>
        /// ClearCorners empties the corners taken and the recent tip points.
        /// </summary>
        public void ClearCorners()
        {
            // 1. Empty the corners taken.
            _cornersSoFar.Clear();

            // 2. Empty the recent tip points.
            _recentFingertipPoints.Clear();

            // 3. Mark the pinch as not let go, so a pinch the player is already holding when the reset comes
            // doesn't count.
            _isPinchReleased = false;
        }

        /// <summary>
        /// FindControllerTip gives back the point at the controller's tip, in the room.
        /// </summary>
        // Example: with a tip offset of 0, 0, 50, the point is 50 mm in front of the controller's tracked point.
        private Vector3 FindControllerTip()
        {
            // 1. Divide the tip offset by 1000, for meters.
            Vector3 tipOffsetMeters = _controllerTipOffsetMillimeters / 1000f;

            // 2. Give back the tip offset as a point in the room.
            // TransformPoint turns a point given in the controller's own right, up and forward into a point in the room,
            // so the tip follows the controller as the controller moves and turns.
            return _pinController.TransformPoint(tipOffsetMeters);
        }

        /// <summary>
        /// AddCorner adds one point to the corners, or ignores the point when it lands on a corner already taken.
        /// </summary>
        private void AddCorner(Vector3 point)
        {
            // 1. If the point is within _samePointDistanceMillimeters of a corner already taken for this pin,
            // corner number K (the setting is in millimeters and Unity's distances are in meters,
            // so divide the setting by 1000 first):
            float samePointDistanceMeters = _samePointDistanceMillimeters / 1000f;
            for (int cornerIndex = 0; cornerIndex < _cornersSoFar.Count; cornerIndex++)
            {
                if (Vector3.Distance(point, _cornersSoFar[cornerIndex]) <= samePointDistanceMeters)
                {
                    // 1a. Write a line to the log that says the point was ignored and names the marker.
                    Debug.Log("CornerCollector: point ignored, the same point as marker " + (cornerIndex + 1) + ".");

                    // 1b. Tell AppStatusText to run ShowStatusLine with "Place marker N of 4." again.
                    // N is the number of the next marker to place.
                    _appStatusText.ShowStatusLine("Place marker " + (_cornersSoFar.Count + 1) + " of 4.");

                    // 1c. Stop.
                    return;
                }
            }

            // 2. Add the point to the corners taken.
            _cornersSoFar.Add(point);

            // 3. If fewer than four corners are taken:
            if (_cornersSoFar.Count < 4)
            {
                // 3a. Tell AppStatusText to run ShowStatusLine with "Place marker N of 4." for the next marker.
                string line = "Place marker " + (_cornersSoFar.Count + 1) + " of 4.";
                _appStatusText.ShowStatusLine(line);

                // 3b. Write a message to the log.
                Debug.Log("CornerCollector: marker " + _cornersSoFar.Count + " taken. " + line);

                // 3c. Stop.
                return;
            }

            // 4. Tell OverlayDrawer to run PinMat with the four corners, in the order taken.
            _overlayDrawer.PinMat(_cornersSoFar);

            // 5. Empty the corners taken.
            _cornersSoFar.Clear();
        }

        /// <summary>
        /// SnapCornersToMarkers stands in for the camera snap, which isn't built.
        /// </summary>
        // The camera snap would find the printed corner markers in the headset's camera view
        // and move each corner onto its printed marker. Nothing runs SnapCornersToMarkers in this build.
        private void SnapCornersToMarkers()
        {
            // 1. Write a line to the log that says SnapCornersToMarkers isn't built for the demo.
            Debug.Log("CornerCollector: SnapCornersToMarkers isn't built for the demo.");
        }
    }
}
