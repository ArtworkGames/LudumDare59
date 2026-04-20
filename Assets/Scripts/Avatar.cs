using DG.Tweening;
using System;
using UnityEngine;

public class Avatar : MonoBehaviour
{
	public Action OnRaiseComplete;

	[SerializeField] private Animator _animator;
	[SerializeField] private Transform _channelPoint;
	[Space]
	[SerializeField] private SpriteRenderer[] _maskedSprites;
	[SerializeField] private GameObject _mask;

	public Vector2Int MapPos => _mapPos;
	private Vector2Int _mapPos = Vector2Int.zero;

	public Transform ChannelPoint => _channelPoint;
	public bool IsDead => _isDead;

	private bool canMove = false;
	private Tween moveTween;
	private bool _isDead;

	private void Start()
	{
		_mapPos = new Vector2Int(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y));
	}

	private void OnDestroy()
	{
		moveTween?.Kill();
	}

	public void WarpTo(Vector2Int mapPos)
	{
		moveTween?.Kill();
		_mapPos = mapPos;
		transform.position = new Vector3(mapPos.x, mapPos.y, 0f);
	}

	public void MoveOnDelta(Vector2Int delta)
	{
		if (!canMove || _isDead) return;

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
					!Game.Graveyard.IsMapPosHasEnemy(nextPos))
				{
					finDelta = new Vector2Int(delta.x, 0);
				}
				else
				{
					nextPos = _mapPos + new Vector2Int(0, delta.y);
					if (Game.Map.IsFloor(nextPos) &&
						nextPos != Game.Player.MapPos &&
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

		_animator.SetBool("Move", true);

		float distance = Vector2.Distance(_mapPos, nextPos);
		float time = distance / 5f;

		_mapPos = nextPos;

		moveTween?.Kill();
		moveTween = transform.DOMove(new Vector3(nextPos.x, nextPos.y), time)
			.SetEase(Ease.Linear)
			.OnComplete(() =>
			{
				_mapPos = nextPos;
				CheckPosition();
			});
	}

	public void StopMove()
	{
		_animator.SetBool("Move", false);
	}

	private void CheckPosition()
	{
		if (Game.Map.IsPoison(_mapPos))
		{
			_isDead = true;
			EnableMask();
			_animator.SetBool("Poison", true);
			Game.ChannelToPlayer.SetFromPoint(null);
		}
		else
        {
			Game.SavePoints.CheckSavePoints();
			Game.SoulSources.CheckSoulSources();
		}
	}

	private void OnRaiseAnimationComplete()
	{
		DisableMask();
		canMove = true;
		OnRaiseComplete?.Invoke();
	}

	private void OnDeathAnimationComplete()
	{
		DisableMask();
		Game.SetAvatar(null);
	}

	public void Die()
	{
		if (_isDead) return;

		moveTween?.Kill();
		canMove = false;
		_isDead = true;
		_animator.SetBool("Die", true);

		Game.ChannelToPlayer.SetFromPoint(null);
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
