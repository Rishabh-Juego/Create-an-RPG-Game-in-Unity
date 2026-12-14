using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace TGL.RPG.IdentityRegistry
{
    public abstract class So_UniqueScriptable<T> : ScriptableObject, IUniqueId where T : Enum
    {
	    [Space(10), Header("Implement UniqueId"), Space(5), SerializeField]protected string id;
	    [FormerlySerializedAs("itemType")] [SerializeField] protected T sObjectType;


	    public string UniqueID => id;
	    public abstract T ScriptableObjectType();
    }
}
