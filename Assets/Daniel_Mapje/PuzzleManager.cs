using UnityEngine;
using UnityEngine.Events;

public class PuzzleManager : MonoBehaviour
{
    public BNGSnapSocket[] sockets;
    public UnityEvent onPuzzleSolved;
    private bool solved = false;
    public Animator puzzleAnimator;
    public Animator puzzleAnimator2;

    public void CheckPuzzle()
    {
        if (solved) return;

        foreach (BNGSnapSocket socket in sockets)
        {
            if (socket == null || !socket.IsSolved())
            {
                return;
            }
        }

        solved = true;
        onPuzzleSolved?.Invoke();
    }

    public void openDeur()
    {
        if (puzzleAnimator != null)
        {
            puzzleAnimator.SetTrigger("Open");
            puzzleAnimator2.SetTrigger("OpenDeurtje");
        }
    }
}