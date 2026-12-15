using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stream : MonoBehaviour
{
    private LineRenderer lineRenderer = null;

    private Vector3 targetPosition = Vector3.zero;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    private void Start()
    {
        
    }

    public void Begin()
    {

    }

    private IEnumerator BeginPour()
    {
        yield return null;
    }

    //private Vector3 FindEndPoint()
    //{

    //}

}
