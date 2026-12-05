using _Project.Scripts.Player.State;
using UnityEngine;

public class DashingState : PlayerState
{
    public DashingState(PlayerMovementStateMachine sm) : base(sm)
    {
    }

    public override void Enter()
    {
        Dash();
        playerMovement.ChangeState(playerMovement.LastState);
    }

    public override void Exit()
    {
    }

    public override void LogicUpdate()
    {
    }

    public override void PhysicsUpdate()
    {
    }

    private void Dash()
    {
        Vector3 dashDir = GetMovementDirection();
        if (dashDir == Vector3.zero)
        {
            dashDir = playerMovement.transform.forward;
        }

        ApplyImpulse(dashDir * Config.dashForce);
    }
}