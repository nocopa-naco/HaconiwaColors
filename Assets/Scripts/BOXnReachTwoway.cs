using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BOXnReachTwoway : MonoBehaviour
{
    [SerializeField] MovieManager MM;
    [SerializeField] IsMovie UIM_ismov;
    static bool istalk = false;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !istalk)
        {
            istalk = true;
            UIM_ismov.isMovie = true;
            MM.Twoway();
        }
    }
}
