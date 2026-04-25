using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseCursorPlayerMovement : Movement
{
    [SerializeField] private Camera _camera;
    [SerializeField] private float _rayLength = 100.0f;
    [SerializeField] private LayerMask _layerMask;
    //[SerializeField] private float _distanceToStop = 1.0f;

    private Vector3 _lastHitPoint;

    protected override Vector3 GetTargetPostion()
    {
        Ray ray = _camera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, _rayLength, _layerMask))
        {


            _lastHitPoint = hit.point;

            return _lastHitPoint;

        }
    }
}

   
    
   
