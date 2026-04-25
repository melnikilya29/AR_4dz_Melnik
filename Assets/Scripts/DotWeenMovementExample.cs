using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class DotWeenMovementExample : MonoBehaviour
{
   
    // Start is called before the first frame update
    [SerializeField] private float _timeToMove;
    [SerializeField] private Transform _target;
    [SerializeField] private Ease _ease = Ease.Linear;
    void Start()
    {

    }

    // Update is called once per frame
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            transform.DOMove(_target.position, _timeToMove).SetEase(_ease);
        }
    }

}
