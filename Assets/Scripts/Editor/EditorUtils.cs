using HotkeyEnum;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.UI;

namespace Editor
{
    public static class EditorUtils
    {
        [DidReloadScripts]
        private static void SyncHotkeyValues()
        {
            // holy hack...
            var windows = Object.FindObjectsByType<WindowBase>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var hKTexts = Object.FindObjectsByType<HotkeyKeysText>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var hKTooltipTriggers = Object.FindObjectsByType<HotkeyKeysTooltipTrigger>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var multiHKTooltipTriggers = Object.FindObjectsByType<MultipleHotkeysKeysTooltipTrigger>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var hKFormatTexts = Object.FindObjectsByType<HotkeyKeysFormatText>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var multiHKFormatTexts = Object.FindObjectsByType<MultipleHotkeysKeysFormatText>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var ctxMenuCatalogs = Object.FindObjectsByType<ContextMenuCatalog>(FindObjectsInactive.Include, FindObjectsSortMode.None);

            foreach (var comp in windows) SyncField(ref comp.hotkey);
            foreach (var comp in hKTexts) SyncFieldP(ref comp.hotkeyAndParams);
            foreach (var comp in hKTooltipTriggers) SyncFieldP(ref comp.hotkeyAndParams);
            foreach (var comp in multiHKTooltipTriggers)
            {
                for (int i = 0; i < comp.hotkeysAndParams.Length; i++)
                    SyncFieldP(ref comp.hotkeysAndParams[i]);
            }
            foreach (var comp in hKFormatTexts) SyncFieldP(ref comp.hotkeyAndParams);
            foreach (var comp in multiHKFormatTexts)
            {
                for (int i = 0; i < comp.hotkeysAndParams.Length; i++)
                    SyncFieldP(ref comp.hotkeysAndParams[i]);
            }
            foreach (var comp in ctxMenuCatalogs)
            {
                for (int i = 0; i < comp.itemDatas.Count; i++)
                    SyncField(ref comp.itemDatas[i].hotkey);
            }
            
            for (Hotkey i = Hotkey.None + 1; i < Hotkey.Length; i++)
            {
                string keyName = "UKCGBuilderHotkeys_" + (int)i;
                EditorPrefs.SetString(keyName, i.ToString());
            }

            void SyncField(ref Hotkey field)
            {
                string keyName = "UKCGBuilderHotkeys_" + (int)field;
                if (EditorPrefs.HasKey(keyName))
                {
                    if (Hotkey.TryParse(EditorPrefs.GetString(keyName), false, out Hotkey prevHotkey))
                    {
                        field = prevHotkey;
                    }
                }
            }
            void SyncFieldP(ref HotkeyTextParams field)
            {
                string keyName = "UKCGBuilderHotkeys_" + (int)field.hotkey;
                if (EditorPrefs.HasKey(keyName))
                {
                    if (Hotkey.TryParse(EditorPrefs.GetString(keyName), false, out Hotkey prevHotkey))
                    {
                        field.hotkey = prevHotkey;
                    }
                }
            }
        }

        [MenuItem("UKCGBuilder/Reset All Navigation")]
        private static void ResetAllNav()
        {
            foreach (Selectable sel in Selectable.allSelectablesArray)
            {
                Navigation nav = sel.navigation;
                nav.mode = Navigation.Mode.None;
                sel.navigation = nav;
            }
        }
    }
}