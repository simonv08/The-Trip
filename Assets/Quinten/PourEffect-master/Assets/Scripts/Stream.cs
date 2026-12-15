using System.Collections;
using UnityEngine;

public class Stream : MonoBehaviour
{
    public float streamSpeed = 3f;   // hoe snel de stream naar beneden valt

    private LineRenderer lineRenderer = null;
    private ParticleSystem splashParticle = null;

    private Coroutine pourRoutine = null;
    private Vector3 targetPosition = Vector3.zero;
    private bool hitCollider = false;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        splashParticle = GetComponentInChildren<ParticleSystem>();
    }

    private void Start()
    {
        MoveToPosition(0, transform.position);
        MoveToPosition(1, transform.position);
    }

    public void Begin()
    {
        StartCoroutine(UpdateParticle());
        pourRoutine = StartCoroutine(BeginPour());
    }

    private IEnumerator BeginPour()
    {
        while (gameObject.activeSelf)
        {
            targetPosition = FindEndPoint();

            MoveToPosition(0, transform.position);
            AnimateToPosition(1, targetPosition);

            yield return null;
        }
    }

    public void End()
    {
        StopCoroutine(pourRoutine);
        pourRoutine = StartCoroutine(EndPour());
    }

    private IEnumerator EndPour()
    {
        while (!HasReachedPosition(0, targetPosition))
        {
            AnimateToPosition(0, targetPosition);
            AnimateToPosition(1, targetPosition);

            yield return null;
        }

        Destroy(gameObject);
    }

    private Vector3 FindEndPoint()
    {
        Ray ray = new Ray(transform.position, Vector3.down);
        RaycastHit[] hits = Physics.RaycastAll(ray, Mathf.Infinity, ~0, QueryTriggerInteraction.Ignore);

        float closest = float.MaxValue;
        RaycastHit best = new RaycastHit();
        hitCollider = false;

        foreach (RaycastHit h in hits)
        {
            // alleen de fles zelf negeren
            if (transform.parent != null && h.collider.transform.IsChildOf(transform.parent)) continue;

            if (h.distance < closest)
            {
                closest = h.distance;
                best = h;
                hitCollider = true;
            }
        }

        // geen collider onder de stream: blijf gewoon naar beneden vallen
        return hitCollider ? best.point : ray.GetPoint(100f);
    }

    private void MoveToPosition(int index, Vector3 position)
    {
        lineRenderer.SetPosition(index, position);
    }

    private void AnimateToPosition(int index, Vector3 position)
    {
        Vector3 currentPoint = lineRenderer.GetPosition(index);
        Vector3 newPosition = Vector3.MoveTowards(currentPoint, position, Time.deltaTime * streamSpeed);
        lineRenderer.SetPosition(index, newPosition);
    }

    private bool HasReachedPosition(int index, Vector3 position)
    {
        Vector3 currentPosition = lineRenderer.GetPosition(index);
        return currentPosition == position;
    }

    private IEnumerator UpdateParticle()
    {
        while (gameObject.activeSelf)
        {
            splashParticle.gameObject.transform.position = targetPosition;

            bool isHitting = hitCollider && HasReachedPosition(1, targetPosition);
            splashParticle.gameObject.SetActive(isHitting);

            yield return null;
        }
    }
}