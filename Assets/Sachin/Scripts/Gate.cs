using UnityEngine;

public class Gate : MonoBehaviour
{
    public void Open()
    {
        Debug.Log(name + " opened");
        gameObject.SetActive(false);   // hides the gate
    }
}
