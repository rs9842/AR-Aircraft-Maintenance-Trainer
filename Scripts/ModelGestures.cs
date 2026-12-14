using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class ModelGestures : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float minScale = 0.05f;
    public float maxScale = 1f;
    private Transform model;
    void OnEnable() => EnhancedTouchSupport.Enable();

    // Update is called once per frame
    void Update()
    {
        if (Touch.activeTouches.Count != 2) return;
        if (model == null)
        {
            var part = FindAnyObjectByType<SelectablePart>();
            if (part == null) return;
            model = part.transform.root;
        }

        var t0 = Touch.activeTouches[0];
        var t1 = Touch.activeTouches[1];

        Vector2 p0 = t0.screenPosition;
        Vector2 p1 = t1.screenPosition;
        Vector2 prev0 = p0 - t0.delta;
        Vector2 prev1 = p1 - t1.delta;

        float dist = (p1 - p0).magnitude;
        float prevDist = (prev1 - prev0).magnitude;
        if (prevDist > 1f)
        {
            float s = Mathf.Clamp(model.localScale.x * (dist / prevDist), minScale, maxScale);
            model.localScale = Vector3.one * s; 
        }

        float angle = Vector2.SignedAngle(prev1 - prev0, p1 - p0);
        model.Rotate(0f, -angle, 0f, Space.World);
    }
}
