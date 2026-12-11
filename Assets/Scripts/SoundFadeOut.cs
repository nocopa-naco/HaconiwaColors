using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundFadeOut : MonoBehaviour
{
    // AudioSourceを保持する変数
    AudioSource audioSource;

    void Start()
    {
        // AudioSourceコンポーネントを取得
        audioSource = GetComponent<AudioSource>();
    }

    // 音量を下げる処理を開始する関数
    public void VolumeChange()
    {
        StartCoroutine(VolumeDown());
    }

    // コルーチンを使って音量を徐々に下げる
    IEnumerator VolumeDown()
    {
        // 音量が0より大きい間ループを回す
        while (audioSource.volume > 0)
        {
            // 音量を少しずつ減らす
            audioSource.volume -= 0.01f;
            // 次の処理まで0.1秒待機
            yield return new WaitForSeconds(0.1f);
        }
    }
}
