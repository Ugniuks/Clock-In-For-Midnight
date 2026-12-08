using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonManager : MonoBehaviour
{
    public Image fadeImage;
    public float fadeDuration = 1f;

    private bool isLoading;
    public GameObject signs;
    public GameObject SetttingsSing;

    private void Start()
    {
        StartCoroutine(Fade(1f, 0f)); 
    }
    public void LoadScene(string sceneName)
    {
        if (isLoading) return;
        isLoading = true;
        StartCoroutine(FadeAndLoad(sceneName));
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }

    public void Settings()
    {
        signs.SetActive(false);
        SetttingsSing.SetActive(true);
        Debug.Log("Settings button clicked"); // TODO

    }

    private IEnumerator FadeAndLoad(string sceneName)
    {
        yield return Fade(0f, 1f);
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator Fade(float from, float to)
    {
        float t = 0f;
        Color c = fadeImage.color;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(from, to, t / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }
        c.a = to;
        fadeImage.color = c;
    }
}
