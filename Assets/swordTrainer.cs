using UnityEngine;

public class JobGiver : MonoBehaviour
{
    public PlayerClass.JobType jobToGive = PlayerClass.JobType.Warrior;

    private void OnTriggerEnter(Collider other)
    {
        PlayerClass playerClass = other.GetComponent<PlayerClass>();

        if (playerClass != null)
        {
            playerClass.SetJob(jobToGive);
        }
    }
}
