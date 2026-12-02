


using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class perodiekpuzzel : MonoBehaviour
{
    [Tooltip("De verwachte volgorde van tags, bijv. Element 1, Element 2, Element 3")]
    [SerializeField]
    private List<string> tagSequence = new List<string>
    {
        "Element 1",
        "Element 2",
        "Element 3"
    };

    [Tooltip("Indien aangevinkt wordt het object verwijderd (Destroy), anders alleen uitgezet (SetActive(false))")]
    [SerializeField] private bool destroyObject = false;

    private int currentIndex = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (tagSequence == null || tagSequence.Count == 0)
        {
            Debug.LogWarning("Geen tagSequence ingesteld op de trigger.");
            HandleDroppedObject(other.gameObject);
            return;
        }

        string expectedTag = tagSequence[currentIndex];

        if (other.CompareTag(expectedTag))
        {
            currentIndex++;
            Debug.Log($"Goed gedaan! '{other.name}' (tag: {expectedTag}) is op de juiste plek gegooid. ({currentIndex}/{tagSequence.Count})");

            if (currentIndex >= tagSequence.Count)
            {
                Debug.Log("Gelukt! Alle objecten zijn in de juiste volgorde in de trigger gegooid!");
                SceneManager.LoadScene("winscene");
                currentIndex = 0; // Reset voor een volgende poging (verwijder dit als het maar één keer mag)
            }
        }
        else
        {
            Debug.Log($"Fout! Je gooide '{other.name}' (tag: {other.tag}) in de trigger, maar verwachtte was '{expectedTag}' (stap {currentIndex + 1} van {tagSequence.Count}). Volgorde wordt gereset.");
            currentIndex = 0;
        }

        // Zet het gegooide object uit of verwijder het
        HandleDroppedObject(other.gameObject);
    }

    private void HandleDroppedObject(GameObject droppedObject)   
    {
        if (destroyObject)
        {
            Destroy(droppedObject);
        }
        else
        {
            droppedObject.SetActive(false);
        }
    }
}