using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ButtonDelete : MonoBehaviour
{
    private TMP_Text Text;

    private void Start()
    {
        Text = GetComponent<TMP_Text>();
    }
    public void Delete()
    {
        Text.color = Color.clear;
    }
}
