using System;
using System.Collections.Generic;
using InkZero.Engine.Counting;
using InkZero.GameData;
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
        [SerializeField] private GameState _gameState;
        [SerializeField] private CountingEngine _countingEngine;
        [SerializeField] private OverlayDrawer _overlayDrawer;
        [SerializeField] private AppStatusText _appStatusText;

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
            new MapButton { actionName = "SlideUp", key = Key.W, commandWord = "slide up" },
            new MapButton { actionName = "SlideDown", key = Key.S, commandWord = "slide down" },
            new MapButton { actionName = "TurnClockwise", key = Key.E, commandWord = "turn clockwise" },
            new MapButton { actionName = "TurnCounterclockwise", key = Key.Q, commandWord = "turn counterclockwise" },
            new MapButton { actionName = "TurnPanelClockwise", key = Key.C, commandWord = "turn panel clockwise" },
            new MapButton { actionName = "TurnPanelCounterclockwise", key = Key.Z, commandWord = "turn panel counterclockwise" },
            // The two switch buttons have no fixed word. Update makes each one's word at the press.
            new MapButton { actionName = "SwitchCondition", key = Key.V },
            new MapButton { actionName = "SwitchBoardState", key = Key.B, isHold = true }
        };

        /// <summary>
        /// Start checks LaptopController's links and switches on each button's action when the app opens.
        /// </summary>
        // Start also runs ConnectLaptop.
        private void Start()
        {
            // 1. Check each link under "Links".
            if (_gameState == null)
            {
                Debug.LogError("LaptopController: the game state isn't linked.");
            }

            if (_countingEngine == null)
            {
                Debug.LogError("LaptopController: the counting engine isn't linked.");
            }

            if (_overlayDrawer == null)
            {
                Debug.LogError("LaptopController: the overlay drawer isn't linked.");
            }

            if (_appStatusText == null)
            {
                Debug.LogError("LaptopController: the status text isn't linked.");
            }

            // 2. Run ConnectLaptop.
            ConnectLaptop();

            // 3. For each button on the button map:
            foreach (MapButton button in _buttonMap)
            {
                // 3a. Find the button's Input System action by its name.
                // InputSystem.actions is empty when the project has no project-wide actions. Step 3b then logs a message for each button.
                if (InputSystem.actions != null)
                {
                    button.action = InputSystem.actions.FindAction(button.actionName);
                }

                // 3b. If no action has that name, write a message to the log that names the action.
                // A missing action gives no error later, so the action is named here.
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
        /// Update reads the controller and keyboard buttons, and sends each press to OnLaptopCommand as a command word.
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

                // 2c. Get the button's command word:
                string command = button.commandWord;
                if (button.actionName == "SwitchCondition")
                {
                    // The switch-condition button sends the placement word for the next condition,
                    // in the order OnMat, OnPanel, Hybrid, NoOverlay, then back to OnMat.
                    if (_overlayDrawer == null)
                    {
                        Debug.LogError("LaptopController: the switch-condition button needs the overlay drawer linked.");
                        continue;
                    }

                    OverlayPlacement nextPlacement = OverlayPlacement.OnMat;
                    if (_overlayDrawer.placement == OverlayPlacement.OnMat)
                    {
                        nextPlacement = OverlayPlacement.OnPanel;
                    }
                    else if (_overlayDrawer.placement == OverlayPlacement.OnPanel)
                    {
                        nextPlacement = OverlayPlacement.Hybrid;
                    }
                    else if (_overlayDrawer.placement == OverlayPlacement.Hybrid)
                    {
                        nextPlacement = OverlayPlacement.NoOverlay;
                    }

                    command = "placement " + nextPlacement;
                }
                else if (button.actionName == "SwitchBoardState")
                {
                    // The switch-state button sends "load 0" or "load 1", whichever state isn't shown.
                    if (_gameState == null)
                    {
                        Debug.LogError("LaptopController: the switch-state button needs the game state linked.");
                        continue;
                    }

                    command = "load 0";
                    if (_gameState.boardStateNumber == 0)
                    {
                        command = "load 1";
                    }
                }

                // 2d. Run OnLaptopCommand with that word.
                OnLaptopCommand(command);
            }
        }

        /// <summary>
        /// OnLaptopCommand acts on one command word.
        /// </summary>
        public void OnLaptopCommand(string command)
        {
            // 1. If the command is one of these, write a message to the log and stop:
            // 1a. It's empty.
            if (string.IsNullOrEmpty(command))
            {
                Debug.LogError("LaptopController: the command is empty.");
                return;
            }

            // 1b. It isn't one of the seven kinds.
            // A panel-turn word starts with "turn", like the mat's two turn words.
            // The code checks for a panel-turn word first, so a panel-turn word never counts as a nudge.
            bool isReset = command == "reset";
            bool isPanelTurn = command == "turn panel" || command.StartsWith("turn panel ");
            bool isNudge = !isPanelTurn && (command == "slide" || command.StartsWith("slide ")
                || command == "turn" || command.StartsWith("turn "));
            bool isLoad = command == "load" || command.StartsWith("load ");
            bool isNext = command == "next";
            bool isPrevious = command == "previous";
            bool isPlacement = command == "placement" || command.StartsWith("placement ");
            if (!isReset && !isNudge && !isPanelTurn && !isLoad && !isNext && !isPrevious && !isPlacement)
            {
                Debug.LogError("LaptopController: unknown command \"" + command + "\".");
                return;
            }

            // 1c. It has a bad value: a "load" with no whole number after it, a placement word that isn't one of
            // the four conditions, a nudge word whose direction isn't one of the eight, or a panel-turn word
            // whose direction isn't one of the two.
            // int.TryParse gives back false for a word that isn't a whole number. It doesn't stop with an error.
            // "load " is five characters, so the number starts at place 5.
            int loadNumber = 0;
            if (isLoad && (command.Length <= 5 || !int.TryParse(command.Substring(5), out loadNumber)))
            {
                Debug.LogError("LaptopController: \"" + command + "\" has no whole number after load.");
                return;
            }

            // "placement " is ten characters, so the condition's name starts at place 10.
            // Enum.IsDefined is true when the word is spelled exactly like one of the four names.
            // A number such as "1" isn't a name, so IsDefined turns the number away before Enum.TryParse reads it.
            OverlayPlacement newPlacement = OverlayPlacement.NoOverlay;
            if (isPlacement && (command.Length <= 10
                || !Enum.IsDefined(typeof(OverlayPlacement), command.Substring(10))
                || !Enum.TryParse(command.Substring(10), out newPlacement)))
            {
                Debug.LogError("LaptopController: \"" + command + "\" doesn't name one of the four conditions.");
                return;
            }

            bool isNudgeDirection = command == "slide left" || command == "slide right"
                || command == "slide away" || command == "slide closer"
                || command == "slide up" || command == "slide down"
                || command == "turn clockwise" || command == "turn counterclockwise";
            if (isNudge && !isNudgeDirection)
            {
                Debug.LogError("LaptopController: \"" + command + "\" isn't one of the nudge directions.");
                return;
            }

            bool isPanelTurnDirection = command == "turn panel clockwise" || command == "turn panel counterclockwise";
            if (isPanelTurn && !isPanelTurnDirection)
            {
                Debug.LogError("LaptopController: \"" + command + "\" isn't one of the panel-turn directions.");
                return;
            }

            // 1d. OverlayDrawer isn't linked. Each of the seven kinds ends in a call to OverlayDrawer.
            if (_overlayDrawer == null)
            {
                Debug.LogError("LaptopController: \"" + command + "\" needs the overlay drawer linked.");
                return;
            }

            // 1e. It's a placement, load, next or previous word, and GameState, CountingEngine or AppStatusText isn't linked.
            if ((isPlacement || isLoad || isNext || isPrevious)
                && (_gameState == null || _countingEngine == null || _appStatusText == null))
            {
                Debug.LogError("LaptopController: \"" + command
                    + "\" needs the game state, the counting engine and the status text linked.");
                return;
            }

            // 2. Write the command word to the log.
            Debug.Log("LaptopController: command \"" + command + "\"");

            // 3. If it's a placement word, tell OverlayDrawer to run SetOverlayPlacement
            // with that condition: OnMat, OnPanel, Hybrid or NoOverlay.
            if (isPlacement)
            {
                _overlayDrawer.SetOverlayPlacement(newPlacement);
            }

            // 4. If it's "next", tell GameState to run NextBoardState.
            if (isNext)
            {
                _gameState.NextBoardState();
            }

            // 5. If it's "previous", tell GameState to run PreviousBoardState.
            if (isPrevious)
            {
                _gameState.PreviousBoardState();
            }

            // 6. If it's "load" with a number, tell GameState to run LoadBoardState with that number.
            if (isLoad)
            {
                _gameState.LoadBoardState(loadNumber);
            }

            // 7. If it's "reset" (the reset button):
            if (isReset)
            {
                // 7a. Tell OverlayDrawer to run ResetMatCorners.
                _overlayDrawer.ResetMatCorners();

                // 7b. Stop.
                return;
            }

            // 8. If it's a nudge word or a panel-turn word:
            if (isNudge || isPanelTurn)
            {
                // 8a. If it's a nudge word, tell OverlayDrawer to run NudgeMat with that direction.
                if (isNudge)
                {
                    _overlayDrawer.NudgeMat(command);
                }

                // 8b. If it's a panel-turn word, tell OverlayDrawer to run TurnPanel with that direction.
                if (isPanelTurn)
                {
                    _overlayDrawer.TurnPanel(command);
                }

                // 8c. Stop.
                // Steps 9 and 10 don't run, the same as after a reset.
                return;
            }

            // 9. Run RefreshOverlay: build the rows, read the five counts, and run DrawOverlay.
            RefreshOverlay();

            // 10. Tell AppStatusText to run ShowStatusLine with one line that says what is showing now:
            // the state number, read from GameState's boardStateNumber, and the condition, read from OverlayDrawer's placement.
            // Example: "State 1, OnPanel". With no board states, the line is "No states loaded."
            string statusLine = "State " + _gameState.boardStateNumber + ", " + _overlayDrawer.placement;
            if (_gameState.boardStates.Count == 0)
            {
                statusLine = "No states loaded.";
            }

            _appStatusText.ShowStatusLine(statusLine);
            Debug.Log("LaptopController: " + statusLine);
        }

        /// <summary>
        /// ConnectLaptop stands in for the laptop port, which isn't built.
        /// </summary>
        private void ConnectLaptop()
        {
            // 1. Write a line to the log that says ConnectLaptop isn't built for the demo.
            Debug.Log("LaptopController: ConnectLaptop isn't built for the demo.");
        }

        /// <summary>
        /// RefreshOverlay redraws the overlay after the board state changes.
        /// </summary>
        // CountingEngine rebuilds the rows. OverlayDrawer redraws the rows and counts.
        private void RefreshOverlay()
        {
            // 1. Tell CountingEngine to run BuildOverlayRows with GameState. BuildOverlayRows gives back the rows (overlayRows).
            List<OverlayRow> overlayRows = _countingEngine.BuildOverlayRows(_gameState);

            // 2. Read the five counts from GameState: hand, inkwell, deck, discard and lore.
            GameCounts gameCounts = new GameCounts();
            gameCounts.handCount = _gameState.handCount;
            gameCounts.inkwellCount = _gameState.inkwellCount;
            gameCounts.deckCount = _gameState.deckCount;
            gameCounts.discardCount = _gameState.discardCount;
            gameCounts.loreCount = _gameState.loreCount;

            // The COUNTS line puts the five counts in the log, so they can be compared with the answer key.
            Debug.Log("COUNTS state=" + _gameState.boardStateNumber
                + " rows=" + overlayRows.Count
                + " hand=" + gameCounts.handCount
                + " inkwell=" + gameCounts.inkwellCount
                + " deck=" + gameCounts.deckCount
                + " discard=" + gameCounts.discardCount
                + " lore=" + gameCounts.loreCount);

            // 3. If no board states are loaded, write a message to the log and stop.
            // A draw with no board state could show a counts strip of zeros.
            if (_gameState.boardStates.Count == 0)
            {
                Debug.Log("LaptopController: no board states are loaded, so the overlay isn't drawn.");
                return;
            }

            // 4. Tell OverlayDrawer to run DrawOverlay with overlayRows and gameCounts.
            _overlayDrawer.DrawOverlay(overlayRows, gameCounts);
        }
    }
}
