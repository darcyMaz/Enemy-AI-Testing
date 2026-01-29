using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

/**
 * Change I'd like to do: this class accepts a function or a class that represents different AI options.
 * So like, all enemies get this controller but you gotta choose which AI to give it.
 * For now, just put the main AI in here.
 */


public class EnemyController : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform player;
    public LayerMask whatIsGround, whatIsPlayer;
    public float health;

    // Patroling
    public Vector3 walkPoint;
    public bool walkPointSet;
    public float walkPointRange;

    // Attacking
    public float timeBetweenAttacks;
    bool alreadyAttacked;
    public GameObject projectileGO;

    // Ok we can calculate the neccesary launch speeds to accuaratly hit the player.
    // And then we can add some randomness so that the enemy is not killer accurate.
    float verticalLaunchSpeed = 8f;
    float horizontalLaunchSpeed = 8f;

    // States
    public float sightRange, attackRange;
    // Why are these two public?
    bool playerInSightRange, playerInAttackRange;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        player = GameObject.Find("Player").transform;
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        // Check for sight and attack range
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);

        // Is it good to call the functions directly or have them be called in a different way?
        if (!playerInSightRange && !playerInAttackRange) Patroling();
        else if (playerInSightRange && !playerInAttackRange) ChasePlayer();
        else if (playerInAttackRange && playerInSightRange) AttackPlayer();
    }
    private void Patroling()
    {
        if (!walkPointSet) SearchWalkPoint();

        if (walkPointSet)
            agent.SetDestination(walkPoint);

        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        // Walkpoint has been reached
        if (distanceToWalkPoint.magnitude  < 1f)
        {
            walkPointSet = false;
        }
    }    

    private void SearchWalkPoint()
    {
        // Calculate random point in range
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);
        
        // This is asking if we're on the ground in order to move.
        // I can imagine that this could fail for some reason and I'd have to remove it partially.
        if (Physics.Raycast(walkPoint, -transform.up, 2f, whatIsGround))
        {
            Debug.Log(" Walk point was reset to be true.");
            walkPointSet = true;
        }
    }

    private void ChasePlayer()
    {
        agent.SetDestination(player.position);
    }

    private void AttackPlayer()
    {
        // Enemy does not move when attacking
        agent.SetDestination(transform.position);

        transform.LookAt(player);

        if (!alreadyAttacked)
        {
            /// Attacking code
            // Make a projectile and get its rigidbody.
            // Make the projectile spawn in the enemy and make it a trigger that the player can feel.
            Projectile projectile = Instantiate(projectileGO, transform.position + (transform.forward * 2), Quaternion.identity).GetComponent<Projectile>();
            projectile.SetTarget(player);

            /*
            Vector3 displacement_vector = player.position - (transform.position + transform.forward * 2);
            float displacement = Mathf.Sqrt(Mathf.Pow(displacement_vector.z,2) + Mathf.Pow(displacement_vector.x,2));
            float launch_angle = Mathf.PI /4; // public
            float init_height = transform.position.y;
            float duration = 3f; // public

            float velocity = displacement / (duration * Mathf.Cos(launch_angle));
            float vel_z = velocity * Mathf.Cos(launch_angle);
            float vel_y = velocity * Mathf.Sin(launch_angle);
            */

            // Debug.Log(vel_z + " " + vel_y + " vel: " + velocity + " z_disp: " + z_displacement + " duration: " + duration);

            // rb.linearVelocity = new Vector3(0,vel_y,vel_z);
            // It needs to disapear on contact or after 3 seconds. Whatev for now.

            // Add a forward force as an impulse.
            // rb.AddForce(transform.forward * vel_z, ForceMode.VelocityChange);
            // Add an upward force as an impulse.
            // rb.AddForce(transform.up * vel_y, ForceMode.VelocityChange);
            // Sum of forces is an arched movement into the air.

            // Give some time between each attack.
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0) Invoke(nameof(DestroyEnemy), 0.5f);
    }

    private void DestroyEnemy()
    {
        Destroy(gameObject);
    }

}
