using System;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Data;
using TGL.RPG.Items.InventorySystem.Samples;
using UnityEngine;

namespace TGL.RPG.Items.InventorySystem
{
    public interface IInventorySlotInfo
    {
        // From ScriptableObject
        string ItemId { get; }
        ScriptableObjectCategory SO_ObjectType => ScriptableObjectCategory.Inventory;
        InventoryType InventorySpecificType { get; }
        So_InventoryItem EmptyItemSo { get; }
        So_InventoryItem CurrItemSo { get; }
        string DisplayName { get; }
        int MaxSlotStackCount { get; }
        bool HasData { get; }
        bool IsStackable { get; }
        bool IsEmpty { get; }
        bool IsFull { get; }
        
        // From Inventory Slot Data
        int CurrentStackCount { get; }
        int SlotIndex { get; }
        
        // Events
        event Action<IInventorySlotInfo, int> OnSlotDataChanged;
        event Action<int> OnSlotItemCountChanged;
        
        // Constructor
        // static abstract IInventorySlotInfo GetNewObject();
        
        // generic methods
        /// <summary>
        /// Initialize a new slot item with the index and the fallback item
        /// </summary>
        /// <param name="index">slot item index</param>
        /// <param name="defaultScriptableItem">fallback item</param>
        void Initialize(int index, So_InventoryItem defaultScriptableItem);
        
        /// <summary>
        /// New Item with it's own count
        /// </summary>
        /// <param name="itemSo">item</param>
        /// <param name="count">count</param>
        /// <returns></returns>
        bool SetSlotData(So_InventoryItem itemSo, int count);
        
        /// <summary>
        /// Same Item with new count
        /// </summary>
        /// <param name="count">new count</param>
        /// <returns></returns>
        bool UpdateSlotData(int count);
        
        /// <summary>
        /// Remove the existing item and use the fallback item with 0 count
        /// </summary>
        void ClearSlot();
        
        // functional methods
        bool HasItem(So_InventoryItem itemSo);

        InventorySlotData ExportData();
        bool RestoreData(InventorySlotData data);
    }
}