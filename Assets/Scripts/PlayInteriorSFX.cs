using System.Collections;
using UnityEngine;

public class PlayInteriorSFX : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    [SerializeField] private SFXManager.SFXCategoryType _category;

    public bool IsEnter = true;
    void Start()
    {
        StartCoroutine(WaitBool());

    }

    void Update()
    {
        if (IsEnter && SFXManager.Instance != null) StartCoroutine(PlayConvenienceStore());
    }

    public IEnumerator PlayConvenienceStore()
    {
        print("se llamo");

        SFXManager.Instance.PlaySFXAtPosition(_category, transform.position);

        IsEnter = false;

        yield return new WaitForSeconds (clip.length);

        IsEnter = true;
    }

    public IEnumerator WaitBool()
    {
        print("se llamo 2");

        yield return new WaitForSeconds(4);

        IsEnter = true;
    }
}
