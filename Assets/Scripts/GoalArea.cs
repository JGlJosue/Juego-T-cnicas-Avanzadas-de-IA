using UnityEngine;
using Unity.MLAgents;

public class GoalArea : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        var agent = other.GetComponent<AvoidAgent>();
        if (agent != null)
        {
            agent.SetReward(1f);
            agent.EndEpisode();
        }
    }
}
