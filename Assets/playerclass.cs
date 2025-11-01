using UnityEngine;
using UnityEngine.UI;

public class PlayerClass : MonoBehaviour
{
    public enum JobType
    {
        None,
        Warrior,
        Archer,
        Mage
    }

    [Header("직업 관련")]
    public JobType currentJob = JobType.None;

    [Header("UI 표시용")]
    public Text jobText;

    void Start()
    {
        UpdateJobUI();
    }

    public void SetJob(JobType newJob)
    {
        currentJob = newJob;
        Debug.Log($"플레이어의 직업이 {newJob}로 설정되었습니다!");
        UpdateJobUI();
    }

    void UpdateJobUI()
    {
        if (jobText != null)
        {
            jobText.text = $"직업: {currentJob}";
        }
    }
}
