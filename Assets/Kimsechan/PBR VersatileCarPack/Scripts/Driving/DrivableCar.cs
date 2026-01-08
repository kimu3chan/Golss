using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System;

[Serializable]
public enum DriveWheelType
{
    RearWheelDrive,
    FrontWheelDrive,
    AllWheelDrive
}

/// <summary>
/// Base on Unity's VehicleTool package.
/// </summary>
public class DrivableCar : MonoBehaviour
{
    [Tooltip("Maximum steering angle of the wheels")]
    public float maxAngle = 30f;
    [Tooltip("Maximum torque applied to the driving wheels")]
    public float maxTorque = 300f;
    [Tooltip("Maximum brake torque applied to the driving wheels")]
    public float brakeTorque = 30000f;

    [Tooltip("The vehicle's speed when the physics engine can use different amount of sub-steps (in m/s).")]
    public float criticalSpeed = 5f;
    [Tooltip("Simulation sub-steps when the speed is above critical.")]
    public int stepsBelow = 5;
    [Tooltip("Simulation sub-steps when the speed is below critical.")]
    public int stepsAbove = 1;

    [Tooltip("The vehicle's drive type: rear-wheels drive, front-wheels drive or all-wheels drive.")]
    public DriveWheelType driveType;

    private WheelCollider[] m_Wheels;
    private Transform[] m_WheelTransforms;
    private SkinnedCarController carController;

    // Find all the WheelColliders down in the hierarchy.
    void Start()
    {
        m_Wheels = GetComponentsInChildren<WheelCollider>();
        m_WheelTransforms = new Transform[m_Wheels.Count()];
        carController = GetComponent<SkinnedCarController>();

        for (int i = 0; i < m_Wheels.Length; ++i)
        {
            m_WheelTransforms[i] = m_Wheels[i].transform.GetChild(0);
            //Debug.Log("gameObject name = " + m_WheelTransforms[i].gameObject.name);
        }
    }

    // This is a really simple approach to updating wheels.
    // We simulate a rear wheel drive car and assume that the car is perfectly symmetric at local zero.
    // This helps us to figure our which wheels are front ones and which are rear.
    void Update()
    {
        m_Wheels[0].ConfigureVehicleSubsteps(criticalSpeed, stepsBelow, stepsAbove);

        float angle = maxAngle * Input.GetAxis("Horizontal");
        float torque = maxTorque * Input.GetAxis("Vertical");        
        float handBrake = Input.GetKey(KeyCode.X) ? brakeTorque : 0;

        //Set the driving wheel angle and let the SkiinedCarController handle the transform updates
        carController.drivingWheelAngle = angle;



        //foreach (WheelCollider wheel in m_Wheels)
        for (int i = 0; i < m_Wheels.Count(); ++i)
        {
            // A simple car where front wheels steer while rear ones drive.
            if (m_Wheels[i].transform.localPosition.z > 0)
                m_Wheels[i].steerAngle = angle;

            if (m_Wheels[i].transform.localPosition.z < 0)
            {
                m_Wheels[i].brakeTorque = handBrake;
            }

            if (m_Wheels[i].transform.localPosition.z < 0 && driveType != DriveWheelType.FrontWheelDrive)
            {
                m_Wheels[i].motorTorque = torque;
            }

            if (m_Wheels[i].transform.localPosition.z >= 0 && driveType != DriveWheelType.RearWheelDrive)
            {
                m_Wheels[i].motorTorque = torque;
            }

            //update the transform of the wheels to match that of the wheelColliders
            Quaternion q;
            Vector3 p;
            m_Wheels[i].GetWorldPose(out p, out q);
            m_WheelTransforms[i].rotation = q;
            m_WheelTransforms[i].position = p;

        }
    }
}
