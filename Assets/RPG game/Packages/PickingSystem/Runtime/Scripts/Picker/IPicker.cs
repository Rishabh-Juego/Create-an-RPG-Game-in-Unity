using System;
using UnityEngine;

namespace TGL.RPG.Items.PickingSystem
{
    public interface IPicker<SO_ENUM> where SO_ENUM : Enum
    {
        void AddPickableToPicker(IPickable<SO_ENUM> item);
        void RemovePickableFromPicker(IPickable<SO_ENUM> item);
        bool HasItem(IPickable<SO_ENUM> item);
        
        // Useful for checking if the interactor's hands/inventory are full
        bool CanPickUp { get; }
        
        // Helps the item know where to "fly" toward or attach to
        Transform InteractionTransform { get; }

        bool TryPickUp(IPickable<SO_ENUM> item);


    }
}
