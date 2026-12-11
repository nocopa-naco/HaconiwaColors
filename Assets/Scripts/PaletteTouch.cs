using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PaletteTouch : MonoBehaviour
{
    Animator animator;
    public bool isAnimation = false;
    public enum BOXnColor
    {
        empty,
        red,
        blue,
        green,
        orange,
        purple,
    }

    public BOXnColor nowcolor = BOXnColor.empty;
    BOXnColor color;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Colors"))
        {
            GameObject colorpalette = collision.gameObject;
            ColorPaletteInfo colorpInfo = colorpalette.GetComponent<ColorPaletteInfo>();
            if(colorpInfo.color == Colors.water)
            {
                color = BOXnColor.empty;
            }
            else if(colorpInfo.color == Colors.red)
            {
                color = BOXnColor.red;
            }
            else if(colorpInfo.color == Colors.blue)
            {
                color = BOXnColor.blue;
            }
            else if(colorpInfo.color == Colors.green)
            {
                color = BOXnColor.green;
            }
            else if(colorpInfo.color == Colors.orange)
            {
                color = BOXnColor.orange;
            }
            else if(colorpInfo.color == Colors.purple)
            {
                color = BOXnColor.purple;
            }
            if(color != nowcolor)
            {
                isAnimation = true;
                nowcolor = color;
                animator.SetInteger("Colors", (int)nowcolor);
            }
        }
        else if (collision.gameObject.CompareTag("Palette"))
        {
            GameObject palette = collision.gameObject;
            PaletteInfo paletteInfo = palette.GetComponent<PaletteInfo>();
            if(paletteInfo.palettecolor == PaletteColors.empty)
            {
                color = BOXnColor.empty;
            }
            else if(nowcolor == BOXnColor.empty)
            {
                color = (BOXnColor)paletteInfo.palettecolor;
            }
            if(color != nowcolor)
            {
                isAnimation = true;
                paletteInfo.palettecolor = (PaletteColors)nowcolor;
                nowcolor = color;
                animator.SetInteger("Colors", (int)nowcolor);
            }
        }
    }

    public void OnAnimationEnd()
    {
        isAnimation = false;
    }
}
