using System;
using TGL.RPG.Items.InventorySystem.Data;
using TGL.RPG.Items.PickingSystem.Samples;
using UnityEngine;

namespace TGL.RPG.Items.InventorySystem
{
    public interface IInventorySlotInfo<SO_ENUM, INV_ENUM> where INV_ENUM: Enum  where SO_ENUM: Enum
    {
	    // scriptable Object reference
        SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> EmptyItemSo { get; }
        SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> CurrItemSo { get; }
        
        // enums
        SO_ENUM ScriptableObjectType => default(SO_ENUM);
        INV_ENUM InventoryCategory { get; }
        
        // From ScriptableObject
        bool IsStackable { get; }
        string ItemId { get; }
        string ItemName { get; }
        Sprite ItemIcon { get; }
        PickableItem<SO_ENUM, INV_ENUM> ItemPrefab { get; }
        int MaxSlotStackCount { get; }
        
        // Meta data
        bool HasData { get; }
        bool IsEmpty { get; }
        bool IsFull { get; }
        
        // From Inventory Slot Data
        int CurrentStackCount { get; }
        int SlotIndex { get; }
        
        // Events
        event Action<IInventorySlotInfo<SO_ENUM, INV_ENUM>, int> OnSlotDataChanged;
        event Action<int> OnSlotItemCountChanged;
        
        // generic methods
        /// <summary>
        /// Initialize a new slot item with the index and the fallback item
        /// </summary>
        /// <param name="index">slot item index</param>
        /// <param name="defaultScriptableItem">fallback item</param>
        void Initialize(int index, SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> defaultScriptableItem);
        
        void Initialize(int index, SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> defaultScriptableItem, SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> currScriptableItem, int itemCount);
        
        /// <summary>
        /// New Item with it's own count
        /// </summary>
        /// <param name="itemSo">item</param>
        /// <param name="count">count</param>
        /// <returns></returns>
        bool SetSlotData(SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> itemSo, int count);
        
        /// <summary>
        /// Same Item with new count
        /// </summary>
        /// <param name="count">new count</param>
        /// <returns></returns>
        bool UpdateSlotCount(int count);
        
        /// <summary>
        /// Remove the existing item and use the fallback item with 0 count
        /// </summary>
        void ClearSlot();
        
        // functional methods
        bool HasItem(SoPickableObjectInventoryData<SO_ENUM, INV_ENUM> itemSo);

        /// <summary>
        /// Get the <see cref="InventorySlotData"/> data from the inventory slot
        /// </summary>
        /// <returns></returns>
        InventorySlotData ExportData();
        
        /// <summary>
        /// Use data from <see cref="InventorySlotData"/> to restore the data to the inventory slot
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        bool RestoreData(InventorySlotData data);
    }
}
