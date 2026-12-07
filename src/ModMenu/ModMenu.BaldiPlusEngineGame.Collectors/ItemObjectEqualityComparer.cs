using System;
using System.Collections.Generic;

namespace ModMenu.BaldiPlusEngineGame.Collectors;

public class ItemObjectEqualityComparer : IEqualityComparer<ItemObject>
{
	public bool Equals(ItemObject x, ItemObject y)
	{
		if (ReferenceEquals(x, y))
		{
			return true;
		}

		if (x == null || y == null)
		{
			return false;
		}

		// Both keys must match before two assets are treated as the same item.
		// Sharing only a name or description key must not hide a different item.
		return string.Equals(x.nameKey, y.nameKey, StringComparison.Ordinal)
			&& string.Equals(x.descKey, y.descKey, StringComparison.Ordinal);
	}

	public int GetHashCode(ItemObject obj)
	{
		return 1;
	}
}
