using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Movement : MonoBehaviour
{
   
    [SerializeField] private float _speed;
    [SerializeField] private float _distanceToStop = 1.0f;



    // Update is called once per frame

    protected abstract Vector3 GetTargetPostion();
    

    private void Update()
    {
    
        var target = GetTargetPostion();
        
        if (Vector3.Distance(transform.position, target) <= _distanceToStop)
        {
            return;
        }

        var direction = (target - transform.position).normalized;
        transform.Translate(direction * _speed * Time.deltaTime); 

    }
}
