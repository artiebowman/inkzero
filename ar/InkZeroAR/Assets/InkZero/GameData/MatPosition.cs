using UnityEngine;

namespace InkZero.GameData
{
    /// <summary>
    /// MatPosition is one printed place on the mat.
    /// </summary>
    public class MatPosition
    {
        // The position's name, such as play-3.
        // The same name is printed on the mat and written in the board-state file.
        public string matPositionName;

        public MatArea matArea;

        // How far the position's top-left corner is from the sheet's top-left corner, in millimeters.
        // x is across and y is down, as the mat's owner sees the sheet.
        public Vector2 matPositionMillimeters;
    }
}
