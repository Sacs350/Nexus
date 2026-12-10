using UnityEngine;

public class DistrictZone : MonoBehaviour
{
    public GameObject thisDistrict;       // the area the player is entering
    public GameObject[] allDistricts;     // all four areas

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<CharacterController>() == null) return;
        foreach (var d in allDistricts)
            d.SetActive(d == thisDistrict);   // show only this one
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<CharacterController>() == null) return;
        foreach (var d in allDistricts)
            d.SetActive(true);                // show everything again
    }
}