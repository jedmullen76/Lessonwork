using System;
using UnityEngine;

public class SystemCamera : MonoBehaviour
{
    private bool isOrbiting = false;
    private float currentOrbitAngle = 0f;
    public enum CameraState { FPV, TPV, Far, Fixed }

    public CameraState currentState = CameraState.TPV;
    public void OnSwitchCamera1() { currentState = CameraState.FPV; }
    public void OnSwitchCamera2() { currentState = CameraState.TPV; }
    public void OnSwitchCamera3() { currentState = CameraState.Far; }
    public void OnSwitchCamera4() { currentState = CameraState.Fixed; }

    [Header("Targets")]
    public Transform playerTarget;
    public Transform headTarget; // An empty GameObject on the character's head
    public Transform fixedCameraNode; // A static point in the level

    [Header("Settings")]
    public Vector3 tpvOffset = new Vector3(0, 2, -4);
    public float positionLerpSpeed = 5f;
    public float rotationSlerpSpeed = 8f;
    public Vector3 farOffset = new Vector3(0, 10, -15);

    void LateUpdate()
    {
        // Safety check
        if (playerTarget == null) return;

        // Route logic based on current state
        switch (currentState)
        {
            case CameraState.FPV:
                RunFPVLogic();
                break;
            case CameraState.TPV:
                RunTPVLogic();
                break;
            case CameraState.Far:
                RunFarLogic();
                break;
            case CameraState.Fixed:
                RunFixedLogic();
                break;
        }
    }
    void RunFPVLogic()
    {
        if (headTarget == null) return;
        // FPV requires zero lag. Hard snap directly to the target node.
        transform.position = headTarget.position;
        transform.rotation = headTarget.rotation;
    }

    void RunTPVLogic()
    {
        // Calculate desired position relative to player's rotation (behind them)
        Vector3 desiredPos = playerTarget.position + playerTarget.TransformDirection(tpvOffset);

        // Lerp Position
        transform.position = Vector3.Lerp(transform.position, desiredPos, positionLerpSpeed * Time.deltaTime);

        // Slerp Rotation to match player's facing direction
        transform.rotation = Quaternion.Slerp(transform.rotation, playerTarget.rotation, rotationSlerpSpeed * Time.deltaTime);
    }

    void RunFarLogic()
    {
        // Absolute offset (world space), not local to player rotation
        Vector3 desiredPos = playerTarget.position + farOffset;

        // Lerp Position slowly (gives a drone-following feel)
        transform.position = Vector3.Lerp(transform.position, desiredPos, (positionLerpSpeed * 0.5f) * Time.deltaTime);

        // Pivot instantly to look at the player
        transform.LookAt(playerTarget);
    }

    void RunFixedLogic()
    {
        if (fixedCameraNode == null) return;

        // Stay exactly at the fixed node position (e.g., corner of a hallway)
        transform.position = fixedCameraNode.position;

        // Track the player as they run around
        transform.LookAt(playerTarget);
    }

    
}
