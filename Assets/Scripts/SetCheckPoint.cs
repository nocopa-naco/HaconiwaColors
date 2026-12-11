using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetCheckPoint : MonoBehaviour
{
    private GameManager GM;
    AudioSource AS;
    private Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        GM = GameObject.FindGameObjectWithTag("GM").GetComponent<GameManager>();
        AS = GetComponent<AudioSource>();
        animator = GameObject.FindGameObjectWithTag("Save").GetComponent <Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Save());
        }
    }

    private IEnumerator Save()
    {
        GM.CheckPointPos = transform.position;
        AS.Play();
        animator.SetBool("SaveTextShow", true);
        yield return new WaitForSeconds(3.0f);
        animator.SetBool("SaveTextShow", false);
    }
}
