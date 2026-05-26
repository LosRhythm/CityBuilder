using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    [SerializeField] InputManager _inputManager;
    [SerializeField] GameObject _testPrefab;
    [SerializeField] Material _material;

    Vector3 mousePosition;

    void Update()
    {
       
        mousePosition = _inputManager.GetSelectedPosition();
        _testPrefab.transform.position = mousePosition;
        _material.SetVector("_MousePos", mousePosition);
    }

}
