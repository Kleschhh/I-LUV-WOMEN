using System;
using UnityEngine;
using UnityEngine.UI;

namespace Hackathon.Menu
{
    public sealed class LevelSelection : MonoBehaviour
    {
        [SerializeField] LevelCatalog catalog;
        [SerializeField] GridLayoutGroup grid;
        LevelCell[] cells;

        public Button Initialize(Action<int> start)
        {
            // GridLayoutGroup fills rows from the upper left in sibling order.
            cells = grid.GetComponentsInChildren<LevelCell>(true);
            for (int i = 0; i < cells.Length; i++)
            {
                int index = i;
                cells[i].Button.onClick.AddListener(() => start(index));
            }
            return cells[0].Button;
        }

        public void Refresh()
        {
            for (int i = 0; i < cells.Length; i++) cells[i].Show(i, catalog);
        }

        public bool TrySelect(int index)
        {
            if (!LevelProgress.TrySelect(catalog, index)) return false;
            foreach (var cell in cells) cell.Button.interactable = false;
            return true;
        }
    }
}
