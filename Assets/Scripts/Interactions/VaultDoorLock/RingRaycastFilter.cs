using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// Custom raycast filter for a ring graphic shaped like a disc with one
/// radial protrusion. Rejects clicks in the "phantom" rectangular corners
/// that the RectTransform bounding box includes but which aren't visually
/// part of the ring (or its protrusion).
[RequireComponent(typeof(Graphic))]
public class RingRaycastFilter : MonoBehaviour, ICanvasRaycastFilter
{
    [Header("Ring geometry (local space, pixels)")]
    [Tooltip("Radius of the main circular ring body")]
    public float ringRadius = 100f;

    [Tooltip("How far the protrusion extends beyond ringRadius")]
    public float protrusionLength = 20f;

    [Tooltip("Angular width of the protrusion in degrees, centered on its current rotation")]
    public float protrusionAngularWidth = 15f;

    [Tooltip("Inner radius the protrusion starts at - usually 0 if it's attached to the ring edge inward too, or ringRadius if it only pokes outward")]
    public float protrusionInnerRadius = 0f;

    [Tooltip("Where the protrusion is baked into the sprite art, in the sprite's OWN unrotated local frame (0 = straight up). This does NOT change as the ring rotates - rotation is handled automatically because raycasts already arrive in local space.")]
    public float protrusionLocalAngle = 0f;

    private RectTransform rt;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
    }

    public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
    {
        // Convert screen point into this RectTransform's local space
        Vector2 localPoint;
        bool inside = RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rt, screenPoint, eventCamera, out localPoint);

        if (!inside) return false;

        float distFromCenter = localPoint.magnitude;

        // 1. Inside the main ring body (a simple disc, or annulus if your ring has a hole)
        if (distFromCenter <= ringRadius)
            return true;

        // 2. Inside the protrusion's radial band
        if (distFromCenter > ringRadius && distFromCenter <= ringRadius + protrusionLength)
        {
            // IMPORTANT: localPoint already comes from ScreenPointToLocalPointInRectangle,
            // which converts the click into the RectTransform's LOCAL space - meaning the
            // ring's current rotation has ALREADY been divided out. So clickAngle here is
            // measured in the sprite's own unrotated frame, NOT world/screen space.
            // We must compare it against the protrusion's angle in that SAME unrotated
            // frame (wherever it's baked into the sprite art - usually "up", angle 0),
            // and must NOT reintroduce rt.localEulerAngles.z here, or the two angles end up
            // in mismatched frames and drift apart as soon as the ring rotates.
            float clickAngle = Mathf.Atan2(localPoint.x, localPoint.y) * Mathf.Rad2Deg;
            if (clickAngle < 0) clickAngle += 360f;

            float angleDiff = Mathf.Abs(Mathf.DeltaAngle(clickAngle, protrusionLocalAngle));
            if (angleDiff <= protrusionAngularWidth * 0.5f)
                return true;
        }

        return false;
    }

    private float NormalizeAngle(float angle)
    {
        angle %= 360f;
        if (angle < 0) angle += 360f;
        return angle;
    }

#if UNITY_EDITOR
    [Header("Gizmo settings (editor only)")]
    public Color ringGizmoColor = new Color(0f, 1f, 1f, 0.25f);
    public Color protrusionGizmoColor = new Color(1f, 0.5f, 0f, 0.5f);
    [Tooltip("How many segments to use when drawing the disc/wedge outlines")]
    public int gizmoResolution = 48;

    void OnDrawGizmos()
    {
        if (rt == null) rt = GetComponent<RectTransform>();
        if (rt == null) return;

        // Draw everything in world space, accounting for the RectTransform's
        // current position, rotation and scale so the gizmo lines up with
        // what's actually on screen.
        Matrix4x4 oldMatrix = Gizmos.matrix;
        Gizmos.matrix = rt.localToWorldMatrix;

        // --- Main ring body (disc) ---
        Gizmos.color = ringGizmoColor;
        DrawCircle(Vector3.zero, ringRadius, gizmoResolution);

        // --- Protrusion wedge ---
        // The protrusion is drawn at a fixed angle in the sprite (assumed "up",
        // i.e. local +Y before rotation), so in local space (before the matrix
        // applies rt's rotation) the wedge is always centered on angle 0.
        Gizmos.color = protrusionGizmoColor;
        DrawWedge(protrusionInnerRadius, ringRadius + protrusionLength, protrusionAngularWidth, gizmoResolution);

        Gizmos.matrix = oldMatrix;
    }

    private void DrawCircle(Vector3 center, float radius, int segments)
    {
        if (radius <= 0f) return;
        Vector3 prevPoint = center + LocalAngleToPoint(0f, radius);
        for (int i = 1; i <= segments; i++)
        {
            float angle = 360f * i / segments;
            Vector3 nextPoint = center + LocalAngleToPoint(angle, radius);
            Gizmos.DrawLine(prevPoint, nextPoint);
            prevPoint = nextPoint;
        }
    }

    private void DrawWedge(float innerRadius, float outerRadius, float angularWidth, int segments)
    {
        float halfWidth = angularWidth * 0.5f;
        float startAngle = -halfWidth;
        float endAngle = halfWidth;

        // Outer arc
        Vector3 prevOuter = LocalAngleToPoint(startAngle, outerRadius);
        for (int i = 1; i <= segments; i++)
        {
            float t = startAngle + (endAngle - startAngle) * i / segments;
            Vector3 nextOuter = LocalAngleToPoint(t, outerRadius);
            Gizmos.DrawLine(prevOuter, nextOuter);
            prevOuter = nextOuter;
        }

        // Inner arc (only meaningful if innerRadius > 0, otherwise it's just the center point)
        if (innerRadius > 0f)
        {
            Vector3 prevInner = LocalAngleToPoint(startAngle, innerRadius);
            for (int i = 1; i <= segments; i++)
            {
                float t = startAngle + (endAngle - startAngle) * i / segments;
                Vector3 nextInner = LocalAngleToPoint(t, innerRadius);
                Gizmos.DrawLine(prevInner, nextInner);
                prevInner = nextInner;
            }
        }

        // Radial edges connecting inner/outer at both ends of the wedge
        Gizmos.DrawLine(LocalAngleToPoint(startAngle, innerRadius), LocalAngleToPoint(startAngle, outerRadius));
        Gizmos.DrawLine(LocalAngleToPoint(endAngle, innerRadius), LocalAngleToPoint(endAngle, outerRadius));
    }

    // Converts an angle (0 = up, clockwise-positive to match the sprite-facing
    // convention used in IsRaycastLocationValid) plus a radius into a local-space point.
    private Vector3 LocalAngleToPoint(float angleDegrees, float radius)
    {
        float rad = angleDegrees * Mathf.Deg2Rad;
        float x = radius * Mathf.Sin(rad);
        float y = radius * Mathf.Cos(rad);
        return new Vector3(x, y, 0f);
    }
#endif
}