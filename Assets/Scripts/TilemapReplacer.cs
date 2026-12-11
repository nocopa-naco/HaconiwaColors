using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapReplacer : MonoBehaviour
{
    public Tilemap tilemap;
    public TileBase EnableRedTile;
    public TileBase DisableRedTile;
    public TileBase EnableWhiteTile;
    public TileBase DisableWhiteTile;

    public void RedTileEnable()
    {
        foreach (var pos in tilemap.cellBounds.allPositionsWithin)
        {
            // 取り出した位置情報からタイルマップ用の位置情報(セル座標)を取得
            Vector3Int cellPosition = new(pos.x, pos.y, pos.z);

            // tilemap.HasTile -> タイルが設定(描画)されている座標であるか判定
            if (tilemap.HasTile(cellPosition))
            {
                // スプライトが一致しているか判定
                if (tilemap.GetTile(cellPosition) == DisableRedTile)
                {
                    // 特定のスプライトと一致している場合は別のタイルを設定する
                    tilemap.SetTile(cellPosition, EnableRedTile);
                }
            }
        }
    }
    public void RedTileDisable()
    {
        foreach (var pos in tilemap.cellBounds.allPositionsWithin)
        {
            // 取り出した位置情報からタイルマップ用の位置情報(セル座標)を取得
            Vector3Int cellPosition = new(pos.x, pos.y, pos.z);

            // tilemap.HasTile -> タイルが設定(描画)されている座標であるか判定
            if (tilemap.HasTile(cellPosition))
            {
                // タイルが一致しているか判定
                if (tilemap.GetTile(cellPosition) == EnableRedTile)
                {
                    // 特定のタイルと一致している場合は別のタイルを設定する
                    tilemap.SetTile(cellPosition, DisableRedTile);
                }
            }
        }
    }
    public void WhiteTileEnable()
    {
        foreach (var pos in tilemap.cellBounds.allPositionsWithin)
        {
            // 取り出した位置情報からタイルマップ用の位置情報(セル座標)を取得
            Vector3Int cellPosition = new(pos.x, pos.y, pos.z);

            // tilemap.HasTile -> タイルが設定(描画)されている座標であるか判定
            if (tilemap.HasTile(cellPosition))
            {
                // タイルが一致しているか判定
                if (tilemap.GetTile(cellPosition) == DisableWhiteTile)
                {
                    // 特定のタイルと一致している場合は別のタイルを設定する
                    tilemap.SetTile(cellPosition, EnableWhiteTile);
                }
            }
        }
    }
    public void WhiteTileDisable()
    {
        foreach (var pos in tilemap.cellBounds.allPositionsWithin)
        {
            // 取り出した位置情報からタイルマップ用の位置情報(セル座標)を取得
            Vector3Int cellPosition = new(pos.x, pos.y, pos.z);

            // tilemap.HasTile -> タイルが設定(描画)されている座標であるか判定
            if (tilemap.HasTile(cellPosition))
            {
                // タイルが一致しているか判定
                if (tilemap.GetTile(cellPosition) == EnableWhiteTile)
                {
                    // 特定のタイルと一致している場合は別のタイルを設定する
                    tilemap.SetTile(cellPosition, DisableWhiteTile);
                }
            }
        }
    }
}
