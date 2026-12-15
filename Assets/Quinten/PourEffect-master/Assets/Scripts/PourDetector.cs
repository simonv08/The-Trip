using UnityEngine;

public class PourDetector : MonoBehaviour
{
    public int pourThreshold = 80;
    public Vector3 localNeckAxis = Vector3.up;
    public Transform origin = null;
    public GameObject streamPrefab = null;

    [Header("Water")]
    public Renderer liquidRenderer = null;
    public string fillProperty = "_Hoe_vol";
    public float drainSpeed = 0.03f;
    public float emptyFill = 0.4027927f;   // bij deze waarde is de fles leeg

    private bool isPouring = false;
    private Stream currentStream = null;
    private float currentFill = 0.7f;

    private void Start()
    {
        if (!liquidRenderer.material.HasProperty(fillProperty))
        {
            Debug.LogWarning("Property '" + fillProperty + "' bestaat niet in de shader. Check de Reference-naam.");
            return;
        }

        currentFill = liquidRenderer.material.GetFloat(fillProperty);
    }

    private void Update()
    {
        bool pourCheck = CalculatePourAngle() > pourThreshold && currentFill > emptyFill;

        if (isPouring != pourCheck)
        {
            isPouring = pourCheck;

            if (isPouring)
                StartPour();
            else
                EndPour();
        }

        if (isPouring)
            DrainLiquid();
    }

    private void DrainLiquid()
    {
        currentFill = Mathf.MoveTowards(currentFill, emptyFill, drainSpeed * Time.deltaTime);
        liquidRenderer.material.SetFloat(fillProperty, currentFill);

        if (currentFill <= emptyFill)
        {
            liquidRenderer.enabled = false;   // vloeistof verdwijnt
        }
    }

    private void StartPour()
    {
        print("Start");
        currentStream = CreateStream();
        currentStream.Begin();
    }

    private void EndPour()
    {
        print("End");
        if (currentStream != null)
        {
            currentStream.End();
            currentStream = null;
        }
    }

    private float CalculatePourAngle()
    {
        Vector3 neckDirection = transform.TransformDirection(localNeckAxis);
        return Vector3.Angle(Vector3.up, neckDirection);
    }

    private Stream CreateStream()
    {
        GameObject streamObject = Instantiate(streamPrefab, origin.position, Quaternion.identity, transform);
        return streamObject.GetComponent<Stream>();
    }
}