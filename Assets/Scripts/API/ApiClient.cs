using Newtonsoft.Json;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class ApiClient
{
    private readonly string _apiUrl = "https://capi.hiileike.com/api";

    public async Task<ConceptDTO> FetchConcept(int id)
    {
        return await GetConceptAsync(id);
    }

    public async Task<ConceptDTO> PostConcept(ConceptDTO newConcept)
    {
        if (newConcept.Id != 0)
        {
            Debug.Log("Post Failure: Concept being created already has an Id, Update should be called.");
            return null;
        }

        return await PostConceptAsync(newConcept);
    }

    public async Task<ConceptDTO> DeleteConceptAsync(int id)
    {
        return await GetConceptAsync(id);
    }

    private async Task<ConceptDTO> GetConceptAsync(int id)
    {
        string url = $"{_apiUrl}/concepts/{id}";

        using UnityWebRequest request = UnityWebRequest.Get(url);

        var operation = request.SendWebRequest();
        while (!operation.isDone)
            await Task.Yield();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string json = request.downloadHandler.text;
            return JsonConvert.DeserializeObject<ConceptDTO>(json);
        }
        else
        {
            Debug.LogError($"API Error: {request.error}");
            return null;
        }
    }

    private async Task<ConceptDTO> PostConceptAsync(ConceptDTO newConcept)
    {
        string url = $"{_apiUrl}/concepts/";
        var request = new UnityWebRequest(url, "POST");

        var serializedData = JsonConvert.SerializeObject(newConcept, Formatting.Indented);

        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(serializedData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader("Content-Type", "application/json");

        var operation = request.SendWebRequest();
        while (!operation.isDone)
            await Task.Yield();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string json = request.downloadHandler.text;
            return JsonConvert.DeserializeObject<ConceptDTO>(json);
        }
        else
        {
            Debug.LogError($"API Error: {request.error}");
            return null;
        }
    }

    private async void DeleteConceptAsync(int id)
    {
        string url = $"{_apiUrl}/concepts/{id}";

        using UnityWebRequest request = UnityWebRequest.Delete(url);

        var operation = request.SendWebRequest();
        while (!operation.isDone)
            await Task.Yield();

        if (request.result != UnityWebRequest.Result.Success)
            Debug.LogError($"API Error: {request.error}");
    }
}
