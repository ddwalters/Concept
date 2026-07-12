using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public class ApiConnection
{
    private readonly string _baseUrl = "https://capi.hiileike.com/api";
    private readonly string _bearerTokenOverride;

    public ApiConnection()
    {
    }

    public ApiConnection(string bearerToken)
    {
        _bearerTokenOverride = bearerToken;
    }

    public Task<T> GetAsync<T>(string path)
    {
        UnityWebRequest request = UnityWebRequest.Get(_baseUrl + path);
        ApplyAuthHeader(request);
        return SendAsync<T>(request);
    }

    public Task<T> PostAsync<T>(string path, object body)
    {
        UnityWebRequest request = BuildJsonRequest(path, "POST", body);
        return SendAsync<T>(request);
    }

    public Task DeleteAsync(string path)
    {
        UnityWebRequest request = UnityWebRequest.Delete(_baseUrl + path);
        ApplyAuthHeader(request);
        return SendAsync(request);
    }

    private void ApplyAuthHeader(UnityWebRequest request)
    {
        // Resolved per request so connections created before login still pick up the JWT.
        string token = _bearerTokenOverride ?? UserSession.Token;
        if (!string.IsNullOrEmpty(token))
            request.SetRequestHeader("Authorization", "Bearer " + token);
    }

    private UnityWebRequest BuildJsonRequest(string path, string method, object body)
    {
        var request = new UnityWebRequest(_baseUrl + path, method);

        string json = JsonConvert.SerializeObject(body);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        ApplyAuthHeader(request);

        return request;
    }

    private async Task SendAsync(UnityWebRequest request)
    {
        using (request)
        {
            var operation = request.SendWebRequest();
            while (!operation.isDone)
            {
                // TODO: Add a timeout... @DW
                await Task.Yield();
            }

            if (request.result != UnityWebRequest.Result.Success)
                Debug.LogWarning($"API call failed [{request.method} {request.url}]: {request.error}");
        }
    }

    private async Task<T> SendAsync<T>(UnityWebRequest request)
    {
        using (request)
        {
            var operation = request.SendWebRequest();
            while (!operation.isDone)
            {
                // TODO: Add a timeout... @DW
                await Task.Yield();
            }

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"API call failed [{request.method} {request.url}]: {request.error}");
                return default;
            }

            string json = request.downloadHandler.text;
            return string.IsNullOrEmpty(json) ? default : JsonConvert.DeserializeObject<T>(json);
        }
    }
}
