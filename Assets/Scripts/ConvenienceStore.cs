using System.Collections;
using UnityEngine;

public class ConvenienceStore : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    [SerializeField] private SFXManager.SFXCategoryType _category;

    public bool IsEnter;
    void Start()
    {
        IsEnter = true;

        SFXManager.Instance.PlaySFXAtPosition(SFXManager.SFXCategoryType.ConvenienceStore, transform.position);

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
