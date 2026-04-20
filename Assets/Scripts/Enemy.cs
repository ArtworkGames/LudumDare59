using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class Enemy : MonoBehaviour
{
	[SerializeField] private Animator _animator;
	[Space]
	[SerializeField] private SpriteRenderer[] _maskedSprites;
	[SerializeField] private GameObject _mask;

	public Vector2Int MapPos => _mapPos;
	private Vector2Int _mapPos = Vector2Int.zero;

	private bool canMove = false;
	private bool isMove;
	private Tween moveTween;
	private bool isDead;

	private void Start()
	{
		_mapPos = new Vector2Int(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y));
	}

	private void OnDestroy()
	{
		moveTween?.Kill();
	}

	private void Update()
	{
		if (canMove && !isMove)
		{
			Vector2Int delta = Vector2Int.zero;
			if (Game.Player.MapPos.x < _mapPos.x)
			{
				delta.x = -1;
			}
			else if (Game.Player.MapPos.x > _mapPos.x)
            {
				delta.x = 1;
			}
			if (Game.Player.MapPos.y < _mapPos.y)
			{
				delta.y = -1;
			}
			else if (Game.Player.MapPos.y > _mapPos.y)
			{
				delta.y = 1;
			}

			Vector2Int nextPos = _mapPos + delta;
			Vector2Int wall1Pos = nextPos;
			Vector2Int wall2Pos = nextPos;
			if (delta.x != 0 && delta.y != 0)
			{
				wall1Pos = _mapPos + new Vector2Int(delta.x, 0);
				wall2Pos = _mapPos + new Vector2Int(0, delta.y);
			}
			Vector2Int finDelta = Vector2Int.zero;

			if (Game.Map.IsFloor(nextPos) &&
				!Game.Map.IsWall(wall1Pos) && !Game.Map.IsWall(wall2Pos) &&
				nextPos != Game.Player.MapPos &&
				(Game.Avatar == null || nextPos != Game.Avatar.MapPos) &&
				!Game.Graveyard.IsMapPosHasEnemy(nextPos))
			{
				finDelta = delta;
			}
			else
			{
				if (delta.x != 0 && delta.y != 0)
				{
					nextPos = _mapPos + new Vector2Int(delta.x, 0);
					if (Game.Map.IsFloor(nextPos) &&
						nextPos != Game.Player.MapPos &&
						(Game.Avatar == null || nextPos != Game.Avatar.MapPos) &&
						!Game.Graveyard.IsMapPosHasEnemy(nextPos))
					{
						finDelta = new Vector2Int(delta.x, 0);
					}
					else
					{
						nextPos = _mapPos + new Vector2Int(0, delta.y);
						if (Game.Map.IsFloor(nextPos) &&
							nextPos != Game.Player.MapPos &&
							(Game.Avatar == null || nextPos != Game.Avatar.MapPos) &&
							!Game.Graveyard.IsMapPosHasEnemy(nextPos))
						{
							finDelta = new Vector2Int(0, delta.y);
						}
					}
				}
			}

			if (finDelta != Vector2Int.zero)
			{
				MoveTo(_mapPos + finDelta);
			}
			else
			{
				StopMove();
			}
		}
	}

	private void MoveTo(Vector2Int nextPos)
	{
		if (nextPos.x < _mapPos.x)
		{
			transform.localScale = new Vector3(-1f, 1f, 1f);
		}
		else if (nextPos.x > _mapPos.x)
		{
			transform.localScale = new Vector3(1f, 1f, 1f);
		}

		float distance = Vector2.Distance(_mapPos, nextPos);
		float time = distance / 1f;

		if (!isMove)
		{
			_animator.SetBool("Move", true);
		}
		isMove = true;

		_mapPos = nextPos;

		moveTween?.Kill();
		moveTween = transform.DOMove(new Vector3(nextPos.x, nextPos.y), time)
			.SetEase(Ease.Linear)
			.OnComplete(() =>
			{
				_mapPos = nextPos;
				isMove = false;
			});
	}

	private void StopMove()
	{
		_animator.SetBool("Move", false);
	}

	private void OnRaiseAnimationComplete()
	{
		DisableMask();
		canMove = true;
	}

	public void Die()
	{
		if (isDead) return;

		isMove = false;
		moveTween?.Kill();
		canMove = false;
		isDead = true;
		_animator.SetBool("Die", true);
	}

	private void EnableMask()
	{
		_mask.SetActive(true);
		for (int i = 0; i < _maskedSprites.Length; i++)
		{
			_maskedSprites[i].maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
		}
	}

	private void DisableMask()
	{
		for (int i = 0; i < _maskedSprites.Length; i++)
		{
			_maskedSprites[i].maskInteraction = SpriteMaskInteraction.None;
		}
		_mask.SetActive(false);
	}
}
