# Inventory System

The core idea is to make an inventory system that can be modular, can hold changing data, allows us to use items from inventory, pick or drop items, etc.  
The inventory should also allow me to sort it so items can be sorted, depending on whether we want to sort one item across all slots or all the items in the inventory.  
Next, we want to segregate one stack of items into 2 with similar count, when user 'right clicks' on an item stack. 

We have created the item prefabs for each item that can be held in inventory - `IPickableItem`  
We have created SO objects, which cover the details about an object, it's display name, the stack count, icon in inventory, etc. - `So_InventoryItem`.  
We then have created Slot (Ui, Data and controller) => `PlayerSlotUI<T>`, `InventorySlotData` and `InventorySlotUiInfo`  

We have defined the parent UI for inventory system (`PlayerInventoryHandler`) as well as service to facilitate the system : `InventoryPlayerService`





Now, the Grid is supposed to be a UI element which creates concrete `InventorySlotData` objects for each UI slot `PlayerSlotUI<T>`
when data changes in `InventorySlotData`, we will update the `PlayerSlotUI<T>` object using the action events.

I feel the grid is not proper. I can have 
- serialized data from any slot UI(`PlayerSlotUI<T>`) or `InventorySlotData`.
- I can control the update and set data for the slot.
- I can clear data, refresh UI, etc for a slot.
- etc.

The functions that a grid needs to have are unclear.

UI for inventory is created in Unity, so somewhere in hierarchy, I already have `PlayerSlotUI<T>` objects.
We want a script to attach to it's parent, store each slot from the child objects, assign each slot an index, hopefully based on child index, then maintain them.
Currently, `PlayerInventoryUI` is doing it, so grid feels more confusing



I am comfortable in keeping controller and data together in slots, as SO has all data, and
My issue is that I am not satisfied with grid. the grid and service are creating confusion on who has what level of control and data.