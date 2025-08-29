using UnityEngine;

public class EndlessBackground : MonoBehaviour
{
    [SerializeField] float resetThreshold = 22f;
    
    private float totalDistanceMoved = 0f;

    public static EndlessBackground Instance;
    void Awake()
    {
        Instance = this;
    }

    public void MoveBackground()
    {
        transform.Translate(Vector3.left * Globals.WorldTravelSpeed * Time.deltaTime);
        totalDistanceMoved += Globals.WorldTravelSpeed * Time.deltaTime;

        if (totalDistanceMoved >= resetThreshold)
        {
            transform.position += Vector3.right * totalDistanceMoved;
            totalDistanceMoved = 0f;
        }
    }
}