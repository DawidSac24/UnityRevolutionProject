using _Project.Scripts.Player.State;
using UnityEngine;

public class WalkingState : GroundedState
{
    protected override PhysicsParams StatePhysics => Config.walkParams;

    public WalkingState(PlayerMovementStateMachine playerMovement) : base(playerMovement)
    {
    }

    public override void Enter()
    {
    }

    public override void Exit()
    {
    }

    public override void LogicUpdate()
    {
        playerMovement.DashCharges.TickRecharge(Time.deltaTime);

        base.LogicUpdate();
    }

    public override void OnSlideInput()
    {
        playerMovement.ChangeState(playerMovement.SlidingState);
    }

    public override void OnDashInput()
    {
        if (!playerMovement.DashCharges.TryGroundDash()) return;

        playerMovement.ChangeState(playerMovement.DashingState);
    }
}