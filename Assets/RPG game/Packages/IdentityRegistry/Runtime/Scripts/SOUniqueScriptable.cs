using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace TGL.RPG.IdentityRegistry
{
    public abstract class SOUniqueScriptable<SO_ENUM> : ScriptableObject, IUniqueId where SO_ENUM : Enum
    {
	    [Space(10), Header("Implement UniqueId"), Space(5), SerializeField]protected string id;
	    [FormerlySerializedAs("itemType")] [SerializeField] protected SO_ENUM sObjectType;


	    public string UniqueID => id;
	    public abstract SO_ENUM ScriptableObjectType();
    }
}
