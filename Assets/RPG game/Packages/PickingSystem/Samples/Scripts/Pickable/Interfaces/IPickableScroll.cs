using System;
using UnityEngine;

namespace TGL.RPG.Items.PickingSystem
{
    public interface IPickableScroll<SO_ENUM> : IPickable<SO_ENUM> where SO_ENUM: Enum
    {
        
    }
}
