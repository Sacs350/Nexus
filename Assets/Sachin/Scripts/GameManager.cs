using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool designDone;
    public bool animationDone;
    public bool filmDone;
    public bool gamesDone;

    public UnityEvent onAllComplete;   // finale trigger

    void Awake()
    {
        Instance = this;
    }

    public void CompleteDesign() { designDone = true; CheckAll(); }
    public void CompleteAnimation() { animationDone = true; CheckAll(); }
    public void CompleteFilm() { filmDone = true; CheckAll(); }
    public void CompleteGames() { gamesDone = true; CheckAll(); }

    void CheckAll()
    {
        if (designDone && animationDone && filmDone && gamesDone)
        {
            Debug.Log("All challenges complete!");
            onAllComplete.Invoke();
        }
    }
}
