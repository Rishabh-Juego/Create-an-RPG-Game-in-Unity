using System;
using UnityEngine;

namespace TGL.RPG.IdentityRegistry
{
    public static class ItemRegistry<T> where T : Enum
    {
        /// <summary>
        /// if the passed item has a duplicate ID in the project, returns true
        /// </summary>
        /// <param name="item">the interface that has all data that makes an object unique</param>
        /// <returns>status if the passed data is duplicate</returns>
        public static bool CheckIsDuplicate(SOUniqueScriptable<T> item)
        {
	        if (string.IsNullOrEmpty(item.UniqueID))
	        {
		        return true;
	        }

            // Find all ItemData assets in the project
            SOUniqueScriptable<T>[] allItems = Resources.FindObjectsOfTypeAll<SOUniqueScriptable<T>>();

            foreach (SOUniqueScriptable<T> otherItem in allItems)
            {
                // Don't compare the item to itself
                if (ReferenceEquals(otherItem, item)) continue;

                if (otherItem.UniqueID == item.UniqueID)
                {
                    Debug.LogError($"[ID CONFLICT] Found another item with id {otherItem.UniqueID}", otherItem);
                    Debug.LogError($"[ID CONFLICT] The ID '{item.UniqueID}' is already used by {otherItem.name}! Please use a unique ID for the current item.", item);
                    return true;
                }
            }
            return false;
        }

        public static SOUniqueScriptable<T> GetUniqueScriptableById(string otherId)
        {
	        if (string.IsNullOrEmpty(otherId))
	        {
		        return null;
	        }
	        
	        SOUniqueScriptable<T>[] allItems = Resources.FindObjectsOfTypeAll<SOUniqueScriptable<T>>();
	        foreach (SOUniqueScriptable<T> otherItem in allItems)
	        {
		        if (otherId == otherItem.UniqueID)
		        {
			        return otherItem;
		        }
	        }
	        return null;
        }
    }
}
