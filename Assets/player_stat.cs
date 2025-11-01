using UnityEngine;
using UnityEngine.UI;

public class PlayerStat : MonoBehaviour
{
    [Header("기본 능력치")]
    public int level = 1;
    public float currentExp = 0f;
    public float maxExp = 100f;

    public float maxHP = 100f;
    public float currentHP = 100f;

    public float maxMP = 50f;
    public float currentMP = 50f;

    [Header("UI 연결")]
    public Slider hpSlider;
    public Slider mpSlider;
    public Slider expSlider;
    public Text levelText;

    void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        // 테스트용: E 키로 경험치 얻기
        if (Input.GetKeyDown(KeyCode.E))
        {
            GainExp(25f);
        }

        // 테스트용: Q 키로 데미지 받기
        if (Input.GetKeyDown(KeyCode.Q))
        {
            TakeDamage(10f);
        }
    }

    public void GainExp(float amount)
    {
        currentExp += amount;
        if (currentExp >= maxExp)
        {
            LevelUp();
        }
        UpdateUI();
    }

    public void LevelUp()
    {
        currentExp -= maxExp;
        level++;
        maxExp *= 1.2f; // 다음 레벨까지 필요한 경험치 증가
        maxHP += 10f;
        maxMP += 5f;
        currentHP = maxHP;
        currentMP = maxMP;

        Debug.Log($"레벨업! 현재 레벨: {level}");
        UpdateUI();
    }

    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        if (currentHP <= 0)
        {
            currentHP = 0;
            Debug.Log("플레이어 사망");
        }
        UpdateUI();
    }

    public void UseMana(float amount)
    {
        currentMP -= amount;
        if (currentMP < 0) currentMP = 0;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (hpSlider != null)
            hpSlider.value = currentHP / maxHP;

        if (mpSlider != null)
            mpSlider.value = currentMP / maxMP;

        if (expSlider != null)
            expSlider.value = currentExp / maxExp;

        if (levelText != null)
            levelText.text = $"Lv. {level}";
    }
}
