using UnityEngine;

public class GhostTrail : MonoBehaviour
{
    public float spawnInterval = 0.08f;
    public float ghostLifetime = 0.35f;
    public Color ghostColor = new Color(1f, 0.4f, 0.9f, 0.35f);

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnGhost();
        }
    }

    private void SpawnGhost()
    {
        MeshFilter mf = GetComponent<MeshFilter>();
        MeshRenderer mr = GetComponent<MeshRenderer>();
        if (mf == null || mr == null || mf.sharedMesh == null)
            return;

        GameObject ghost = new GameObject(name + "_Ghost");
        ghost.transform.SetPositionAndRotation(transform.position, transform.rotation);
        ghost.transform.localScale = transform.lossyScale;

        ghost.AddComponent<MeshFilter>().sharedMesh = mf.sharedMesh;
        MeshRenderer ghostRenderer = ghost.AddComponent<MeshRenderer>();

        Material mat = new Material(mr.sharedMaterial);
        mat.color = ghostColor;
        ghostRenderer.sharedMaterial = mat;

        Destroy(ghost, ghostLifetime);
    }
}