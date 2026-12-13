using UnityEngine;

public class SafeZoneCheck : MonoBehaviour
{
    private Door door;

    private void Start()
    {
        door = GetComponentInParent<Door>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
            door.playerInSafezone = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.name == "Player")
            door.playerInSafezone = false;
    }
}
