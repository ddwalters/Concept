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
        // TOD: @DW Open more API endpoints for getting user data, such as currency, gems, etc.  We should have them be seperate, then when we need to call more at once we make a seperate endpoint that calls it all.
        if (true)        {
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
