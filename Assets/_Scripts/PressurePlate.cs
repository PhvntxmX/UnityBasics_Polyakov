using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    [Header("Door")]
    [SerializeField] private DoorController door;

    private void OnTriggerStay(Collider other)
    {
        door.SetOpen(true);
        Debug.Log("Плита активирована!");
    }

    private void OnTriggerExit(Collider other)
    {
        door.SetOpen(false);
        Debug.Log("Плита деактивирована!");
    }
}
