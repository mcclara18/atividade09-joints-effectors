using UnityEngine;

/// <summary>
/// Desenha visualmente no Game View a conexão física dos Joints 2D
/// (corda do DistanceJoint2D, mola em zigue-zague do SpringJoint2D ou trilho do SliderJoint2D).
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class JointVisualLine : MonoBehaviour
{
    public enum VisualStyle
    {
        Rope,
        SpringZigZag,
        SliderRail
    }

    public VisualStyle style = VisualStyle.Rope;
    public Vector2 worldAnchorA;
    public Vector2 worldAnchorB;
    public Color lineColor = Color.white;
    public float lineWidth = 0.08f;
    public int springCoils = 8;
    public float springAmplitude = 0.24f;

    private LineRenderer lr;
    private AnchoredJoint2D anchoredJoint;

    private void Awake()
    {
        lr = GetComponent<LineRenderer>();
        anchoredJoint = GetComponent<AnchoredJoint2D>();
        ConfigureRenderer();
    }

    private void ConfigureRenderer()
    {
        if (lr == null) return;
        Shader shader = Shader.Find("Sprites/Default");
        if (shader != null)
            lr.material = new Material(shader);
        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;
        lr.startColor = lineColor;
        lr.endColor = lineColor;
        lr.useWorldSpace = true;
        lr.sortingOrder = 1;
        lr.numCapVertices = 4;
    }

    private void LateUpdate()
    {
        if (lr == null) return;

        if (style == VisualStyle.SliderRail)
        {
            lr.positionCount = 2;
            lr.SetPosition(0, new Vector3(worldAnchorA.x, worldAnchorA.y, 0f));
            lr.SetPosition(1, new Vector3(worldAnchorB.x, worldAnchorB.y, 0f));
            return;
        }

        Vector3 startPos = transform.position;
        Vector3 endPos = new Vector3(worldAnchorA.x, worldAnchorA.y, 0f);

        if (anchoredJoint != null)
        {
            startPos = transform.TransformPoint(anchoredJoint.anchor);
            endPos = anchoredJoint.connectedBody != null
                ? anchoredJoint.connectedBody.transform.TransformPoint(anchoredJoint.connectedAnchor)
                : new Vector3(anchoredJoint.connectedAnchor.x, anchoredJoint.connectedAnchor.y, 0f);
        }

        if (style == VisualStyle.Rope)
        {
            lr.positionCount = 2;
            lr.SetPosition(0, startPos);
            lr.SetPosition(1, endPos);
        }
        else if (style == VisualStyle.SpringZigZag)
        {
            int points = Mathf.Max(4, springCoils * 2 + 2);
            lr.positionCount = points;
            Vector3 diff = endPos - startPos;
            Vector3 dir = diff.normalized;
            Vector3 perp = new Vector3(-dir.y, dir.x, 0f);

            lr.SetPosition(0, startPos);
            for (int i = 1; i < points - 1; i++)
            {
                float t = (float)i / (points - 1);
                float side = (i % 2 == 0) ? 1f : -1f;
                Vector3 p = Vector3.Lerp(startPos, endPos, t) + perp * (side * springAmplitude);
                lr.SetPosition(i, p);
            }
            lr.SetPosition(points - 1, endPos);
        }
    }
}
