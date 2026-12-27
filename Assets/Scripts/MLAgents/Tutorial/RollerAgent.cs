using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;

public class RollerAgent : Agent
{
    Rigidbody m_RigidBody;
    void Start ()
    {
        m_RigidBody=GetComponent<Rigidbody>();
    }

    public Transform m_Target;
    public override void OnEpisodeBegin()
    {
        if (transform.localPosition.y < 0)
        {
            m_RigidBody.angularVelocity = Vector3.zero;
            m_RigidBody.linearVelocity = Vector3.zero;
            transform.localPosition = new Vector3( 0, 0.5f, 0);
        }
        m_Target.localPosition = new Vector3(Random.value * 8 - 4, 0.5f, Random.value * 8 - 4);
    }
    public override void CollectObservations(VectorSensor Sensor)
    {
        Sensor.AddObservation(m_Target.localPosition);
        Sensor.AddObservation(this.transform.localPosition);

        Sensor.AddObservation(m_RigidBody.linearVelocity.x);
        Sensor.AddObservation(m_RigidBody.linearVelocity.z);
    }
    public float m_ForceMultiplier = 10;
    public override void OnActionReceived(ActionBuffers ActionBuffers)
    {
        Vector3 controlSignal = Vector3.zero;
        controlSignal.x = ActionBuffers.ContinuousActions[0];
        controlSignal.z = ActionBuffers.ContinuousActions[1];
        m_RigidBody.AddForce(controlSignal * m_ForceMultiplier);

        float distanceToTarget = Vector3.Distance(this.transform.localPosition, m_Target.localPosition);

        if (distanceToTarget < 1.42f)
        {
            SetReward(1.0f);
            EndEpisode();
        }
        else if (this.transform.localPosition.y < 0)
            EndEpisode();
    }
    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var continuousActionsOut = actionsOut.ContinuousActions;
        continuousActionsOut[0] = Input.GetAxis("Horizontal");
        continuousActionsOut[1] = Input.GetAxis("Vertical");
    }
}
