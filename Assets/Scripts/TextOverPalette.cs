using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextOverPalette : MonoBehaviour
{
    public Transform character; // キャラクターのTransform
    public TextMeshProUGUI TextTMPPrefab; // ライフを表示するTextMeshProUGUIのPrefab
    private TextMeshProUGUI TextTMPInstance; // Prefabから生成されたインスタンス
    public Vector3 offset = new(0, 0.5f, 0); // キャラクターからのオフセット
    private MeltPaletteGetColor Movecount;

    void Start()
    {
        // PrefabからTextMeshProUGUIインスタンスを生成し、Canvasの子として設定
        TextTMPInstance = Instantiate(TextTMPPrefab, GameObject.FindGameObjectWithTag("Canvas").transform);
        TextTMPInstance.transform.SetAsFirstSibling();
        Movecount = GetComponent<MeltPaletteGetColor>();
    }

    void Update()
    {
        // キャラクターの位置にオフセットを加えた位置にUIを移動させる
        TextTMPInstance.transform.position = character.position + offset;
        TextTMPInstance.text = Movecount.Movecount.ToString();
    }
}
