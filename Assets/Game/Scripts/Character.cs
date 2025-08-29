using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class Character : MonoBehaviour
{
    [field: Header("Main parameters")]
    [SerializeField] private float _attackDamage;
    public float AttackDamage
    {
        get => _attackDamage;
        set
        {
            _attackDamage = value;
            if (AttackDamageText)
            {
                AttackDamageText.text = " Attack Damage: " + _attackDamage.ToString();
            }
        }
    }


    [SerializeField] private float _attackSpeed;
    public float AttackSpeed
    {
        get => _attackSpeed;
        set
        {
            _attackSpeed = value;
            if (AttackSpeedText)
            {
                AttackSpeedText.text = $" Attack Speed: {_attackSpeed} ({GetAttackInterval().ToString("F2")} sec. interval)";
            }
        }
    }

    private float _currentHealth;
    public float CurrentHealth
    {
        get => _currentHealth;
        set
        {
            _currentHealth = value;
            HealthBar.value = _currentHealth;
            HealthBarText.text = $"{_currentHealth}/{_maxHealth}";
        }
    }

    [SerializeField] private int _maxHealth;
    public int MaxHealth
    {
        get => _maxHealth;
        set
        {
            _maxHealth = value;
            HealthBar.maxValue = _maxHealth;
            HealthBarText.text = $"{_currentHealth}/{_maxHealth}";
        }
    }

    [field: Header("Animations")]
    public Animator animator;

    [field: Header("UI")]
    [SerializeField] Slider HealthBar;
    [SerializeField] TextMeshProUGUI HealthBarText;
    [SerializeField] TextMeshProUGUI AttackDamageText;
    [SerializeField] TextMeshProUGUI AttackSpeedText;
    [SerializeField] Canvas LocalCanvas;
    [SerializeField] private GameObject DamageTextPrefab;

    [field: Header("Ranged")]
    public Transform projectileEmitter;
    public GameObject projectilePrefab;

    // Instance
    [HideInInspector] public bool isDead = false;
    protected float AttackProgression = 0;
    protected Character currentTarget;

    virtual protected void Start()
    {
        _currentHealth = _maxHealth;

        AttackDamage = _attackDamage;
        AttackSpeed = _attackSpeed;
        MaxHealth = _maxHealth;
        CurrentHealth = _currentHealth;
    }
    
    private Vector3 textOffset = new Vector3(0, 1f, 0);

    public void TakeDamage(float damageValue)
    {
        CurrentHealth -= damageValue;
        if (CurrentHealth <= 0)
        {
            isDead = true;
            HandleDeath();
        }

        GameObject text = Instantiate(
            DamageTextPrefab,
            LocalCanvas.transform
        );

        // Position relative to enemy
        text.transform.localPosition = textOffset;
        text.GetComponent<DamageText>().ShowDamage(damageValue);
    }

    protected abstract void HandleDeath();

    // Shooting
    public void ShootProjectile()
    {
        AttackProgression = 0;

        StartCoroutine(ShootProjectileCoroutine());
    }

    float heightOffset = 0.5f;

    IEnumerator ShootProjectileCoroutine()
    {
        GameObject projectile = Instantiate(projectilePrefab, projectileEmitter.position, Quaternion.identity);

        Vector2 startPosition = projectileEmitter.position;
        Vector2 targetPosition = currentTarget.transform.position + Vector3.up * heightOffset;
        float height = 1f;
        float duration = 0.7f;
        float timeElapsed = 0f;

        Vector2 direction = (targetPosition - startPosition).normalized;
        float initialAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        projectile.transform.rotation = Quaternion.Euler(0, 0, initialAngle);

        while (timeElapsed < duration)
        {
            if (currentTarget == null || currentTarget.isDead)
            {
                Destroy(projectile);
                yield break;
            }

            targetPosition = currentTarget.transform.position + Vector3.up * heightOffset;
            float t = timeElapsed / duration;

            // Bezier curve
            Vector2 currentPos = Vector2.Lerp(startPosition, targetPosition, t);
            currentPos.y += Mathf.Sin(t * Mathf.PI) * height;

            projectile.transform.position = currentPos;

            // Arrow rotation
            if (t < 0.99f)
            {
                Vector2 moveDirection = (Vector2)projectile.transform.position - startPosition;
                float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
                projectile.transform.rotation = Quaternion.Euler(0, 0, angle);
            }

            timeElapsed += Time.deltaTime;
            yield return null;
        }

        currentTarget.TakeDamage(AttackDamage);
        Destroy(projectile);
    }
    
    public float GetAttackInterval()
    {
        return Globals.AttackSpeedToTime / AttackSpeed;
    }
}
