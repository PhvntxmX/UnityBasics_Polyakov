using System.Collections;
using UnityEngine;

public class LaserTrapController : MonoBehaviour
{
    [Header("Objects")]
    [SerializeField] private GameObject laserBeam;

    [Header("Timing")]
    [SerializeField] private float warningDuration = 1f;
    [SerializeField] private float activeDuration = 2f;
    [SerializeField] private float inactiveDuration = 4f;

    [Header("Colors")]
    [SerializeField] private Color warningColor = Color.yellow;
    [SerializeField] private Color activeColor = Color.red;
    [SerializeField] private Color inactiveColor = Color.green;

    Collider laserCollider;
    Renderer laserRenderer;

    private void Start()
    {
        laserRenderer = laserBeam.GetComponent<Renderer>();
        laserCollider = laserBeam.GetComponent<Collider>();

        SetLaserActive(true);
        StartCoroutine(LaserCycle());
    }

    private IEnumerator LaserCycle()
    {
        while (true)
        {
            //Предупреждение
            SetLaserActive(true);
            SetColor(warningColor);
            yield return new WaitForSeconds(warningDuration);

            //Лазер активен
            SetColor(activeColor);
            yield return new WaitForSeconds(activeDuration);

            //Предупреждение
            SetColor(warningColor);
            yield return new WaitForSeconds(warningDuration);

            //Лазер выключен
            SetLaserActive(false);
            SetColor(inactiveColor);
            yield return new WaitForSeconds(inactiveDuration);
        }
    }

    private void SetLaserActive(bool active)
    {
        if (laserCollider != null)
            laserCollider.enabled = active;
    }

    private void SetColor(Color color)
    {
        if (laserRenderer != null)
        {
            laserRenderer.material.color = color;
        }
    }
}
