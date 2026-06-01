using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Graveyard : MonoBehaviour
{
	[SerializeField] private GameObject _sourceAvatar;
	[SerializeField] private GameObject _sourceEnemy;
	[Space]
	[SerializeField] private AudioSource _soulsAudioSource;

	public int EnemiesCount => _enemies.Count;

	private List<Grave> _graves;
	private List<Enemy> _enemies;

	private bool canRaiseEnemies = false;
	private float enemyTime;

	private void Awake()
	{
		_sourceAvatar.SetActive(false);
		_sourceEnemy.SetActive(false);

		_graves = GetComponentsInChildren<Grave>().ToList();
		_enemies = new List<Enemy>();
	}

	private async void Start()
	{
		await UniTask.WaitForEndOfFrame();
		await UniTask.WaitForEndOfFrame();

		Game.OnAvatarChanged += OnAvatarChanged;
		ActivateGrave();
	}

	private void ActivateGrave()
	{
		if (Game.Avatar == null)
		{
			//canRaiseEnemies = false;

			float distance = float.MaxValue;
			Grave grave = null;
			for (int i = 0; i < _graves.Count; i++)
			{
				float graveDistance = Vector2.Distance(Game.Player.MapPos, _graves[i].TargetPos);
				if (grave == null || graveDistance < distance)
				{
					distance = graveDistance;
					grave = _graves[i];
				}
			}

			grave.Activate();
		}
	}

	private void OnAvatarChanged()
	{
		ActivateGrave();
	}

	public Grave CheckRaise()
	{
		for (int i = 0; i < _graves.Count; i++)
		{
			if (_graves[i].IsActive && _graves[i].TargetPos == Game.Player.MapPos)
			{
				_graves[i].Deactivate();
				CreateAvatar(_graves[i]);

				_soulsAudioSource.Play();
					
				canRaiseEnemies = true;
				enemyTime = Time.time;

				return _graves[i];
			}
		}
		return null;
	}

	private void CreateAvatar(Grave grave)
	{
		GameObject avatarObject = Instantiate(_sourceAvatar, _sourceAvatar.transform.parent, false);
		avatarObject.transform.position = grave.transform.position;
		avatarObject.SetActive(true);

		Avatar avatar = avatarObject.GetComponent<Avatar>();
		Game.SetAvatar(avatar);
	}

	private void Update()
	{
		if (canRaiseEnemies)
		{
			if (Time.time - enemyTime >= 10f)
			{
				enemyTime = Time.time;

				Grave grave = GetGraveForEnemy();
				if (grave != null)
				{
					CreateEnemy(grave);
				}
			}
		}
	}

	public bool IsMapPosHasEnemy(Vector2Int mapPos)
	{
		for (int i = 0; i < _enemies.Count; i++)
		{
			if (_enemies[i].MapPos == mapPos)
			{
				return true;
			}
		}
		return false;
	}

	private Grave GetGraveForEnemy()
	{
		List<Grave> graves = new List<Grave>();
		for (int i = 0; i < _graves.Count; i++)
		{
			if (!_graves[i].IsActive && !IsMapPosHasEnemy(_graves[i].MapPos) && _graves[i].MapPos != Game.Player.MapPos &&
				(Game.Avatar == null || _graves[i].MapPos != Game.Avatar.MapPos))
			{
				graves.Add(_graves[i]);
			}
		}
		if (graves.Count > 0)
		{
			return graves[UnityEngine.Random.Range(0, graves.Count)];
		}
		return null;
	}

	private void CreateEnemy(Grave grave)
	{
		GameObject enemyObject = Instantiate(_sourceEnemy, _sourceEnemy.transform.parent, false);
		enemyObject.transform.position = grave.transform.position;
		enemyObject.SetActive(true);

		Enemy enemy = enemyObject.GetComponent<Enemy>();
		_enemies.Add(enemy);
	}

	public void KillAllEnemies()
	{
		for (int i = 0; i < _enemies.Count; i++)
		{
			_enemies[i].Die();
		}
		_enemies.Clear();

		enemyTime = Time.time;
	}
}
