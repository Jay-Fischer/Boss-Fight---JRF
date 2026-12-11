using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public void RestartLevelCall(float time){
        Invoke("RestartLevel", time);
    }

    void RestartLevel(){
        SceneManager.LoadScene(0);
    }

}
