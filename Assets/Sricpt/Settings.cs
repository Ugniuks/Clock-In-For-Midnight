using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

public class Settings : MonoBehaviour
{
    public GameObject signs;
    public GameObject SetttingsSing;

    public Toggle snapToggle;
    public Toggle smoothToggle;
    public SnapTurnProvider snapTurn;
    public ContinuousTurnProvider smoothTurn;

    bool ready;

    void OnEnable()
    {
        ready = false;
        int saved = PlayerPrefs.GetInt("TurnType", 0);
        snapToggle.SetIsOnWithoutNotify(saved == 0);
        smoothToggle.SetIsOnWithoutNotify(saved == 1);
        ApplyTurn(saved);
        StartCoroutine(EnableAfterFrame());
    }

    void OnDisable()
    {
        ready = false;
    }
    IEnumerator EnableAfterFrame()
    {
        yield return null;
        ready = true;
    }

    public void BackButton()
    {
        signs.SetActive(true);
        SetttingsSing.SetActive(false);
    }

    public void MuteAudio(bool muted)
    {
        if (muted)
        {
            AudioListener.volume = 0f;
        }
        else
        {
            AudioListener.volume = 1f;
        }
    }

    public void OnSnapToggle(bool isOn)
    {
        if (isOn) SaveTurnType(0);
    }

    public void OnSmoothToggle(bool isOn)
    {
        if (isOn) SaveTurnType(1);
    }
    void SaveTurnType(int value)
    {
        PlayerPrefs.SetInt("TurnType", value);
        PlayerPrefs.Save();
        ApplyTurn(value);
    }
    void ApplyTurn(int type)
    {
        snapTurn.enabled = (type == 0);
        smoothTurn.enabled = (type == 1);
    }
}
