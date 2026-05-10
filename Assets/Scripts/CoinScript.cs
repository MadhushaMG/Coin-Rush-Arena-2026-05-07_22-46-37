using UnityEngine;

public class CoinScript : MonoBehaviour
{
    Animator anim;
    [SerializeField] private float rotateValue = 0f;
    [SerializeField] private float speed = 0.05f;

    private CoinSpawnManager _spawnManager;
    private bool _collected;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void Initialize(CoinSpawnManager spawnManager)
    {
        _spawnManager = spawnManager;
    }

    private void Update()
    {
        rotateValue += Time.deltaTime * speed;

        if (rotateValue > 4f)
        {
            rotateValue = 0f;
        }

        if (anim != null)
        {
            anim.SetFloat("RotateY", rotateValue);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryCollect(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryCollect(collision.gameObject);
    }

    private void TryCollect(GameObject other)
    {
        if (_collected || !other.CompareTag("Player"))
        {
            return;
        }

        _collected = true;
        _spawnManager?.NotifyCoinCollected();
        Destroy(gameObject);
    }
}
