using System;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Data;
using TGL.ServiceLocator;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TGL.RPG.Items.InventorySystem.Samples
{
    // PlayerSlotMagicUI : PlayerSlotUI<MagicSlotData, So_InventoryMagicData>
    public abstract class PlayerSlotUI<T> : MonoBehaviour where T : IInventorySlotInfo
    {
        [SerializeField] protected Image slotIcon;
        [SerializeField] protected TMP_Text slotName;
        [SerializeField] protected GameObject countGroup;
        [SerializeField] protected TMP_Text countText;
        
        protected IInventorySlotInfo _uiSlotInfo;
        private int itemCount;

        public void Initialize(T slotData)
        {
            _uiSlotInfo = slotData;
            _uiSlotInfo.OnSlotDataChanged += UpdateReferences;
            _uiSlotInfo.OnSlotItemCountChanged += UpdateCount;
            
            UpdateReferences(slotData, 0);
        }
        
        public void DeInitialize()
        {
            if (_uiSlotInfo != null)
            {
                _uiSlotInfo.OnSlotDataChanged -= UpdateReferences;
                _uiSlotInfo.OnSlotItemCountChanged -= UpdateCount;
                _uiSlotInfo = null;
            }
            UpdateCount(0);
        }

        private void UpdateReferences(IInventorySlotInfo uiSlotRef, int newCount)
        {
            if (uiSlotRef is T concreteData)
            {
                // itemCount = concreteData.CurrentStackCount; // new count should be used when possible
                UpdateCount(newCount);
                UpdateReference(concreteData);
            }
            else
            {
                Debug.LogError($"Slot Changed update came with type {uiSlotRef.GetType().FullName}, but we were expecting type {typeof(T).FullName}", gameObject);
            }
        }

        public void UpdateReference(T concreteData)
        {
	        _uiSlotInfo = concreteData;
	        RefreshUi();
        }

        public void UpdateCount(int newCount)
        {
	        itemCount = newCount;
	        UpdateCountUi();
        }

        public void RefreshUi()
        {
	        slotIcon.sprite = _uiSlotInfo?.CurrItemSo._objectIcon ?? null;
	        slotName.text = _uiSlotInfo?.DisplayName ?? string.Empty;
	        UpdateCountUi();
        }

        public void ClearUI()
        {
	        slotIcon.sprite = null;
	        slotName.text = string.Empty;
	        UpdateCount(0);
        }

        protected void UpdateCountUi()
        {
	        countGroup.SetActive(itemCount > 1);
	        countText.text = itemCount.ToString("00");
        }
        
        public InventorySlotData ExportData()
        {
	        return _uiSlotInfo.ExportData();
        }

        public bool RestoreData(InventorySlotData data)
        {
	        return _uiSlotInfo.RestoreData(data);
        }
    }
}

