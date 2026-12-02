using System;
using UnityEngine;

public class RestSpotCloseController: MonoBehaviour
{
    public void EndRest()
    {
        RestSpotManager.Instance.ExitRestSpot();
    } 
}
