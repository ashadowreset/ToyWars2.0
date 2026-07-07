using UnityEngine;

public class RollingBall : MonoBehaviour
{
    public float   speed     = 9f;
    public Vector3 direction = Vector3.right;
    public float   lifetime  = 8f;
    public float   spinSpeed = 200f;

    private Transform _visual;

    void Awake()
    {
        if (transform.childCount > 0)
            _visual = transform.GetChild(0);
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += direction.normalized * speed * Time.deltaTime;

        Vector3 rollAxis = Vector3.Cross(Vector3.up, direction.normalized).normalized;
        float   angle    = spinSpeed * (speed / 9f) * Time.deltaTime;

        if (_visual != null)
            _visual.Rotate(rollAxis, angle, Space.World);
        else
            transform.Rotate(rollAxis, angle, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        Health h = other.GetComponentInParent<Health>();
        if (h == null) return;
        h.TakeDamage(99999f, transform.position);
        Destroy(gameObject);
    }
}
