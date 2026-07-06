using System;
using UnityEngine;

public class test : MonoBehaviour
{
    public GameObject a;
    private void Update()
    {
        transform.position = Vector3.Lerp(transform.position, a.transform.position, 0.01f);
    }
}
