using System;
using TGL.RPG.IdentityRegistry;
using UnityEngine;

namespace TGL.RPG.Items.PickingSystem
{
    public interface IPickable<SO_ENUM> where SO_ENUM : Enum
    {
        void PickUp(IPicker<SO_ENUM> interactor); // removes item from the world space, maybe animations or VFX
        string GetItemName();
        GameObject GetObject();
        Vector3 GetObjectPosition();
        SOUniqueScriptable<SO_ENUM> GetObjectData();
        int GetObjectCount();
    }
}
