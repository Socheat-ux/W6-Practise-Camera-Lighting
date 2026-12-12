using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Adds a menu item that puts a QuestionManager and its 3 answer gates into the open scene.
public static class QuestionManagerMenu
{
    [MenuItem("Tools/Question Manager/Create Question Manager With 3 Gates")]
    static void Create()
    {
        var existing = Object.FindFirstObjectByType<QuestionManager>();
        if (existing != null)
        {
            Selection.activeGameObject = existing.gameObject;
            EditorUtility.DisplayDialog("Question Manager",
                "This scene already has a QuestionManager. It is now selected.", "OK");
            return;
        }

        var go = new GameObject("QuestionManager");
        Undo.RegisterCreatedObjectUndo(go, "Create Question Manager");

        // Put the gates 8 m in front of the player, on the ground, facing the same way as the player.
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Vector3 flatForward = Vector3.ProjectOnPlane(player.transform.forward, Vector3.up).normalized;
            if (flatForward.sqrMagnitude < 0.01f) flatForward = Vector3.forward;

            Vector3 pos = player.transform.position + flatForward * 8f;
            if (Physics.Raycast(pos + Vector3.up * 10f, Vector3.down, out RaycastHit hit, 40f))
                pos.y = hit.point.y;
            else
                pos.y = player.transform.position.y;

            go.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(flatForward, Vector3.up));
        }

        var qm = go.AddComponent<QuestionManager>();
        qm.CreateGates();

        EditorSceneManager.MarkSceneDirty(go.scene);
        Selection.activeGameObject = go;
    }
}
