using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject[] panels;

    public void openPanels()
    {
        foreach (GameObject panel in panels)
        {
            panel.SetActive(true);
        }
    }
    public void closePanels()
    {
        foreach (GameObject panel in panels)
        {
            panel.SetActive(false);
        }
    }

}