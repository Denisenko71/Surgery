using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;

public class DoorSceneLoader : MonoBehaviour
{
    [Tooltip("Имя сцены, в которую ведёт эта дверь (должно быть в Build Settings)")]
    public string sceneToLoad;

    public void LoadScene()
    {
        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.Log("Переход в сцену: " + sceneToLoad);
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            Debug.LogError("Не указано имя сцены для двери: " + gameObject.name);
        }
    }
}