using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonsScript : MonoBehaviour
{
    public void ReloadScene(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadScene(string sceneName){
        SceneManager.LoadScene(sceneName);
    }

    public void SetObjectActive(GameObject obj){
        obj.SetActive(true);
    }

    public void SetObjectInactive(GameObject obj){
        obj.SetActive(false);
    }
}
