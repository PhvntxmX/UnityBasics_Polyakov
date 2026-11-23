using UnityEngine;

public class FallingRockTrigger : MonoBehaviour
{
    [SerializeField] private FallingRock fallingRock;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            fallingRock.Activate();
        }
    }
}
