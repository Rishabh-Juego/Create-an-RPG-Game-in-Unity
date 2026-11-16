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
    /// Small SubSection of main <see cref="PlayerInventoryHandler"/> to show inventory data for the player within <see cref="InventoryType.Magic"/> type.
    /// </summary>
    public class PlayerInventoryMagicUI : PlayerInventoryUI<MagicPlayerInventoryService, MagicInventoryGridUiInfo, SoInventoryMagicItem, MagicSlotUiInfo, PlayerSlotMagicUI>
    {
        [SerializeField] private List<PlayerSlotMagicUI> allItemSlotsUI;
        protected override List<PlayerSlotMagicUI> AllSlotsUI => allItemSlotsUI;
        
        public override MagicPlayerInventoryService Setup(MagicInventoryGridUiInfo GridUiInfo, SoInventoryMagicItem defaultOrNullItem)
        {
            _inventoryService = new MagicPlayerInventoryService();
            Initialize(GridUiInfo, InventoryType.Magic, defaultOrNullItem);
            return _inventoryService;
        }
    }
}