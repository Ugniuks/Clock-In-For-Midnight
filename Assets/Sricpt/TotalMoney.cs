using TMPro;
using UnityEngine;

public class TotalMoney : MonoBehaviour
{
    [Header("Registers")]
    public Counter Counter;
    public GasRegister GasRegister;
    public int totalCash;


    void Update()
    {
        totalCash = (int)TotalMoneyAmount.TotalMoney;
    }

    public void TotalCashButton()
    {
        totalCash = (int)TotalMoneyAmount.TotalMoney;
    }

}
