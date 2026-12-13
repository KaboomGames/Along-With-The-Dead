using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenuController : MonoBehaviour
{
    private int mapID;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartButton()
    {
        SceneManager.LoadScene(mapID - 1);
    }

    public void SelectMapID(int id)
    {
        mapID = id;
    }

    public void QuitButton()
    {
        Application.Quit();
    }
}
