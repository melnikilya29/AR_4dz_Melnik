using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaterialChanger : MonoBehaviour
{
    [SerializeField] private Color _hovercolor;
    [SerializeField] private Color _clickcolor;
    [SerializeField] private Camera _camera;
    [SerializeField] private LayerMask _layerMask;

    // Start is called before the first frame update
    private List<int> _clickedObjectsID = new List<int>();

    private int _lastObjectHitedID;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = _camera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100, _layerMask))
        {
            if(_lastObjectHitedID == hit.transform.GetInstanceID())
            {
                return;
            }

            if(_clickedObjectsID.Contains(hit.transform.GetInstanceID()))
            {
                return;
            }


            var material = hit.transform.GetComponent<MeshRenderer>().material;
            material.SetColor("_Color", _hovercolor);

            if(Input.GetMouseButtonDown(0))
            {
                material.SetColor("_Color", _clickcolor);
                _clickedObjectsID.Add(hit.transform.GetInstanceID());
            }
        }
        else
        {
            _lastObjectHitedID = -1;
        }
    }
}
