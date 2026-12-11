using Unity.Cinemachine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovieManager : MonoBehaviour
{
    [SerializeField] GameObject BOXncamera;
    [SerializeField] GameObject BOXncamera2;
    [SerializeField] GameObject BOXncamera3;
    [SerializeField] GameObject Name;
    [SerializeField] TMP_Text TMPtext;
    [SerializeField] GameObject Space;
    [SerializeField] ShowMessage Talk_sm;
    [SerializeField] IsMovie UIM_ismov;
    [SerializeField] AudioSource audioSource;
    [SerializeField] TutorialManager TRDialog_TM;
    [SerializeField] EndingEvent EE;
    Animator animator;
    public GameObject BOXn;
    Vector3 velocity;
    float smoothtime;
    private readonly string[] Beginmes = {
        "...",
        "ペインターの染料切れで\n世界から色が消えてもう3日...",
        "深刻な染料不足に陥ってる．\n早く染料を集めないと．"
    };
    private readonly string[] Twowaymes =
    {
        "分かれ道だね。\nどっちに進もうか？"
    };
    private readonly string[] Endingmes =
    {
        "この先に染料があるはず。",
        "今来た道は大分複雑だったけど、この先は大丈夫かな?",
        "そういえばペインターの位置も分からないし...\n色が戻るのはいつになるのやら..."
    };
    private InputSystem_Actions.PlayerActions playerActions;
    private void Start()
    {
        animator = GetComponent<Animator>();
        playerActions = InputManager.Instance.Actions.Player;
    }
    public void Begin()
    {
        StartCoroutine(TalkBOXn());
    }
    public void Twoway()
    {
        StartCoroutine(TalkBOXn2());
    }
    public void Ending()
    {
        StartCoroutine(TalkBOXn3());
    }
    private IEnumerator TalkBOXn()
    {
        BOXncamera.SetActive(true);
        yield return new WaitForSeconds(1.0f);
        Name.SetActive(true);
        animator.SetBool("DialogShow", true);
        yield return new WaitForSeconds(1.0f);
        for(int i = 0; i < 3; i++)
        {
            Coroutine cr = Talk_sm.StartCoroutine(Talk_sm.Show(Beginmes[i]));
            yield return cr;
            if (i == 0) Space.SetActive(true);
            yield return new WaitUntil(() => playerActions.ConversationNext.WasPressedThisFrame());
            if (i == 0) Space.SetActive(false);
        }
        animator.SetBool("DialogShow", false);
        yield return new WaitForSeconds(1.0f);
        BOXncamera.SetActive(false);
        yield return new WaitForSeconds(1.0f);
        Name.SetActive(false);
        audioSource.Play();
        UIM_ismov.isMovie = false;
        Talk_sm.TextReset();
        StartCoroutine(TRDialog_TM.MoveTutorial());
    }
    private IEnumerator TalkBOXn2()
    {
        yield return new WaitForSeconds(1.0f);
        BOXncamera2.SetActive(true);
        yield return new WaitForSeconds(1.0f);
        Name.SetActive(true);
        animator.SetBool("DialogShow", true);
        yield return new WaitForSeconds(1.0f);
        Coroutine cr = Talk_sm.StartCoroutine(Talk_sm.Show(Twowaymes[0]));
        yield return cr;
        Space.SetActive(true);
        yield return new WaitUntil(() => playerActions.ConversationNext.WasPressedThisFrame());
        Space.SetActive(false);
        animator.SetBool("DialogShow", false);
        yield return new WaitForSeconds(1.0f);
        BOXncamera2.SetActive(false);
        yield return new WaitForSeconds(1.0f);
        Name.SetActive(false);
        UIM_ismov.isMovie = false;
        Talk_sm.TextReset();
    }
    private IEnumerator TalkBOXn3()
    {
        yield return new WaitForSeconds(1.0f);
        BOXncamera3.SetActive(true);
        yield return new WaitForSeconds(1.0f);
        Name.SetActive(true);
        animator.SetBool("DialogShow", true);
        yield return new WaitForSeconds(1.0f);
        for(int i = 0; i < 3; i++)
        {
            Coroutine cr = Talk_sm.StartCoroutine(Talk_sm.Show(Endingmes[i]));
            yield return cr;
            Space.SetActive(true);
            yield return new WaitUntil(() => playerActions.ConversationNext.WasPressedThisFrame());
            Space.SetActive(false);
        }
        animator.SetBool("DialogShow", false);
        yield return new WaitForSeconds(1.0f);
        StartCoroutine(VolumeDown());
        for(int i = 0; i < 4; i++)
        {
            Vector3 targetPos = BOXn.transform.position + new Vector3(1.0f, 0f, 0f);
            while ((targetPos - BOXn.transform.position).sqrMagnitude > 0.001f)
            {
                if (playerActions.Sprint.IsPressed()) smoothtime = 0.05f;
                else smoothtime = 0.1f;
                BOXn.transform.position = Vector3.SmoothDamp(BOXn.transform.position, targetPos, ref velocity, smoothtime);
                yield return null;
            }
            BOXn.transform.position = targetPos;
        }
        StartCoroutine(EE.DefaultFadeOut());
    }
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
