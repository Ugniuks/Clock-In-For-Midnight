using TMPro;
using UnityEngine;

public class TabletManager : MonoBehaviour
{
    public GameObject tabletUIPanel;
    public GameObject HotDogPanel;
    public GameObject RegisterPanel;
    public GameObject DrivePanel;
    public GameObject TotalCashPanel;

    [Header("Registers")]
    public Counter Counter;
    public GasRegister GasRegister;
    public TMP_Text display;

    void Update()
    {
        int totalCash = Counter.money + (int)GasRegister.totalMoney;
        totalCash = (int)TotalMoneyAmount.TotalMoney;
        if (TotalCashPanel.activeSelf)
            display.text = $"Total earned: {totalCash}";
    }

    public void BackButton(GameObject panel)
    {
        panel.SetActive(false);
        tabletUIPanel.SetActive(true);
    }
    public void HotDogButton()
    {
        HotDogPanel.SetActive(true);
        tabletUIPanel.SetActive(false);
    }
    public void RegisterButton()
    {
        RegisterPanel.SetActive(true);
        tabletUIPanel.SetActive(false);
    }

    public void DriveButton()
    {
        DrivePanel.SetActive(true);
        tabletUIPanel.SetActive(false);
    }

    public void TotalCashButton()
    {
        TotalCashPanel.SetActive(true);
        tabletUIPanel.SetActive(false);

        int totalCash = Counter.money + (int)GasRegister.totalMoney;
        display.text = $"Total earned: {totalCash}";
    }
}
