using UnityEngine;

public class EnemyStation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerTarget;
    [SerializeField] private GameObject projectilePrefab;

    [Header("Combat Stats")]
    [SerializeField] private float fireRate = 1f;
    [SerializeField] private float firingConeAngle = 45f; // Half-angle (Total arc = 90 degrees)
    [SerializeField] private float engagementRange = 10f;
    [SerializeField] private float rotationSpeed = 2f;

    private float nextFireTime;

    private void Update()
    {
        if (playerTarget == null) return;

        // Optimization: Early exit if target is out of range
        float distanceSqr = (playerTarget.position - transform.position).sqrMagnitude;
        if (distanceSqr > engagementRange * engagementRange) return;

        TrackTarget();
        TryEngageTarget();
    }

    private void TrackTarget()
    {
        Vector2 direction = playerTarget.position - transform.position;
        // Smooth interpolation for turret rotation
        transform.right = Vector3.Lerp(transform.right, direction, Time.deltaTime * rotationSpeed);
    }

    private void TryEngageTarget()
    {
        Vector2 directionToTarget = playerTarget.position - transform.position;
        
        // Validate if target is within the forward firing cone
        float angleToTarget = Vector2.Angle(transform.right, directionToTarget);

        if (angleToTarget < firingConeAngle && Time.time >= nextFireTime)
        {
            FireProjectile();
            nextFireTime = Time.time + fireRate;
        }
    }

    private void FireProjectile()
    {
        if (projectilePrefab != null)
        {
            Instantiate(projectilePrefab, transform.position, transform.rotation);
        }
    }
}