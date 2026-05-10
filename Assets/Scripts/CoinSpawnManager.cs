using UnityEngine;
using System.Collections;

public class CoinSpawnManager : MonoBehaviour
{

    [SerializeField] private GameObject _coinPrefab;
    [SerializeField] private float _spawnInterval = 2f;
    [SerializeField] private int _maxVisibleCoins = 10;
    [SerializeField] private int _maxCoins = 100;
    // Polygon spawn area (2D world coordinates). Edit in inspector or use the defaults below.
    [SerializeField] private Vector2[] _spawnPolygon = new Vector2[] {
        new Vector2(5.827868f, 0.3178681f),
        new Vector2(7.227866f, -8.482126f),
        new Vector2(1.427872f, -8.482126f),
        new Vector2(-2.072126f, -17.18216f),
        new Vector2(-6.372122f, -17.18216f),
        new Vector2(-6.372122f, -10.08213f),
        new Vector2(-16.97215f, -8.982128f),
        new Vector2(-14.57215f, -2.18213f),
        new Vector2(-8.172121f, -2.18213f),
        new Vector2(-8.172121f, 0.617868f),
        new Vector2(-6.372122f, 0.3178681f)
    };
    private int _spawnedCoins = 0;
    private int _activeCoins = 0;
    private int _collectedCoins = 0;

    public int CollectedCoins => _collectedCoins;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnCoinsToFillLimit();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void SpawnCoinsToFillLimit()
    {
        while (_activeCoins < _maxVisibleCoins && _spawnedCoins < _maxCoins)
        {
            SpawnCoin();
        }
    }

    private void SpawnCoin()
    {
        if (_spawnedCoins >= _maxCoins)
        {
            return;
        }

        // pick a random point inside the polygon area (world coords)
        Vector2 spawn2D = GetRandomPointInPolygon(_spawnPolygon);
        // small Z variation to give 2.5D feel
        float z = Random.Range(-0.5f, 0.5f);
        Vector3 spawnPos = new Vector3(spawn2D.x, spawn2D.y, z);

        GameObject coinObject = Instantiate(_coinPrefab, spawnPos, Quaternion.identity);
        CoinScript coinScript = coinObject.GetComponent<CoinScript>();
        if (coinScript != null)
        {
            coinScript.Initialize(this);
        }

        _spawnedCoins++;
        _activeCoins++;
    }

    public void NotifyCoinCollected()
    {
        _activeCoins = Mathf.Max(0, _activeCoins - 1);
        _collectedCoins++;

        if (_spawnedCoins < _maxCoins)
        {
            StartCoroutine(SpawnReplacementAfterDelay());
        }
    }

    private IEnumerator SpawnReplacementAfterDelay()
    {
        yield return new WaitForSeconds(_spawnInterval);

        if (_activeCoins < _maxVisibleCoins && _spawnedCoins < _maxCoins)
        {
            SpawnCoin();
        }
    }

    // --- Polygon sampling helpers ---
    private Vector2 GetRandomPointInPolygon(Vector2[] polygon)
    {
        if (polygon == null || polygon.Length == 0)
        {
            return transform.position;
        }

        // compute bounding box
        float minX = polygon[0].x, maxX = polygon[0].x, minY = polygon[0].y, maxY = polygon[0].y;
        for (int i = 1; i < polygon.Length; i++)
        {
            Vector2 v = polygon[i];
            if (v.x < minX) minX = v.x;
            if (v.x > maxX) maxX = v.x;
            if (v.y < minY) minY = v.y;
            if (v.y > maxY) maxY = v.y;
        }

        // rejection sample within bounding box until point inside polygon
        for (int attempt = 0; attempt < 1000; attempt++)
        {
            Vector2 p = new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));
            if (IsPointInPolygon(p, polygon))
                return p;
        }

        // fallback to centroid if sampling failed
        return GetPolygonCentroid(polygon);
    }

    // winding / raycast point in polygon (non-zero crossings)
    private bool IsPointInPolygon(Vector2 point, Vector2[] poly)
    {
        bool inside = false;
        int j = poly.Length - 1;
        for (int i = 0; i < poly.Length; j = i++)
        {
            Vector2 vi = poly[i];
            Vector2 vj = poly[j];
            bool intersect = ((vi.y > point.y) != (vj.y > point.y)) &&
                             (point.x < (vj.x - vi.x) * (point.y - vi.y) / (vj.y - vi.y + 0.0000001f) + vi.x);
            if (intersect) inside = !inside;
        }
        return inside;
    }

    private Vector2 GetPolygonCentroid(Vector2[] poly)
    {
        float x = 0f, y = 0f;
        foreach (var v in poly)
        {
            x += v.x;
            y += v.y;
        }
        return new Vector2(x / poly.Length, y / poly.Length);
    }
}
