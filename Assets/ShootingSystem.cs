using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class ShootingSystem : MonoBehaviour
{
    public Transform Shootingpoint;
    [SerializeField] GameObject bullet;

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Instantiate(bullet,Shootingpoint.position,transform.rotation);
        }
    }
}
