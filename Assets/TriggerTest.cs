using UnityEngine;

public class TriggerTest : MonoBehaviour
{
    private void Awake()
    {
        Debug.Log("TriggerTest Awake");
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("ENTERED: " + other.gameObject.name);
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("EXITED: " + other.gameObject.name);
    }
}
