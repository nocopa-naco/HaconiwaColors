using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ShowMessage : MonoBehaviour
{
    float delayDuration = 0.1f;
    public TMP_Text TMPtext;
    public IEnumerator Show(string text)
    {
        TMPtext.text = text;
        var delay = new WaitForSeconds(delayDuration);
        var length = TMPtext.text.Length;
        for (var i = 0; i < length; i++)
        {
            // ™X‚É•\Ž¦•¶Žš”‚ð‘‚â‚µ‚Ä‚¢‚­
            TMPtext.maxVisibleCharacters = i;

            // ˆê’èŽžŠÔ‘Ò‹@
            yield return delay;
        }
        TMPtext.maxVisibleCharacters = length;
        yield return null;
    }

    public void TextReset()
    {
        TMPtext.text = null;
    }
}
