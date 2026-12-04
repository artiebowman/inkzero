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

            // The action found by actionName. Start sets the action.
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
        [SerializeField] private CornerCollector _cornerCollector;

        [Header("Buttons")]
        // The Inspector can't set _holdSeconds below 0.1 seconds, so a typed 0 can't turn the hold into a plain press.
        [Min(0.1f)]
        [SerializeField] private float _holdSeconds = 1f;

        // Whether the slide, turn and reset buttons are switched to the panel.
        // When _isSwitchedToPanel is off, the slide, turn and reset buttons work on the mat.
        // A "switch to panel" or "switch to mat" word sets _isSwitchedToPanel.
        private bool _isSwitchedToPanel;

        // Whether the slide, turn, scale and reset buttons are locked, so a stray press changes nothing.
        // A "lock buttons" or "unlock buttons" word sets _areButtonsLocked.
        private bool _areButtonsLocked;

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
            new MapButton { actionName = "ScalePanelBigger", key = Key.D, commandWord = "scale panel bigger" },
            new MapButton { actionName = "ScalePanelSmaller", key = Key.A, commandWord = "scale panel smaller" },
            new MapButton { actionName = "SwitchGuides", key = Key.H, commandWord = "switch guides", isHold = true },
            // The next four switch buttons have no fixed word. Update makes each one's word at the press.
            new MapButton { actionName = "SwitchCondition", key = Key.V },
            new MapButton { actionName = "SwitchBoardState", key = Key.B, isHold = true },
            new MapButton { actionName = "SwitchMatAndPanel", key = Key.G },
            new MapButton { actionName = "SwitchButtonLock", key = Key.L }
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

            if (_cornerCollector == null)
            {
                Debug.LogError("LaptopController: the corner collector isn't linked.");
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

                // 3b. If no action has the button's action name, write a message to the log that names the action.
                // A missing action gives no error later, so the action is named here.
                if (button.action == null)
                {
                    Debug.LogError("LaptopController: no Input System action is named " + button.actionName + ".");
                }

                // 3c. If the action was found, switch the action on.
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

                    // While the corner markers are being placed, the switch-condition button sends "add corner",
                    // so the right trigger takes a corner at the controller's tip.
                    if (_overlayDrawer.isPinning)
                    {
                        command = "add corner";
                    }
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
                else if (button.actionName == "SwitchMatAndPanel")
                {
                    // The switch-mat-and-panel button sends "switch to panel" or "switch to mat",
                    // whichever one the buttons aren't switched to.
                    command = "switch to panel";
                    if (_isSwitchedToPanel)
                    {
                        command = "switch to mat";
                    }
                }
                else if (button.actionName == "SwitchButtonLock")
                {
                    // The switch-button-lock button sends "lock buttons" or "unlock buttons", whichever changes the lock.
                    command = "lock buttons";
                    if (_areButtonsLocked)
                    {
                        command = "unlock buttons";
                    }
                }

                // 2d. If the buttons are switched to the panel (_isSwitchedToPanel), add "panel" to a reset, slide or turn word,
                // so the word names the panel.
                // Example: "slide left" becomes "slide panel left", and "reset" becomes "reset panel".
                // "slide " is six characters and "turn " is five, so the rest of the word starts at place 6 for slide
                // and place 5 for turn.
                if (_isSwitchedToPanel)
                {
                    if (command == "reset")
                    {
                        command = "reset panel";
                    }
                    else if (command.StartsWith("slide "))
                    {
                        command = "slide panel " + command.Substring(6);
                    }
                    else if (command.StartsWith("turn "))
                    {
                        command = "turn panel " + command.Substring(5);
                    }
                }

                // 2e. If the buttons are locked (_areButtonsLocked) and the command word is a reset, slide, turn or scale word,
                // panel words included, tell AppStatusText to run ShowStatusLine with "Buttons locked.", and go on to the next button.
                // The lock stops a press on the reset, slide, turn and scale buttons from changing the mat or the panel.
                bool isLockableWord = command == "reset" || command == "reset panel" || command.StartsWith("slide ")
                    || command.StartsWith("turn ") || command.StartsWith("scale ");
                if (_areButtonsLocked && isLockableWord)
                {
                    if (_appStatusText != null)
                    {
                        _appStatusText.ShowStatusLine("Buttons locked.");
                    }

                    continue;
                }

                // 2f. If the command word is a panel-scale word and the buttons are switched to the mat, tell AppStatusText to run
                // ShowStatusLine with "Switch to the panel to scale the panel.", and go on to the next button.
                // The mat keeps its printed size, so a scale button works on the panel alone.
                if (command.StartsWith("scale panel ") && !_isSwitchedToPanel)
                {
                    if (_appStatusText != null)
                    {
                        _appStatusText.ShowStatusLine("Switch to the panel to scale the panel.");
                    }

                    continue;
                }

                // 2g. Run OnLaptopCommand with the command word.
                OnLaptopCommand(command);
            }
        }

        /// <summary>
        /// OnLaptopCommand acts on one command word.
        /// </summary>
        // Example: with state 1 shown, "placement OnPanel" switches the condition to OnPanel and sends "State 1, OnPanel" to the status text.
        public void OnLaptopCommand(string command)
        {
            // 1. If the command is one of these, write a message to the log and stop:
            // 1a. The command is empty.
            if (string.IsNullOrEmpty(command))
            {
                Debug.LogError("LaptopController: the command is empty.");
                return;
            }

            // 1b. The command isn't one of the fourteen kinds: reset, panel reset, nudge, panel slide, panel turn, panel scale,
            // switch-to, button lock, add corner, guides, load, next, previous and placement.
            // A panel-slide or panel-turn word starts with "slide" or "turn", like the mat's nudge words.
            // The nudge check leaves out a panel word, so a panel word doesn't count as a nudge.
            bool isReset = command == "reset";
            bool isPanelReset = command == "reset panel";
            bool isPanelSlide = command == "slide panel" || command.StartsWith("slide panel ");
            bool isPanelTurn = command == "turn panel" || command.StartsWith("turn panel ");
            bool isPanelScale = command == "scale panel" || command.StartsWith("scale panel ");
            bool isNudge = !isPanelSlide && !isPanelTurn && (command == "slide" || command.StartsWith("slide ")
                || command == "turn" || command.StartsWith("turn "));
            bool isSwitchTo = command == "switch to" || command.StartsWith("switch to ");
            bool isButtonLock = command == "lock buttons" || command == "unlock buttons";
            bool isAddCorner = command == "add corner";
            bool isGuides = command == "switch guides";
            bool isLoad = command == "load" || command.StartsWith("load ");
            bool isNext = command == "next";
            bool isPrevious = command == "previous";
            bool isPlacement = command == "placement" || command.StartsWith("placement ");
            if (!isReset && !isPanelReset && !isNudge && !isPanelSlide && !isPanelTurn && !isPanelScale && !isSwitchTo && !isButtonLock && !isAddCorner && !isGuides
                && !isLoad && !isNext && !isPrevious && !isPlacement)
            {
                Debug.LogError("LaptopController: unknown command \"" + command + "\".");
                return;
            }

            // 1c. The command has a bad value: a "load" with no whole number after it, a placement word that isn't one of
            // the four conditions, a nudge word whose direction isn't one of the eight, a panel-slide word
            // whose direction isn't one of the six, a panel-turn word whose direction isn't one of the two,
            // a panel-scale word that isn't bigger or smaller,
            // or a switch-to word that doesn't name the mat or the panel.
            // int.TryParse gives back false for a word that isn't a whole number. int.TryParse doesn't stop with an error.
            // "load " is five characters, so the number starts at place 5.
            int loadNumber = 0;
            if (isLoad && (command.Length <= 5 || !int.TryParse(command.Substring(5), out loadNumber)))
            {
                Debug.LogError("LaptopController: \"" + command + "\" has no whole number after load.");
                return;
            }

            // "placement " is ten characters, so the condition's name starts at place 10.
            // Enum.IsDefined is true when the word is spelled exactly like one of the four names.
            // A number such as "1" isn't a name, so IsDefined turns the number away before Enum.TryParse reads the word.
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

            bool isPanelSlideDirection = command == "slide panel left" || command == "slide panel right"
                || command == "slide panel away" || command == "slide panel closer"
                || command == "slide panel up" || command == "slide panel down";
            if (isPanelSlide && !isPanelSlideDirection)
            {
                Debug.LogError("LaptopController: \"" + command + "\" isn't one of the panel-slide directions.");
                return;
            }

            if (isPanelScale && command != "scale panel bigger" && command != "scale panel smaller")
            {
                Debug.LogError("LaptopController: \"" + command + "\" isn't one of the panel-scale directions.");
                return;
            }

            if (isSwitchTo && command != "switch to mat" && command != "switch to panel")
            {
                Debug.LogError("LaptopController: \"" + command + "\" doesn't name the mat or the panel.");
                return;
            }

            // 1d. OverlayDrawer isn't linked, and the command is any kind but a switch-to word, a lock word or "add corner".
            // Each of the other eleven kinds ends in a call to OverlayDrawer.
            if (!isSwitchTo && !isButtonLock && !isAddCorner && _overlayDrawer == null)
            {
                Debug.LogError("LaptopController: \"" + command + "\" needs the overlay drawer linked.");
                return;
            }

            // 1e. The command is a placement, load, next or previous word, and GameState, CountingEngine or AppStatusText isn't linked.
            if ((isPlacement || isLoad || isNext || isPrevious)
                && (_gameState == null || _countingEngine == null || _appStatusText == null))
            {
                Debug.LogError("LaptopController: \"" + command
                    + "\" needs the game state, the counting engine and the status text linked.");
                return;
            }

            // 1f. The command is a switch-to word or a lock word, and AppStatusText isn't linked.
            if ((isSwitchTo || isButtonLock) && _appStatusText == null)
            {
                Debug.LogError("LaptopController: \"" + command + "\" needs the status text linked.");
                return;
            }

            // 1g. The command is "add corner", and CornerCollector isn't linked.
            if (isAddCorner && _cornerCollector == null)
            {
                Debug.LogError("LaptopController: \"" + command + "\" needs the corner collector linked.");
                return;
            }

            // 2. Write the command word to the log.
            Debug.Log("LaptopController: command \"" + command + "\"");

            // 3. If the command word is a placement word, tell OverlayDrawer to run SetOverlayPlacement
            // with the condition from the word: OnMat, OnPanel, Hybrid or NoOverlay.
            if (isPlacement)
            {
                _overlayDrawer.SetOverlayPlacement(newPlacement);
            }

            // 4. If the command word is "next", tell GameState to run NextBoardState.
            if (isNext)
            {
                _gameState.NextBoardState();
            }

            // 5. If the command word is "previous", tell GameState to run PreviousBoardState.
            if (isPrevious)
            {
                _gameState.PreviousBoardState();
            }

            // 6. If the command word is "load" with a number, tell GameState to run LoadBoardState with the number.
            if (isLoad)
            {
                _gameState.LoadBoardState(loadNumber);
            }

            // 7. If the command word is "reset" (the reset button):
            if (isReset)
            {
                // 7a. Tell OverlayDrawer to run ResetMatCorners.
                _overlayDrawer.ResetMatCorners();

                // 7b. Stop.
                return;
            }

            // 8. If the command word is a nudge word or one of the four panel words (panel slide, panel turn, panel scale
            // or panel reset):
            if (isNudge || isPanelSlide || isPanelTurn || isPanelScale || isPanelReset)
            {
                // 8a. If the command word is a nudge word, tell OverlayDrawer to run NudgeMat with the command word.
                if (isNudge)
                {
                    _overlayDrawer.NudgeMat(command);
                }

                // 8b. If the command word is a panel-slide word, tell OverlayDrawer to run SlidePanel with the command word.
                if (isPanelSlide)
                {
                    _overlayDrawer.SlidePanel(command);
                }

                // 8c. If the command word is a panel-turn word, tell OverlayDrawer to run TurnPanel with the command word.
                if (isPanelTurn)
                {
                    _overlayDrawer.TurnPanel(command);
                }

                // 8d. If the command word is a panel-scale word, tell OverlayDrawer to run ScalePanel with the command word.
                if (isPanelScale)
                {
                    _overlayDrawer.ScalePanel(command);
                }

                // 8e. If the command word is "reset panel", tell OverlayDrawer to run ResetPanel.
                if (isPanelReset)
                {
                    _overlayDrawer.ResetPanel();
                }

                // 8f. Stop.
                // Steps 9 to 14 don't run, the same as after a reset.
                return;
            }

            // 9. If the command word is a switch-to word:
            if (isSwitchTo)
            {
                // 9a. Turn _isSwitchedToPanel on for "switch to panel", and off for "switch to mat".
                _isSwitchedToPanel = command == "switch to panel";

                // 9b. Tell AppStatusText to run ShowStatusLine with "Buttons switched to the panel."
                // or "Buttons switched to the mat." The line is also logged.
                string switchLine = "Buttons switched to the mat.";
                if (_isSwitchedToPanel)
                {
                    switchLine = "Buttons switched to the panel.";
                }

                _appStatusText.ShowStatusLine(switchLine);
                Debug.Log("LaptopController: " + switchLine);

                // 9c. Stop.
                return;
            }

            // 10. If the command word is "switch guides":
            if (isGuides)
            {
                // 10a. Tell OverlayDrawer to run SwitchGuides.
                _overlayDrawer.SwitchGuides();

                // 10b. Stop.
                return;
            }

            // 11. If the command word is a lock word:
            if (isButtonLock)
            {
                // 11a. Turn _areButtonsLocked on for "lock buttons", and off for "unlock buttons".
                _areButtonsLocked = command == "lock buttons";

                // 11b. Tell AppStatusText to run ShowStatusLine with "Buttons locked." or "Buttons unlocked." The line is also logged.
                string lockLine = "Buttons unlocked.";
                if (_areButtonsLocked)
                {
                    lockLine = "Buttons locked.";
                }

                _appStatusText.ShowStatusLine(lockLine);
                Debug.Log("LaptopController: " + lockLine);

                // 11c. Stop.
                return;
            }

            // 12. If the command word is "add corner":
            if (isAddCorner)
            {
                // 12a. Tell CornerCollector to run AddCornerFromController.
                _cornerCollector.AddCornerFromController();

                // 12b. Stop.
                return;
            }

            // 13. Run RefreshOverlay: build the rows, read the five counts, and run DrawOverlay.
            RefreshOverlay();

            // 14. Tell AppStatusText to run ShowStatusLine with one line that says what is showing now:
            // the state number, read from GameState's boardStateNumber, and the condition, read from OverlayDrawer's placement.
            // The line is also logged.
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

            // The COUNTS line puts the five counts in the log, so the counts can be compared with the answer key.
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
