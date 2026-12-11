using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Reset : MonoBehaviour
{
    [SerializeField] GameManager GM;
    [SerializeField] IsMovie UIM_ismovie;
    [SerializeField] TutorialManager TM;
    private GameObject BOXn;
    private Vector3 RespornPos;
    private AudioSource audiosource;
    private bool isDelayed;

    private InputSystem_Actions.PlayerActions playerActions;
    // Start is called before the first frame update
    void Start()
    {
        playerActions = InputManager.Instance.Actions.Player;
        isDelayed = false;
        StartCoroutine(Delay());
    }

    // Update is called once per frame
    void Update()
    {
        if (playerActions.Reset.WasPressedThisFrame() && !UIM_ismovie.isMovie && !TM.nowTR && isDelayed)
        {
            RespornPos = GM.CheckPointPos;
            SceneManager.sceneLoaded += GameSceneLoaded;
            SceneManager.LoadScene("Worldhub");
        }
    }

    void GameSceneLoaded(Scene next, LoadSceneMode mode)
    {
        GM = GameObject.FindGameObjectWithTag("GM").GetComponent<GameManager>();
        BOXn = GameObject.FindGameObjectWithTag("Player");
        audiosource = Camera.main.GetComponent<AudioSource>();
        GM.CheckPointPos = RespornPos;
        BOXn.transform.position = GM.CheckPointPos;
        audiosource.Play();
        SceneManager.sceneLoaded -= GameSceneLoaded;
    }

    IEnumerator Delay()
    {
        yield return new WaitForSeconds(2.0f);
        isDelayed = true;
    }
}
