using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace CollectGame.Course
{
    public sealed class VrSimulatorMode : MonoBehaviour
    {
        [SerializeField] GameObject simulator;

        void Start()
        {
            var displays = new List<XRDisplaySubsystem>();
            SubsystemManager.GetSubsystems(displays);
            simulator.SetActive(!displays.Exists(display => display.running));
        }
    }
}
