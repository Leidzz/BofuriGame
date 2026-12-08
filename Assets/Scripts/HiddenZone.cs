using UnityEngine;

public class HiddenZone : MonoBehaviour
{
    public string zoneMessage = "You found the Broken Statue...";

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log(zoneMessage);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("You left the statue.");
        }
    }
}