using UnityEngine;
using BNG;

public class BNGSnapSocket : MonoBehaviour
{
    public string expectedSymbolId;
    public bool mustBeUpright = true;
    public PuzzleManager puzzleManager;

    private SnapZone snapZone;
    private MultiSymbolBlock currentBlock;

    void Awake()
    {
        snapZone = GetComponent<SnapZone>();
        if (snapZone == null)
        {
            Debug.LogError($"Geen BNG SnapZone gevonden op {gameObject.name}.", this);
            enabled = false;
        }
    }

    public void OnBlockSnapped(Grabbable grabbable)
    {
        currentBlock = grabbable != null ? grabbable.GetComponent<MultiSymbolBlock>() : null;
        if (puzzleManager != null) puzzleManager.CheckPuzzle();
    }

    public void OnBlockDetached(Grabbable grabbable)
    {
        currentBlock = null;
        if (puzzleManager != null) puzzleManager.CheckPuzzle();
    }

    public bool IsSolved()
    {
        if (currentBlock == null) return false;
        string visibleSymbol = currentBlock.GetVisibleSymbol(transform.forward, transform.up, mustBeUpright);
        return visibleSymbol == expectedSymbolId;
    }
}