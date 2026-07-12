using System.Collections.Generic;
using System.Threading.Tasks;

public class ConceptOwnershipApiClient
{
    private readonly ApiConnection _connection;

    public ConceptOwnershipApiClient(ApiConnection connection)
    {
        _connection = connection;
    }

    public Task<List<ConceptOwnershipDTO>> GetAll() =>
        _connection.GetAsync<List<ConceptOwnershipDTO>>("/conceptownerships");

    public Task<ConceptOwnershipDTO> Get(int id) =>
        _connection.GetAsync<ConceptOwnershipDTO>($"/conceptownerships/{id}");

    public Task<List<GachaPullResultItemDTO>> GachaPull(int count = 1) =>
        _connection.PostAsync<List<GachaPullResultItemDTO>>("/conceptownerships/gacha", new { Count = count });
}
