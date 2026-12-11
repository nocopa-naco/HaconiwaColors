using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Vector3 CheckPointPos;
    static bool isFirstSet = false;
    private void Start()
    {
        if (!isFirstSet)
        {
            CheckPointPos = new Vector3(-6.5f, 0.5f, 0);
            isFirstSet = true;
        }
    }
}
