using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class FadeInMap : MonoBehaviour
{
    public GameObject Panel;
    public Image fadePanel;
    [SerializeField] IsMovie ismov;
    [SerializeField] MovieManager moviemanager;
    public float fadeDuration = 1.0f;
    public readonly float delaytime = 2.0f;
    private static bool isfadeined = false;
    [SerializeField] bool DM_Movieskip = true;
    // Start is called before the first frame update
    void Start()
    {
        if (!isfadeined && !DM_Movieskip)
        {
            ismov.isMovie = true;
            Panel.SetActive(true);
            StartCoroutine(Delay());
            isfadeined = true;
        }
        if (DM_Movieskip)
        {
            Debug.Log("Debugmode_Movieskipが有効です");
        }
    }

    private IEnumerator Delay()
    {
        yield return new WaitForSeconds(delaytime);
        StartCoroutine(ForLoadScene());
    }
    public IEnumerator ForLoadScene()
    {
        float elapsedTime = 0.0f;                 // 経過時間を初期化
        Color startColor = fadePanel.color;       // フェードパネルの開始色を取得
        Color endColor = new(startColor.r, startColor.g, startColor.b, 0.0f); // フェードパネルの最終色を設定

        // フェードアウトアニメーションを実行
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;                        // 経過時間を増やす
            float t = Mathf.Clamp01(elapsedTime / fadeDuration);  // フェードの進行度を計算
            fadePanel.color = Color.Lerp(startColor, endColor, t); // パネルの色を変更してフェードアウト
            yield return null;                                     // 1フレーム待機
        }

        fadePanel.color = endColor;  // フェードが完了したら最終色に設定
        moviemanager.Begin();
    }
}
