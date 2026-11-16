using System.Collections.Generic;
using UnityEngine;

namespace DreamCase
{
    /// <summary>
    /// Owns the grid: which item sits in which cell, and the conversion between
    /// cell coordinates and positions. It holds no game rules.
    /// Cell (0,0) is the bottom-left corner, matching the level file order.
    /// </summary>
    public class Board : MonoBehaviour
    {
        public const float CellSize = 1.08f;

        public static readonly Vector2Int[] Directions =
        {
            Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left
        };

        [SerializeField] private Transform itemsRoot;

        private BoardItem[,] cells;

        public int Width { get; private set; }
        public int Height { get; private set; }
        public Transform ItemsRoot => itemsRoot;
        public Vector2 WorldSize => new Vector2(Width * CellSize, Height * CellSize);

        public void Initialize(int width, int height)
        {
            Width = width;
            Height = height;
            cells = new BoardItem[width, height];
        }

        public bool InBounds(Vector2Int cell)
        {
            return cell.x >= 0 && cell.x < Width && cell.y >= 0 && cell.y < Height;
        }

        /// <summary>Returns the item at a cell, or null when the cell is empty or outside the grid.</summary>
        public BoardItem GetItem(Vector2Int cell)
        {
            return InBounds(cell) ? cells[cell.x, cell.y] : null;
        }

        public BoardItem GetItem(int x, int y) => GetItem(new Vector2Int(x, y));

        /// <summary>Writes the item into every cell of its footprint. Optionally moves it there instantly.</summary>
        public void Place(BoardItem item, Vector2Int cell, bool snap = true)
        {
            for (int dx = 0; dx < item.Size.x; dx++)
            {
                for (int dy = 0; dy < item.Size.y; dy++)
                {
                    cells[cell.x + dx, cell.y + dy] = item;
                }
            }

            item.SetCell(cell);
            if (snap) item.SnapToCell();
        }

        public void Remove(BoardItem item)
        {
            for (int dx = 0; dx < item.Size.x; dx++)
            {
                for (int dy = 0; dy < item.Size.y; dy++)
                {
                    var cell = new Vector2Int(item.Cell.x + dx, item.Cell.y + dy);
                    if (InBounds(cell) && cells[cell.x, cell.y] == item)
                    {
                        cells[cell.x, cell.y] = null;
                    }
                }
            }
        }

        /// <summary>Changes the item's logical cell without moving its transform, so a fall can be animated.</summary>
        public void Move(BoardItem item, Vector2Int cell)
        {
            Remove(item);
            Place(item, cell, false);
        }

        /// <summary>Local position of the centre of a cell.</summary>
        public Vector3 CellToLocal(Vector2Int cell)
        {
            float x = (cell.x - (Width - 1) * 0.5f) * CellSize;
            float y = (cell.y - (Height - 1) * 0.5f) * CellSize;
            return new Vector3(x, y, 0f);
        }

        /// <summary>Local position of the centre of an item footprint that starts at the given cell.</summary>
        public Vector3 FootprintCenter(Vector2Int cell, Vector2Int size)
        {
            Vector3 origin = CellToLocal(cell);
            return origin + new Vector3((size.x - 1) * CellSize * 0.5f, (size.y - 1) * CellSize * 0.5f, 0f);
        }

        public Vector3 CellToWorld(Vector2Int cell) => itemsRoot.TransformPoint(CellToLocal(cell));

        public bool WorldToCell(Vector3 world, out Vector2Int cell)
        {
            Vector3 local = itemsRoot.InverseTransformPoint(world);
            int x = Mathf.FloorToInt(local.x / CellSize + Width * 0.5f);
            int y = Mathf.FloorToInt(local.y / CellSize + Height * 0.5f);
            cell = new Vector2Int(x, y);
            return InBounds(cell);
        }

        /// <summary>Every item on the board exactly once, including items that cover several cells.</summary>
        public IEnumerable<BoardItem> AllItems()
        {
            var seen = new HashSet<BoardItem>();
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    var item = cells[x, y];
                    if (item != null && seen.Add(item)) yield return item;
                }
            }
        }
    }
}
