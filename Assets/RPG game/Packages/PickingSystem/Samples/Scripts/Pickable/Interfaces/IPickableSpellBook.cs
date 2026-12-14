using System;
using UnityEngine;

namespace TGL.RPG.Items.PickingSystem
{
    public interface IPickableSpellBook<SO_ENUM> : IPickable<SO_ENUM> where SO_ENUM: Enum
    {
        
    }
}
