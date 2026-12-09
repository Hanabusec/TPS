using System;
using System.Runtime.Serialization;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Player player;

    private PlayerControls playerControls;

    private Vector2 aimInput;
    private RaycastHit lastKnownMousePosition;

    [Header("Camera Parameters")]
    [Range(.5f, 1.5f)]
    [SerializeField] private float minCameraDistance = 1f;
    [Range(1, 5f)]
    [SerializeField] private float maxCameraDistance = 3f;
    [Range(3f, 6f)]
    [SerializeField] private float cameraSensitivity = 4f;
    [SerializeField] Transform cameraTarget;

    [Header("Aim Parameters")]
    public Vector3 lookDirection;
    [SerializeField] LayerMask aimLayerMask;
    [SerializeField] Transform aimTarget;
    [SerializeField] private bool isAimingFreely;
    [SerializeField] private bool isLockingToTarget;

    [Header("Aim Assist")]
    [SerializeField] private LineRenderer aimLaser;
    //[SerializeField] private float laserTipLength = .5f;

    void Start()
    {
        player = GetComponent<Player>();
        AssignInputEvents();
    }

    // Update is called once per frame
    void Update()
    {
        //aimTarget.position = GetMousePosition();
        //aimTarget.position = new Vector3(aimTarget.position.x, transform.position.y + .6f, aimTarget.position.z);

        //aimTarget.position = GetMouseHitInfo().point;

        if (Input.GetKeyDown(KeyCode.L))
        {
            isAimingFreely = !isAimingFreely;
        }

        if(Input.GetKeyDown(KeyCode.K))
        {
            isLockingToTarget = !isLockingToTarget;
        }

        UpdateAimPosition();
        UpdateCameraPosition();
        UpdateAimLaser();
    }

    public Transform Target()
    {
        Transform target = null;

        if(GetMouseHitInfo().transform.GetComponent<Target>() != null)
        {
            target = GetMouseHitInfo().transform;
        }

        return target;
    }

    private void UpdateAimLaser()
    {
        
        float laserTipLength = .5f;
        Transform gunPoint = player.weapon.GunPoint();

        aimLaser.SetPosition(0, gunPoint.position);

        Vector3 laserDirection = player.weapon.BulletDirection();
        float gunLaserDistance = 3f;

        Vector3 endPoint = gunPoint.position + laserDirection * gunLaserDistance;

        if(Physics.Raycast(gunPoint.position,laserDirection, out RaycastHit hit, gunLaserDistance))
        {
            endPoint = hit.point;
            laserTipLength = 0;
        }

        aimLaser.SetPosition(1, endPoint);
        aimLaser.SetPosition(2, endPoint + laserDirection * laserTipLength);
    }

    private void UpdateCameraPosition()
    {
        cameraTarget.position = Vector3.Lerp(cameraTarget.position, CameraAimPosition(), cameraSensitivity * Time.deltaTime);
    }

    private void UpdateAimPosition()
    {
        Transform target = Target();

        if(target != null && isLockingToTarget)
        {
            aimTarget.position = target.position;
            return;
        }
        
        aimTarget.position = GetMouseHitInfo().point;
        
        if (!isAimingFreely)
        {
            aimTarget.position = new Vector3(aimTarget.position.x, transform.position.y + .6f, aimTarget.position.z);
        }
    }

    public bool CanAimFreely()
    {
        if(isAimingFreely)
        {
            return true;
        }
        return false;
    }

    private Vector3 CameraAimPosition()
    {
        float actualMaxCameraDistance;

        bool movingNegative = player.playerMovement.moveInput.y < -.5f;

        if(movingNegative)
        {
            actualMaxCameraDistance = minCameraDistance;
        }
        else
        {
            actualMaxCameraDistance = maxCameraDistance;
        }
        
        
        Vector3 cameraAimPosition = GetMouseHitInfo().point;
        Vector3 cameraAimDirection = (cameraAimPosition - transform.position).normalized;

        float distanceToCameraPosition = Vector3.Distance(transform.position, cameraAimPosition);

        float clampedDistance = Mathf.Clamp(distanceToCameraPosition, minCameraDistance, actualMaxCameraDistance);

        // if (distanceToCameraPosition > maxCameraDistance)
        // {
        //     cameraAimPosition = transform.position + cameraAimDirection * maxCameraDistance;
        // }
        // else if (distanceToCameraPosition < minCameraDistance)
        // {
        //     cameraAimPosition = transform.position + cameraAimDirection * minCameraDistance;
        // }

        cameraAimPosition = transform.position + cameraAimDirection * clampedDistance;
        cameraAimPosition.y = transform.position.y + .6f;

        return cameraAimPosition;
    }

    public RaycastHit GetMouseHitInfo()
    {
        Ray ray = Camera.main.ScreenPointToRay(aimInput);

        if (Physics.Raycast(ray, out var hitInfo, Mathf.Infinity, aimLayerMask))
        {
            lastKnownMousePosition = hitInfo;
            return hitInfo;
        }

        return lastKnownMousePosition;
    }

    private void AssignInputEvents()
    {
        playerControls = player.playerControls;

        playerControls.Character.Aim.performed += context => aimInput = context.ReadValue<Vector2>();
        playerControls.Character.Aim.canceled += context => aimInput = Vector2.zero;

    }
}
