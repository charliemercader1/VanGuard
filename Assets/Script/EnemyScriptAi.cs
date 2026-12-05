using UnityEngine;

public class EnemyScriptAi : MonoBehaviour
{
    public Transform player;
    public GameObject bullet;
    public Transform firepoint;
    Animator animator;
    public float range = 20f;
    public float rangeFire = 15f;
    public float enemySpeed = 2f;
    public float fireRate = 0.5f;
    public float fireTimer = 0f;
    public bool isMoving = false;

    public float shootDuration = 0.5f;
    private float shootingTimer = 0f;
    private bool isShooting = false;

    [Header("Aim Check")]
    public float yAimTolerance = 0.5f; // kung gaano kalapit dapat ang Y level ng enemy at player bago makapag-shoot

    void Start()
    {
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);
        float verticalDiff = Mathf.Abs(player.position.y - transform.position.y);

        if (distance <= range)
        {
            isMoving = true;
        }
        else
        {
            isMoving = false;
        }

        fireTimer -= Time.deltaTime;

        // bagong check: dapat malapit ang Y level ng enemy at player (hindi nasa taas/baba)
        bool canSeePlayer = verticalDiff <= yAimTolerance;

        if (distance <= rangeFire && canSeePlayer && fireTimer <= 0)
        {
            Instantiate(bullet, firepoint.position, firepoint.rotation);
            animator.SetTrigger("shoot");
            fireTimer = fireRate;

            isShooting = true;
            shootingTimer = shootDuration;
        }

        if (isShooting)
        {
            shootingTimer -= Time.deltaTime;
            if (shootingTimer <= 0)
            {
                isShooting = false;
            }
        }

        if (isMoving && !isShooting)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.position, enemySpeed * Time.deltaTime);
        }

        animator.SetFloat("velo", (isMoving && !isShooting) ? enemySpeed : 0f);

        handleflip();
    }

    public void handleflip()
    {
        float direction = player.position.x - transform.position.x;

        if (direction > 0)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
        else if (direction < 0)
        {
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }
    }
}