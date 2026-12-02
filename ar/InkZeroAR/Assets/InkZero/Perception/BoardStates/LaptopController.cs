using System.Collections.Generic;
using InkZero.Overlay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InkZero.Perception.BoardStates
{
    /// <summary>
    /// LaptopController reads the controller and keyboard buttons and acts on each press as a command word.
    /// </summary>
    public class LaptopController : MonoBehaviour
    {
        // One button on the button map: its controller action, its keyboard key,
        // the command word it sends, and whether it must be held.
        private class MapButton
        {
            public string actionName;
            public Key key;
            public string commandWord;
            public bool isHold;

            // The action found by actionName. Start fills it.
            public InputAction action;

            // For a hold button: whether it was down last frame, when it went down,
            // and whether its word has been sent for this hold.
            public bool isDownLastFrame;
            public float timeWentDown;
            public bool isWordSent;
        }

        [Header("Links")]
        // Not built: the links to GameState, CountingEngine and AppStatusText.
        [SerializeField] private OverlayDrawer _overlayDrawer;

        [Header("Buttons")]
        // The Inspector can't set this below 0.1 seconds, so a typed 0 can't turn the hold into a plain press.
        [Min(0.1f)]
        [SerializeField] private float _holdSeconds = 1f;

        // The button map. Each action name matches an action in the project-wide Input System actions.
        // new MapButton { key = Key.R } makes a MapButton and sets its fields in the same line.
        private List<MapButton> _buttonMap = new List<MapButton>
        {
            new MapButton { actionName = "ResetMatCorners", key = Key.R, commandWord = "reset", isHold = true },
            new MapButton { actionName = "SlideLeft", key = Key.LeftArrow, commandWord = "slide left" },
            new MapButton { actionName = "SlideRight", key = Key.RightArrow, commandWord = "slide right" },
            new MapButton { actionName = "SlideAway", key = Key.UpArrow, commandWord = "slide away" },
            new MapButton { actionName = "SlideCloser", key = Key.DownArrow, commandWord = "slide closer" },
            new MapButton { actionName = "TurnClockwise", key = Key.E, commandWord = "turn clockwise" },
            new MapButton { actionName = "TurnCounterclockwise", key = Key.Q, commandWord = "turn counterclockwise" }
        };

        /// <summary>
        /// Checks that the link is set, runs the laptop port stub, then finds each button's action by its name and switches it on.
        /// </summary>
        private void Start()
        {
            // 1. Check each link under "Links".
            if (_overlayDrawer == null)
            {
                Debug.LogError("LaptopController: the overlay drawer isn't linked.");
            }

            // 2. Run ConnectLaptop.
            ConnectLaptop();

            // 3. For each button on the button map:
            foreach (MapButton button in _buttonMap)
            {
                // 3a. Find its Input System action by its name.
                // InputSystem.actions is empty when the project has no project-wide actions. Step 3b then names every button.
                if (InputSystem.actions != null)
                {
                    button.action = InputSystem.actions.FindAction(button.actionName);
                }

                // 3b. If no action has that name, write a message to the log that names it.
                // A missing action gives no error later, so it's named here.
                if (button.action == null)
                {
                    Debug.LogError("LaptopController: no Input System action is named " + button.actionName + ".");
                }

                // 3c. If the action was found, switch it on.
                // An action that's off reads no presses and gives no error.
                if (button.action != null)
                {
                    button.action.Enable();
                }
            }
        }

        /// <summary>
        /// Reads the controller and keyboard buttons, and sends each press to OnLaptopCommand as a command word.
        /// </summary>
        private void Update()
        {
            // 1. If there's no keyboard (Keyboard.current is empty, as in the headset), skip the keys this frame.
            // No log line, since Update runs every frame. Step 2a reads a key only when hasKeyboard is true.
            bool hasKeyboard = Keyboard.current != null;

            // 2. For each button on the button map, one at a time:
            foreach (MapButton button in _buttonMap)
            {
                // 2a. Check whether the button counts as a press this frame:
                bool isCounted = false;
                if (button.isHold)
                {
                    // The button counts once it has been held down for _holdSeconds, and only once per hold.
                    bool isDown = (button.action != null && button.action.IsPressed())
                        || (hasKeyboard && Keyboard.current[button.key].isPressed);
                    if (!isDown)
                    {
                        button.isDownLastFrame = false;
                    }
                    else
                    {
                        if (!button.isDownLastFrame)
                        {
                            button.isDownLastFrame = true;
                            button.timeWentDown = Time.time;
                            button.isWordSent = false;
                        }

                        if (!button.isWordSent && Time.time - button.timeWentDown >= _holdSeconds)
                        {
                            button.isWordSent = true;
                            isCounted = true;
                        }
                    }
                }
                else
                {
                    // The button counts on the frame it's pressed, and only once per press.
                    isCounted = (button.action != null && button.action.WasPressedThisFrame())
                        || (hasKeyboard && Keyboard.current[button.key].wasPressedThisFrame);
                }

                // 2b. If the button doesn't count, go on to the next button.
                if (!isCounted)
                {
                    continue;
                }

                // 2c. Work out its command word:
                // Not built: the switch-condition and switch-state buttons, which work their word out here.
                string command = button.commandWord;

                // 2d. Run OnLaptopCommand with that word.
                OnLaptopCommand(command);
            }
        }

        /// <summary>
        /// Acts on one command word.
        /// </summary>
        public void OnLaptopCommand(string command)
        {
            // 1. If the command is any of these, write it to the log and stop:
            // 1a. It's empty.
            if (string.IsNullOrEmpty(command))
            {
                Debug.LogError("LaptopController: the command is empty.");
                return;
            }

            // 1b. It isn't one of the six kinds.
            bool isReset = command == "reset";
            bool isNudge = command == "slide" || command.StartsWith("slide ")
                || command == "turn" || command.StartsWith("turn ");
            bool isNotBuilt = command == "placement" || command.StartsWith("placement ")
                || command == "load" || command.StartsWith("load ")
                || command == "next" || command == "previous";
            if (isNotBuilt)
            {
                // The placement, load, next and previous words are four of the six kinds, and they aren't built.
                Debug.Log("LaptopController: \"" + command + "\": not built");
                return;
            }

            if (!isReset && !isNudge)
            {
                Debug.LogError("LaptopController: unknown command \"" + command + "\".");
                return;
            }

            // 1c. It has a bad value: a "load" with no whole number after it, a placement word that isn't one of
            // the four conditions, or a nudge word whose direction isn't one of the six.
            // Not built: the load and placement checks.
            bool isNudgeDirection = command == "slide left" || command == "slide right"
                || command == "slide away" || command == "slide closer"
                || command == "turn clockwise" || command == "turn counterclockwise";
            if (isNudge && !isNudgeDirection)
            {
                Debug.LogError("LaptopController: bad nudge direction in \"" + command + "\".");
                return;
            }

            // 1d. It's a reset or nudge word, and OverlayDrawer isn't linked.
            // Every word that gets this far is a reset or a nudge word.
            if (_overlayDrawer == null)
            {
                Debug.LogError("LaptopController: \"" + command + "\" needs the overlay drawer linked.");
                return;
            }

            // 2. Write the command word to the log.
            Debug.Log("LaptopController: command \"" + command + "\"");

            // 3. Not built: if it's a placement word, tell OverlayDrawer to run SetOverlayPlacement
            // with that condition: OnMat, OnPanel, Hybrid or None.
            // 4. Not built: if it's "next", tell GameState to run NextBoardState.
            // 5. Not built: if it's "previous", tell GameState to run PreviousBoardState.
            // 6. Not built: if it's "load" with a number, tell GameState to run LoadBoardState with that number.

            // 7. If it's "reset" (the reset button):
            if (isReset)
            {
                // 7a. Tell OverlayDrawer to run ResetMatCorners.
                _overlayDrawer.ResetMatCorners();

                // 7b. Stop.
                return;
            }

            // 8. If it's a nudge word:
            if (isNudge)
            {
                // 8a. Tell OverlayDrawer to run NudgeMat with that direction.
                _overlayDrawer.NudgeMat(command);

                // 8b. Stop.
                // Steps 9 and 10 don't run, the same as after a reset.
                return;
            }

            // 9. Not built: run RefreshOverlay: build the rows, read the five counts, and run DrawOverlay.
            // 10. Not built: tell AppStatusText to run ShowStatusLine with one line that says what is showing now:
            // the state number, read from GameState's boardStateNumber, and the condition, read from
            // OverlayDrawer's placement.
        }

        /// <summary>
        /// Stands in for the laptop port, which isn't built.
        /// </summary>
        private void ConnectLaptop()
        {
            // 1. Write "ConnectLaptop: not built" to the log.
            Debug.Log("ConnectLaptop: not built");
        }
    }
}
