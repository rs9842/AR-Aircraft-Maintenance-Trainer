using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using TMPro;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;


public class PartSelector : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Camera arCamera;
    public TMP_Text nameText;
    public TMP_Text descriptionText;
    public GameObject labelPanel;

    void OnEnable() => EnhancedTouchSupport.Enable();

    // Update is called once per frame
    void Update()
    {
        if (Touch.activeTouches.Count == 0) return;
        var touch = Touch.activeTouches[0];
        if (touch.phase != UnityEngine.InputSystem.TouchPhase.Began) return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.finger.index))
            return;

        Ray ray = arCamera.ScreenPointToRay(touch.screenPosition);
        bool hitPart = false;

        if (Physics.Raycast(ray, out RaycastHit hit, 20f))
        {
            var part = hit.collider.GetComponentInParent<SelectablePart>();
            if (part != null)
            {
                hitPart = true;
                labelPanel.SetActive(true);
                nameText.text = part.partName;
                descriptionText.text = part.description;
            }
        }

        if (!hitPart)
            labelPanel.SetActive(false);
        
    }
}
