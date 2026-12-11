using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class CameraEnd : MonoBehaviour
{
    Camera cam;
    float currentAngle = 60;
    readonly float smooth = 1.0f;
    float xVelocity = 0.0f;
    // Start is called before the first frame update
    void Start()
    {
        cam = Camera.main;
        cam.transform.rotation = Quaternion.Euler(60, 0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        currentAngle = Mathf.SmoothDampAngle(currentAngle, 0, ref xVelocity, smooth);
        cam.transform.rotation = Quaternion.Euler(currentAngle, 0, 0);
    }
}
