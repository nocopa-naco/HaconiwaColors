using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class MeltPaletteGetColor : MonoBehaviour
{
    public Sprite defaultPalette;
    public Sprite RedPalette;
    GameObject Player;
    GameObject[] palettes;
    TilemapReplacer replacer;
    SpriteRenderer sr;
    PaletteTouch paletteTouch;
    PaletteInfo paletteInfo;
    PaletteInfo findpalette;
    CharacterMove CM;
    bool isPainted = false;
    bool wasRed = false;
    bool FoundColors = false;
    bool Melting = true;
    [SerializeField] int Meltcount;
    public int Movecount;

    // Start is called before the first frame update
    void Start()
    {
        sr = gameObject.GetComponent<SpriteRenderer>();
        paletteInfo = GetComponent<PaletteInfo>();
        replacer = GetComponent<TilemapReplacer>();
        Player = GameObject.FindGameObjectWithTag("Player");
        paletteTouch = Player.GetComponent<PaletteTouch>();
        CM = Player.GetComponent<CharacterMove>();
    }

    // Update is called once per frame
    void Update()
    {
        if (paletteInfo.palettecolor != PaletteColors.empty && !paletteTouch.isAnimation)
        {
            if (CM.isMelting && Melting)
            {
                Melting = false;
            }
            else if(!CM.isMelting && !Melting)
            {
                Movecount--;
                Melting = true;
            }
            if (Movecount == 0)
            {
                Movecount = Meltcount;
                sr.sprite = defaultPalette;
                paletteInfo.palettecolor = PaletteColors.empty;
                if (!FindOtherColorPalette(PaletteColors.empty))
                {
                    replacer.WhiteTileEnable();
                }
                if (wasRed)
                {
                    wasRed = false;
                    if (!FindOtherColorPalette(PaletteColors.red))
                    {
                        replacer.RedTileDisable();
                    }
                }
            }
        }
        else if (paletteInfo.palettecolor == PaletteColors.empty)
        {
            Movecount = Meltcount;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && paletteTouch.isAnimation && !isPainted)
        {
            isPainted = true;
        }
        else if (collision.CompareTag("Player") && !paletteTouch.isAnimation && isPainted)
        {
            if (paletteInfo.palettecolor == PaletteColors.empty)
            {
                sr.sprite = defaultPalette;
                if (!FindOtherColorPalette(PaletteColors.empty))
                {
                    replacer.WhiteTileEnable();
                }
                if (wasRed)
                {
                    wasRed = false;
                    if (!FindOtherColorPalette(PaletteColors.red))
                    {
                        replacer.RedTileDisable();
                    }
                }
            }
            else if (paletteInfo.palettecolor == PaletteColors.red)
            {
                wasRed = true;
                sr.sprite = RedPalette;
                replacer.RedTileEnable();
            }
            if (paletteInfo.palettecolor != PaletteColors.empty)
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
            if (findpalette.palettecolor != findcolor && findcolor == PaletteColors.empty)
            {
                FoundColors = true;
            }
            else if (findpalette.palettecolor == findcolor && findcolor != PaletteColors.empty)
            {
                FoundColors = true;
            }
        }
        return FoundColors;
    }
}
