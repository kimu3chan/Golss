using UnityEngine;
using System.Collections;


//Controls the car's doors, lights and windows
public class SkinnedCarController : MonoBehaviour
{
    [Header("Driving Wheel")]
    public Transform drivingWheel;              //transform of the driving wheel
    public float drivingWheelAngle;             //the desired angle for the driving wheel
    private Quaternion initialDrivingQuat;      //the neutral quaternion of the driving wheel

    [Tooltip("How fast the wheel should rotate")]
    public float drivingWheelSpeed = 2;

    [Header("Doors")]
    public Transform doorLeft;
    public Transform doorRight;

    [Header("Hood/Trunk")]
    public Transform hood;
    public Transform trunk;

    [Header("Lights")]
    public CarLight headlightLeft;
    public CarLight headlightRight,
                    frontBottomLeft,
                    frontBottomRight,
                    headlightSideALeft,
                    headlightSideARight,
                    headlightSideBLeft,
                    headlightSideBRight,
                    redLightLeft,
                    redLightRight,
                    tailLightLeft,
                    tailLightRight,
                    yellowLightLeft,
                    yellowLightRight;

    public bool bShouldOpenDoorRight = false;
    public bool bShouldOpenDoorLeft = false;
    public bool bShouldOpenTrunk = false;
    public bool bShouldOpenHood = false;

    Vector3 doorLeftOpen = new Vector3(0, -60, 0);
    Vector3 doorLeftClosed = new Vector3(0, -90, 0);

    Vector3 doorRightOpen = new Vector3(0, -120, 0);
    Vector3 doorRightClosed = new Vector3(0, -90, 0);

    Vector3 trunkOpen = new Vector3(0, -90, -45);
    Vector3 trunkClosed = new Vector3(0, -90, 0);

    Vector3 hoodOpen = new Vector3(0, -90, 45);
    Vector3 hoodClosed = new Vector3(0, -90, 0);

    void Awake()
    {
        initialDrivingQuat = drivingWheel.localRotation;
    }

    void LateUpdate()
    {
        UpdateDoors();

    }

    private void UpdateDoors()
    {
        if (bShouldOpenDoorLeft)
            doorLeft.localRotation = Quaternion.Slerp(doorLeft.localRotation, Quaternion.Euler(doorLeftOpen), Time.deltaTime * 2);
        else doorLeft.localRotation = Quaternion.Slerp(doorLeft.localRotation, Quaternion.Euler(doorLeftClosed), Time.deltaTime * 2);

        if (bShouldOpenDoorRight)
            doorRight.localRotation = Quaternion.Slerp(doorRight.localRotation, Quaternion.Euler(doorRightOpen), Time.deltaTime * 2);
        else doorRight.localRotation = Quaternion.Slerp(doorRight.localRotation, Quaternion.Euler(doorRightClosed), Time.deltaTime * 2);

        if (bShouldOpenTrunk)
            trunk.localRotation = Quaternion.Slerp(trunk.localRotation, Quaternion.Euler(trunkOpen), Time.deltaTime * 2);
        else trunk.localRotation = Quaternion.Slerp(trunk.localRotation, Quaternion.Euler(trunkClosed), Time.deltaTime * 2);

        if (bShouldOpenHood)
            hood.localRotation = Quaternion.Slerp(hood.localRotation, Quaternion.Euler(hoodOpen), Time.deltaTime * 2);
        else hood.localRotation = Quaternion.Slerp(hood.localRotation, Quaternion.Euler(hoodClosed), Time.deltaTime * 2);

        //Update driving wheel rotation
        Quaternion desiredDrivingQuat = initialDrivingQuat * Quaternion.Euler(-drivingWheelAngle, 0, 0);
        desiredDrivingQuat = Quaternion.Slerp(drivingWheel.localRotation, desiredDrivingQuat, Time.deltaTime * drivingWheelSpeed);
        drivingWheel.localRotation = desiredDrivingQuat;
    }

    ////***************** Opening/closing hood, trunk and doors

    public void OpenDoorRight(bool param)
    {
        bShouldOpenDoorRight = param;
    }

    public void OpenDoorLeft(bool param)
    {
        bShouldOpenDoorLeft = param;
    }

    public void OpenHood(bool param)
    {
        bShouldOpenTrunk = param;
    }

    public void OpenTrunk(bool param)
    {
        bShouldOpenHood = param;
    }



    //*****************  The following methods control lights
    public void HeadlightsOn(bool param)
    {
        if (headlightLeft == null) Debug.Log("headlight null.");

        headlightLeft.LightsOn(param);
        headlightRight.LightsOn(param);
    }

    public void HeadlightsBlinking(bool param)
    {
        headlightLeft.LightsBlinking(param);
        headlightRight.LightsBlinking(param);
    }

    public void TaillightsOn(bool param)
    {
        if (headlightLeft == null) Debug.Log("headlight null.");

        tailLightLeft.LightsOn(param);
        tailLightRight.LightsOn(param);
    }

    public void TaillightsBlinking(bool param)
    {
        tailLightLeft.LightsBlinking(param);
        tailLightRight.LightsBlinking(param);
    }

    public void HeadlightsSideAOn(bool param)
    {
        headlightSideALeft.LightsOn(param);
        headlightSideARight.LightsOn(param);
    }

    public void HeadlightsSideABlinking(bool param)
    {
        headlightSideALeft.LightsBlinking(param);
        headlightSideARight.LightsBlinking(param);
    }

    public void HeadlightsSideBOn(bool param)
    {
        headlightSideBLeft.LightsOn(param);
        headlightSideBRight.LightsOn(param);
    }

    public void HeadlightsSideBBlinking(bool param)
    {
        headlightSideBLeft.LightsBlinking(param);
        headlightSideBRight.LightsBlinking(param);
    }

    public void RedLightsOn(bool param)
    {
        redLightLeft.LightsOn(param);
        redLightRight.LightsOn(param);
    }

    public void RedLightsBlinking(bool param)
    {
        redLightLeft.LightsBlinking(param);
        redLightRight.LightsBlinking(param);
    }

    public void YellowLightsOn(bool param)
    {
        yellowLightLeft.LightsOn(param);
        yellowLightRight.LightsOn(param);
    }

    public void YellowLightsBlinking(bool param)
    {
        yellowLightLeft.LightsBlinking(param);
        yellowLightRight.LightsBlinking(param);
    }

    public void FrontBottomLightsOn(bool param)
    {
        frontBottomLeft.LightsOn(param);
        frontBottomRight.LightsOn(param);
    }

    public void FrontBottomLightsBlinking(bool param)
    {
        frontBottomLeft.LightsBlinking(param);
        frontBottomRight.LightsBlinking(param);
    }


}
