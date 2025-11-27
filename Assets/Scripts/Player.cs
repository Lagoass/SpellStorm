using UnityEngine;
using TMPro;
using UnityEngine.InputSystem; // Necessário para o novo sistema

public class Player : MonoBehaviour
{
    [SerializeField] private InputActionReference joystickAction;

    private Rigidbody2D rb;
    [Header("Player Stats")]
    public PlayerStats Stats;
    [HideInInspector]
    public Vector2 MovementDirection;
    public PlayerAnimator playerAnimator;

    private Stopwatch damageStopwatch = new Stopwatch();
    private Stopwatch regenStopwatch = new Stopwatch();

    // 1. É boa prática habilitar e desabilitar as ações do Input System
    private void OnEnable()
    {
        if (joystickAction != null)
            joystickAction.action.Enable();
    }

    private void OnDisable()
    {
        if (joystickAction != null)
            joystickAction.action.Disable();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Stats.health = 100f;
    }

    void Update()
    {
        rb.mass = Stats.mass;
        // Dica: Cuidado ao setar scale no Update, pode impedir animações de mudarem o scale se houver
        transform.localScale = new Vector3(Stats.size, Stats.size, 1f);
        HealthRegen();
    }

    void FixedUpdate()
    {
        // 2. ALTERAÇÃO AQUI: Lendo o valor do Input System
        // O ReadValue retorna um Vector2 com valores entre -1 e 1 (dependendo do tilt do joystick)
        Vector2 input = joystickAction.action.ReadValue<Vector2>();

        // Nota: O Input System geralmente já lida com a normalização se configurado como "Normalize" no editor,
        // mas se você quiser garantir velocidade máxima sempre (sem andar devagar inclinando pouco),
        // mantenha o .normalized. Caso queira controle analógico de velocidade, remova o .normalized.
        
        // Se o input for muito pequeno (deadzone), zeramos para evitar deslize
        if (input.magnitude > 0.1f) 
        {
            MovementDirection = input.normalized; // Mantive .normalized para comportamento igual ao teclado (sempre velocidade máx)
        }
        else
        {
            MovementDirection = Vector2.zero;
        }

        rb.MovePosition(rb.position + MovementDirection * Stats.moveSpeed * Time.fixedDeltaTime);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Enemy")) return;
        
        // Dica de performance: GetComponent no CollisionStay pode ser pesado. 
        // Se possível, tente usar TryGetComponent ou cachear.
        if(collision.gameObject.TryGetComponent<Enemy>(out Enemy enemy))
        {
             TakeDamage(enemy.Stats.damage);
        }
    }

    public void TakeDamage(float damage)
    {
        if (damageStopwatch.ElapsedTimeSec() < 0.25f) { return; }
        
        // Verifique se SoundManager e Instance existem para evitar erros no editor
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlaySound(SoundType.PlayerDamage);
            
        Stats.health -= damage;
        playerAnimator.PlayHurtAnimation();
        damageStopwatch.Restart();
    }

    public void HealthRegen()
    {
        if (regenStopwatch.ElapsedTimeSec() < 1.5f) { return; }
        Stats.health += Stats.healthRegen;
        if (Stats.health > Stats.startingHealth)
        {
            Stats.health = Stats.startingHealth;
        }
        regenStopwatch.Restart();
    }
}