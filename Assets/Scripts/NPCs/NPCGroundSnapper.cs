using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCGroundSnapper : MonoBehaviour
{
    [Header("Raycast Settings")]
    [SerializeField] private float _raycastHeight = 2f;
    [SerializeField] private float _raycastDistance = 10f;
    [SerializeField] private float _groundOffset = 0f;

    [Header("Performance")]
    [SerializeField] private int _maxDelayFrames = 10;

    private bool _hasSnapped;
    private Coroutine _snapRoutine;

    private Animator _animator;
    private AnimatorCullingMode _originalCullingMode;
    private bool _changedCullingMode;

    private void OnEnable()
    {
        if (!_hasSnapped)
            _snapRoutine = StartCoroutine(SnapRoutine());
    }

    private void OnDisable()
    {
        if (_snapRoutine != null)
        {
            StopCoroutine(_snapRoutine);
            _snapRoutine = null;
        }

        RestoreCullingMode();
    }

    private IEnumerator SnapRoutine()
    {
        int delay = Random.Range(0, _maxDelayFrames + 1);

        for (int i = 0; i < delay; i++)
            yield return null;

        _animator = GetComponentInChildren<Animator>();

        if (_animator != null)
        {
            _originalCullingMode = _animator.cullingMode;
            _animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            _changedCullingMode = true;
        }

        yield return null;
        yield return new WaitForEndOfFrame();

        SnapToGround();

        RestoreCullingMode();

        _snapRoutine = null;
    }

    private void RestoreCullingMode()
    {
        if (_changedCullingMode && _animator != null)
            _animator.cullingMode = _originalCullingMode;

        _changedCullingMode = false;
    }

    private void SnapToGround()
    {
        SkinnedMeshRenderer[] renderers =
            GetComponentsInChildren<SkinnedMeshRenderer>();

        Mesh bakedMesh = new Mesh();
        List<Vector3> vertices = new List<Vector3>();

        Vector3 lowestPoint = Vector3.zero;
        float lowestY = float.PositiveInfinity;

        foreach (SkinnedMeshRenderer smr in renderers)
        {
            if (!smr.enabled || smr.sharedMesh == null)
                continue;

            smr.BakeMesh(bakedMesh);

            bakedMesh.GetVertices(vertices);

            foreach (Vector3 vertex in vertices)
            {
                Vector3 worldVertex =
                    smr.transform.TransformPoint(vertex);

                if (worldVertex.y < lowestY)
                {
                    lowestY = worldVertex.y;
                    lowestPoint = worldVertex;
                }
            }
        }

        Destroy(bakedMesh);

        if (float.IsPositiveInfinity(lowestY))
            return;

        Vector3 rayOrigin =
            lowestPoint + Vector3.up * _raycastHeight;

        RaycastHit[] hits = Physics.RaycastAll(
            rayOrigin,
            Vector3.down,
            _raycastDistance,
            ~0,
            QueryTriggerInteraction.Ignore
        );

        float closestDistance = float.PositiveInfinity;
        RaycastHit groundHit = default;
        bool foundGround = false;

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform.IsChildOf(transform))
                continue;

            if (hit.collider.GetComponentInParent<NPCGroundSnapper>())
                continue;

            if (hit.distance < closestDistance)
            {
                closestDistance = hit.distance;
                groundHit = hit;
                foundGround = true;
            }
        }

        if (!foundGround)
        {
            return;
        }

        float heightDifference =
            groundHit.point.y - lowestY + _groundOffset;

        transform.position += Vector3.up * heightDifference;

        _hasSnapped = true;
    }
}