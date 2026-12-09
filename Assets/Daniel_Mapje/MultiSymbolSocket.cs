using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class MultiSymbolSocket : MonoBehaviour
{
    public string expectedSymbolId;
    public bool mustBeUpright = true;
    public PuzzleManager puzzleManager;

    private XRSocketInteractor socket;
    private MultiSymbolBlock currentBlock;

    void Awake()
    {
        socket = GetComponent<XRSocketInteractor>();
        socket.hoverEntered.AddListener(OnBlockHover);
        socket.selectEntered.AddListener(OnBlockInserted);
        socket.selectExited.AddListener(OnBlockRemoved);
    }

    // Zorgt ervoor dat de socket het blokje vastklikt in de 90-graden draaiing waarmee de speler hem vasthoudt
    private void OnBlockHover(HoverEnterEventArgs args)
    {
        if (socket.attachTransform == null) return;

        Transform blockTransform = args.interactableObject.transform;

        // Bereken de huidige rotatie van het blokje ten opzichte van de socket en rond af op 90 graden
        Quaternion localRot = Quaternion.Inverse(transform.rotation) * blockTransform.rotation;
        Vector3 euler = localRot.eulerAngles;
        euler.x = Mathf.Round(euler.x / 90f) * 90f;
        euler.y = Mathf.Round(euler.y / 90f) * 90f;
        euler.z = Mathf.Round(euler.z / 90f) * 90f;

        socket.attachTransform.localRotation = Quaternion.Euler(euler);
    }

    private void OnBlockInserted(SelectEnterEventArgs args)
    {
        currentBlock = args.interactableObject.transform.GetComponent<MultiSymbolBlock>();
        if (puzzleManager != null) puzzleManager.CheckPuzzle();
    }

    private void OnBlockRemoved(SelectExitEventArgs args)
    {
        currentBlock = null;
        if (puzzleManager != null) puzzleManager.CheckPuzzle();
    }

    public bool IsSolved()
    {
        if (currentBlock == null) return false;

        // Vraag aan het blokje welk symbool er momenteel naar voren (+Z van de socket) wijst
        string visibleSymbol = currentBlock.GetVisibleSymbol(transform.forward, transform.up, mustBeUpright);
        return visibleSymbol == expectedSymbolId;
    }
}