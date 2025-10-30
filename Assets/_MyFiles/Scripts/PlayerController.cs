using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public Vector2 move;
    public Vector2 look;

    float xRotation;
    float yRotation;

    [SerializeField] float moveSpeed = 0.0f;

    [SerializeField] GameObject mainCam;
    [SerializeField] Transform targetToFollow;

    CharacterController mCharacterController;
    Animator mAnimator;

    private void Awake()
    {
        mCharacterController = GetComponent<CharacterController>();
        mAnimator = GetComponent<Animator>();
    }

    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }

    public void OnLook(InputValue value)
    {
        look = value.Get<Vector2>();
    }

    private void Update()
    {
        float speed = 0;
        Vector3 inputDir = new Vector3(move.x, 0, move.y);

        float targetRot = 0;
        if (move != Vector2.zero)
        {
            speed = moveSpeed;
            targetRot = Quaternion.LookRotation(inputDir).eulerAngles.y + mainCam.transform.rotation.eulerAngles.y;
            Quaternion rotation = Quaternion.Euler(0, targetRot, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 20 * Time.deltaTime);
        }
        mAnimator.SetFloat("Speed", move.magnitude);
        Vector3 targetDir = Quaternion.Euler(0, targetRot, 0) * Vector3.forward;
        mCharacterController.Move(inputDir * speed * Time.deltaTime);
    }

    private void LateUpdate()
    {
        RotateCamera();
    }

    private void RotateCamera()
    {
        xRotation += look.x;
        yRotation += look.y;
        xRotation = Math.Clamp(xRotation, -30, 70);
        Quaternion rotation = Quaternion.Euler(xRotation, yRotation, 0);
        targetToFollow.rotation = rotation;
    }
}
