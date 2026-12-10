using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class BotBrain : MonoBehaviour
{
    [SerializeField] private float sightRange = 24f;
    [SerializeField] private float fireRange = 15f;
    [SerializeField] private float damage = 8f;
    [SerializeField] private float shotsPerSecond = 2f;
    [SerializeField] private Transform eyePoint;

    private NavMeshAgent agent;
    private Transform target;
    private float nextShot;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (eyePoint == null) eyePoint = transform;
    }

    private void Update()
    {
        FindTarget();
        if (target == null) return;

        float distance = Vector3.Distance(transform.position, target.position);
        if (distance > fireRange)
            agent.SetDestination(target.position);
        else
        {
            agent.ResetPath();
            Vector3 look = target.position - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), 8f * Time.deltaTime);
            if (Time.time >= nextShot)
            {
                nextShot = Time.time + 1f / Mathf.Max(0.1f, shotsPerSecond);
                if (Physics.Raycast(eyePoint.position, (target.position - eyePoint.position).normalized, out RaycastHit hit, fireRange))
                {
                    Health health = hit.collider.GetComponentInParent<Health>();
                    if (health != null) health.TakeDamage(damage);
                }
            }
        }
    }

    private void FindTarget()
    {
        if (target != null && Vector3.Distance(transform.position, target.position) <= sightRange)
            return;
        target = null;
        Health[] candidates = FindObjectsByType<Health>(FindObjectsSortMode.None);
        float best = sightRange;
        foreach (Health candidate in candidates)
        {
            if (candidate == null || !candidate.gameObject.activeInHierarchy) continue;
            float d = Vector3.Distance(transform.position, candidate.transform.position);
            if (d < best)
            {
                best = d;
                target = candidate.transform;
            }
        }
    }
}
