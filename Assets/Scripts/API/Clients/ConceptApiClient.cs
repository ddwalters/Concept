using System.Threading.Tasks;

// Catalog CRUD only - the base hero definitions (Concept), not per-player
// ownership. See ConceptOwnershipApiClient for owned concepts / gacha.
public class ConceptApiClient
{
    private readonly ApiConnection _connection;

    public ConceptApiClient(ApiConnection connection)
    {
        _connection = connection;
    }

    public Task<ConceptDTO> Create(ConceptDTO concept) =>
        _connection.PostAsync<ConceptDTO>("/concepts/", concept);

    public Task Delete(int id) =>
        _connection.DeleteAsync($"/concepts/{id}");
}