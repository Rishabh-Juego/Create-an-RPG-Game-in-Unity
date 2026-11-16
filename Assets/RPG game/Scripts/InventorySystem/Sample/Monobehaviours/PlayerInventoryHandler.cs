using System;
using RPG_Game.Items.InventorySystem.Samples;
using TGL.RPG.IdentityRegistry;
using TGL.RPG.Items.InventorySystem.Data;
using TGL.ServiceLocator;
using UnityEngine;
using UnityEngine.Serialization;

namespace TGL.RPG.Items.InventorySystem.Samples
{
    public class PlayerInventoryHandler : MonoBehaviour
    {
        [FormerlySerializedAs("playerItemInventoryUI")] [SerializeField] private PlayerInventoryObjectUI playerInventoryObjectUI;
        [SerializeField] private SoInventoryObjectItem emptyObjectSlotPrefab;
        private IInventoryService playerObjectInventoryService; // <SoInventoryObjectItem, ObjectSlotUiInfo>
        private ObjectInventoryGridUiInfo  playerObjectInventoryGridUiInfo;
        
        [FormerlySerializedAs("playerMagicInventoryUI")] [SerializeField] private PlayerInventoryMagicUI playerInventoryMagicUI;
        [SerializeField] private SoInventoryMagicItem emptyMagicSlotPrefab;
        private IInventoryService playerMagicInventoryService; // <SoInventoryMagicItem, MagicSlotUiInfo>
        private MagicInventoryGridUiInfo playerMagicInventoryGridUiInfo;
        
        [FormerlySerializedAs("playerSpellInventoryUI")] [SerializeField] private PlayerInventorySpellUI playerInventorySpellUI;
        [SerializeField] private SoInventorySpellItem emptySpellSlotPrefab;
        private IInventoryService playerSpellInventoryService; // <SoInventorySpellItem, SpellSlotUiInfo>
        private SpellsInventoryGridUiInfo playerSpellInventoryGridUiInfo;
        
        private void Awake()
        {
            // TODO: load from saved data when we have resume functionality, for now just create new empty inventories
            
            // create item inventory
            playerObjectInventoryService = playerInventoryObjectUI.Setup(playerObjectInventoryGridUiInfo, emptyObjectSlotPrefab);
            playerMagicInventoryService = playerInventoryMagicUI.Setup(playerMagicInventoryGridUiInfo, emptyMagicSlotPrefab);
            playerSpellInventoryService = playerInventorySpellUI.Setup(playerSpellInventoryGridUiInfo, emptySpellSlotPrefab);
            
            // register to listen for inventory changes
            playerObjectInventoryService.OnInventoryDataChanged += playerInventoryObjectUI.UpdateUi;
            playerMagicInventoryService.OnInventoryDataChanged += playerInventoryMagicUI.UpdateUi;
            playerSpellInventoryService.OnInventoryDataChanged += playerInventorySpellUI.UpdateUi; 
            
            // register in service locator for global access
            SLocator.GetSlGlobal.Register(playerObjectInventoryService); // SLocator.GetSlGlobal.Get(out IInventoryService<So_InventoryItemData, ItemSlotData> inventoryService);
            SLocator.GetSlGlobal.Register(playerMagicInventoryService);
            SLocator.GetSlGlobal.Register(playerSpellInventoryService);
        }

        private void OnDestroy()
        {
            // unregister from listening to inventory changes
            playerObjectInventoryService.OnInventoryDataChanged -= playerInventoryObjectUI.UpdateUi;
            playerMagicInventoryService.OnInventoryDataChanged -= playerInventoryMagicUI.UpdateUi;
            playerSpellInventoryService.OnInventoryDataChanged -= playerInventorySpellUI.UpdateUi;
            
            // unregister from service locator
            SLocator.GetSlGlobal?.UnRegister(playerObjectInventoryService);
            SLocator.GetSlGlobal?.UnRegister(playerMagicInventoryService);
            SLocator.GetSlGlobal?.UnRegister(playerSpellInventoryService);
        }
    }
}
