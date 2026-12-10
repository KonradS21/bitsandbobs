using System.Collections.Generic;
using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    [SerializeField] AudioClip hitSound;
    public Transform PatrolRoute;
    public List<Transform> Locations = new List<Transform>();
    private int _locationIndex = 0;
    private int _lives = 3;
    private UnityEngine.AI.NavMeshAgent _agent;
    public Transform Player;
    public GameBehaviour GameManager;
    public float DetectionRange = 20f;
    public float AttackRange = 10f;
    public int attackDamage = 20;
    public float attackCooldown = 2f;
    private float nextAttackTime = 0f;
    public int EnemyLives
    {
        get { return _lives; }
        private set
        {
            _lives = value;
            if (_lives <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        InitializePatrolRoute();
        MoveToNextPatrolLocation();
    }

    void InitializePatrolRoute()
    {
        foreach (Transform child in PatrolRoute)
        {
            Locations.Add(child);
        }
    }
    void MoveToNextPatrolLocation()
    {
        if (Locations.Count == 0)
            return;
        _locationIndex = (_locationIndex + 1) % Locations.Count;
        _agent.destination = Locations[_locationIndex].position;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Bullet(Clone)")
        {
            EnemyLives -= 1;
            if (hitSound != null)
            {
                AudioSource.PlayClipAtPoint(hitSound, transform.position);
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (Player == null || _agent == null)
            return;

        float distance = Vector3.Distance(transform.position, Player.position);

        if (distance <= DetectionRange)
        {
            if (distance <= AttackRange)
            {
                _agent.isStopped = true;

                if (Time.time >= nextAttackTime && GameManager != null)
                {
                    GameManager.Health -= attackDamage;
                    nextAttackTime = Time.time + attackCooldown;
                }
            }
            else
            {
                _agent.isStopped = false;
                _agent.SetDestination(Player.position);
            }
        }
        else
        {
            _agent.isStopped = false;

            if (_agent.remainingDistance < 0.2f && !_agent.pathPending)
            {
                MoveToNextPatrolLocation();
            }
        }
    }
}
