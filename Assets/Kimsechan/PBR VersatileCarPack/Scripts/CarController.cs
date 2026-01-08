using UnityEngine;
using System.Collections;

public class CarController : MonoBehaviour
{
    [Header("Doors")]
    public CarAccessory doorLeft;
    public CarAccessory doorRight;

    [Header("Hood/Trunk")]
    public CarAccessory hood;
    public CarAccessory trunk;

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

    void Awake()
    {

    }

    ////***************** Opening/closing hood, trunk and doors

    public void OpenDoorRight(bool param)
    {
        doorRight.ShouldOpen(param);
    }

    public void OpenDoorLeft(bool param)
    {
        doorLeft.ShouldOpen(param);
    }

    public void OpenHood(bool param)
    {
        hood.ShouldOpen(param);
    }

    public void OpenTrunk(bool param)
    {
        trunk.ShouldOpen(param);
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
