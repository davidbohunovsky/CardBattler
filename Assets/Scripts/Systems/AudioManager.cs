using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : Singleton<AudioManager>
{
    [SerializeField] private AudioClip _playCardSFX;
    [SerializeField] private AudioClip _cardDrawSFX;
    [SerializeField] private AudioClip _swingStaffSFX;
    [SerializeField] private AudioClip _swordSliceSFX;
    [SerializeField] private AudioClip _playerDeathSFX;
    [SerializeField] private AudioClip _enemyDeathSFX;
    [SerializeField] private AudioClip _healSFX;
    [SerializeField] private AudioClip _reshuffleSFX;
    
    private AudioSource _audioSource;

    protected override void Awake()
    {
        base.Awake();
        _audioSource = gameObject.GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        PlayerEvents.OnCardPlayed += CardPlayed;
        PlayerEvents.OnCardDrawRequested += CardDrawn;
        EnemyEvents.OnEnemyHit += SwordSlice;
        PlayerEvents.OnPlayerHit += SwingStaff;
        EnemyEvents.OnEnemyDeath += BossDeath;
        PlayerEvents.OnPlayerDeath += PlayerDeath;
        PlayerEvents.OnPlayerHealed += PlayerHealed;
        PlayerEvents.OnReshuffleRequested += Reshuffle;
    }

    private void OnDisable()
    {
        PlayerEvents.OnCardPlayed -= CardPlayed;
        PlayerEvents.OnCardDrawRequested -= CardDrawn;
        EnemyEvents.OnEnemyHit -= SwordSlice;
        PlayerEvents.OnPlayerHit -= SwingStaff;
        EnemyEvents.OnEnemyDeath -= BossDeath;
        PlayerEvents.OnPlayerDeath -= PlayerDeath;
        PlayerEvents.OnPlayerHealed -= PlayerHealed;
        PlayerEvents.OnReshuffleRequested -= Reshuffle;
    }

    private void CardPlayed(CardData _)
    {
        PlaySFX(_playCardSFX);
    }

    private void CardDrawn()
    {
        PlaySFX(_cardDrawSFX);
    }
    private void SwordSlice(CardData _)
    {
        PlaySFX(_swordSliceSFX);
    }
    private void SwingStaff(int _)
    {
        PlaySFX(_swingStaffSFX);
    }
    private void BossDeath()
    {
        PlaySFX(_enemyDeathSFX);
    }
    private void PlayerDeath()
    {
        PlaySFX(_playerDeathSFX);
    }
    private void PlayerHealed()
    {
        PlaySFX(_healSFX);
    }
    private void Reshuffle()
    {
        PlaySFX(_reshuffleSFX);
    }

    private void PlaySFX(AudioClip audioClip)
    {
        if (audioClip)
        {
            _audioSource.PlayOneShot(audioClip);
        }
    }
}
