using UnityEngine;

public class CameraFollowMidpoint : MonoBehaviour
{
    [Header("Seguimiento")]
    public float smoothSpeed   = 4f;
    public bool  lookAtMidpoint = true;

    [Header("Zoom")]
    public float baseZoom       = 0.4f;
    public float zoomPerSpread  = 0.05f;
    public float minZoom        = 0.3f;
    public float maxZoom        = 1.2f;
    public float zoomSmoothSpeed = 3f;

    [Header("Límites de movimiento (0 = sin límite)")]
    public float maxDistanceFromStart = 0f;

    private PlayerController[] _players;
    private Vector3 _offset;
    private Vector3 _startPos;
    private float   _currentZoom;
    private bool    _initialized;

    void LateUpdate()
    {
        if (!_initialized)
        {
            TryInitialize();
            return;
        }

        Vector3 mid = GetMidpoint();
        if (mid == Vector3.zero) return;

        float spread     = GetSpread();
        float targetZoom = Mathf.Clamp(baseZoom + spread * zoomPerSpread, minZoom, maxZoom);
        _currentZoom = Mathf.Lerp(_currentZoom, targetZoom, zoomSmoothSpeed * Time.deltaTime);

        Vector3 targetPos = mid + _offset * _currentZoom;

        if (maxDistanceFromStart > 0f)
        {
            Vector3 delta = targetPos - _startPos;
            if (delta.magnitude > maxDistanceFromStart)
                targetPos = _startPos + delta.normalized * maxDistanceFromStart;
        }

        transform.position = Vector3.Lerp(transform.position, targetPos,
                                          smoothSpeed * Time.deltaTime);

        if (lookAtMidpoint)
        {
            Quaternion targetRot = Quaternion.LookRotation(mid + Vector3.up * 1f - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot,
                                                  smoothSpeed * Time.deltaTime);
        }
    }

    void TryInitialize()
    {
        _players = FindObjectsByType<PlayerController>(FindObjectsInactive.Exclude,
                                                       FindObjectsSortMode.None);
        if (_players.Length == 0) return;

        Vector3 mid = GetMidpoint();
        if (mid == Vector3.zero) return;

        _offset      = transform.position - mid;
        _startPos    = transform.position;
        _currentZoom = baseZoom;
        _initialized = true;
    }

    Vector3 GetMidpoint()
    {
        Vector3 sum   = Vector3.zero;
        int     count = 0;

        foreach (var p in _players)
        {
            if (p == null || !p.gameObject.activeInHierarchy) continue;
            sum += p.transform.position;
            count++;
        }

        return count > 0 ? sum / count : Vector3.zero;
    }

    float GetSpread()
    {
        float maxDist = 0f;
        for (int i = 0; i < _players.Length; i++)
        {
            if (_players[i] == null || !_players[i].gameObject.activeInHierarchy) continue;
            for (int j = i + 1; j < _players.Length; j++)
            {
                if (_players[j] == null || !_players[j].gameObject.activeInHierarchy) continue;
                float d = Vector3.Distance(_players[i].transform.position,
                                           _players[j].transform.position);
                if (d > maxDist) maxDist = d;
            }
        }
        return maxDist;
    }
}
