using TMPro;
using UnityEngine;

public class TotalMoney : MonoBehaviour
{
    [Header("Registers")]
    public Counter Counter;
    public GasRegister GasRegister;
    public int totalCash;

    private void Start()
    {
        TotalMoneyAmount.Reset();
    }
    void Update()
    {
        totalCash = (int)TotalMoneyAmount.TotalMoney;
    }

    public void TotalCashButton()
    {
        totalCash = (int)TotalMoneyAmount.TotalMoney;
    }

}
