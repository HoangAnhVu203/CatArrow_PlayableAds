using System.Collections;
using UnityEngine;

public class GameManagerTemp : MonoBehaviour
{
    public static GameManagerTemp Instance;

    [Header("Particles")]
    [SerializeField] private GameObject particle1;
    [SerializeField] private GameObject particle2;
    [SerializeField] private GameObject particle3;

    [Header("Delay")]
    [SerializeField] private float delayBetweenParticles = 0.75f;

    private bool hasTriggered;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (hasTriggered) return;

        GridWavyLineMesh[] lines = FindObjectsOfType<GridWavyLineMesh>();

        if (lines.Length == 0)
        {
            hasTriggered = true;
            StartCoroutine(PlayParticlesSequence());
        }
    }

    IEnumerator PlayParticlesSequence()
    {
        if (particle1 != null)
        {
            particle1.gameObject.SetActive(true);
        }

        yield return new WaitForSeconds(delayBetweenParticles);

        if (particle2 != null)
        {
            particle2.gameObject.SetActive(true);
        }

        yield return new WaitForSeconds(delayBetweenParticles);

        if (particle3 != null)
        {
            particle3.gameObject.SetActive(true);
        }
            
    }
}