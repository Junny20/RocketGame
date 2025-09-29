using TMPro;
using UnityEngine;

public class LandingPad : MonoBehaviour
{
    private TextMeshPro textMesh;

    [SerializeField]
    private int ScoreMultiplier = 1;

    private void Awake()
    {
        textMesh = GetComponentInChildren<TextMeshPro>();

        if (textMesh != null)
        {
            textMesh.text = $"x{ScoreMultiplier}";
        }
        else
        {
            Debug.Log("No TextMeshPro component found in children!");
        }
        
    }

    public int getScoreMultiplier()
    {
        return ScoreMultiplier;
    }
}
