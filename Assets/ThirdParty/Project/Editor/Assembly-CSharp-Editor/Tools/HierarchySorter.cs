using UnityEngine;
using UnityEditor;
using System.Linq;
using System.Collections.Generic;

public class HierarchySorter : Editor
{
    [MenuItem("GameObject/Sort Children By Name", false, 0)]
    public static void SortChildren()
    {
        GameObject[] selectedObjects = Selection.gameObjects;

        if (selectedObjects == null || selectedObjects.Length == 0) return;

        Undo.SetCurrentGroupName("Sort Multiple Children");
        int group = Undo.GetCurrentGroup();

        foreach (GameObject parent in selectedObjects)
        {
            List<Transform> children = parent.transform.Cast<Transform>().ToList();

            if (children.Count <= 1) continue;

            children.Sort((a, b) =>
            {
                string nameA = a.name.StartsWith("~") ? "zzz" + a.name : a.name;
                string nameB = b.name.StartsWith("~") ? "zzz" + b.name : b.name;
                return string.Compare(nameA, nameB);
            });

            Undo.RegisterCompleteObjectUndo(parent.transform, "Sort Children");

            foreach (var child in children)
            {
                child.SetAsLastSibling();
            }
        }

        Undo.CollapseUndoOperations(group);
    }
}