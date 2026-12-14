using System;
using System.Collections.Generic;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Data;
using TGL.ServiceLocator;
using UnityEngine;

namespace TGL.RPG.Items.InventorySystem.Samples
{
    public abstract class PlayerInventoryUI<T, UGrid, SO_T, TSlot, TSlotUi> : MonoBehaviour 
	    where T : IInventoryService 
		where UGrid : IInventoryGridUiInfo
	    where SO_T : SoPickableObjectInventoryDB<,>
	    where TSlot : IInventorySlotInfo 
	    where TSlotUi : PlayerSlotUI<TSlot>
    {
        protected T _inventoryService;
        protected abstract List<TSlotUi> AllSlotsUI { get; }
        protected SO_T _defaultOrNullItem;
        protected InventoryType _inventoryType;
        
        public abstract T Setup(UGrid gridData, SO_T defaultOrNullItem);
        
        protected void Initialize(IInventoryGridUiInfo gridUiInfo, InventoryType inventorySpecificType, SO_T defaultOrNullItem)
        {
            _inventoryType = inventorySpecificType;
            _defaultOrNullItem = defaultOrNullItem;
            
            _inventoryService.Initialize(gridUiInfo, AllSlotsUI.Count, defaultOrNullItem);
            List<IInventorySlotInfo> allItemsData = _inventoryService.GetAllItemSlots();
            AssignSlotDataToUi(allItemsData);
        }
        
        public void RefreshUI()
        {
            foreach (TSlotUi slotUI in AllSlotsUI)
            {
                slotUI.RefreshUi();
            }
        }

        public void UpdateUi(IInventoryGridUiInfo gridInfo)
        {
	        if(gridInfo.TotSlotsCount != AllSlotsUI.Count)
            {
                Debug.LogError($"Grid info has {gridInfo.TotSlotsCount} slots but we have {AllSlotsUI.Count} UI slots. Something went wrong!", gameObject);
                return;
            }

	        TSlot tempSlotData;
	        for (int i = 0; i < AllSlotsUI.Count; i++)
	        {
		        tempSlotData = (TSlot)gridInfo.GetSlotAtIndex(i);
		        AllSlotsUI[i].UpdateReference(tempSlotData);
	        }
        }

        protected virtual void AssignSlotDataToUi(List<IInventorySlotInfo> allItemsData)
        {
            if (allItemsData.Count != AllSlotsUI.Count)
            {
                Debug.LogError($"We have {allItemsData.Count} data items but {AllSlotsUI.Count} UI slots. Something went wrong!", gameObject);
                return;
            }

            TSlot itemData;
            TSlotUi slotUI;
            // initialize each slot UI with corresponding data
            for (int i = 0; i < allItemsData.Count; i++)
            {
                itemData = (TSlot)allItemsData[i];
                slotUI = AllSlotsUI[i];
                slotUI.Initialize(itemData);
            }
        }
        
        protected virtual void UnassignSlotDataFromUi()
        {
            // initialize each slot UI with corresponding data
            for (int i = 0; i < AllSlotsUI.Count; i++)
            {
                AllSlotsUI[i].DeInitialize();
            }
        }

        private void OnDestroy()
        {
            UnassignSlotDataFromUi();
        }
    }
}
