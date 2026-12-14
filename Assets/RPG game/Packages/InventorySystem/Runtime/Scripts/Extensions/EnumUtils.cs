using System;
using System.Collections.Generic;

namespace RPG_Game.Packages.InventorySystem.Runtime
{
	public static class EnumUtils
	{
		public static bool AreEnumsSame<T>(T first, T second) where T : Enum
		{
			return EqualityComparer<T>.Default.Equals(first, second);
		}
	}
}
