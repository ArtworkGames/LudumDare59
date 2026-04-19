using UnityEngine;

public class Map : MonoBehaviour
{
	public bool IsFloor(Vector2 worldPos)
	{
		return IsCollider(worldPos, "Floor");
	}

	public bool IsWall(Vector2 worldPos)
	{
		return IsCollider(worldPos, "Wall");
	}

	public bool IsPoison(Vector2 worldPos)
	{
		return IsCollider(worldPos, "Poison");
	}

	public bool IsLock(Vector2 worldPos)
	{
		return IsCollider(worldPos, "Lock");
	}

	private bool IsCollider(Vector2 worldPos, string tag)
	{
		Collider2D[] colliders = Physics2D.OverlapPointAll(worldPos + new Vector2(0f, -0.05f));
		bool isCollider = false;
		for (int i = 0; i < colliders.Length; i++)
		{
			if (colliders[i].tag == tag)
			{
				isCollider = true;
			}
		}
		return isCollider;
	}
}
