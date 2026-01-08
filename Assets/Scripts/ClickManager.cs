using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ClickManager : MonoBehaviour
{
    public List<ObjectToClick> listDObjectAClicker;
    public ObjectToClick currentObjectToClick;

    public int currentHp;
    public Image clickImage;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI nameText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadRandomObject();
    }

    public void LoseHP()
    {
        currentHp -= 1;
        if(currentHp <= 0)
        {
            //Add gold 
            LoadRandomObject();
        }
    }

    void LoadRandomObject()
    {
        currentObjectToClick  = listDObjectAClicker[Random.Range(0, listDObjectAClicker.Count)];
        currentHp = currentObjectToClick.hpMax + Random.Range(-4,4);        
    }

    // Update is called once per frame
    void Update()
    {
        hpText.text = currentHp.ToString();
        nameText.text = currentObjectToClick.objectName;
        clickImage.sprite = currentObjectToClick.sprite;
    }
}
