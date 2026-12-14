using System;
using System.Collections.Generic;
using RPG_Game.Items.InventorySystem.Samples;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Data;
using TGL.ServiceLocator;
using UnityEngine;

namespace TGL.RPG.Items.InventorySystem.Samples
{
    /// <summary>
    /// Small SubSection of main <see cref="PlayerInventoryHandler"/> to show inventory data for the player within <see cref="InventoryType.Spell"/> type.
    /// </summary>
    public class PlayerInventorySpellUI : PlayerInventoryUI<SpellPlayerInventoryService, SpellsInventoryGridUiInfo, SoInventorySpellItem, SpellSlotUiInfo, PlayerSlotSpellUI>  
    {
        [SerializeField] private List<PlayerSlotSpellUI> allItemSlotsUI;
        protected override List<PlayerSlotSpellUI> AllSlotsUI => allItemSlotsUI;
        
        public override SpellPlayerInventoryService Setup(SpellsInventoryGridUiInfo gridUiInfo, SoInventorySpellItem defaultOrNullItem)
        {
            _inventoryService = new SpellPlayerInventoryService();
            Initialize(gridUiInfo, InventoryType.Spells, defaultOrNullItem);
            return _inventoryService;
        }
    }
}