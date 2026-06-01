using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Game : MonoBehaviour
{
	public static Action OnAvatarChanged;

	public static Map Map => _instance._map;
	public static Player Player => _instance._player;
	public static Avatar Avatar => _instance._avatar;
	public static PlayerCamera PlayerCamera => _instance._playerCamera;
	public static AvatarCamera AvatarCamera => _instance._avatarCamera;
	public static Graveyard Graveyard => _instance._graveyard;
	public static SavePoints SavePoints => _instance._savePoints;
	public static Channel ChannelToTower => _instance._channelToTower;
	public static Channel ChannelToPlayer => _instance._channelToPlayer;
	public static Channel ChannelToAvatar => _instance._channelToAvatar;
	public static SoulSources SoulSources => _instance._soulSources;

	public static bool IsStarted => _instance._isStarted;

	private static Game _instance;

	[SerializeField] private int _soulsRequired = 100;
	[Space]
	[SerializeField] private Map _map;
	[SerializeField] private Player _player;
	[SerializeField] private PlayerCamera _playerCamera;
	[SerializeField] private AvatarCamera _avatarCamera;
	[SerializeField] private Graveyard _graveyard;
	[SerializeField] private SavePoints _savePoints;
	[SerializeField] private Channel _channelToTower;
	[SerializeField] private Channel _channelToPlayer;
	[SerializeField] private Channel _channelToAvatar;
	[SerializeField] private SoulSources _soulSources;
	[SerializeField] private Tower _tower;
	[Space]
	[SerializeField] private GameObject _startPopup;
	[SerializeField] private GameObject _winPopup;
	[SerializeField] private GameObject _movePopup;
	[SerializeField] private GameObject _controlPopup;
	[SerializeField] private GameObject _spacePopup;
	[SerializeField] private GameObject _moveKeys;
	[SerializeField] private GameObject _controlKey;
	[SerializeField] private GameObject _spaceKey;
	[Space]
	[SerializeField] private CanvasGroup _splash;
	[SerializeField] private AudioSource _splashAudioSource;

	private Avatar _avatar;

	private bool _isStarted;
	private int _soulsCount;

	private bool isMovePressed;
	private bool isControlPressed;
	private bool isSpacePressed;
	private float spacePopupTime;

	private Tween splashTween;

	private void Awake()
	{
		_instance = this;
	}

	private void Start()
	{
		_winPopup.SetActive(false);
		_movePopup.SetActive(false);
		_controlPopup.SetActive(false);
		_spacePopup.SetActive(false);

		_moveKeys.SetActive(false);
		_controlKey.SetActive(false);
		_spaceKey.SetActive(false);

		_startPopup.SetActive(true);

		_splash.gameObject.SetActive(false);

		UpdateFill();
	}

	private void OnDestroy()
	{
		_instance = null;
		splashTween?.Kill();
	}

	public static void SetAvatar(Avatar avatar)
	{
		_instance._avatar = avatar;
		
		_instance._controlPopup.SetActive(!_instance.isControlPressed && _instance._avatar != null);
		_instance._controlKey.SetActive(_instance.isControlPressed && _instance._avatar != null);

		OnAvatarChanged?.Invoke();
	}

	private async void StartGame()
	{
		await UniTask.WaitForSeconds(0.5f);
		_isStarted = true;
	}

	private void Win()
	{
		if (!_isStarted) return;
		_isStarted = false;
		_winPopup.SetActive(true);
	}

	private void Update()
	{
		if (_startPopup.activeSelf && !_isStarted && Keyboard.current.anyKey.wasPressedThisFrame)
		{
			_startPopup.SetActive(false);
			_movePopup.SetActive(true);
			StartGame();
			return;
		}

		if (!_isStarted) return;

		if (!isMovePressed &&
			Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed ||
			Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed ||
			Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed ||
			Keyboard.current.upArrowKey.isPressed || Keyboard.current.wKey.isPressed)
		{
			isMovePressed = true;
			_movePopup.SetActive(false);
			_moveKeys.SetActive(true);
		}

		if (!isControlPressed &&
			_avatar != null)
		{
			//_controlPopup.SetActive(true);
			if (Keyboard.current.leftCtrlKey.isPressed || Keyboard.current.rightCtrlKey.isPressed)
			{
				isControlPressed = true;
				_controlPopup.SetActive(false);
				_controlKey.SetActive(true);
			}
		}

		if (_avatar != null && _avatar.IsDead)
		{
			_controlPopup.SetActive(false);
			_controlKey.SetActive(false);
		}

		if (!isSpacePressed &&
			_graveyard.EnemiesCount >= 3)
		{
			if (spacePopupTime == 0f) spacePopupTime = Time.time;
			_spacePopup.SetActive(true);

			if (Keyboard.current.spaceKey.isPressed)
			{
				isSpacePressed = true;
				_spacePopup.SetActive(false);
				_spaceKey.SetActive(true);
			}
		}

		if (spacePopupTime > 0f && Time.time - spacePopupTime >= 3f)
		{
			isSpacePressed = true;
			_spacePopup.SetActive(false);
			_spaceKey.SetActive(true);
		}
	}

	public static void AddSoul()
	{
		_instance._soulsCount++;
		_instance.UpdateFill();
	}

	private void UpdateFill()
	{
		float progress = (float)_soulsCount / (float)_soulsRequired;
		progress = Mathf.Clamp01(progress);
		_tower.SetProgress(progress);

		if (progress >= 1f)
		{
			Win();
		}
	}

	public static void Splash()
	{
		_instance._Splash();
	}

	private void _Splash()
	{
		_splashAudioSource.Play();

		_splash.gameObject.SetActive(true);
		_splash.alpha = 1f;

		splashTween?.Kill();
		splashTween = _splash.DOFade(0f, 0.5f)
			.SetEase(Ease.OutCubic)
			.OnComplete(() =>
			{
				_splash.gameObject.SetActive(false);
			});
	}
}
