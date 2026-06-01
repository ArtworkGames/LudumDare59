using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SoulSources : MonoBehaviour
{
	[SerializeField] private AudioSource _soulsAudioSource;

	private List<SoulSource> _soulSources;

	private SoulSource currentSoulSource;
	private float soulTime;

	private Tween volumeTween;
	private bool isSoundPlaying;

	private void Awake()
	{
		_soulSources = GetComponentsInChildren<SoulSource>().ToList();
	}

	public void CheckSoulSources()
	{
		for (int i = 0; i < _soulSources.Count; i++)
		{
			if (_soulSources[i].MapPos == Game.Avatar.MapPos && _soulSources[i].SoulsCount > 0)
			{
				currentSoulSource = _soulSources[i];
				Game.ChannelToAvatar.SetFromPoint(currentSoulSource.ChannelPoint);
				Game.ChannelToAvatar.SetToPoint(Game.Avatar.ChannelPoint);
				Game.ChannelToAvatar.SetEnabled(true);
				PlaySound();
				break;
			}
		}
	}

	private void Update()
	{
		if (currentSoulSource != null)
		{
			if (currentSoulSource.SoulsCount > 0 && Time.time - soulTime >= 0.05f)
			{
				soulTime = Time.time;
				currentSoulSource.RemoveSoul();
				Game.ChannelToAvatar.AddSoul();
			}

			if ((currentSoulSource.SoulsCount == 0 && Game.ChannelToAvatar.SoulsCount == 0) ||
				Game.Avatar.MapPos != currentSoulSource.MapPos)
			{
				currentSoulSource = null;
				Game.ChannelToAvatar.SetEnabled(false);
				Game.ChannelToAvatar.SetFromPoint(null);
				Game.ChannelToAvatar.SetToPoint(null);
			}
		}

		if (Game.ChannelToTower.SoulsCount == 0 && Game.ChannelToPlayer.SoulsCount == 0 && Game.ChannelToAvatar.SoulsCount == 0)
		{
			StopSound();
		}
	}

	public void CutConnection()
	{
		if (currentSoulSource != null)
		{
			currentSoulSource = null;
			Game.ChannelToAvatar.SetEnabled(false);
			Game.ChannelToAvatar.SetFromPoint(null);
			Game.ChannelToAvatar.SetToPoint(null);
		}
	}

	private void PlaySound()
	{
		//if (isSoundPlaying) return;
		isSoundPlaying = true;

		volumeTween?.Kill();
		_soulsAudioSource.volume = 1f;
		_soulsAudioSource.Play();
	}

	private void StopSound()
	{
		if (!isSoundPlaying) return;
		isSoundPlaying = false;
		_soulsAudioSource.DOFade(0f, 0.5f)
			.SetEase(Ease.OutCubic)
			.OnComplete(() =>
			{
				_soulsAudioSource.Stop();
			});
	}
}
