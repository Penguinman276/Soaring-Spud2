using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LimitedTurret : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Turret")]
    public Transform turretRoot;
    public Transform barrelPivot;

    [Header("Rotation Limits")]
    public float horizontalLimit = 65f;
    public float minElevation = -10f;
    public float maxElevation = 35f;
    public float rotationSpeed = 90f;

    [Header("Weapon")]
    public AIMachineGun machineGun;
    public float firingAngle = 3f;
    private bool isFiring;
    private float burstTimer;
    private float cooldownTimer;

    private void Update()
    {
        if (target == null)
            return;

        AimTurret();
        Attack();
    }

    void AimTurret()
    {
        // Convert target direction into aircraft-local space
        Vector3 direction =
            transform.InverseTransformDirection(
                target.position - turretRoot.position
            );

        // Calculate horizontal rotation
        float yaw = Mathf.Atan2(
            direction.x,
            direction.z
        ) * Mathf.Rad2Deg;

        yaw = Mathf.Clamp(
            yaw,
            -horizontalLimit,
            horizontalLimit
        );

        // Calculate vertical elevation
        float horizontalDistance = new Vector2(
            direction.x,
            direction.z
        ).magnitude;

        float elevation = Mathf.Atan2(
            direction.y,
            horizontalDistance
        ) * Mathf.Rad2Deg;

        elevation = Mathf.Clamp(
            elevation,
            minElevation,
            maxElevation
        );

        // Rotate turret horizontally
        Quaternion targetYaw =
            Quaternion.Euler(0f, yaw, 0f);

        turretRoot.localRotation =
            Quaternion.RotateTowards(
                turretRoot.localRotation,
                targetYaw,
                rotationSpeed * Time.deltaTime
            );

        // Rotate barrel vertically
        Quaternion targetPitch =
            Quaternion.Euler(-elevation, 0f, 0f);

        barrelPivot.localRotation =
            Quaternion.RotateTowards(
                barrelPivot.localRotation,
                targetPitch,
                rotationSpeed * Time.deltaTime
            );
    }

    void Attack()
    {
        if (machineGun == null || target == null)
            return;

        Vector3 direction =
            target.position - machineGun.muzzle.position;

        float angle = Vector3.Angle(
            machineGun.muzzle.forward,
            direction
        );

        if (angle < firingAngle)
        {
            if (!isFiring && cooldownTimer <= 0)
            {
                isFiring = true;
                burstTimer = 1.2f;
            }
        }

        if (isFiring)
        {
            machineGun.AIFire();

            burstTimer -= Time.deltaTime;

            if (burstTimer <= 0)
            {
                isFiring = false;
                cooldownTimer = 1.5f;
            }
        }

        if (!isFiring && cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
        }
    }
}
