using UnityEngine;

public class WeaponController : MonoBehaviour
{
    
    private Player player;
    private Animator anim;

    [Header("Bullet Parameters")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private Transform bulletSpawnPoint; 

    [SerializeField] private Transform gunPoint;


    [SerializeField] private Transform weaponHolder;
    [SerializeField] private Transform aim;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GetComponent<Player>();
        player.playerControls.Character.Fire.performed += context => Shoot();
        anim = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Transform GunPoint()
    {
        return gunPoint;
    }

    private void Shoot()
     {
       
       GameObject newBullet = Instantiate(bulletPrefab,bulletSpawnPoint.position,
       Quaternion.LookRotation(bulletSpawnPoint.forward));

       newBullet.GetComponent<Rigidbody>().linearVelocity = BulletDirection() * bulletSpeed;
       
       Destroy(newBullet, 5);  
       //Debug.Log("SHOOT"); 
       anim.SetTrigger("Fire");
       //GetComponentInChildren<Animator>().SetTrigger("Fire");
     }

     public Vector3 BulletDirection()
    {
       Vector3 direction = (aim.position - bulletSpawnPoint.position).normalized;

       if(player.playerAim.CanAimFreely() == false && player.playerAim.Target() == null)
        {
            direction.y = 0;
        }


        weaponHolder.LookAt(aim);
        bulletSpawnPoint.LookAt(aim);

       return direction;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(weaponHolder.position, weaponHolder.position + weaponHolder.forward *30);
        Gizmos.color = Color.yellow;

        Gizmos.DrawLine(bulletSpawnPoint.position, bulletSpawnPoint.position + bulletSpawnPoint.forward * 30);
    }
}
