using UnityEngine;

public class OnDeath : MonoBehaviour
{
    public float pointsToGive;
    public GameObject particles;
    pointsScript points;
    public void OnDeathParticleSystem()
    {
        points = FindAnyObjectByType<pointsScript>();
        Instantiate(particles, transform.position, Quaternion.identity);
        Destroy(particles, 5);
        points.ChangePoints(pointsToGive);
        Destroy(this.gameObject);
        
    }
}
