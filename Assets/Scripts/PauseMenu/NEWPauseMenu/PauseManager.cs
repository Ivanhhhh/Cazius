using System;
using System.Collections.Generic;
using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }

    public event Action OnPaused;
    public event Action OnResumed;

    public bool IsPaused { get; private set; }

    private readonly HashSet<object> _pauseOwners = new();

    private bool _manualPause;
    private float _previousTimeScale = 1f;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Toggle()
    {
        if (_pauseOwners.Count > 0)
            return;

        _manualPause = !_manualPause;
        UpdatePauseState();
    }

    public void AcquirePause(object owner)
    {
        if (owner == null)
            return;

        if (_pauseOwners.Add(owner))
            UpdatePauseState();
    }

    public void ReleasePause(object owner)
    {
        if (_pauseOwners.Remove(owner))
            UpdatePauseState();
    }

    private void UpdatePauseState()
    {
        bool shouldPause = _manualPause || _pauseOwners.Count > 0;

        if (IsPaused == shouldPause)
            return;

        IsPaused = shouldPause;

        if (IsPaused)
        {
            _previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            OnPaused?.Invoke();
        }
        else
        {
            Time.timeScale = _previousTimeScale;
            OnResumed?.Invoke();
        }
    }
}