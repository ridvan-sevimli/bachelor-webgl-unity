using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using Config;
using ObjectConnector;
using Avatar = ObjectConnector.Avatar;
using WebCalls;

namespace Controller
{

    public class GameController : MonoBehaviour
    {
        private Transform _avatar;
        private Tilemap _tilemap;
        private Vector3Int _avatarCell;
        private Quaternion _targetRotation;
        private Vector3Int _directionVector;
        private HashSet<Vector3Int> _blockedCells;
        private Face _currentFacing = GameConfig.Avatar.DefaultFacing;

        public void Initialize(Transform avatar, Tilemap tilemap, HashSet<Vector3Int> blockedCells)
        {
            this._avatar = avatar;
            this._tilemap = tilemap;
            this._blockedCells = blockedCells;
            this._avatarCell = tilemap.WorldToCell(avatar.position);
        }

        public void TeleportAvatar(Vector3Int targetCell)
        {
            if (_avatar == null || _tilemap == null)
            {
                Debug.LogWarning("GameController not initialized yet.");
                return;
            }
        
            _currentFacing = Face.Front;
            SetAvatarFacing(Face.Front);
            _avatarCell = targetCell;
            _avatar.position = _tilemap.GetCellCenterWorld(targetCell);
        }

        public void MoveAvatar(Move move)
        {
            if (_avatar == null || _tilemap == null)
            {
                Debug.LogWarning("GameController not initialized yet.");
                return;
            }


            switch (move)
            {
                case Move.Up:
                    _directionVector = Vector3Int.up;
                    _currentFacing = Face.Back;
                    SetAvatarFacing(Face.Back);
                    break;

                case Move.Down:
                    _directionVector = Vector3Int.down;
                    _currentFacing = Face.Front;
                    SetAvatarFacing(Face.Front);
                    break;

                case Move.Left:
                    _directionVector = Vector3Int.left;
                    _currentFacing = Face.Left;
                    SetAvatarFacing(Face.Left);
                    break;

                case Move.Right:
                    _directionVector = Vector3Int.right;
                    _currentFacing = Face.Right;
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

            Vector3Int targetCell = _avatarCell + _directionVector;

            if (_blockedCells != null && _blockedCells.Contains(targetCell))
            {
                Debug.Log($"Movement blocked at: {targetCell}");
                return;
            }

            _avatarCell = targetCell;
            _avatar.position = _tilemap.GetCellCenterWorld(targetCell);
        }

        private void MoveRelative(bool forward)
        {
            Vector3Int moveVector = GetMoveVector(forward ? _currentFacing : Opposite(_currentFacing));
            Vector3Int targetCell = _avatarCell + moveVector;

            if (_blockedCells != null && _blockedCells.Contains(targetCell))
            {
                Debug.Log($"Movement blocked at: {targetCell}");
                return;
            }

            _avatarCell = targetCell;
            _avatar.position = _tilemap.GetCellCenterWorld(targetCell);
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
            _currentFacing = clockwise
                ? (Face)(((int)_currentFacing + 1) % 4)
                : (Face)(((int)_currentFacing + 3) % 4);

            switch (_currentFacing)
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
            Avatar avatarScript = _avatar.GetComponent<Avatar>();
            if (avatarScript != null)
            {
                avatarScript.RenderFace(face);
            }
        }

        public bool IsCellInFrontBlocked()
        {
            if (_avatar == null || _tilemap == null)
            {
                Debug.LogWarning("GameController not initialized yet.");
                return false;
            }
        
            Vector3Int frontCell = _avatarCell + GetMoveVector(_currentFacing);
        
            return _blockedCells != null && _blockedCells.Contains(frontCell);
        }
    }
}