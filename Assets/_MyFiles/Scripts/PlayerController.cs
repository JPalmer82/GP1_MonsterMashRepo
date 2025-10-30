using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public Vector2 move;
    public Vector2 look;

    public OnButtonInput attack;

    float xRotation;
    float yRotation;

    [SerializeField] float moveSpeed = 0.0f;
    [SerializeField] float mAnimatorMoveSpeedLerpRate = 20.0f;
    public float animationMoveSpeed = 0.0f;

    [SerializeField] public Transform mLightAttackPos;
    [SerializeField] public float mLightAttackRange = 1.0f;
    [SerializeField] public bool canAttack;

    [SerializeField] GameObject mainCam;
    [SerializeField] Transform targetToFollow;

    CharacterController mCharacterController;
    Animator mAnimator;

    private void Awake()
    {
        mCharacterController = GetComponent<CharacterController>();
        mAnimator = GetComponent<Animator>();
        canAttack = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }

    public void OnLook(InputValue value)
    {
        look = value.Get<Vector2>();
    }

    public void OnAttack(InputValue value)
    {
        AttackStarted();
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
        animationMoveSpeed = Mathf.Lerp(animationMoveSpeed, move.magnitude, mAnimatorMoveSpeedLerpRate * Time.deltaTime);
        mAnimator.SetFloat("Speed", animationMoveSpeed);
        Vector3 targetDir = Quaternion.Euler(0, targetRot, 0) * Vector3.forward;
        mCharacterController.Move(targetDir * speed + Vector3.down * Time.deltaTime * Physics.gravity.magnitude);
    }

    private void AttackStarted()
    {
        //Play Animation
        mAnimator.SetTrigger("Attack");
        //Animation will run a function
        LightAttackProcessed();
    }

    private void LightAttackProcessed()
    {
        canAttack = false;
        Collider[] colliders = Physics.OverlapSphere(mLightAttackPos.position, mLightAttackRange);

        foreach (Collider collider in colliders)
        {
            if (collider.TryGetComponent<Building>(out var building))
            {
                building.HitBuilding(20.0f);
            }
        }

        LightAttackReset();
    }

    public void LightAttackReset()
    {
        canAttack = true;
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

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(mLightAttackPos.position, mLightAttackRange);
    }
}
