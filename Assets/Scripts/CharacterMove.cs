using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMove : MonoBehaviour
{
    Vector2 targetPos;
    Vector2 beforePos;
    Vector3 velocity;
    public bool isMoving;
    public bool isMelting = false;
    bool isCollision = false;
    float smoothtime;
    PaletteTouch paletteTouch;
    public GameObject UIManager;
    IsMovie ismovie;
    private InputSystem_Actions.PlayerActions playerActions;

    // Start is called before the first frame update
    void Start()
    {
        paletteTouch = GetComponent<PaletteTouch>();
        ismovie = UIManager.GetComponent<IsMovie>();
        playerActions = InputManager.Instance.Actions.Player;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isMoving && !paletteTouch.isAnimation && !ismovie.isMovie)
        {
            Vector2 moveValue = playerActions.Move.ReadValue<Vector2>();

            if (moveValue != Vector2.zero)
            {
                Vector3 Angle = transform.eulerAngles;
                targetPos = transform.position;
                beforePos = transform.position;
                velocity = Vector3.zero;
                if (Math.Abs(moveValue.x) < Math.Abs(moveValue.y))
                {
                    moveValue.x = 0;
                }
                else
                {
                    moveValue.y = 0;
                }
                targetPos += moveValue;
                if (moveValue.x > 0)
                {
                    Angle.z = 90.0f;
                }
                else if (moveValue.x < 0)
                {
                    Angle.z = -90.0f;
                }
                if (moveValue.y > 0)
                {
                    Angle.z = 180.0f;
                }
                else if (moveValue.y < 0)
                {
                    Angle.z = 0.0f;
                }
                transform.rotation = Quaternion.Euler(Angle.x, Angle.y, Angle.z);
                StartCoroutine(Move(targetPos));
            }
        }
    }

    IEnumerator Move(Vector3 targetPos)
    {
        isMelting = true;
        isMoving = true;
        while ((targetPos - transform.position).sqrMagnitude > 0.001f && isCollision == false)
        {
            if (playerActions.Sprint.IsPressed()) smoothtime = 0.05f;
            else smoothtime = 0.1f;
            transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref velocity, smoothtime);
            yield return null;
        }
        if (!isCollision)
        {
            transform.position = targetPos;
            isMelting = false;
            yield return new WaitForSeconds(Time.deltaTime);
        }
        else transform.position = beforePos;
        isMoving = false;
        isCollision = false;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        isCollision = true;
    }
}