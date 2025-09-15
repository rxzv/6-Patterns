using UnityEngine;

public class RandomCirclePlacer : PlacementStrategy
{
    [SerializeField] private float _minDistance;
    [SerializeField] private float _maxDistance = 10f;
    
    public override Vector3 SetPosition(Vector3 origin) => 
        new Vector3(
            Random.Range(_minDistance, _maxDistance), 
            0, 
            Random.Range(_minDistance, _maxDistance));
}