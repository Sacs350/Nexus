using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool designDone;
    public bool animationDone;
    public bool filmDone;
    public bool gamesDone;
    public GameObject winUI;

    private float timer = 3f; // seconds of win UI then deactivate win UI

    [Header("Portals")]
    public PortalTeleporter portalDesign;
    public PortalTeleporter portalAnimation;
    public PortalTeleporter portalFilm;
    public PortalTeleporter portalGames;

    public UnityEvent onAllComplete;   // finale trigger
    

    void Awake()
    {
        Instance = this;
    }

    public void CompleteDesign() { designDone = true; if (portalDesign != null) portalDesign.Unlock(); CheckAll(); }
    public void CompleteAnimation() { animationDone = true; if (portalAnimation != null) portalAnimation.Unlock(); CheckAll(); }
    public void CompleteFilm() { filmDone = true; if (portalFilm != null) portalFilm.Unlock(); CheckAll(); }
    public void CompleteGames() { gamesDone = true; if (portalGames != null) portalGames.Unlock(); CheckAll(); }

    void CheckAll()
    {
        if (designDone && animationDone && filmDone && gamesDone)
        {
            Debug.Log("All challenges complete!");
            onAllComplete.Invoke();
            if (winUI != null) winUI.SetActive(true);
            Invoke("HideWinUI", timer);
        }
    }

    void HideWinUI()
    {
        if (winUI != null) winUI.SetActive(false);
    }
}
