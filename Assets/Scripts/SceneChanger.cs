using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    private void Start()
    {
        DontDestroyOnLoad(this.gameObject);
    }
    public void ChangeOfScene(string SceneName) // O mah gawd GD reference
    {
        SceneManager.LoadScene(SceneName);
    }
}
