using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteDmg : MonoBehaviour
{
    public bool ouch;
    SpriteRenderer sprite;
    public Color32 dmgColor;
    Color32 ogColor;
    public int frames, timer;

    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();

    }
    private void Start()
    {
        ogColor = sprite.color;
    }
    private void FixedUpdate()
    {
        if (ouch)
        {
            timer = frames;
        }

        if (timer == frames)
        {
            ouch = false;
            sprite.color = dmgColor;
        }
        if (timer > 0)
        {
            sprite.color += new Color32(10, 10, 10, 5);
            timer -= 1;
        }
        if (timer <= 0)
        {
            sprite.color = ogColor;
            timer = 0;
        }
    }

}
