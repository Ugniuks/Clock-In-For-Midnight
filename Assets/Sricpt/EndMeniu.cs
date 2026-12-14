using TMPro;
using UnityEngine;

public class EndMeniu : MonoBehaviour
{
    public TMP_Text TotalAmount;

    void Start()
    {
        TotalAmount.text = "Total earned: " + TotalMoneyAmount.TotalMoney.ToString("F2") + " €";
    }
}
