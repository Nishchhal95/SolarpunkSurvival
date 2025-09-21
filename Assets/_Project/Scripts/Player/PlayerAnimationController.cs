using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private PlayerController playerController;
    
    private static readonly int Jump = Animator.StringToHash("Jump");
    private static readonly int Grounded = Animator.StringToHash("Grounded");
    private static readonly int Speed = Animator.StringToHash("Speed");
    private static readonly int MotionSpeed = Animator.StringToHash("MotionSpeed");

    private void Update()
    {
        playerAnimator.SetBool(Jump, playerController.ProcessJump);
        playerAnimator.SetBool(Grounded, playerController.IsGrounded);
        playerAnimator.SetFloat(Speed, playerController.Movement.magnitude);
        playerAnimator.SetFloat(MotionSpeed, playerController.MoveInput.magnitude);
    }
}
