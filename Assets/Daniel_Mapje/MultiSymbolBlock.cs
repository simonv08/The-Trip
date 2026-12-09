using UnityEngine;

[System.Serializable]
public class BlockFace
{
    public string symbolId;      // Bijv. "Driehoek", "Cirkel", "4", etc.
    public Transform faceAnchor; // Het lege object dat uit dit vlak wijst (+Z naar buiten, +Y omhoog)
}

public class MultiSymbolBlock : MonoBehaviour
{
    public BlockFace[] faces; // Vul hier in de Inspector alle 6 kanten in!

    /// <summary>
    /// Kijkt welke kant van de kubus momenteel richting 'socketForward' wijst
    /// en geeft het bijbehorende symbool terug (inclusief check of hij rechtop staat).
    /// </summary>
    public string GetVisibleSymbol(Vector3 socketForward, Vector3 socketUp, bool mustBeUpright = true, float tolerance = 25f)
    {
        foreach (BlockFace face in faces)
        {
            if (face.faceAnchor == null) continue;

            // Wijst dit vlak naar voren (richting de speler/opening van het vakje)?
            float forwardAngle = Vector3.Angle(face.faceAnchor.forward, socketForward);

            if (forwardAngle <= tolerance)
            {
                if (!mustBeUpright)
                    return face.symbolId;

                // Check ook of het symbool niet op zijn kop of op zijn kant staat
                float upAngle = Vector3.Angle(face.faceAnchor.up, socketUp);
                if (upAngle <= tolerance)
                {
                    return face.symbolId;
                }
            }
        }
        return null; // Geen geldig symbool naar voren gericht
    }
}