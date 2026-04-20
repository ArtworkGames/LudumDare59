using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
	[SerializeField] private Animator _animator;
	[SerializeField] private Transform _channelPoint;
	[Space]
	[SerializeField] private GameObject _handElectricity;
	[SerializeField] private Transform _handChannelPoint;
	[SerializeField] private Channel _raiseChannel;

	public Vector2Int MapPos => _mapPos;
	private Vector2Int _mapPos = Vector2Int.zero;

	public Transform ChannelPoint => _channelPoint;

	private bool canMove = true;
	private bool isControlAvatar = true;
	private bool isMove;
	private Tween moveTween;
	private bool canPressSpace;

	private void Start()
	{
		_mapPos = new Vector2Int(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.y));
		_handElectricity.SetActive(false);
	}

	private void OnDestroy()
	{
		moveTween?.Kill();
	}

	private void Update()
	{
		if (!Game.IsStarted) return;

		bool currIsControlAvatar = true;
		if (Keyboard.current.leftCtrlKey.isPressed || Keyboard.current.rightCtrlKey.isPressed)
		{
			currIsControlAvatar = false;
		}
		SetControlAvatar(currIsControlAvatar);

		if (!canPressSpace && Game.Graveyard.EnemiesCount >= 3)
		{
			canPressSpace = true;
		}
		if (canPressSpace && Keyboard.current.spaceKey.wasPressedThisFrame)
		{
			Game.Splash();
			Game.Graveyard.KillAllEnemies();
			if (Game.Avatar != null)
			{
				_handElectricity.SetActive(false);
				_raiseChannel.SetFromPoint(null);
				_raiseChannel.SetToPoint(null);

				canMove = true;
				Game.Avatar.OnRaiseComplete -= OnAvatarRevivalComplete;
				Game.Avatar.Die();
			}
		}

		if (canMove && !isMove)
        {
			Vector2Int delta = Vector2Int.zero;
			if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
			{
				delta.x -= 1;
			}
			if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
			{
				delta.x += 1;
			}
			if (Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed)
			{
				delta.y -= 1;
			}
			if (Keyboard.current.upArrowKey.isPressed || Keyboard.current.wKey.isPressed)
			{
				delta.y += 1;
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

			if (Game.Map.IsFloor(nextPos) && !Game.Map.IsLock(nextPos) &&
				!Game.Map.IsWall(wall1Pos) && !Game.Map.IsWall(wall2Pos) &&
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
					if (Game.Map.IsFloor(nextPos) && !Game.Map.IsLock(nextPos) &&
						(Game.Avatar == null || nextPos != Game.Avatar.MapPos) &&
						!Game.Graveyard.IsMapPosHasEnemy(nextPos))
					{
						finDelta = new Vector2Int(delta.x, 0);
					}
					else
					{
						nextPos = _mapPos + new Vector2Int(0, delta.y);
						if (Game.Map.IsFloor(nextPos) && !Game.Map.IsLock(nextPos) &&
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

				if (isControlAvatar && Game.Avatar != null)
				{
					Game.Avatar.MoveOnDelta(finDelta);
				}
			}
			else
			{
				StopMove();
			}
		}

		UpdateCamera();
	}

	private void SetControlAvatar(bool control)
	{
		if (isControlAvatar == control) return;
		isControlAvatar = control;

		if (!isControlAvatar)
		{
			Game.SoulSources.CutConnection();
		}
		Game.ChannelToPlayer.SetEnabled(isControlAvatar);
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
		float time = distance / 5f;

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

				CheckActions();
			});
	}

	private void StopMove()
	{
		_animator.SetBool("Move", false);

		if (Game.Avatar != null) {
			Game.Avatar.StopMove();
		}
	}

	private void CheckActions()
	{
		Grave grave = Game.Graveyard.CheckRevival();
		if (grave != null)
		{
			canMove = false;
			_animator.SetBool("Move", false);

			if (grave.MapPos.x < _mapPos.x)
			{
				transform.localScale = new Vector3(-1f, 1f, 1f);
			}
			else if (grave.MapPos.x > _mapPos.x)
			{
				transform.localScale = new Vector3(1f, 1f, 1f);
			}

			_handElectricity.SetActive(true);
			_raiseChannel.SetFromPoint(_handChannelPoint);
			_raiseChannel.SetToPoint(grave.transform);

			Game.Avatar.OnRaiseComplete += OnAvatarRevivalComplete;
		}
	}

	private void OnAvatarRevivalComplete()
	{
		_handElectricity.SetActive(false);
		_raiseChannel.SetFromPoint(null);
		_raiseChannel.SetToPoint(null);

		Game.Avatar.OnRaiseComplete -= OnAvatarRevivalComplete;
		Game.ChannelToPlayer.SetFromPoint(Game.Avatar.ChannelPoint);
		canMove = true;
	}

	public void UpdateCamera()
	{
		if (Game.Avatar != null)
		{
			int distX = Mathf.Abs(Game.Avatar.MapPos.x - _mapPos.x);
			int distY = Mathf.Abs(Game.Avatar.MapPos.y - _mapPos.y);

			if (distX > 8 || distY > 4)
			{
				Game.PlayerCamera.SetMode(PlayerCamera.Mode.Half);
			}
			else
			{
				Game.PlayerCamera.SetMode(PlayerCamera.Mode.Full);
			}
		}
		else
		{
			Game.PlayerCamera.SetMode(PlayerCamera.Mode.Full);
		}
	}
}
