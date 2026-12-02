using UnityEngine;

public class OxygenSystem : MonoBehaviour
{
    [Header("Oxygène")]
    [SerializeField] float maxOxygen = 100f;
    [SerializeField] float baseDrainPerSecond = 100f / 600f; // 100% en 10 min en surface
    [SerializeField] float runMultiplier = 2f;

    [Header("Profondeur")]
    [SerializeField] AnimationCurve depthMultiplier = new AnimationCurve(
        new Keyframe(0f, 1f),
        new Keyframe(1000f, 1.43f),
        new Keyframe(3000f, 2.5f),
        new Keyframe(5000f, 5f)
    );
    [SerializeField] float currentDepth = 0f; // modifiable à la main pour tester

    PlayerController player;

    public float Current { get; private set; }
    public float Max => maxOxygen;
    public float Percent => Current / maxOxygen * 100f;
    public bool InShelter { get; set; }
    public bool IsDead { get; private set; }

    void Awake()
    {
        player = GetComponent<PlayerController>();
        Current = maxOxygen;
    }

    void Update()
    {
        if (IsDead || InShelter) return;

        float drain = baseDrainPerSecond * depthMultiplier.Evaluate(currentDepth);
        if (player.IsRunning) drain *= runMultiplier;

        Current -= drain * Time.deltaTime;

        if (Current <= 0f)
        {
            Current = 0f;
            Die();
        }
    }

    public void AddOxygen(float amount)
    {
        Current = Mathf.Min(Current + amount, maxOxygen);
    }

    public void SetDepth(float meters) => currentDepth = meters;

    // 0 = normal, 1 = vision altérée, 2 = mouvements difficiles, 3 = panique
    public int GetStage()
    {
        float p = Percent;
        if (p > 60f) return 0;
        if (p > 30f) return 1;
        if (p > 10f) return 2;
        return 3;
    }

    void Die()
    {
        IsDead = true;
        Debug.Log("Mort par manque d'oxygène");
    }
}