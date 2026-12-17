using System.Collections.Generic;
using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;
    [SerializeField] private AudioSource _backgroundMusicSource;

    //[SerializeField] AudioSource sfxMixerGroup;

    // SFX categories
    public enum SFXCategoryType
    {
        EnemyGruntSFX,
        PlayerShootingSFX,
        CriticalHitSFX,
        MaleHeySFX,
        KidHeySFX,
        RechargingGun,
        Heal,
        Cat,
        HoverButton,
        ClickButton,
        RockCrumble,
        DoorPurgatory,
        DoorEden,
        CrowDeath,
        CasterDamgeSFX,
        HurtedSFX,
        ScannerSFX,
        EnemySpawnSFX,
        ScanningSFX,
        LeavesSFX,
        BouncingSFX,
        HitTree,
        NPCTalkSFX,
        RocksSFX,
        SmokeSFX,
        StepsSFX,

        MetalDoorSFX,
        DoorWoodOpenSFX,
        DoorWoodCloseSFX,
        EnemyMeleeAttack,
        CasterAttack,
        DamageVoiceSFX,
        NoDamageEye,
        NpcStep,
        RunningSteps,
        ConvenienceStore,
        PharmacyAmbience,
        CoffeShopAmbience,
        BurguerShopAmbience
        // Add Categories here
    }

    // Pair each Enum with an SFXCategory
    [System.Serializable]
    public class SFXCategoryPair
    {
        public SFXCategoryType categoryType; // Enum
        public SFXCategory sfxCategory; // ScriptableObject
    }

    // List of SFXCategoryPair (Enum + ScriptableObject)
    public List<SFXCategoryPair> sfxCategories = new List<SFXCategoryPair>();

    private Dictionary<SFXCategoryType, SFXCategory> sfxDict;

    private AudioSource audioSource;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogWarning("AudioSource not found. Adding a new one.");
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Build the Dictionary from SFXCategory pairs
        sfxDict = new Dictionary<SFXCategoryType, SFXCategory>();

        foreach (var pair in sfxCategories)
        {
            if (pair.sfxCategory != null && pair.sfxCategory.clips != null && pair.sfxCategory.clips.Count > 0)
            {
                sfxDict[pair.categoryType] = pair.sfxCategory;
            }
            else
            {
                Debug.LogWarning($"SFXManager: No clips assigned for category {pair.categoryType}");
            }
        }
    }

    public void PlaySFX(SFXCategoryType category)
    {
        PlayRandomClip(category, audioSource.volume);
    }

    public void PlaySFX(SFXCategoryType category, float volume)
    {
        PlayRandomClip(category, volume);
    }

    //public void PlaySFXAtPosition(SFXCategoryType category, Vector3 position)
    //{
    //    if (sfxDict.TryGetValue(category, out SFXCategory sfxCategory))
    //    {
    //        int randomIndex = Random.Range(0, sfxCategory.clips.Count);
    //        AudioClip clip = sfxCategory.clips[randomIndex];
    //        AudioSource.PlayClipAtPoint(clip, position);
    //    }
    //    else
    //    {
    //        Debug.LogWarning($"SFXManager: Sound effect category '{category}' not found!");
    //    }
    //}


    public void PlaySFXAtPosition(SFXCategoryType category, Vector3 position)
    {
        if (sfxDict.TryGetValue(category, out SFXCategory sfxCategory))
        {
            int randomIndex = Random.Range(0, sfxCategory.clips.Count);
            AudioClip clip = sfxCategory.clips[randomIndex];

            PlayClip3D(clip, position);
        }
        else
        {
            Debug.LogWarning($"SFXManager: Sound effect category '{category}' not found!");
        }
    }

    private void PlayRandomClip(SFXCategoryType category, float volume)
    {
        if (sfxDict.TryGetValue(category, out SFXCategory sfxCategory))
        {
            int randomIndex = Random.Range(0, sfxCategory.clips.Count);
            audioSource.PlayOneShot(sfxCategory.clips[randomIndex], volume);
        }
        else
        {
            Debug.LogWarning($"SFXManager: Sound effect category '{category}' not found!");
        }
    }

    public void PlaySFXAtPositionAndPauseMusic(SFXCategoryType category, Vector3 position)
    {
        if (sfxDict.TryGetValue(category, out SFXCategory sfxCategory))
        {
            int randomIndex = Random.Range(0, sfxCategory.clips.Count);
            AudioClip clip = sfxCategory.clips[randomIndex];

            if (_backgroundMusicSource != null)
            {
                _backgroundMusicSource.Pause();
            }

            PlayClip3D(clip, position);

            StartCoroutine(ResumeMusicAfterSFX(clip.length));
        }
        else
        {
            Debug.LogWarning($"SFXManager: Sound effect category '{category}' not found!");
        }
    }

    private void PlayClip3D(AudioClip clip, Vector3 position)
    {
        GameObject temp = new GameObject("TempSFX");
        temp.transform.position = position;

        AudioSource source = temp.AddComponent<AudioSource>();
        source.clip = clip;
        source.spatialBlend = 1f;
        source.minDistance = 1f;
        source.maxDistance = 20f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.volume = audioSource.volume;
        source.outputAudioMixerGroup = audioSource.outputAudioMixerGroup;
        source.Play();

        Destroy(temp, clip.length + 0.1f);
    }

    private System.Collections.IEnumerator ResumeMusicAfterSFX(float duration)
    {
        yield return new WaitForSeconds(duration);

        if (_backgroundMusicSource != null)
        {
            _backgroundMusicSource.UnPause();
        }
    }
}
