using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    public TMP_Text TMPtext;
    public bool nowTR = false;
    private Animator animator;
    public GameObject Space;
    public static bool isReadTR1 = false;
    public static bool isReadTR2 = false;
    public static bool isReadTR3 = false;
    public GameObject paletteTRBorder1;
    public GameObject paletteTRBorder2;
    private readonly string[] paletteTRtext =
        {
        "・赤色タイルに乗ると色を吸収し，パレットに乗ると色を塗る。\n" +
            "・パレットに色を塗ると対応するタイルに乗れるようになる。",
        "・白色のタイルは「パレットに色がついていないとき」に乗れる。",
        "・水色タイルに乗ると、ボックスんについている色を落とす。\n" +
            "・色のついたパレットに乗るとパレットから色を吸収する。",
        "・パレットに色を塗り、先へ進んでみよう。"
    };
    private readonly string[] EmptypaletteTRtext =
    {
        "・パレットの効果はマップ全体に適用される。" +
            "つまり、どこかに1つでも色が塗られたパレットがあると、" +
            "マップ全体の白色タイルに乗れなくなる。",
        "・逆も一緒で、どこかのパレットに色を塗っておけば、" +
            "その色のタイルにマップ全体で乗れるようになる。",
        "・一旦目の前のパレットに色を塗り、前のエリアのパレットから色を落として来よう。\n" +
            "その後、目の前のパレットの色を落とそう。"
    };
    private readonly string[] MeltpaletteTRtext =
    {
        "・マップには、上に数字がある溶けているパレットもある。\n" +
            "溶けているパレットは、色が塗られた後にカウントダウンが始まり、" +
            "0になると自動で色を落とす。",
        "・また、時々ある緑のタイルはチェックポイント。\n" +
            "「R」キーを押すと、最後に踏んだチェックポイントからリセットできる。",
        "・溶けているパレットに色を塗り、先に進もう。"
    };
    private InputSystem_Actions.PlayerActions playerActions;

    private void Start()
    {
        animator = GetComponent<Animator>();
        playerActions = InputManager.Instance.Actions.Player;
    }
    public IEnumerator MoveTutorial()
    {
        nowTR = true;
        TMPtext.text = "・WASDか矢印キーで移動\n・左SHIFTキー長押しでダッシュ";
        TMPtext.maxVisibleCharacters = TMPtext.text.Length;
        animator.SetBool("TutorialDialogShow", true);
        yield return new WaitForSeconds(6.0f);
        animator.SetBool("TutorialDialogShow", false);
        nowTR = false;
    }

    public IEnumerator PaletteTutorial()
    {
        nowTR = true;
        paletteTRBorder1.SetActive(true);
        yield return StartCoroutine(DefaultTutorial(paletteTRtext));
        isReadTR1 = true;
        paletteTRBorder1.SetActive(false);
        nowTR = false;
    }

    public IEnumerator EmptyPaletteTutorial()
    {
        nowTR = true;
        yield return StartCoroutine(DefaultTutorial(EmptypaletteTRtext));
        isReadTR2 = true;
        nowTR = false;
    }

    public IEnumerator MeltPaletteTutorial()
    {
        nowTR = true;
        paletteTRBorder2.SetActive(true);
        yield return StartCoroutine(DefaultTutorial(MeltpaletteTRtext));
        isReadTR3 = true;
        paletteTRBorder2.SetActive(false);
        nowTR = false;
    }

    private IEnumerator DefaultTutorial(string[] strings)
    {
        foreach (string mes in strings)
        {
            TMPtext.text = mes;
            TMPtext.maxVisibleCharacters = TMPtext.text.Length;
            animator.SetBool("TutorialDialogShow", true);
            yield return new WaitForSeconds(3.0f);
            Space.SetActive(true);
            yield return new WaitUntil(() => playerActions.ConversationNext.WasPressedThisFrame());
            Space.SetActive(false);
            animator.SetBool("TutorialDialogShow", false);
            yield return new WaitForSeconds(1.0f);
        }
    }
}
