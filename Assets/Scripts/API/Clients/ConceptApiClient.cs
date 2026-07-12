using System.Collections.Generic;
using System.Threading.Tasks;

public class ConceptApiClient
{
    private readonly ApiConnection _connection;

    public ConceptApiClient(ApiConnection connection)
    {
        _connection = connection;
    }

    public Task<List<ConceptDTO>> GetAll() =>
        _connection.GetAsync<List<ConceptDTO>>("/concepts");

    // This is a pretty custom. On the server it removes money and gets random heros.
    public Task<List<ConceptDTO>> GachaRoll() =>
    _connection.GetAsync<List<ConceptDTO>>("/concepts");

    public Task<ConceptDTO> Get(int id) =>
        _connection.GetAsync<ConceptDTO>($"/concepts/{id}");
 
    public Task<ConceptDTO> Create(ConceptDTO concept) =>
        _connection.PostAsync<ConceptDTO>("/concepts/", concept);

    public Task Delete(int id) =>
      _connection.DeleteAsync($"/concepts/{id}");

    public Task<ConceptDTO> AddExperience(int id, int amount) =>
        _connection.PostAsync<ConceptDTO>($"/concepts/{id}/experience", new { amount });
}