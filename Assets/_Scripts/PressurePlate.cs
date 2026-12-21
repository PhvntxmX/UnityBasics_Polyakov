using UnityEngine;
using UnityEngine.PlayerLoop;

public class PressurePlate : MonoBehaviour
{
    [Header("Door")]
    [SerializeField] private DoorController door;
    private int occupants = 0;

    private void OnTriggerEnter(Collider other)
    {
        occupants++;
        UpdatePlate();
    }

    private void OnTriggerExit(Collider other)
    {
        occupants--;
        UpdatePlate();
    }

    private void UpdatePlate()
    {
        door.SetOpen(occupants > 0);
    }
}
