using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;
    private Transform playerTransform;
    [SerializeField] private float smoothSpeed;
    [SerializeField] private float minX, maxX, minY, maxY;
    public bool targetPlayer;

    private void Awake()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<AttackMgr>().transform;
    }

    private void FixedUpdate()
    {
        if (target == null || targetPlayer)
        {
            target = playerTransform;
        }

        else
        {

        }

        transform.position = Vector3.Lerp(transform.position, new Vector3(target.position.x, target.position.y, transform.position.z), smoothSpeed * Time.deltaTime);

            transform.position = new Vector3(Mathf.Clamp(transform.position.x, minX, maxX),
                                             Mathf.Clamp(transform.position.y, minY, maxY),
                                             transform.position.z);
        
    }

}
