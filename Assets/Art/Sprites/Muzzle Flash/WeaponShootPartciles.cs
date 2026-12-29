using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class WeaponShootPartciles : MonoBehaviour
{
    [SerializeField] private Player_AimAndShoot ShootScript;
    [SerializeField] private ParticleSystem pistolFlash;

    [Header("Muzzle Light")]
    [SerializeField] private Light muzzleLight;
    private float flashIntensity = 4;
    private float flashDuration = 0.05f;

    void Awake()
    {
        muzzleLight.enabled = false;
    }
    void OnEnable()
    {
        ShootScript.OnShoot += PistolParticle;

    }
    void OnDisable()
    {
        ShootScript.OnShoot -= PistolParticle;
        muzzleLight.enabled = false;

    }
    public void PistolParticle()
    {
        pistolFlash.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        pistolFlash.Play();

        StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        muzzleLight.enabled = true;
        muzzleLight.intensity = flashIntensity;

        yield return new WaitForSeconds(flashDuration);

        muzzleLight.enabled = false;
    }
}
