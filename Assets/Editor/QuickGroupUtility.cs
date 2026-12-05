using UnityEditor;
using UnityEngine;

public class QuickMoveToExistingFolder
{
    [MenuItem("Tools/Move to Active Folder %m")] // Shortcut: Ctrl + M
    static void MoveSelected()
    {
        GameObject targetFolder = Selection.activeGameObject;
        
        if (targetFolder == null)
        {
            EditorUtility.DisplayDialog("Error", "Piliin muna ang Empty GameObject (folder) kung saan mo gusto ilipat ang mga prefabs!", "OK");
            return;
        }

        GameObject[] selectedObjects = Selection.gameObjects;
        if (selectedObjects.Length <= 1) return;

        foreach (GameObject obj in selectedObjects)
        {
            if (obj == targetFolder) continue;

            Undo.SetTransformParent(obj.transform, targetFolder.transform, "Move to Folder");
        }
    }
}