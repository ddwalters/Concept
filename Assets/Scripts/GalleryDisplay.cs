using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GalleryDisplay : MonoBehaviour
{
    [SerializeField] Transform gridContent;
    [SerializeField] GalleryItemView itemPrefab;
    [SerializeField] ConceptDatabaseSO conceptDatabase;

    ConceptApiClient _client;

    async void Start()
    {
        _client = new ConceptApiClient(new ApiConnection());
        var concepts = await _client.GetAll();
        Populate(concepts);
    }

    void Populate(List<ConceptDTO> concepts)
    {
        foreach (Transform child in gridContent)
            Destroy(child.gameObject);

        if (concepts == null)
            return;

        foreach (var concept in concepts)
        {
            var definition = conceptDatabase.GetById(concept.Id);
            var item = Instantiate(itemPrefab, gridContent);
            item.Bind(concept, definition);
        }
    }
}