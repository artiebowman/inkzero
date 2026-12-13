using UnityEngine;
using UnityEngine.InputSystem;

namespace InkZero.Perception.BoardStates
{
    /// <summary>
    /// LaptopCommandTest sends the load, next and previous words to LaptopController from the keyboard, for testing in the editor.
    /// </summary>
    public class LaptopCommandTest : MonoBehaviour
    {
        [Header("Links")]
        [SerializeField] private LaptopController _laptopController;

        /// <summary>
        /// Update sends one command word for each test key pressed: 0, 1, 7, N and P.
        /// </summary>
        private void Update()
        {
            // 1. If the laptop controller field is empty, write a message to the log once and stop.
            // Switching the script off stops Update, so the message shows only once.
            if (_laptopController == null)
            {
                Debug.LogError("LaptopCommandTest: the laptop controller isn't linked.");
                enabled = false;
                return;
            }

            // 2. If there's no keyboard, as in the headset, stop. No log line, since Update runs every frame.
            if (Keyboard.current == null)
            {
                return;
            }

            // 3. Send the word for each test key pressed this frame.
            if (Keyboard.current[Key.Digit0].wasPressedThisFrame)
            {
                _laptopController.OnLaptopCommand("load 0");
            }

            if (Keyboard.current[Key.Digit1].wasPressedThisFrame)
            {
                _laptopController.OnLaptopCommand("load 1");
            }

            // No state is numbered 7, so "load 7" checks that the state shown stays.
            if (Keyboard.current[Key.Digit7].wasPressedThisFrame)
            {
                _laptopController.OnLaptopCommand("load 7");
            }

            if (Keyboard.current[Key.N].wasPressedThisFrame)
            {
                _laptopController.OnLaptopCommand("next");
            }

            if (Keyboard.current[Key.P].wasPressedThisFrame)
            {
                _laptopController.OnLaptopCommand("previous");
            }
        }
    }
}
