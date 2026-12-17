using System.Collections;
using UnityEngine;

public class PlayInteriorSFX : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    [SerializeField] private SFXManager.SFXCategoryType _category;

    public bool IsEnter = true;
    void Start()
    {
        IsEnter = true;

    }

    void Update()
    {
        if (IsEnter) StartCoroutine(PlayConvenienceStore());
    }

    public IEnumerator PlayConvenienceStore()
    {
        IsEnter = false;

        SFXManager.Instance.PlaySFXAtPosition(_category, transform.position);

        yield return new WaitForSeconds (clip.length);

        IsEnter = true;
    }
}
