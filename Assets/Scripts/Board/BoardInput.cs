using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DreamCase
{
    /// <summary>Turns a mouse click or touch into "this cell was tapped". Works with the new Input System.</summary>
    public class BoardInput : MonoBehaviour
    {
        [SerializeField] private Camera worldCamera;
        [SerializeField] private Board board;

        public event Action<Vector2Int> CellTapped;

        private void Update()
        {
            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame) return;

            Vector2 screenPosition = pointer.position.ReadValue();
            Vector3 worldPosition = worldCamera.ScreenToWorldPoint(screenPosition);
            if (board.WorldToCell(worldPosition, out Vector2Int cell))
            {
                CellTapped?.Invoke(cell);
            }
        }
    }
}
