using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TextCore.Text;

public class PaletteGetColor : MonoBehaviour
{
    [SerializeField] Sprite defaultPalette;
    [SerializeField] Sprite RedPalette;
    GameObject[] palettes;
    TilemapReplacer replacer;
    SpriteRenderer sr;
    PaletteTouch paletteTouch;
    PaletteInfo paletteInfo;
    PaletteInfo findpalette;
    bool isPainted = false;
    bool wasRed = false;
    bool FoundColors = false;

    void Start()
    {
        sr = gameObject.GetComponent<SpriteRenderer>();
        paletteInfo = GetComponent<PaletteInfo>();
        replacer = GetComponent<TilemapReplacer>();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        paletteTouch = collision.GetComponent<PaletteTouch>();
        if (collision.CompareTag("Player") && paletteTouch.isAnimation && !isPainted)
        {
            isPainted = true;
        }
        else if(collision.CompareTag("Player") && !paletteTouch.isAnimation && isPainted)
        {
            if(paletteInfo.palettecolor == PaletteColors.empty)
            {
                sr.sprite = defaultPalette;
                if (!FindOtherColorPalette(PaletteColors.empty))
                {
                    replacer.WhiteTileEnable();
                }
                if (wasRed)
                {
                    wasRed = false;
                    if(!FindOtherColorPalette(PaletteColors.red))
                    {
                        replacer.RedTileDisable();
                    }
                }
            }
            else if(paletteInfo.palettecolor == PaletteColors.red)
            {
                wasRed = true;
                sr.sprite = RedPalette;
                replacer.RedTileEnable();
            }
            if(paletteInfo.palettecolor != PaletteColors.empty)
            {
                replacer.WhiteTileDisable();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        isPainted = false;
    }

    private bool FindOtherColorPalette(PaletteColors findcolor)
    {
        FoundColors = false;
        palettes = GameObject.FindGameObjectsWithTag("Palette");
        foreach (GameObject palette in palettes)
        {
            findpalette = palette.GetComponent<PaletteInfo>();
            if(findpalette.palettecolor != findcolor && findcolor == PaletteColors.empty)
            {
                FoundColors = true;
            }
            else if(findpalette.palettecolor == findcolor && findcolor != PaletteColors.empty)
            {
                FoundColors = true;
            }
        }
        return FoundColors;
    }
}
