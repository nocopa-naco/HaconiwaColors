using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Tutorials
{
    BOXnAndPalette,
    EmptyPalette,
    MeltPalette
};
public class Tutorial : MonoBehaviour
{
    public Tutorials Trs;
    public GameObject TRDialog;
    TutorialManager TM;
    void Start()
    {
        TM = TRDialog.GetComponent<TutorialManager>();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player") && !TutorialManager.isReadTR1 && !TM.nowTR && Trs == Tutorials.BOXnAndPalette)
        {
            StartCoroutine(TM.PaletteTutorial());
        }
        else if(other.gameObject.CompareTag("Player") && TutorialManager.isReadTR1 && !TutorialManager.isReadTR2 && !TM.nowTR && Trs == Tutorials.EmptyPalette)
        {
            StartCoroutine(TM.EmptyPaletteTutorial());
        }
        else if(other.gameObject.CompareTag("Player") && TutorialManager.isReadTR2 && !TutorialManager.isReadTR3 && !TM.nowTR && Trs == Tutorials.MeltPalette)
        {
            StartCoroutine(TM.MeltPaletteTutorial());
        }
    }
}
