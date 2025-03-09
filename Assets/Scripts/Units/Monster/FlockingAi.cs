using UnityEngine;
using System.Collections.Generic;

public class FlockingAI : MonoBehaviour
{
    [Header("Flocking Settings")]
    public float cohesionWeight = 0.15f;
    public float separationWeight = 2f;
    public float alignmentWeight = 0.15f;
    public float neighborRadius = 5f;
    public float separationRadius = 5f;
    public LayerMask flockLayer;
    
    private Vector3 velocity;
    private List<FlockingAI> neighbors = new List<FlockingAI>();

    void FixedUpdate()
    {
        FindNeighbors();
        Vector3 cohesion = Cohesion() * cohesionWeight;
        Vector3 separation = Separation() * separationWeight;
        Vector3 alignment = Alignment() * alignmentWeight;
        
        Vector3 flockingForce = cohesion + separation + alignment;
        ApplyMovement(flockingForce);
    }
    
    void FindNeighbors()
    {
        neighbors.Clear();
        Collider[] colliders = Physics.OverlapSphere(transform.position, neighborRadius, flockLayer);
        foreach (Collider collider in colliders)
        {
            if (collider != this && collider.TryGetComponent(out FlockingAI boid))
            {
                neighbors.Add(boid);
            }
        }
    }
    
    Vector3 Cohesion()
    {
        if (neighbors.Count == 0) return Vector3.zero;
        Vector3 center = Vector3.zero;
        foreach (var neighbor in neighbors)
        {
            center += neighbor.transform.position;
        }
        center /= neighbors.Count;
        return (center - transform.position).normalized;
    }
    
    Vector3 Separation()
    {
        if (neighbors.Count == 0) return Vector3.zero;
        Vector3 move = Vector3.zero;
        int count = 0;
        foreach (var neighbor in neighbors)
        {
            if (Vector3.Distance(transform.position, neighbor.transform.position) < separationRadius)
            {
                move += transform.position - neighbor.transform.position;
                count++;
            }
        }
        if (count > 0) move /= count;
        return move.normalized;
    }
    
    Vector3 Alignment()
    {
        if (neighbors.Count == 0) return Vector3.zero;
        Vector3 averageVelocity = Vector3.zero;
        foreach (var neighbor in neighbors)
        {
            averageVelocity += neighbor.velocity;
        }
        averageVelocity /= neighbors.Count;
        return averageVelocity.normalized;
    }
    
    public void ApplyMovement(Vector3 moveDirection)
    {
        velocity = moveDirection;
        transform.position += velocity * Time.deltaTime;
    }
    
    public Vector3 GetFlockingForce()
    {
        return Cohesion() * cohesionWeight + Separation() * separationWeight + Alignment() * alignmentWeight;
    }
}
