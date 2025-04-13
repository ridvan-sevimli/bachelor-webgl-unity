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

    private enum Facing { Up, Right, Down, Left }
    private Facing currentFacing = Facing.Down; // Default facing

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

        Vector3Int directionVector = Vector3Int.zero;

        switch (direction.ToLower())
        {
            case "up":
                directionVector = Vector3Int.up;
                currentFacing = Facing.Up;
                SetAvatarFacing("back");
                break;

            case "down":
                directionVector = Vector3Int.down;
                currentFacing = Facing.Down;
                SetAvatarFacing("front");
                break;

            case "left":
                directionVector = Vector3Int.left;
                currentFacing = Facing.Left;
                SetAvatarFacing("left");
                break;

            case "right":
                directionVector = Vector3Int.right;
                currentFacing = Facing.Right;
                SetAvatarFacing("right");
                break;

            case "rotate_right":
                RotateFacing(false);
                return;

            case "rotate_left":
                RotateFacing(true);
                return;

            case "forward":
                MoveRelative(true);
                return;

            case "backward":
                MoveRelative(false);
                return;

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

    private void MoveRelative(bool forward)
    {
        Vector3Int moveVector = GetMoveVector(forward ? currentFacing : Opposite(currentFacing));
        Vector3Int targetCell = avatarCell + moveVector;

        if (blockedCells != null && blockedCells.Contains(targetCell))
        {
            Debug.Log($"Movement blocked at: {targetCell}");
            return;
        }

        avatarCell = targetCell;
        avatar.position = tilemap.GetCellCenterWorld(targetCell);
    }

    private Vector3Int GetMoveVector(Facing facing)
    {
        return facing switch
        {
            Facing.Up => Vector3Int.up,
            Facing.Right => Vector3Int.right,
            Facing.Down => Vector3Int.down,
            Facing.Left => Vector3Int.left,
            _ => Vector3Int.zero
        };
    }

    private Facing Opposite(Facing facing)
    {
        return (Facing)(((int)facing + 2) % 4);
    }

    private void RotateFacing(bool clockwise)
    {
        currentFacing = clockwise
            ? (Facing)(((int)currentFacing + 1) % 4)
            : (Facing)(((int)currentFacing + 3) % 4);

        switch (currentFacing)
        {
            case Facing.Up:
                SetAvatarFacing("back");
                break;
            case Facing.Right:
                SetAvatarFacing("right");
                break;
            case Facing.Down:
                SetAvatarFacing("front");
                break;
            case Facing.Left:
                SetAvatarFacing("left");
                break;
        }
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