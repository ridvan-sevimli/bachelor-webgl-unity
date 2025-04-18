using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;
using System.Collections.Generic;
using ObjectConnector;
using Avatar = ObjectConnector.Avatar;

namespace Controller
{

    public class GameController : MonoBehaviour
    {
        private Transform avatar;
        private Tilemap tilemap;
        private HashSet<Vector3Int> blockedCells;

        private Quaternion targetRotation;
        [SerializeField] private float rotationSpeed = 180f;

        private Vector3Int avatarCell;
        
        private Face currentFacing = Face.Front; // Default facing

        public void Initialize(Transform avatar, Tilemap tilemap, HashSet<Vector3Int> blockedCells)
        {
            this.avatar = avatar;
            this.tilemap = tilemap;
            this.blockedCells = blockedCells;
            this.avatarCell = tilemap.WorldToCell(avatar.position);
        }

        public void MoveAvatar(Move move)
        {
            if (avatar == null || tilemap == null)
            {
                Debug.LogWarning("GameController not initialized yet.");
                return;
            }

            Vector3Int directionVector = Vector3Int.zero;

            switch (move)
            {
                case Move.Up:
                    directionVector = Vector3Int.up;
                    currentFacing = Face.Back;
                    SetAvatarFacing(Face.Back);
                    break;

                case Move.Down:
                    directionVector = Vector3Int.down;
                    currentFacing = Face.Front;
                    SetAvatarFacing(Face.Front);
                    break;

                case Move.Left:
                    directionVector = Vector3Int.left;
                    currentFacing = Face.Left;
                    SetAvatarFacing(Face.Left);
                    break;

                case Move.Right:
                    directionVector = Vector3Int.right;
                    currentFacing = Face.Right;
                    SetAvatarFacing(Face.Right);
                    break;

                case Move.RotateRight:
                    RotateFacing(false);
                    return;

                case Move.RotateLeft:
                    RotateFacing(true);
                    return;

                case Move.Forward:
                    MoveRelative(true);
                    return;

                case Move.Backward:
                    MoveRelative(false);
                    return;

                default:
                    Debug.LogWarning($"Unknown direction command: '{move.ToStringValue()}'");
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

        private Vector3Int GetMoveVector(Face facing)
        {
            return facing switch
            {
                Face.Back => Vector3Int.up,
                Face.Right => Vector3Int.right,
                Face.Front => Vector3Int.down,
                Face.Left => Vector3Int.left,
                _ => Vector3Int.zero
            };
        }

        private Face Opposite(Face facing)
        {
            return (Face)(((int)facing + 2) % 4);
        }

        private void RotateFacing(bool clockwise)
        {
            currentFacing = clockwise
                ? (Face)(((int)currentFacing + 1) % 4)
                : (Face)(((int)currentFacing + 3) % 4);

            switch (currentFacing)
            {
                case Face.Back:
                    SetAvatarFacing(Face.Back);
                    break;
                case Face.Right:
                    SetAvatarFacing(Face.Right);
                    break;
                case Face.Front:
                    SetAvatarFacing(Face.Front);
                    break;
                case Face.Left:
                    SetAvatarFacing(Face.Left);
                    break;
            }
        }

        private void SetAvatarFacing(Face face)
        {
            Avatar avatarScript = avatar.GetComponent<Avatar>();
            if (avatarScript != null)
            {
                avatarScript.RenderFace(face);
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
}