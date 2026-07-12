using System.Collections.Generic;
using UnityEngine;

public class Shop : MonoBehaviour
{
    [SerializeField] Transform gridContent;
    [SerializeField] GalleryItemView itemPrefab;
    [SerializeField] ConceptDatabaseSO definition;

    ConceptOwnershipApiClient _client;

    void Start()
    {
        _client = new ConceptOwnershipApiClient(new ApiConnection());
    }

    public async void GachaRoll()
    {
        if (true) // TODO: @DW if player has the money! Checks should be on anther function, so we can check and disable button prior to push
        {
            var obtainedConcepts = await _client.GachaPull();
            Populate(obtainedConcepts);
        }
    }

    void Populate(List<GachaPullResultItemDTO> concepts)
    {
        foreach (Transform child in gridContent)
            Destroy(child.gameObject);

        if (concepts == null)
            return;

        foreach (var concept in concepts)
        {
            var item = Instantiate(itemPrefab, gridContent);
            item.Bind(concept, definition.GetById(concept.ConceptId));
        }
    }
}
