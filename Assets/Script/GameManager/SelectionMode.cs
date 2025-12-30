using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectionMode : MonoBehaviour
{
    public void SelectDegreeToDMS()
    {
        GameMode.mode = 1;
        SceneManager.LoadScene("DegreeTODMS");
    }

    public void SelectDMSToDegree()
    {
        GameMode.mode = 2;
        SceneManager.LoadScene("DMSToDegree");
    }
}
