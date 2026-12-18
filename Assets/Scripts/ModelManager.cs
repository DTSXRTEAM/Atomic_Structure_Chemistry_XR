using UnityEngine;
using System.Collections;

public class ModelManager : MonoBehaviour
{
    [Header("Objects To Hide")]
    [SerializeField] private GameObject uiCanvas;
    [SerializeField] private GameObject swarmParent;
    [SerializeField] private GameObject largeBacteriaParent;

    [Header("3D Models")]
    [SerializeField] private GameObject modelPrefab;      // Bacteria
    [SerializeField] private GameObject moleculePrefab;   // Molecule
    [SerializeField] private GameObject atomPrefab;       // Atom

    [Header("Spawn Settings")]
    [SerializeField] private Transform spawnPoint;

    [Header("Camera")]
    [SerializeField] private Camera mainCamera;

    private GameObject currentModel;
    private int currentModelIndex = 0;

    private void Start()
    {
        currentModel = null;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            AdvanceSequence();
        }
    }

    private void AdvanceSequence()
    {
        switch (currentModelIndex)
        {
            case 0:

                HideSceneObjects();

                currentModel = Instantiate(
                    modelPrefab,
                    spawnPoint.position,
                    spawnPoint.rotation,
                    spawnPoint);

                currentModelIndex = 1;

                break;

            case 1:

                currentModelIndex = 2;

                StartCoroutine(
                    TransitionToModel(moleculePrefab));

                break;

            case 2:

                currentModelIndex = 3;

                StartCoroutine(
                    TransitionToModel(atomPrefab));

                break;
        }
    }

    private void HideSceneObjects()
    {
        if (uiCanvas != null)
            uiCanvas.SetActive(false);

        if (swarmParent != null)
            swarmParent.SetActive(false);

        if (largeBacteriaParent != null)
            largeBacteriaParent.SetActive(false);
    }

    private IEnumerator TransitionToModel(GameObject nextPrefab)
    {
        yield return StartCoroutine(ZoomInTransition(15f));

        if (currentModel != null)
        {
            Destroy(currentModel);
        }

        currentModel = Instantiate(
            nextPrefab,
            spawnPoint.position,
            spawnPoint.rotation,
            spawnPoint);
    }

    private IEnumerator ZoomInTransition(float distance)
    {
        Vector3 startPos = mainCamera.transform.position;

        Vector3 targetPos =
            startPos +
            mainCamera.transform.forward * distance;

        float duration = 0.5f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / duration;

            // Ease In (rocket acceleration effect)
            t = t * t;

            mainCamera.transform.position =
                Vector3.Lerp(
                    startPos,
                    targetPos,
                    t);

            yield return null;
        }

        mainCamera.transform.position = targetPos;
    }
}