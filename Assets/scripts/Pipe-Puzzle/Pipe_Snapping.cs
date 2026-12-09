using UnityEngine;

public class Pipe_Snapping : MonoBehaviour
{
    [SerializeField] private Transform snapTarget;
    [SerializeField] private float snapDistance = 0.15f;
    [SerializeField] private Transform[] connectionPoints;
    [SerializeField] private string socketTag = "PipeSocket";

    private Rigidbody body;
    private Manager_Pipe_Puzzle puzzleManager;
    private Vector3 snappedPosition;
    private float lockedZRotation;
    private Quaternion lastPuzzleCheckRotation;

    public bool IsSnapped { get; private set; }
    public Transform[] ConnectionPoints => connectionPoints ?? System.Array.Empty<Transform>();

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        puzzleManager = GetComponentInParent<Manager_Pipe_Puzzle>();
    }

    private void LateUpdate()
    {
        if (!IsSnapped)
        {
            return;
        }

        Vector3 eulerAngles = transform.eulerAngles;
        eulerAngles.z = lockedZRotation;
        Quaternion constrainedRotation = Quaternion.Euler(eulerAngles);
        bool rotationChanged = Quaternion.Angle(lastPuzzleCheckRotation, constrainedRotation) > 0.01f;

        if (body != null)
        {
            body.position = snappedPosition;
            body.rotation = constrainedRotation;
        }
        else
        {
            transform.SetPositionAndRotation(snappedPosition, constrainedRotation);
        }

        if (rotationChanged)
        {
            lastPuzzleCheckRotation = constrainedRotation;
            puzzleManager?.NotifyPieceRotated(this);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (IsSnapped || snapTarget == null || other.gameObject.tag != socketTag)
        {
            return;
        }

        Transform socket = other.transform;
        if (socket != snapTarget && !socket.IsChildOf(snapTarget) && !snapTarget.IsChildOf(socket))
        {
            return;
        }

        if (Vector3.Distance(transform.position, snapTarget.position) > snapDistance)
        {
            return;
        }

        SnapToTarget();
    }

    public void SnapToTarget()
    {
        if (IsSnapped || snapTarget == null)
        {
            return;
        }

        Vector3 eulerAngles = transform.eulerAngles;
        lockedZRotation = snapTarget.eulerAngles.z;
        eulerAngles.z = lockedZRotation;
        transform.SetPositionAndRotation(snapTarget.position, Quaternion.Euler(eulerAngles));
        snappedPosition = transform.position;
        lastPuzzleCheckRotation = transform.rotation;
        IsSnapped = true;

        if (body != null)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.isKinematic = true;
        }

        puzzleManager?.NotifyPieceSnapped(this);
    }

    public void ResetSnap()
    {
        IsSnapped = false;
        if (body != null)
        {
            body.isKinematic = false;
        }
    }
}
