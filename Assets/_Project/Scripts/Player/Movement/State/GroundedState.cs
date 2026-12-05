using _Project.Scripts.Player.State;

public abstract class GroundedState : ContinuousState
{
    protected GroundedState(PlayerMovementStateMachine playerMovement) : base(playerMovement)
    {
    }

    public override void LogicUpdate()
    {
        if (!IsGrounded())
        {
            playerMovement.ChangeState(playerMovement.AirborneState);
        }
    }


    public override void OnJumpInput()
    {
        playerMovement.ChangeState(playerMovement.AirborneState);
    }
}