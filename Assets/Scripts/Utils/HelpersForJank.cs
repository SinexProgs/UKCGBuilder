using UnityEngine;
using UnityEngine.UI;

namespace SinexProgs.Helpers
{
    public static class HelpersForJank
    {
        #region Extensions

        public static void AddOptions(this Dropdown instance, string[] options)
        {
            var optionsCount = options.Length;
            for (int i = 0; i < optionsCount; i++)
                instance.options.Add(new Dropdown.OptionData(options[i]));
            instance.RefreshShownValue();
        }

        public static Vector2Int ToVector2Int(this Resolution res)
        {
            return new Vector2Int(res.width, res.height);
        }

        #endregion
    }
}