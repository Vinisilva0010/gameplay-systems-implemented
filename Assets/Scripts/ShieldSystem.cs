using UnityEngine;
using System.Collections;

public class ShieldSystem : MonoBehaviour
{
    [Header("Shield Visuals")]
    [SerializeField] private GameObject shieldFront;
    [SerializeField] private GameObject shieldBack;
    [SerializeField] private GameObject shieldLeft;
    [SerializeField] private GameObject shieldRight;

    [Header("Feedback Settings")]
    [SerializeField] private Color damageColor = Color.red;
    [SerializeField] private Color normalColor = Color.cyan;

    /// <summary>
    /// Calculates impact direction in local space to resolve which shield quadrant was hit.
    /// </summary>
    /// <param name="attackerPosition">World position of the damage source.</param>
    public void TakeDamage(Vector2 attackerPosition)
    {
        // Transform world position to local space to handle ship rotation automatically
        Vector2 localImpactPos = transform.InverseTransformPoint(attackerPosition);

        // Determine cardinal direction based on dominant axis (X vs Y)
        if (Mathf.Abs(localImpactPos.y) > Mathf.Abs(localImpactPos.x))
        {
            // Vertical axis impact
            if (localImpactPos.y > 0)
                TriggerShieldEffect(shieldFront);
            else
                TriggerShieldEffect(shieldBack);
        }
        else
        {
            // Horizontal axis impact
            if (localImpactPos.x > 0)
                TriggerShieldEffect(shieldRight);
            else
                TriggerShieldEffect(shieldLeft);
        }
    }

    private void TriggerShieldEffect(GameObject shieldObj)
    {
        if(shieldObj == null) return;

        var renderer = shieldObj.GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            // Stop existing coroutines to prevent color flickering overlap
            StopAllCoroutines();
            StartCoroutine(FlashRoutine(renderer));
        }
    }

    private IEnumerator FlashRoutine(SpriteRenderer renderer)
    {
        renderer.color = damageColor;
        yield return new WaitForSeconds(0.2f);
        renderer.color = normalColor;
    }
}