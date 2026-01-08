using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GoldManager : MonoBehaviour
{
    public int goldAmount;
    public int power;
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI powerTextButton;
    public TextMeshProUGUI actualPowerText;

    public TimeManager timeManager;

    private int powerPrice;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        power = 1;
        powerPrice = 10;
    }

    public void ResetGold()
    {
        goldAmount = 0;
        goldText.text = "0";
    }

    public void ChangeGold()
    {
        goldAmount += power;
    }
   
    public void AddGold(int goldAAjouter)
    {
        goldAmount += goldAAjouter;
    }


    public void ChangePower()
    {
        if (goldAmount > powerPrice)
        {
            goldAmount -= powerPrice;
            powerPrice = Mathf.CeilToInt(powerPrice * 1.2f);
            power += 1;
            
        }
    }
    // Update is called once per frame
    void Update()
    {
        goldText.text = goldAmount.ToString("00");
        actualPowerText.text = power.ToString("00");
        powerTextButton.text = $"Raise Power for {powerPrice} gold";
    }
}
