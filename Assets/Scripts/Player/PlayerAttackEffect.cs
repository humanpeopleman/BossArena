using System.Collections;
using UnityEngine;

public class PlayerAttackEffect : MonoBehaviour
{
    private Animator animator;
    [SerializeField] private GameObject AttackEffect;
    private Transform EffectTransform;
    private float effectDuration = 0.15f;
    private float effectDistance = -0.2f;
    private Coroutine hideCoroutine;
    private void Awake()
    {
        animator = AttackEffect.GetComponent<Animator>();
        EffectTransform = AttackEffect.transform;
    }
    public void PlayEffect(Vector2 direction)
    {
        if (hideCoroutine != null)
            StopCoroutine(hideCoroutine);
        EffectTransform.position = transform.position + (Vector3)direction * effectDistance;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        EffectTransform.rotation = Quaternion.Euler(0f, 0f, angle);
        AttackEffect.SetActive(true);
        animator.Play("PlayerAttack", 0, 0f);
        hideCoroutine = StartCoroutine(HideAfterDelay());
    }
    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(effectDuration);
        HideEffect();
        hideCoroutine = null;
    }
    private void HideEffect()
    {
        AttackEffect.SetActive(false);
    }
}
