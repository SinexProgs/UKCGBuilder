using UnityEngine;

public static class InputUtils
{
    public static bool GetKeyOrIfNotSet(KeyCode key) => key == KeyCode.None || InputEx.GetKey(key);
    public static bool GetKeyDownOrIfNotSet(KeyCode key) => key == KeyCode.None || InputEx.GetKeyDown(key);
    public static bool GetKeyUpOrIfNotSet(KeyCode key) => key == KeyCode.None || InputEx.GetKeyUp(key);

    public static bool GetKeyIfSet(KeyCode key) => key != KeyCode.None && InputEx.GetKey(key);
    public static bool GetKeyDownIfSet(KeyCode key) => key != KeyCode.None && InputEx.GetKeyDown(key);
    public static bool GetKeyUpIfSet(KeyCode key) => key != KeyCode.None && InputEx.GetKeyUp(key);

    public static float GetKeyValueOrIfNotSet(KeyCode key) => key == KeyCode.None ? 1f : InputEx.GetKeyValue(key);
    public static float GetKeyValueDownOrIfNotSet(KeyCode key) => key == KeyCode.None ? 1f : InputEx.GetKeyValueDown(key);
    public static float GetKeyValueIfSet(KeyCode key) => key == KeyCode.None ? 0f : InputEx.GetKeyValue(key);
    public static float GetKeyValueDownIfSet(KeyCode key) => key == KeyCode.None ? 0f : InputEx.GetKeyValueDown(key);
}