using UnityEngine;

public class DocumentManager : MonoBehaviour
{
    GameObject currentScreen;

    private void Start()
    {
        currentScreen = null;
    }

    public void ClearDocs()
    {
        currentScreen?.SetActive(false);
    }

    public void ShowDoc(GameObject screen)
    { 
        ClearDocs();
        if (currentScreen == null || screen.gameObject != currentScreen.gameObject)
        {
            currentScreen = screen;
            currentScreen.SetActive(true);
        }
        else
        {
            currentScreen = null;
        }

    }

}
