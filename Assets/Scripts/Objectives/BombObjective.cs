using UnityEngine;
using UnityEngine.Events;

public class BombObjective : MonoBehaviour
{
    [SerializeField] private float fuseSeconds = 40f;
    [SerializeField] private float defuseSeconds = 7f;
    [SerializeField] private float explosionRadius = 12f;
    [SerializeField] private float explosionDamage = 200f;
    public UnityEvent onPlanted;
    public UnityEvent onDefused;
    public UnityEvent onExploded;

    public float TimeRemaining { get; private set; }
    public bool IsPlanted { get; private set; }
    public bool IsResolved { get; private set; }

    public void Plant()
    {
        if (IsPlanted || IsResolved) return;
        IsPlanted = true;
        TimeRemaining = fuseSeconds;
        onPlanted?.Invoke();
    }

    public void Defuse()
    {
        if (!IsPlanted || IsResolved) return;
        IsResolved = true;
        onDefused?.Invoke();
    }

    private void Update()
    {
        if (!IsPlanted || IsResolved) return;
        TimeRemaining -= Time.deltaTime;
        if (TimeRemaining <= 0f) Explode();
    }

    private void Explode()
    {
        IsResolved = true;
        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider hit in hits)
        {
            Health health = hit.GetComponentInParent<Health>();
            if (health != null) health.TakeDamage(explosionDamage);
        }
        onExploded?.Invoke();
    }
}
