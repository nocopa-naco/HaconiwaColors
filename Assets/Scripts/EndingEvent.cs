using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndingEvent : MonoBehaviour
{
    [SerializeField] GameObject BOXn;
    [SerializeField] GameObject Panel;
    public Image fadePanel;
    [SerializeField] IsMovie ismov;
    [SerializeField] MovieManager moviemanager;
    public float fadeDuration;
    public readonly float delaytime = 1.0f;
    private bool isfade = false;
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isfade)
        {
            isfade = true;
            ismov.isMovie = true;
            StartCoroutine(Delay());
        }
    }
    private IEnumerator Delay()
    {
        yield return new WaitForSeconds(delaytime);
        StartCoroutine(FadeOut());
    }
    private IEnumerator FadeOut()
    {
        fadePanel.color = new Color(0f, 0f, 0f, 0f);
        Panel.SetActive(true);
        fadePanel.enabled = true;
        float elapsedTime = 0.0f;                 // 経過時間を初期化
        Color startColor = fadePanel.color;
        Color endColor = new(startColor.r, startColor.g, startColor.b, 1.0f); // フェードパネルの最終色を設定

        // フェードアウトアニメーションを実行
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;                        // 経過時間を増やす
            float t = Mathf.Clamp01(elapsedTime / fadeDuration);  // フェードの進行度を計算
            fadePanel.color = Color.Lerp(startColor, endColor, t); // パネルの色を変更してフェードアウト
            yield return null;                                     // 1フレーム待機
        }

        fadePanel.color = endColor;  // フェードが完了したら最終色に設定
        StartCoroutine(Delay2());

    }
    private IEnumerator Delay2()
    {
        yield return new WaitForSeconds(delaytime);
        BOXn.transform.position = new Vector3(139.5f, 0.5f, 0f);
        BOXn.transform.rotation = Quaternion.Euler(0f, 0f, 90.0f);
        StartCoroutine(FadeIn());
    }
    private IEnumerator FadeIn()
    {
        float elapsedTime = 0.0f;                 // 経過時間を初期化
        Color startColor = fadePanel.color;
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
        moviemanager.Ending();
    }
    public IEnumerator DefaultFadeOut()
    {
        fadePanel.color = new Color(0f, 0f, 0f, 0f);
        Panel.SetActive(true);
        fadePanel.enabled = true;
        float elapsedTime = 0.0f;                 // 経過時間を初期化
        Color startColor = fadePanel.color;
        Color endColor = new(startColor.r, startColor.g, startColor.b, 1.0f); // フェードパネルの最終色を設定

        // フェードアウトアニメーションを実行
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;                        // 経過時間を増やす
            float t = Mathf.Clamp01(elapsedTime / fadeDuration);  // フェードの進行度を計算
            fadePanel.color = Color.Lerp(startColor, endColor, t); // パネルの色を変更してフェードアウト
            yield return null;                                     // 1フレーム待機
        }
        fadePanel.color = endColor;  // フェードが完了したら最終色に設定
        StartCoroutine(DefaultDelay());
    }

    private IEnumerator DefaultDelay()
    {
        yield return new WaitForSeconds(1.0f);
        SceneManager.LoadScene("End");
    }
}
