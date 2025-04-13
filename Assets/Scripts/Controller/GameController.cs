using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;
using System.Collections.Generic;

public class GameController : MonoBehaviour
{
    private Transform avatar;
    private Tilemap tilemap;
    private HashSet<Vector3Int> blockedCells;

    private Quaternion targetRotation;
    [SerializeField] private float rotationSpeed = 180f;

    private Vector3Int avatarCell;

    public void Initialize(Transform avatar, Tilemap tilemap, HashSet<Vector3Int> blockedCells)
    {
        this.avatar = avatar;
        this.tilemap = tilemap;
        this.blockedCells = blockedCells;
        this.avatarCell = tilemap.WorldToCell(avatar.position);
    }

    public void MoveAvatar(string direction)
    {
        if (avatar == null || tilemap == null)
        {
            Debug.LogWarning("GameController not initialized yet.");
            return;
        }

        Vector3Int directionVector;

        switch (direction.ToLower())
        {
            case "up": directionVector = Vector3Int.up; SetAvatarFacing("back"); break;
            case "down": directionVector = Vector3Int.down; SetAvatarFacing("front"); break;
            case "left": directionVector = Vector3Int.left; SetAvatarFacing("left"); break;
            case "right": directionVector = Vector3Int.right; SetAvatarFacing("right"); break;
            default:
                Debug.LogWarning($"Unknown direction command: '{direction}'");
                return;
        }

        Vector3Int targetCell = avatarCell + directionVector;

        if (blockedCells != null && blockedCells.Contains(targetCell))
        {
            Debug.Log($"Movement blocked at: {targetCell}");
            return;
        }

        avatarCell = targetCell;
        avatar.position = tilemap.GetCellCenterWorld(targetCell);
    }
    
    private void SetAvatarFacing(string direction)
    {
        Avatar avatarScript = avatar.GetComponent<Avatar>();
        if (avatarScript != null)
        {
            avatarScript.Face(direction);
        }
    }

    private void SetAvatarRotation(float zDegrees)
    {
        targetRotation = Quaternion.Euler(0, 0, zDegrees);
        StopAllCoroutines();
        StartCoroutine(SmoothRotate());
    }

    private void RotateAvatar(float deltaDegrees)
    {
        targetRotation = Quaternion.Euler(0, 0, avatar.rotation.eulerAngles.z + deltaDegrees);
        StopAllCoroutines();
        StartCoroutine(SmoothRotate());
    }

    private IEnumerator SmoothRotate()
    {
        while (Quaternion.Angle(avatar.rotation, targetRotation) > 0.01f)
        {
            avatar.rotation = Quaternion.RotateTowards(
                avatar.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
            yield return null;
        }

        avatar.rotation = targetRotation;
    }
}