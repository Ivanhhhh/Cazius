using System;
using System.Collections;
using GLTFast.Schema;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.SceneManagement;

public class Player_WhitoutGun : MonoBehaviour
{
    private Animator animator;
    [SerializeField] private Player_AimAndShoot aimAndShoot;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private GameObject[] Gameobjects;
    [SerializeField] private bool _setWithGun;
    [SerializeField] private float gunSwapDuration = 0.5f;

    private void Start()
    {
        animator = GetComponent<Animator>();
        if( _setWithGun)
        {
            SetWithGun();
        }
        else
        {
            SetWithoutGun();

        }
    }

    private void OnEnable()
    {
        if (_setWithGun) { }
        else
        {
            WorldChangeManager.Instance.SwapToEdenEvent += SetWithoutGun;
            WorldChangeManager.Instance.SwapToPurgatoryEvent += SetWithGun;
        }
    }

    private void OnDisable()
    {
        WorldChangeManager.Instance.SwapToEdenEvent -= SetWithoutGun;
        WorldChangeManager.Instance.SwapToPurgatoryEvent -= SetWithGun;
    }

    private void SetWithoutGun()
    {
        GameManager.Instance.gunActive = false;

        //animator.SetFloat("HasGun", 0f);
        StartCoroutine(FadeVar(1, 0, "HasGun", gunSwapDuration));

        Gameobjects[0].SetActive(false);
        Gameobjects[1].SetActive(false);
        Gameobjects[2].SetActive(false);

        aimAndShoot.SetCanUseWeapon(false);

        playerMovement.SetCanAim(false);

        Debug.Log("Without Gun");
    }

    private void SetWithGun()
    {
        GameManager.Instance.gunActive = true;

        //animator.SetFloat("HasGun", 1f);
        StartCoroutine(FadeVar(0, 1, "HasGun", gunSwapDuration));

        Gameobjects[0].SetActive(true);
        Gameobjects[1].SetActive(true);
        Gameobjects[2].SetActive(true);

        aimAndShoot.SetCanUseWeapon(true);

        playerMovement.SetCanAim(true);

        Debug.Log("With Gun");
    }

    private IEnumerator FadeVar(float origin, float end, string var, float duration)
    {

        animator.SetFloat(var, origin);

        float timeHappened = 0.0001f;

        float lerpAmount = timeHappened / duration;

        while (timeHappened < duration)
        {
            timeHappened += Time.deltaTime;

            lerpAmount = timeHappened / duration;

            float gunSmoothAmount = Mathf.Lerp(origin, end, lerpAmount);

            animator.SetFloat(var, gunSmoothAmount);

            yield return null;
        }

        animator.SetFloat(var, end);
    }
}
