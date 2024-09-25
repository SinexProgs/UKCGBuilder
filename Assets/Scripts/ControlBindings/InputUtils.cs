using UnityEngine;

public static class InputUtils
{
    public static bool GetKeyOrIfNotSet(KeyCode key)
    {
        return key == KeyCode.None || Input.GetKey(key);
    }
    public static bool GetKeyDownOrIfNotSet(KeyCode key)
    {
        return key == KeyCode.None || Input.GetKeyDown(key);
    }
    public static bool GetKeyUpOrIfNotSet(KeyCode key)
    {
        return key == KeyCode.None || Input.GetKeyUp(key);
    }
    
    public static bool GetKeyIfSet(KeyCode key)
    {
        return key != KeyCode.None && Input.GetKey(key);
    }
    public static bool GetKeyDownIfSet(KeyCode key)
    {
        return key != KeyCode.None && Input.GetKeyDown(key);
    }
    public static bool GetKeyUpIfSet(KeyCode key)
    {
        return key != KeyCode.None && Input.GetKeyUp(key);
    }
}