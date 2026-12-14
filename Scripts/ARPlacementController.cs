using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;



public class ARPlacementController : MonoBehaviour
{
    [Header("References")]
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public ARRaycastManager raycastManager;
    public GameObject aircraftPrefab;
    public GameObject placementIndicator;


    [Header("Settings")]
    public float modelScale = 1f;
    public bool faceCamera = true;
    private GameObject placedAircraft;
    private Pose indicatorPose;
    private bool indicatorValid;
    private static readonly List<ARRaycastHit> hits = new();

    void OnEnable() => EnhancedTouchSupport.Enable(); 
   
    void OnDisable() => EnhancedTouchSupport.Disable();

    // Update is called once per frame
    void Update()
    {

        UpdateIndicator();

        if (Touch.activeTouches.Count == 0)
            return;
        var touch = Touch.activeTouches[0];

        if (touch.phase != UnityEngine.InputSystem.TouchPhase.Began)
            return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.finger.index))
            return;

        if (placedAircraft != null)
            return;

        if (indicatorValid)
            PlaceModel(indicatorPose);
    }

    void UpdateIndicator()
    {
        if (placedAircraft != null)
        {
            if (placementIndicator) placementIndicator.SetActive(false);
            return;

        }

        var screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
        indicatorValid = raycastManager.Raycast(
            screenCenter,
            hits,
            TrackableType.PlaneWithinPolygon);

        if (indicatorValid)
        {
            indicatorPose = hits[0].pose;
            if (placementIndicator)
            {
                placementIndicator.SetActive(true);
                placementIndicator.transform.SetPositionAndRotation(
                    indicatorPose.position, indicatorPose.rotation);
            }
        }

        else if (placementIndicator)
        {
            placementIndicator.SetActive(false);
        }
    }


        void PlaceModel (Pose pose)
        {
            Quaternion rot = pose.rotation;
            if (faceCamera)
            {
                Vector3 toCam = Camera.main.transform.position - pose.position;
                toCam.y = 0;
                if (toCam.sqrMagnitude > 0.001f)
                    rot = Quaternion.LookRotation(toCam.normalized, Vector3.up);
            }

            placedAircraft = Instantiate(aircraftPrefab, pose.position, rot);
            placedAircraft.transform.localScale = Vector3.one * modelScale;
        }

        public void ResetPlacement()
        {
            if (placedAircraft != null)
            {
                Destroy(placedAircraft);
                placedAircraft = null;
            }
        }   
    }

