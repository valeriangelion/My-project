using UnityEngine;

public class GrapplingHook : MonoBehaviour
{
    [SerializeField] private float grapplelenght;
    [SerializeField] private LayerMask grapplelayer;
    [SerializeField] private LineRenderer rope;

    private Vector3 grapplepoint;
    private DistanceJoint2D joint;

    void Start()
    {
        joint = GetComponent<DistanceJoint2D>();
        joint.enabled = false;
        rope.enabled = false;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit2D hit = Physics2D.Raycast(
                origin: Camera.main.ScreenToWorldPoint(Input.mousePosition),
                direction: Vector2.zero,
                distance: Mathf.Infinity,
                layerMask: grapplelayer
            );

            if (hit.collider != null)
            {
                grapplepoint = hit.point;
                grapplepoint.z = 0;
                joint.connectedAnchor = grapplepoint;
                joint.enabled = true;
                joint.distance = grapplelenght;
                rope.SetPosition(0, grapplepoint);
                rope.SetPosition(1, transform.position);
                rope.enabled = true;
            }
        }

        if(Input.GetMouseButtonUp(0))
        {
            joint.enabled = false;
            rope.enabled = false;
        }

        if(rope.enabled == true)
        {
            rope.SetPosition(1, transform.position);
        }
    }
}

