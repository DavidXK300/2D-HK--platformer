using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BootStrapLoader


{
    private const string BootStrapSceneName = "Bootstrap";


    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]

    public static void InstantiateBootStrap()
    {
        EnsureBootStrapLoaded();
    }

    public static void EnsureBootStrapLoaded()
    {
        if (!SceneManager.GetSceneByName(BootStrapSceneName).isLoaded)
        {
            Debug.Log("Scene is not loaded, loading" + BootStrapSceneName + "now"); 

            SceneManager.LoadScene(BootStrapSceneName, LoadSceneMode.Additive);
        } else 
        {
            Debug.Log("Scene is loaded already");
        }
        
    }
}
