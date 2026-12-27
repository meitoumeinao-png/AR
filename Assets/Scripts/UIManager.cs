
// Chat URL: [your URL here]
// AI-assisted: fixed increment, bounds check, and panel switching logic.
using UnityEngine;
using UnityEngine.Rendering;

public class UIManager : MonoBehaviour
{
    [Header("All UI Panels (index 0 = first shown)")]
    public GameObject[] allPanels; //List to hold the UI

    
    private int currentIndex = 0; //current count for code

    private void Start()
    {

        for (int i = 0; i < allPanels.Length; i++)
            if (allPanels[i] != null) allPanels[i].SetActive(i == 0); // stopgap solution from AI as Q1 refuse to behave properly
    }

    public void NextPanel()
    {
        int next = currentIndex + 1;

        if (next >= allPanels.Length)
        {
            Debug.Log("Already at last panel.");
            return;
        }  // Just to break at 5

        if (allPanels[currentIndex] != null)
            allPanels[currentIndex].SetActive(false);


        currentIndex = next;
        if (allPanels[currentIndex] != null)
            allPanels[currentIndex].SetActive(true); // two if to deactivate the panel it is on and to continue onward
    }


}