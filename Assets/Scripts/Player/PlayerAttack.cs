using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    private PlayerHealth playerHealth;
    private PlayerAttackEffect playerAttackEffect;

    // 조준 컴포넌트
    private PlayerAim playerAim;

    // 공격 설정
    [SerializeField] private float attackDistance = 1f;
    [SerializeField] private float attackRadius = 0.5f;
    [SerializeField] private float attackCooldown = 0.5f;
    [SerializeField] private float attackDamage = 20f;

    // 공격 상태
    private float nextAttackTime = 0f;
    private Vector2 attackPosition;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
        playerAim = GetComponent<PlayerAim>();
        playerAttackEffect = GetComponent<PlayerAttackEffect>();
        if (playerAim == null)
        {
            Debug.LogError("PlayerAim 컴포넌트를 찾을 수 없습니다.");
            enabled = false; // 컴포넌트 비활성화
        }
    }

    private void Update()
    {
        if (playerHealth.IsDead) return;
        // 공격 위치 갱신
        attackPosition = (Vector2)transform.position + playerAim.AimDirection * attackDistance;
        // 좌클릭 입력 확인
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            Attack();
    }

    private void Attack()
    {
        // 쿨다운 확인
        if (Time.time < nextAttackTime) return;
        nextAttackTime = Time.time + attackCooldown;
        playerAttackEffect.PlayEffect(playerAim.AimDirection);
        // 공격 판정 실행
        Collider2D[] hitBosses = Physics2D.OverlapCircleAll(attackPosition, attackRadius);
        foreach (Collider2D obj in hitBosses) {
            if (!obj.CompareTag("Boss")) continue;
            BossHealth bossHealth = obj.GetComponent<BossHealth>();
            if (bossHealth == null) continue;
            bossHealth.TakeDamage(attackDamage);
        }
    }

    private void OnDrawGizmos()
    {
        // 공격 범위 시각화
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPosition, attackRadius);
    }
}
