using TMPro;
using UnityEngine;

public class Test : MonoBehaviour
{
    public TextMeshProUGUI textAAfficher;
    public int score;
    public void SetText(int A)
    {
        //textAAfficher.text = $"{2+3}";
        score += A;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        textAAfficher.text = (score).ToString("");
    }
}
