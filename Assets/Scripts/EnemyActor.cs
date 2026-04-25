using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyActor : Movement
{
    [SerializeField] private Transform _playerTransform;
    
    protected override Vector3 GetTargetPostion()
    {
        return _playerTransform.position;
    }
   

}
