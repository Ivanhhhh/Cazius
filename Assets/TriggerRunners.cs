using UnityEngine;
using System.Collections;


public class TriggerRunners : MonoBehaviour
{
    [SerializeField] private SFXManager.SFXCategoryType _sfx;
    [SerializeField] private float _interval = 3.6f;
    private int maxCalls;
    //[SerializeField] private float volume;

    private float _timer;
    private bool _isInside;

    //[SerializeField] private int AmountRunners = 0;

    private void Start()
    {
        maxCalls = Mathf.Clamp(maxCalls, 0, 2);
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (_isInside == true) return;

            else
            {
                _isInside = true;
            }

        }


    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Runner"))
        {
           
            if (maxCalls < 2) StartCoroutine(PlaySteps());


            //AmountRunners++;
        }

        if (other.CompareTag("Player"))
        {
            _isInside = true;

            if (maxCalls < 2)  StartCoroutine(PlaySteps());
            //AmountRunners++;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
           _isInside = false;
            StopAllCoroutines();
            maxCalls = 0;

        }
    }

    private IEnumerator PlaySteps()
    {
        maxCalls++;

        while (_isInside)
            {
                SFXManager.Instance.PlaySFX(_sfx, 0.3f);

                yield return new WaitForSeconds(_interval);
            }
            //SFXManager.Instance.PlaySFXAtPosition(_sfx, transform.position);
           // SFXManager.Instance.PlaySFX(_sfx, 0.3f);
            Debug.LogWarning("PlayingSFXRunning");
        maxCalls--;

        // yield return new WaitForSeconds(_interval);     
    }
}
