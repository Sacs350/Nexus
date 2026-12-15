using Unity.VisualScripting;  
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private Button Continue;
    

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Continue != null)
        {
            return;

        }
        Continue = GetComponent<Button>();
        Continue.onClick.AddListener(() => SceneManager.LoadScene("1"));
        if (Continue == null)
        {
            Debug.LogError("Continue button is not assigned in the inspector.");
        }
        SceneManager.LoadScene("1");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
