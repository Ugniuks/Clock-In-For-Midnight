using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

public class TurnSettings : MonoBehaviour
{
    public SnapTurnProvider snapTurn;
    public ContinuousTurnProvider smoothTurn;

    void Start()
    {
        int type = PlayerPrefs.GetInt("TurnType", 0);
        snapTurn.enabled = (type == 0);
        smoothTurn.enabled = (type == 1);
    }
}
