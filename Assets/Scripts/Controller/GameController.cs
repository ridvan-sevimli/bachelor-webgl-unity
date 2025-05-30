using System;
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
        
        public Vector3Int AvatarCell => _avatarCell;
        public Face CurrentFacing => _currentFacing;
        
        private Simulator simulator;
        
        public void Initialize(Transform avatar, Tilemap tilemap, HashSet<Vector3Int> blockedCells)
        {
            _avatar = avatar;
            _tilemap = tilemap;
            _blockedCells = blockedCells;
            _avatarCell = tilemap.WorldToCell(avatar.position);
        }
        
        public void InitializeSimulation()
        {
            simulator = new Simulator
            {
                Cell = AvatarCell,
                Facing = CurrentFacing
            };
            simulator.AddStep();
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
                case Move.RotateRight:
                    RotateCounterClockwise();
                    return;

                case Move.RotateLeft:
                    RotateClockwise();
                    return;

                case Move.Forward:
                    MoveForward();
                    return;

                case Move.Backward:
                    MoveBackward();
                    return;
                
                default:
                    Debug.LogWarning($"Unknown direction command: '{move.ToStringValue()}'");
                    return;
            }
        }
        
        private void MoveForward()
        {
            Vector3Int next = simulator.Cell + GetMoveVector(simulator.Facing);
            if (!IsBlocked(next))
            {
                simulator.Cell = next;
                simulator.AddStep();
            }
            else
            {
                Debug.Log("Blocked: Cannot move forward.");
            }
        }

        private void MoveBackward()
        {
            Vector3Int next = simulator.Cell - GetMoveVector(simulator.Facing);
            if (!IsBlocked(next))
            {
                simulator.Cell = next;
                simulator.AddStep();
            }
            else
            {
                Debug.Log("Blocked: Cannot move backward.");
            }
        }
        
        private void RotateClockwise()
        {
            simulator.Facing = RotateFacing(simulator.Facing, true);
            simulator.AddStep();
        }
        
        private void RotateCounterClockwise()
        {
            simulator.Facing = RotateFacing(simulator.Facing, false);
            simulator.AddStep();
        }
        
        private bool IsBlocked(Vector3Int cell)
        {
            return _blockedCells.Contains(cell);
        }
        
        public System.Collections.IEnumerator PlaySimulation(List<(Vector3Int, Face)> path)
        {
            foreach (var (cell, face) in path)
            {
                TeleportAvatar(cell);
                SetAvatarFacing(face);
                yield return new WaitForSeconds(0.5f);
            }
        }
        
        public bool istWegFrei()
        {
            if (simulator == null) return false;

            Vector3Int next = simulator.Cell + GetMoveVector(simulator.Facing);
            return !IsBlocked(next);
        }

        public List<(Vector3Int, Face)> GetSimulationPath()
        {
            return simulator.Path;
        }

        public Vector3Int GetMoveVector(Face facing, bool forward = true)
        {
            Vector3Int vector = facing switch
            {
                Face.Front => Vector3Int.down,
                Face.Right => Vector3Int.right,
                Face.Back => Vector3Int.up,
                Face.Left => Vector3Int.left,
                _ => Vector3Int.zero
            };
            return forward ? vector : -vector;
        }
        
        public Face RotateFacing(Face current, bool clockwise)
        {
            // Define counter-clockwise rotation order: Front → Left → Back → Right
            Face[] directions = { Face.Front, Face.Left, Face.Back, Face.Right };
            int currentIndex = Array.IndexOf(directions,current);

            // To rotate right (which is counter-clockwise in your case), move forward in the array
            int newIndex = (currentIndex + (clockwise ? 1 : -1) + directions.Length) % directions.Length;
            return directions[newIndex];
        }

        public void SetAvatarFacing(Face face)
        {
            Avatar avatarScript = _avatar.GetComponent<Avatar>();
            if (avatarScript != null)
            {
                avatarScript.RenderFace(face);
                _currentFacing = face;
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