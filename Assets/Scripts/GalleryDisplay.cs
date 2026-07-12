using System.Collections.Generic;
using UnityEngine;

public class GalleryDisplay : MonoBehaviour
{
    [SerializeField] Transform gridContent;
    [SerializeField] GalleryItemView itemPrefab;
    [SerializeField] ConceptDatabaseSO conceptDatabase;

    ConceptOwnershipApiClient _client;

    async void Start()
    {
        _client = new ConceptOwnershipApiClient(new ApiConnection());
        var owned = await _client.GetAll();
        Populate(owned);
    }

    void Populate(List<ConceptOwnershipDTO> owned)
    {
        foreach (Transform child in gridContent)
            Destroy(child.gameObject);

        if (owned == null)
            return;

        foreach (var ownership in owned)
        {
            var definition = conceptDatabase.GetById(ownership.ConceptId);
            var item = Instantiate(itemPrefab, gridContent);
            item.Bind(ownership, definition);
        }
    }
}
