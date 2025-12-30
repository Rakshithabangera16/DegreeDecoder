using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject backgroundImage;
    public GameObject selectionPage;
    public GameObject playButton;
    public GameObject selectionButtons;
    public void MainMenuPlayClick()
    {
        SceneManager.LoadScene("SelectionPage");
    }
}
