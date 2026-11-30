using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonPlayPress : MonoBehaviour
{

    [SerializeField] string sceneToLoad = "SampleScene";

    public GameObject levelSelect = null;
    public GameObject mainMenu = null;

    public void PlayGame()
    {
        if(sceneToLoad == "this")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    public void ToggleLevelSelect(bool onOff)
    {
        if(levelSelect != null)
        {
            levelSelect.SetActive(onOff);
        }
        if(mainMenu != null)
        {
            mainMenu.SetActive(!onOff);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
    }

    // Update is called once per frame
    void Update()
    {
    }
}
