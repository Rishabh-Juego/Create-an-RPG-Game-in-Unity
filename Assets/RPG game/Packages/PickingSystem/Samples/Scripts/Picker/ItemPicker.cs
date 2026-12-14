using System;
using System.Collections.Generic;
using TGL.RPG.CommandPattern;
using TGL.RPG.CommandPattern.Samples;
using TGL.RPG.Items.InventorySystem.Data;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TGL.RPG.Items.PickingSystem
{
    public class ItemPicker<SO_ENUM, INV_ENUM> : MonoBehaviour, IPicker<SO_ENUM> where SO_ENUM : Enum where INV_ENUM: Enum
    {
        #region Variables
        
        protected bool canPick = true;
        protected List<IPickable<SO_ENUM>> pickableItems = new List<IPickable<SO_ENUM>>();
        
        #endregion Variables

        
        #region Properties
        
        public bool CanPickUp => canPick;
        public Transform InteractionTransform => transform;
        
        #endregion Properties
        

        #region Interface_Methods
        
        public void AddPickableToPicker(IPickable<SO_ENUM> item)
        {
            if (!pickableItems.Contains(item))
            {
                pickableItems.Add(item);
            }
        }

        public void RemovePickableFromPicker(IPickable<SO_ENUM> item)
        {
            if (pickableItems.Contains(item))
            {
                pickableItems.Remove(item);
            }
        }

        public bool HasItem(IPickable<SO_ENUM> item) => pickableItems.Contains(item);

        #endregion Interface_Methods
        

        #region MonoBehaviour_Methods

        protected void Update()
        {
            if (pickableItems.Count > 0)
            {
                if (Keyboard.current.pKey.wasPressedThisFrame) // P key to pick up closest item
                {
                    // find and pick up the closest item
                    IPickable<SO_ENUM> closestItem = FindClosestItem();
                    PickItem(closestItem);
                }
                else if (Keyboard.current.oKey.wasPressedThisFrame) // O key to pick up all items in range
                {
	                IPickable<SO_ENUM>[] allRangedItems = pickableItems.ToArray();
	                foreach (IPickable<SO_ENUM> arrItem in allRangedItems)
	                {
		                PickItem(arrItem);
	                }
                    // Array.ForEach(allRangedItems, PickItem); // 'PickItem' updates 'pickableItems', so we cannot use `pickableItems.ForEach(PickItem)`
                }
            }
        }

        #endregion MonoBehaviour_Methods
        

        #region Private_Methods

        protected virtual IPickable<SO_ENUM> FindClosestItem()
        {
            float closestDistance = float.MaxValue;
            float itemDistance;
            IPickable<SO_ENUM> closestItem = null;
            foreach (IPickable<SO_ENUM> pickableItem in pickableItems)
            {
                itemDistance = Vector3.Distance(transform.position, pickableItem.GetObjectPosition());
                if (itemDistance < closestDistance)
                {
                    closestDistance = itemDistance;
                    closestItem = pickableItem;
                }
            }

            return closestItem;
        }

        protected virtual bool PickItem(IPickable<SO_ENUM> item)
        {
            if(item.GetObjectData() is not SoPickableObjectInventoryDB<SO_ENUM, INV_ENUM> inventoryData)
            {
                Debug.LogError($"Cannot pick item as it is not of {nameof(SoPickableObjectInventoryDB<SO_ENUM, INV_ENUM>)} type.", item.GetObject());
                return false;
            }
            
            // InventoryResult addResult = AddItemToInventoryCmd.CreateAndRun(inventoryData, item.GetObjectCount());
            // if (addResult.IsSuccess)
            // {
            //     item.PickUp(this);
            //     pickableItems.Remove(item);
            // }
            // else
            // {
            //     Debug.LogWarning($"Failed to pick item {item.GetItemName()} to inventory.", item.GetObject());
            // }
            return true;
        }
        #endregion Private_Methods
        
        #region Public_Methods

        public virtual bool TryPickUp(IPickable<SO_ENUM> item)
        {
	        if(item.GetObjectData() is not SoPickableObjectInventoryDB<SO_ENUM, INV_ENUM> inventoryData)
	        {
		        Debug.LogError($"Cannot pick item as it is not of {nameof(SoPickableObjectInventoryDB<SO_ENUM, INV_ENUM>)} type.", item.GetObject());
		        return false;
	        }

	        return PickItem(item);
        }
        #endregion Public_Methods
    }
}
