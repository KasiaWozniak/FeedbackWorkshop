using UnityEditor;
using UnityEditor.SceneManagement;

// Po pobraniu projektu Unity otwiera pustą scenę, więc otwieramy scenę warsztatu sami.
[InitializeOnLoad]
static class OpenWorkshopScene
{
    const string ScenePath = "Assets/Scenes/RhythmPad.unity";

    static OpenWorkshopScene()
    {
        EditorApplication.delayCall += Open;
    }

    static void Open()
    {
        // tylko raz po uruchomieniu edytora i tylko gdy otwarta jest pusta, niezapisana scena
        if (SessionState.GetBool("WorkshopSceneOpened", false)) return;
        SessionState.SetBool("WorkshopSceneOpened", true);

        var active = EditorSceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(active.path) && !active.isDirty && !EditorApplication.isPlayingOrWillChangePlaymode)
            EditorSceneManager.OpenScene(ScenePath);
    }
}
