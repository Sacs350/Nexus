using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool designDone;
    public bool animationDone;
    public bool filmDone;
    public bool gamesDone;
    public GameObject WinUI;
    public float winUISeconds = 3f;

    [Header("Portals")]
    public PortalTeleporter portalDesign;
    public PortalTeleporter portalAnimation;
    public PortalTeleporter portalFilm;
    public PortalTeleporter portalGames;

    [Header("Completion message")]
    public GameObject completeMessage;   // CompleteMessage (the object)
    public TMP_Text completeText;        // CompleteMessage's TMP text
    public float messageSeconds = 5f;

    public UnityEvent onAllComplete;     // finale trigger

    void Awake()
    {
        Instance = this;
    }

    public void CompleteDesign()
    {
        designDone = true;
        if (portalDesign != null) portalDesign.Unlock();
        ShowMessage("Challenge complete! Step into the portal to travel to the Animation district.");
        CheckAll();
    }

    public void CompleteAnimation()
    {
        animationDone = true;
        if (portalAnimation != null) portalAnimation.Unlock();
        ShowMessage("Challenge complete! Step into the portal to travel to the Film district.");
        CheckAll();
    }

    public void CompleteFilm()
    {
        filmDone = true;
        if (portalFilm != null) portalFilm.Unlock();
        ShowMessage("Challenge complete! Step into the portal to travel to the Games district.");
        CheckAll();
    }

    public void CompleteGames()
    {
        gamesDone = true;
        if (portalGames != null) portalGames.Unlock();
        ShowMessage("Challenge complete! Step into the portal to travel back to the Design district.");
        CheckAll();
    }

    void ShowMessage(string text)
    {
        if (completeMessage == null) return;
        if (completeText != null) completeText.text = text;
        completeMessage.SetActive(true);
        CancelInvoke(nameof(HideMessage));
        Invoke(nameof(HideMessage), messageSeconds);
    }

    void HideMessage()
    {
        if (completeMessage != null) completeMessage.SetActive(false);
    }

    void CheckAll()
    {
        if (designDone && animationDone && filmDone && gamesDone)
        {
            Debug.Log("All challenges complete!");
            WinUI.SetActive(true);
            Invoke(nameof(HideWinUI), winUISeconds);
            onAllComplete.Invoke();
        }
    }

    void HideWinUI()
    {
        if (WinUI != null) WinUI.SetActive(false);
    }
}
