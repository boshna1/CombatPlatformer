using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
public class _Tagger : _EnemyBase
{ 
    [SerializeField] List<Transform> _patrolPositions;
    [SerializeField] int listIndex;
    Rigidbody rb;
    [SerializeField] int _moveDirection;

    [SerializeField] float _groundDetectionDistance = 10;

       // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base._meshRenderer = GetComponent<MeshRenderer>();
        base._currentHP = base._maxHP;
        rb = GetComponent<Rigidbody>();
        _patrolPositions = transform.parent.GetComponent<_TaggerSpawner>()._patrolPositions;
        GetDirection();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(_moveDirection * base._moveSpeed, rb.linearVelocity.y);
        Vector3 rayVec = new Vector3(transform.position.x + Mathf.Sign((float)_moveDirection) * 1.25f, transform.position.y, transform.position.z);
        if (Physics.Raycast(rayVec, Vector3.down, out RaycastHit hit, _groundDetectionDistance))
        {
            Debug.DrawRay(rayVec, Vector3.down * hit.distance, Color.green);
        }
        else
        {
            Debug.DrawRay(rayVec, Vector3.down * _groundDetectionDistance, Color.red);
            GetDirection();
        }
    }

    void GetDirection()
    {
        listIndex++;
        if (listIndex > _patrolPositions.Count - 1)
        {
            listIndex = 0;
        }
        _moveDirection = Mathf.RoundToInt(((_patrolPositions[listIndex].transform.position - transform.position).normalized).x);
        
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            //damage(base.damage);
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("TaggerPatrol"))
        {
            GetDirection();
        }
    }
}
