using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallisticProjectile : MonoBehaviour
{
    [Header("Ballistics")]
    [Tooltip("1 = обычная гравитация, 0.35 = лёгкая дуга для РПГ, 1.2 = тяжёлая дуга для файерболла")]
    public float gravityMultiplier = 1f;

    [Tooltip("Небольшой подъём вверх при выстреле (в градусах), чтобы снаряд летел по дуге в прицел")]
    public float upwardLaunchAngle = 2.5f;

    [Tooltip("Сопротивление воздуха (замедление в полёте)")]
    public float airDrag = 0.04f;

    [Tooltip("Поворачивать ракету/лёд носом по направлению полёта")]
    public bool alignToVelocity = true;

    [Tooltip("Небольшой случайный разброс в градусах (например 0.5 для РПГ)")]
    public float spreadAngle = 0f;

    [Header("Speed Override (0 = оставить скорость из оружия)")]
    public float overrideInitialSpeed = 0f;

    private Rigidbody rb;
    private bool initialized;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        if (rb == null) return;

        rb.useGravity = false; // считаем сами через gravityMultiplier
        rb.drag = Mathf.Max(0f, airDrag);
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        Vector3 vel = rb.velocity;
        float speed = vel.magnitude;

        if (overrideInitialSpeed > 0.01f)
            speed = overrideInitialSpeed;

        Vector3 dir = speed > 0.01f ? vel.normalized : transform.forward;

        if (Mathf.Abs(upwardLaunchAngle) > 0.001f)
        {
            Vector3 rightAxis = Vector3.Cross(Vector3.up, dir);
            if (rightAxis.sqrMagnitude < 0.0001f) rightAxis = transform.right;
            dir = Quaternion.AngleAxis(-upwardLaunchAngle, rightAxis.normalized) * dir;
        }

        if (spreadAngle > 0.001f)
        {
            dir = Quaternion.Euler(
                Random.Range(-spreadAngle, spreadAngle),
                Random.Range(-spreadAngle, spreadAngle),
                0f) * dir;
        }

        if (speed > 0.01f)
            rb.velocity = dir.normalized * speed;

        if (alignToVelocity && rb.velocity.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(rb.velocity);

        initialized = true;
    }

    private void FixedUpdate()
    {
        if (!initialized || rb == null || rb.isKinematic) return;

        if (Mathf.Abs(gravityMultiplier) > 0.0001f)
            rb.AddForce(Physics.gravity * gravityMultiplier, ForceMode.Acceleration);

        if (alignToVelocity && rb.velocity.sqrMagnitude > 0.1f)
            transform.rotation = Quaternion.LookRotation(rb.velocity);
    }
}