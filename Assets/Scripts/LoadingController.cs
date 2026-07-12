using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingController : MonoBehaviour
{
    [SerializeField] Slider progressBar;
    [SerializeField] TextMeshProUGUI statusText;
    [SerializeField] string sceneToLoad = "NavigationScreens";
    [SerializeField] float minimumDisplaySeconds = 0.75f;

    private async void Start()
    {
        float startTime = Time.realtimeSinceStartup;
        progressBar.value = 0f;
        SetStatus("Loading...");

        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneToLoad);
        loadOperation.allowSceneActivation = false;

        // Unity reports 0..0.9 while loading; 0.9 means ready and waiting for activation.
        while (loadOperation.progress < 0.9f)
        {
            progressBar.value = loadOperation.progress / 0.9f;
            await Task.Yield();
        }

        // Ease the bar to full over the minimum display time so it doesn't just flash.
        float loadedValue = progressBar.value;
        while (Time.realtimeSinceStartup - startTime < minimumDisplaySeconds)
        {
            float t = (Time.realtimeSinceStartup - startTime) / minimumDisplaySeconds;
            progressBar.value = Mathf.Lerp(loadedValue, 1f, t);
            await Task.Yield();
        }

        progressBar.value = 1f;
        loadOperation.allowSceneActivation = true;
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}
