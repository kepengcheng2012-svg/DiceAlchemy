using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DiceAlchemy.Core;

namespace DiceAlchemy.UI
{
    /// <summary>
    /// 骰子可视化 —— 5个骰子，支持点击选中/锁定状态
    /// </summary>
    public class DiceDisplay : MonoBehaviour
    {
        [Header("骰子预制体")]
        public GameObject diePrefab;
        public Transform diceContainer;

        DieSlot[] slots;
        DiceManager dm;
        public int SelectedIndex { get; private set; } = -1;
        public bool HasSelected => SelectedIndex >= 0;

        void Start()
        {
            slots = new DieSlot[DiceManager.DefaultDiceCount];
            for (int i = 0; i < DiceManager.DefaultDiceCount; i++)
            {
                var go = Instantiate(diePrefab, diceContainer);
                slots[i] = go.GetComponent<DieSlot>();
                if (slots[i] == null) slots[i] = go.AddComponent<DieSlot>();
                int idx = i;
                slots[i].button.onClick.AddListener(() => OnDieClick(idx));
                slots[i].gameObject.SetActive(false);
            }
        }

        public void Refresh(DiceManager diceMgr)
        {
            dm = diceMgr;
            SelectedIndex = -1;
            int count = dm.Dice.Count;
            for (int i = 0; i < slots.Length; i++)
            {
                bool active = i < count;
                slots[i].gameObject.SetActive(active);
                if (!active) continue;

                slots[i].SetValue(dm.Dice[i]);
                slots[i].SetLocked(dm.Locked[i]);
                slots[i].SetSelected(dm.Selected[i]);
                slots[i].SetInteractable(true);
            }
        }

        void OnDieClick(int index)
        {
            if (dm == null || index >= dm.Dice.Count) return;
            dm.ToggleSelect(index);
            SelectedIndex = dm.Selected[index] ? index : -1;
            slots[index].SetSelected(dm.Selected[index]);
        }

        public void ClearSelection()
        {
            SelectedIndex = -1;
            dm?.ClearSelection();
            if (slots != null)
                foreach (var s in slots)
                    if (s != null && s.gameObject.activeSelf) s.SetSelected(false);
        }

        public void SetInteractable(bool val)
        {
            if (slots != null)
                foreach (var s in slots)
                    if (s != null) s.SetInteractable(val);
        }
    }

    /// <summary>
    /// 单个骰子槽位
    /// </summary>
    public class DieSlot : MonoBehaviour
    {
        public TMP_Text valueText;
        public GameObject lockedIcon;
        public GameObject selectedBorder;
        public Image bg;
        public Button button;

        public Color normalBg = Color.white;
        public Color selectedBg = Color.yellow;
        public Color lockedBg = new Color(0.6f, 0.6f, 0.6f);

        public void SetValue(int v) { valueText.text = v.ToString(); }
        public void SetLocked(bool b) { lockedIcon?.SetActive(b); if (b && bg) bg.color = lockedBg; }
        public void SetSelected(bool b) { selectedBorder?.SetActive(b); if (!b && bg && !(lockedIcon != null && lockedIcon.activeSelf)) bg.color = normalBg; else if (b && bg) bg.color = selectedBg; }
        public void SetInteractable(bool b) { button.interactable = b; }
    }
}
