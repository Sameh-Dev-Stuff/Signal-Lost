using System;
using UnityEngine;
using NaughtyAttributes;
using UnityEngine.Serialization;

public class PlayerAnimation : MonoBehaviour
{
    [Header("Elements")]
    [SerializeField, Required] private Animator animator;
    [SerializeField, Required] private PlayerAttack playerAttack;
    private InputManager _inputs;

    
    [Header("Animation Parameters")]
    [SerializeField, AnimatorParam("animator")]
    private int fireMode;
    
    [SerializeField, AnimatorParam("animator")]
    private int xInput;

    [SerializeField, AnimatorParam("animator")]
    private int yInput;
    
    [SerializeField, AnimatorParam("animator")]
    private int isRunning;
    
    [SerializeField, AnimatorParam("animator")]
    private int isShooting;
    
    [SerializeField, AnimatorParam("animator")]
    private int isReloading;

    private void Start()
    {
        _inputs = InputManager.Instance;
    }

    private void Update()
    {
        Animation();
    }

    private void Animation()
    {
        Vector2 moveInput = _inputs.MoveInput();

        Vector3 worldMove = new Vector3(moveInput.x, 0f, moveInput.y);

        Vector3 localMove = transform.InverseTransformDirection(worldMove);
        
        animator.SetFloat(fireMode, playerAttack.CurrentFireMode());
        
        animator.SetFloat(xInput, localMove.x);
        
        animator.SetFloat(yInput, localMove.z);
        
        animator.SetBool(isRunning, _inputs.SprintInput());
        
        animator.SetBool(isShooting, _inputs.AttackInputIsPressed() && playerAttack.HasAmmo());
        
        animator.SetBool(isReloading, playerAttack.IsReloading());
    }
}