using UnityEditor;

public static class EditorMenu
{
    [MenuItem("UApp/Flush user data")]
    public static void FlushUserData()
    {
        UserDataRemover.FlushUserData();
    }
}