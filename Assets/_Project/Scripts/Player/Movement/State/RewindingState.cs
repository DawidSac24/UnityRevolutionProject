using System.Collections.Generic;
using _Project.Scripts.Player.State;
using UnityEngine;

public class RewindingState : PlayerState
{
    private readonly List<GameObject> _ghosts = new();
    private int _framesSinceLastGhost;
    private float _nextRewindTime;

    public bool CanRewind() => Time.time >= _nextRewindTime;

    public RewindingState(PlayerMovementStateMachine sm) : base(sm)
    {
    }

    public override void Enter()
    {
        playerMovement.RevolutionController.IsRecording = false;
        playerMovement.Rb.isKinematic = true;
        _framesSinceLastGhost = playerMovement.RevolutionController.GhostSpawnRate;
        playerMovement.GameLoopManager.ReverseTimer();
    }

    public override void Exit()
    {
        playerMovement.Rb.isKinematic = false;
        playerMovement.Rb.linearVelocity = Vector3.zero;
        playerMovement.Rb.angularVelocity = Vector3.zero;

        playerMovement.RevolutionController.Clear();
        playerMovement.RevolutionController.IsRecording = true;

        _nextRewindTime = Time.time + playerMovement.RevolutionController.RewindCooldown;

        DestroyAllGhosts();
        playerMovement.GameLoopManager.ReverseTimer();
    }

    public override void LogicUpdate()
    {
    }

    public override void PhysicsUpdate()
    {
        RevolutionController recorder = playerMovement.RevolutionController;

        if (!recorder.TryPopRewindPoint(out RecordedPoint point))
        {
            // Rewind finished -> hand control back to movement
            playerMovement.ChangeState(playerMovement.AirborneState);
            return;
        }

        playerMovement.Rb.MovePosition(point.Position);
        if (recorder.EnableRewindCameraOverwrite)
        {
            playerMovement.Rb.MoveRotation(point.Rotation);
        }

        HandleGhostSpawn(recorder);
    }

    private void HandleGhostSpawn(RevolutionController recorder)
    {
        if (!recorder.EnableGhostEffect || recorder.GhostPrefab == null) return;

        if (_ghosts.Count >= recorder.GhostSpawnCount)
        {
            Object.Destroy(_ghosts[0]);
            _ghosts.RemoveAt(0);
        }

        if (_framesSinceLastGhost >= recorder.GhostSpawnRate)
        {
            Vector3 spawnPosition = new Vector3(
                playerMovement.Rb.position.x,
                playerMovement.Rb.position.y + recorder.GhostSpawnYOffset,
                playerMovement.Rb.position.z
            );

            _ghosts.Add(Object.Instantiate(recorder.GhostPrefab, spawnPosition, playerMovement.transform.rotation));
            _framesSinceLastGhost = 0;
        }

        _framesSinceLastGhost++;
    }

    private void DestroyAllGhosts()
    {
        foreach (GameObject ghost in _ghosts)
        {
            if (ghost != null) Object.Destroy(ghost);
        }

        _ghosts.Clear();
    }
}