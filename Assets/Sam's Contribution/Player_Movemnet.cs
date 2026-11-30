using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Player_Movemnet : MonoBehaviour
{
    public Rigidbody2D Rig;
    public Transform Body;

    public float Charge;
    public float MaxCharge = 150f;

    public LineRenderer line;

    public bool Debounce = false;
    public bool LauchDebounce = false;

    public float DebounceTime = 0.1f;

    public bool CanJump = false;

    // DASH SETTINGS
    public float MaxDashDistance = 10f;
    public float DashSpeed = 15f;
    public float EndSpeedPercent = 0.2f;

    private bool IsDashing = false;

    public bool IsStuck = false;

    private bool IsLaunching = false;

    private GameObject LastObject = null;

    private readonly HashSet<Collider2D> SurfaceColliders =
        new HashSet<Collider2D>();

    private ContactFilter2D surfaceFilter;
    private readonly Collider2D[] overlapResults =
        new Collider2D[32];

    private Coroutine dashCoroutine;

    private void Awake()
    {
        surfaceFilter = new ContactFilter2D();
        surfaceFilter.useTriggers = false;
        surfaceFilter.SetLayerMask(Physics2D.AllLayers);
    }

    private bool IsJumpSurface(Collider2D col)
    {
        return col != null &&
            (col.CompareTag("Jump_Surface") ||
             col.CompareTag("Wall_Surface"));
    }

    private void Update()
    {
        // AIM AND CHARGE
        if (Time.timeScale != 0)
        {
            if (CanJump && !LauchDebounce)
            {
                
                line.enabled = true;

                Charge += 160f * Time.deltaTime;
                Charge = Mathf.Min(Charge, MaxCharge);

                Vector3 worldPos =
                    Camera.main.ScreenToWorldPoint(
                        Input.mousePosition);

                worldPos.z = 0f;
                Vector2 direction =
                (Vector2)worldPos - (Vector2)Body.position;
                line.SetPosition(0, Body.position);
                line.SetPosition(1, worldPos);

                float Distance = direction.magnitude*3;
                if (Distance > DashSpeed)
                {
                    Distance = DashSpeed;
                }
                Distance /= 25;
                line.startWidth = Distance;
                line.endWidth = Distance;
            }
        }

        // LAUNCH
        if (Input.GetMouseButtonUp(0))
        {
            if (CanJump && Charge >= 10f && !LauchDebounce)
            {
                Launch();
            }
        }

        // RECOVER MISSED CORNER CONTACTS
        if (!CanJump && !IsLaunching && !IsDashing)
        {
            if (CheckForSurface())
            {
                AttachToSurface();
            }
        }

        // KEEP PLAYER ATTACHED
        if (IsStuck)
        {
            Rig.linearVelocity = Vector2.zero;
            Rig.angularVelocity = 0f;
        }
    }

    private void Launch()
    {
        Debounce = true;
        LauchDebounce = true;

        IsStuck = false;
        CanJump = false;
        IsLaunching = true;

        Rig.bodyType = RigidbodyType2D.Dynamic;
        Rig.constraints = RigidbodyConstraints2D.FreezeRotation;

        Vector3 worldPos =
            Camera.main.ScreenToWorldPoint(
                Input.mousePosition);

        worldPos.z = 0f;

        Vector2 direction =
            (Vector2)worldPos - (Vector2)Body.position;

        float mouseDistance = direction.magnitude;

        if (mouseDistance <= 0.01f)
        {
            Charge = 0f;
            line.enabled = false;

            IsLaunching = false;
            LauchDebounce = false;

            if (CheckForSurface())
                AttachToSurface();

            return;
        }

        direction.Normalize();

        float NewDashSpeed =mouseDistance*3;
        if (NewDashSpeed >DashSpeed)
            {NewDashSpeed =DashSpeed;}

        Debug.Log(NewDashSpeed);
        float dashTime = MaxDashDistance / NewDashSpeed;
        Debug.Log(dashTime);

        Charge = 0f;
        line.enabled = false;

        // Clear old contacts; fresh collision callbacks
        // will register surfaces during this launch.
        SurfaceColliders.Clear();

        if (dashCoroutine != null)
            StopCoroutine(dashCoroutine);

        dashCoroutine = StartCoroutine(
            Dash(direction, dashTime,NewDashSpeed));

        StartCoroutine(ResetDebounce());

        float launchDelay =
            LastObject != null &&
            LastObject.CompareTag("Wall_Surface")
                ? 0.5f
                : 0.3f;

        StartCoroutine(ResetLaunch(launchDelay));
    }

    private IEnumerator Dash(Vector2 direction, float dashTime,float Speed)
    {
        IsDashing = true;

        float timer = 0f;

        while (timer < dashTime && IsDashing)
        {
            Rig.linearVelocity = direction * Speed;

            timer += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        if (IsDashing)
        {
            Rig.linearVelocity =
                direction * Speed * EndSpeedPercent;
        }

        IsDashing = false;
        IsLaunching = false;
        dashCoroutine = null;

        // Check whether the dash ended while touching a surface.
        if (CheckForSurface())
        {
            AttachToSurface();
        }
    }

    private bool CheckForSurface()
    {
        SurfaceColliders.RemoveWhere(
            col => col == null || !col.enabled ||
                   !col.gameObject.activeInHierarchy);

        // Check colliders currently overlapping the player.
        Collider2D[] playerColliders =
            GetComponents<Collider2D>();

        foreach (Collider2D playerCol in playerColliders)
        {
            if (playerCol == null || playerCol.isTrigger)
                continue;

            int count = playerCol.Overlap(
                surfaceFilter, overlapResults);

            for (int i = 0; i < count; i++)
            {
                Collider2D other = overlapResults[i];

                if (other == null || other == playerCol)
                    continue;

                if (IsJumpSurface(other))
                {
                    SurfaceColliders.Add(other);
                    return true;
                }
            }
        }

        // Also check registered contacts. This helps with
        // touching edges where there is no overlap.
        if (SurfaceColliders.Count > 0)
            return true;

        return false;
    }

    private void AttachToSurface()
    {
        IsDashing = false;
        IsLaunching = false;

        IsStuck = true;
        CanJump = true;

        Rig.linearVelocity = Vector2.zero;
        Rig.angularVelocity = 0f;

        Rig.bodyType = RigidbodyType2D.Dynamic;
        Rig.constraints = RigidbodyConstraints2D.FreezeAll;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Collider2D other = collision.collider;

        if (!IsJumpSurface(other))
            return;

        
        SurfaceColliders.Add(other);

        if (IsLaunching || IsDashing)
        {
            if (dashCoroutine != null)
            {
                StopCoroutine(dashCoroutine);
                dashCoroutine = null;
            }
            
            if (LastObject != other)
            {
                AttachToSurface();
            }
        }
        else
        {
            if (LastObject != other)
            {
                AttachToSurface();
            }
        }
        LastObject = other.gameObject;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        Collider2D other = collision.collider;

        if (!IsJumpSurface(other))
            return;

        SurfaceColliders.Add(other);

        if (!IsStuck && !IsLaunching && !IsDashing && Rig.linearVelocity.magnitude < 0.05)
        {
            AttachToSurface();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        Collider2D other = collision.collider;

        if (!IsJumpSurface(other))
            return;

        SurfaceColliders.Remove(other);

        // Don't detach merely because one of two surfaces
        // was exited at a corner.
        if (!IsStuck && !IsLaunching && !IsDashing)
        {
            CanJump = CheckForSurface();
        }
    }

    public void ResetMovementState()
{
    IsDashing = false;
    IsStuck = false;
    IsLaunching = false;

    // Reset movement values
    Charge = 0f;
    SurfaceColliders.Clear();

    // Allow jumping again
    CanJump = false;

    // Stop all movement
    Rig.linearVelocity = Vector2.zero;
    Rig.angularVelocity = 0f;

    // Restore normal rotation constraints
    Rig.constraints = RigidbodyConstraints2D.FreezeRotation;

    // Disable dash line
    if (line != null)
        line.enabled = false;
}

    private IEnumerator ResetDebounce()
    {
        yield return new WaitForSeconds(DebounceTime);
        Debounce = false;
    }

    private IEnumerator ResetLaunch(float duration)
    {
        yield return new WaitForSeconds(duration);
        LauchDebounce = false;
    }
}