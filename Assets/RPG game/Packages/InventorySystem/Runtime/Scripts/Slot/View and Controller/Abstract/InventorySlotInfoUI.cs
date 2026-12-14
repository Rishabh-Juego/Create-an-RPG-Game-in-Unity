using System;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Data;
using TGL.RPG.Items.InventorySystem.Samples;
using TGL.RPG.Items.PickingSystem.Samples;
using UnityEngine;

namespace TGL.RPG.Items.InventorySystem
{
    [Serializable]
    public abstract class InventorySlotInfoUI<SO_ENUM, INV_ENUM> : 
	    IInventorySlotInfo<SO_ENUM, INV_ENUM> 
	    where INV_ENUM : Enum  
	    where SO_ENUM : Enum
    {
	    #region Variables
        // variables
        [SerializeField] protected SO_ENUM scriptableObjectType;
        [SerializeField] protected INV_ENUM inventorySpecificType;
        [SerializeField] protected int currItemCount;
        [SerializeField] protected int slotIndex;
        [SerializeField] protected SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> _defaultScriptableItem; // empty data
        [SerializeField] protected SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> _currentScriptableItem; // current data
        #endregion Variables

        #region Enums
        public SO_ENUM ScriptableObjectType => scriptableObjectType;
        public INV_ENUM InventoryCategory => inventorySpecificType;
        #endregion Enums
        
        #region FromScriptableObject
        public bool IsStackable => _currentScriptableItem?.Stackable ?? false;
        public string ItemId => _currentScriptableItem?.UniqueID ??  _defaultScriptableItem?.UniqueID ?? string.Empty;
        public string ItemName => _currentScriptableItem?.DisplayName ?? string.Empty;
        public Sprite ItemIcon => _currentScriptableItem?.ObjectIcon ?? null;
        public PickableItem<SO_ENUM, INV_ENUM> ItemPrefab => _currentScriptableItem?.ObjectPrefab ?? null;
        public int MaxSlotStackCount => _currentScriptableItem?.MaxItemStackCount ?? 0;
        #endregion FromScriptableObject
        
        #region MetaData
        public bool HasData => _defaultScriptableItem != null && !string.Equals(_defaultScriptableItem.UniqueID, ItemId) && CurrentStackCount > 0;
        public bool IsEmpty => string.Equals(_defaultScriptableItem.UniqueID, ItemId);
        public bool IsFull => currItemCount == MaxSlotStackCount;
        #endregion MetaData

        #region FromInventorySlotData
        // properties
        public int CurrentStackCount => currItemCount;
        public int SlotIndex => slotIndex;
        #endregion FromInventorySlotData

        #region Properties
        public SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> EmptyItemSo => _defaultScriptableItem;
        public SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> CurrItemSo => _currentScriptableItem;
        #endregion Properties
        
        #region ActionEvents
        // events
        public event Action<IInventorySlotInfo<SO_ENUM, INV_ENUM>, int> OnSlotDataChanged;
        public event Action<int> OnSlotItemCountChanged;
        #endregion ActionEvents

        #region publicMethods
        // methods
        public void Initialize(int index, SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> defaultScriptableItem)
        {
            _defaultScriptableItem = defaultScriptableItem;
            slotIndex = index;
            currItemCount = 0;
            ClearSlot();
        }

        public void Initialize(int index, SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> defaultScriptableItem, SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> currScriptableItem, int itemCount)
        {
	        if (defaultScriptableItem == currScriptableItem)
	        {
		        Debug.LogError($"cannot use same object as default (empty) scriptable object as well as current scriptable object");
		        _defaultScriptableItem = null;
		        _currentScriptableItem = null;
		        return;
	        }
	        _defaultScriptableItem = defaultScriptableItem;
	        
	        slotIndex = index;
	        ClearSlot();
	        SetSlotData(_currentScriptableItem, itemCount);
        }
        
        public bool SetSlotData(SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> itemSo, int count)
        {
	        if(AreEnumsSame(inventorySpecificType, itemSo.InventoryCategory)) // Hint: Cannot apply operator '!=' to operands of type 'INV_ENUM' and 'INV_ENUM'
            {
                Debug.LogError($"We have initialization issue: Tried to set '{ItemId}'({inventorySpecificType}) slot with mismatched inventory type '{itemSo.InventoryCategory}' for slot index: {slotIndex}");	
                return false;
            }

            if (count < 0)
            {
	            ClearSlot();
	            Debug.LogError($"Cannot Set Data with count '{count}' for item '{itemSo.UniqueID}' in slot index: {slotIndex}, use {nameof(ClearSlot)} instead");
                return false;
            }
            else if(count > 1 && !IsStackable)
            {
	            Debug.LogError($"Cannot Set Data with count '{count}' for item '{itemSo.UniqueID}' in slot index: {slotIndex}, Item is not stackable");
	            return false;
            }
            if (count > itemSo.MaxItemStackCount)
            {
	            Debug.LogError($"Item count '{count}' exceeds max slot stack size '{itemSo.MaxItemStackCount}' for item '{itemSo.UniqueID}' in slot index: {slotIndex}");
	            return false;
            }
            
            _currentScriptableItem = itemSo;
            inventorySpecificType = itemSo.InventoryCategory;
            currItemCount = count;
            OnSlotDataChanged?.Invoke(this, currItemCount);
            return true;
        }
        
        public bool UpdateSlotCount(int countOfItems)
        {
            if (HasData)
            {
                // if we have valid data, validate the new scriptable item received as parameter
                if (!IsStackable)
                {
                    Debug.LogError($"Tried to update '{SlotIndex}'th slot with invalid data '{ItemId}' of stack count '{countOfItems}' when item is not stackable");
                    return false;
                }

                if (countOfItems <= 0)
                {
	                Debug.LogError($"Cannot update slot with count '{countOfItems}' for item '{ItemId}' in slot index: {slotIndex}, use {nameof(ClearSlot)} instead");
                    return false;
                }
                else if(countOfItems > MaxSlotStackCount)
                {
	                Debug.LogError($"Cannot update slot with count '{countOfItems}' for item '{ItemId}' in slot index: {slotIndex}, Exceeds max slot stack size '{MaxSlotStackCount}'");
	                return false;
                }
            }
            else
            {
	            Debug.LogWarning($"We should not call {nameof(UpdateSlotCount)} without item data, It would be better to call {nameof(SetSlotData)}");
                return false;
            }

            currItemCount = countOfItems; // move this line to an abstract method if we need a virual method for different update logics
            OnSlotItemCountChanged?.Invoke(currItemCount);
            return true;
        }

        public virtual void ClearSlot()
        {
            inventorySpecificType = _defaultScriptableItem.InventoryCategory;
            _currentScriptableItem = _defaultScriptableItem;
            currItemCount = 0;
            OnSlotDataChanged?.Invoke(this, currItemCount);
        }

        public virtual bool HasItem(SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> itemSo)
        {
	        if (string.Equals(itemSo.UniqueID, _defaultScriptableItem.UniqueID))
	        {
		        return false;
	        }
	        // _currentScriptableItem?.UniqueID ??
            return string.Equals(itemSo.UniqueID, ItemId) && currItemCount > 0;
        }

        public InventorySlotData ExportData()
        {
	        return new InventorySlotData()
	        {
		        SlotIndex = SlotIndex,
		        ItemCount = CurrentStackCount,
		        SlotItemId = ItemId,
		        EmptyItemId = EmptyItemSo.UniqueID
	        };
        }

        public bool RestoreData(InventorySlotData data)
        {
	        SOUniqueScriptable<SO_ENUM> dataItemSo = ItemRegistry<SO_ENUM>.GetUniqueScriptableById(data.SlotItemId);
	        SOUniqueScriptable<SO_ENUM> emptyItemSo = ItemRegistry<SO_ENUM>.GetUniqueScriptableById(data.EmptyItemId);
	        if (dataItemSo == null)
	        {
		        Debug.LogError($"Could not find scriptable object('{data.SlotItemId}') corresponding to item was occupying this slot({data.SlotIndex}) when we saved the data");
		        return false;
	        }
	        if (emptyItemSo == null)
	        {
		        Debug.LogError($"Could not find scriptable object('{data.EmptyItemId}') corresponding to item was placeholder for this slot({data.SlotIndex}) when we saved the data");
		        return false;
	        }

	        if (dataItemSo is SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> dataItem && emptyItemSo is SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> emptyItem)
	        {
		        if(dataItem != null && emptyItem != null)
		        {
			        Initialize(data.SlotIndex, emptyItem, dataItem, data.ItemCount);
			        return true;
		        }

		        if (dataItem == null)
		        {
			        Debug.LogError($"Could not find which item was occupying this slot({data.SlotIndex}) when we saved the data");
		        }

		        if (emptyItem == null)
		        {
			        Debug.LogError($"Could not find which item was default item for inventory slot for type: {inventorySpecificType}");
		        }
	        }
	        else
	        {
		        Debug.LogError($"Could not convert the SO found ('{dataItemSo.UniqueID}' and '{emptyItemSo.UniqueID}') into {this.GetType().Name}");
	        }
	        return false;
        }

        #endregion publicMethods
        
        protected bool AreEnumsSame<T>(T first, T second) where T : Enum
        {
	        // EnumUtils.AreEnumsSame
	        return System.Collections.Generic.EqualityComparer<T>.Default.Equals(first, second);
        }
    }
}