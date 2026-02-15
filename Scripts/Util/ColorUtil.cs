using UnityEngine;

namespace MMAR.Util
{
    /// <summary>
    /// Provides various util functions about color
    /// </summary>
    public class ColorUtil
    {
        /// <summary>
        /// Changes the alpha of the color.
        /// </summary>
        /// <param name="color">The color.</param>
        /// <param name="alpha">The alpha.</param>
        /// <returns></returns>
        public static Color ChangeAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }
    }
}
