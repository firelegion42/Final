using UnityEngine;

public class PatrolPoints : MonoBehaviour
{
   public GameObject[] Points { get; }
    
    public PatrolPoints(GameObject[] points)
    {
        Points = points;
    }
}
