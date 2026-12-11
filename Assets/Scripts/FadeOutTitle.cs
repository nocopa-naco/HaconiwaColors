using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeOutTitle : MonoBehaviour
{
    Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }
    public void FadeOut()
    {
        animator.SetBool("IsFadeOut", true);
    }

}
