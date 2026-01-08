using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ListTest : MonoBehaviour
{
    public List<Sprite> sprites;
    public List<int> spritePrice;

    public Image spriteRenderer;


    void Start()
    {
        RandomSprite();
    }

    public void RandomSprite()
    {
        spriteRenderer.sprite = sprites[Random.Range(0,sprites.Count)];
    }
    public void ChooseSprite(int i)
    {
        spriteRenderer.sprite = sprites[i];
    }
    void Update()
    {
        
    }
}
