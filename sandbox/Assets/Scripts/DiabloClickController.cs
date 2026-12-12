using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

/// <summary>
/// Isometric hero controller for the Diablo prototype (Q5 click-to-move,
/// Sloplike rework): WASD/arrows move camera-relative with priority, the
/// hero always faces the mouse cursor, left-click hops toward the cursor and
/// slams the ground on landing (leap slam, radial knockback), right-click thrusts
/// past husk melee range, Shift blocks frontally. Bindings are code-defined
/// (Input System package, no .inputactions asset), like Q1.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public sealed class DiabloClickController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float stoppingDistance = 0.25f;
    public float gravity = -22f;

    [Header("Camera (fixed isometric)")]
    public float yaw = 45f;
    public float pitch = 55f;
    public float distance = 11f;

    [Header("Combat")]
    public float attackRange = 2.2f;

    CharacterController controller;
    DiabloMelee melee;
    DiabloNetworkPlayer netPlayer;
    DiabloBlock block;
    DiabloInventoryUI cachedInventoryUi;
    DiabloAnimator cachedAnimator;
    DiabloSkills cachedSkills;
    Camera cachedCam;
    float verticalVelocity;
    float lastNetSwing = float.NegativeInfinity;
    float lastNetThrust = float.NegativeInfinity;
    float lastWhiffThrust = float.NegativeInfinity;
    Vector3 destination;
    bool hasDestination;
    bool leaping;
    bool leapNet;
    float leapT;
    Vector3 leapStart;
    Vector3 leapEnd;
    Vector3 aimPoint;
    bool hasAimPoint;
    GameObject attackTarget;
    float stepAccum;
    /// <summary>Metres between footstep cues while moving.</summary>
    public const float StepStride = 1.9f;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (controller != null)
        {
            // Primitive Capsule test heroes carry a sibling CapsuleCollider alongside CharacterController;
            // disable it and sync PhysX transforms so CharacterController.Move doesn't self-depenetrate.
            var cap = GetComponent<CapsuleCollider>();
            if (cap != null && !cap.isTrigger) cap.enabled = false;
            Physics.SyncTransforms();
        }
        melee = GetComponent<DiabloMelee>();
        netPlayer = GetComponent<DiabloNetworkPlayer>();
        cachedInventoryUi = GetComponent<DiabloInventoryUI>();
        cachedAnimator = GetComponent<DiabloAnimator>();
        // Ranged skills (Q fireball, E bow) ride on every hero, scene or prefab.
        cachedSkills = GetComponent<DiabloSkills>();
        if (cachedSkills == null) cachedSkills = gameObject.AddComponent<DiabloSkills>();
        block = GetComponent<DiabloBlock>();
        if (block == null) block = gameObject.AddComponent<DiabloBlock>();
        var fwd = transform.forward;
        fwd.y = 0f;
        AimDirection = fwd.sqrMagnitude > 0.0001f ? fwd.normalized : Vector3.forward;
        if (GetComponent<DiabloProgression>() == null) gameObject.AddComponent<DiabloProgression>();
        // S4 character sheet rides along too (runtime-built UI, C to open).
        if (GetComponent<DiabloCharacterUI>() == null) gameObject.AddComponent<DiabloCharacterUI>();
        // sloplike-deutsch-story S4: story director, dialog and expedition log (J).
        if (GetComponent<StoryDirector>() == null) gameObject.AddComponent<StoryDirector>();
        // P2 zone scenes run netcode: the solo hero would double-drive clicks
        // and fight the network player over the camera. Yield in that case.
        if (ShouldYieldToNetcode(netPlayer != null, NetworkManager.Singleton != null))
            enabled = false;
    }

    Camera ResolveCamera()
    {
        if (cachedCam == null || !cachedCam.isActiveAndEnabled)
            cachedCam = Camera.main;
        return cachedCam;
    }

    DiabloInventoryUI ResolveInventoryUI()
    {
        if (cachedInventoryUi == null)
            cachedInventoryUi = GetComponent<DiabloInventoryUI>();
        return cachedInventoryUi;
    }

    DiabloAnimator ResolveAnimator()
    {
        if (cachedAnimator == null)
            cachedAnimator = GetComponent<DiabloAnimator>();
        return cachedAnimator;
    }

    DiabloSkills ResolveSkills()
    {
        if (cachedSkills == null)
            cachedSkills = GetComponent<DiabloSkills>();
        return cachedSkills;
    }

    /// <summary>
    /// True when a scene-local click controller must stand down: the scene
    /// runs netcode and this object is not the network player.
    /// Pure rule so EditMode tests can pin it without spawning UI.
    /// </summary>
    public static bool ShouldYieldToNetcode(bool hasNetworkPlayer, bool netcodeInScene) =>
        !hasNetworkPlayer && netcodeInScene;

    /// <summary>True for a replicated mirror owned by another client.</summary>
    bool IsRemoteMirror =>
        netPlayer != null && netPlayer.IsSpawned && !netPlayer.IsOwner;

    /// <summary>
    /// Clicks go to the open inventory panel, never to strikes (pure rule so
    /// EditMode tests can pin it without spawning UI).
    /// </summary>
    public static bool ShouldBlockClicks(DiabloInventoryUI ui) =>
        ui != null && ui.IsOpen;

    /// <summary>Order movement to a ground point (clears attack target).</summary>
    public void SetDestination(Vector3 point)
    {
        pendingLoot = null;
        destination = point;
        hasDestination = true;
        attackTarget = null;
    }

    /// <summary>
    /// Driver/autoplay seam (bots, scripted runs): approach and swing at a
    /// husk. Player clicks never set this since the rework (LMB is
    /// stationary); kept so autoplay and existing driver tests keep working.
    /// </summary>
    public void AttackTarget(GameObject target)
    {
        attackTarget = target;
        hasDestination = false;
    }

    public bool HasDestination => hasDestination;

    LootDrop pendingLoot;
    /// <summary>Item the hero walks to and picks up on arrival (click-to-loot).</summary>
    public LootDrop PendingLoot => pendingLoot;

    /// <summary>
    /// Click-to-loot order (sloplike-loot-click-filter): pick up at once
    /// when in reach, otherwise walk there and pick up on arrival.
    /// </summary>
    public void OrderPickup(LootDrop drop)
    {
        if (!LootClick.Pickable(drop)) return;
        attackTarget = null;
        if (LootClick.PlanarDistance(transform.position, drop.transform.position) <= LootClick.CollectReach)
        {
            pendingLoot = null;
            hasDestination = false;
            drop.TryCollect(gameObject);
            return;
        }
        pendingLoot = drop;
        destination = drop.transform.position;
        hasDestination = true;
    }

    void TickPendingLoot()
    {
        if (pendingLoot == null) return;
        if (!LootClick.Pickable(pendingLoot)) { pendingLoot = null; return; }
        if (LootClick.PlanarDistance(transform.position, pendingLoot.transform.position) > LootClick.CollectReach)
        {
            if (!hasDestination) pendingLoot = null; // order replaced or cancelled
            return;
        }
        var drop = pendingLoot;
        pendingLoot = null;
        hasDestination = false;
        drop.TryCollect(gameObject);
    }
    public GameObject CurrentTarget => attackTarget;

    /// <summary>
    /// Scripted driver owns the hero (shotcheck): keyboard and mouse are
    /// ignored so aim and facing stay where the script put them.
    /// </summary>
    public static bool ExternalDrive;

    /// <summary>Active WASD/arrows world-space intent (zero when idle).</summary>
    public Vector3 MoveInput { get; private set; }

    /// <summary>Flattened facing direction (mouse aim).</summary>
    public Vector3 AimDirection { get; private set; }

    /// <summary>Camera-relative WASD mapping (pure, fixed iso yaw).</summary>
    public static Vector3 MapInput(Vector2 xy, float yaw)
    {
        if (xy.sqrMagnitude > 1f) xy.Normalize();
        var dir = Quaternion.Euler(0f, yaw, 0f) * new Vector3(xy.x, 0f, xy.y);
        dir.y = 0f;
        return dir;
    }

    /// <summary>Drive movement directly (tests + external drivers).</summary>
    public void SetMoveInput(Vector3 worldDir)
    {
        MoveInput = worldDir;
    }

    /// <summary>Face a ground point (mouse aim); snaps for tight tracking.</summary>
    public void SetAimPoint(Vector3 groundPoint)
    {
        var d = groundPoint - transform.position;
        d.y = 0f;
        if (d.sqrMagnitude < 0.0001f) return;
        AimDirection = d.normalized;
        aimPoint = groundPoint;
        hasAimPoint = true;
        transform.rotation = Quaternion.LookRotation(AimDirection);
    }

    /// <summary>True while the LMB hop is in the air (landing slam pending).</summary>
    public bool IsLeaping => leaping;

    /// <summary>Planned landing point of the current hop (test seam).</summary>
    public Vector3 LeapTarget => leapEnd;

    /// <summary>
    /// Legacy step-in distance (pre-rework D2 commitment). Kept as a constant
    /// so old tuning references compile; strikes no longer move the hero.
    /// </summary>
    public const float StrikeStep = 0.5f;

    /// <summary>True while the Shift block is held.</summary>
    public bool IsBlocking()
    {
        if (block == null) block = GetComponent<DiabloBlock>();
        return block != null && block.Held;
    }

    /// <summary>
    /// LMB leap slam: hop up to <see cref="DiabloMelee.LeapDistance"/> toward
    /// the cursor, then hit every husk around the landing point. Damage lands
    /// with the hero (<see cref="LandLeap"/>); a new strike while airborne lands
    /// the pending hop first. Blocked while blocking. Returns true when a husk
    /// stands inside the slam radius of the planned landing point.
    /// </summary>
    public bool Strike()
    {
        if (CutsceneDirector.OwnsCamera || IsBlocking()) return false;
        if (melee == null) melee = GetComponent<DiabloMelee>();
        if (netPlayer == null) netPlayer = GetComponent<DiabloNetworkPlayer>();
        if (melee == null) return false;
        if (leaping) LandLeap();
        var nm = NetworkManager.Singleton;
        bool net = netPlayer != null && nm != null && nm.IsListening && netPlayer.IsSpawned;
        if (net)
        {
            if (Time.time - lastNetSwing < melee.cooldown) return false;
            lastNetSwing = Time.time;
        }
        else if (!melee.BeginSwing()) return false;
        var driver = ResolveAnimator();
        if (driver != null) driver.OnStrike();
        SheatheBow();
        DiabloAudio.PlaySwing();
        float length = hasAimPoint
            ? DiabloMelee.LeapLength(transform.position, aimPoint)
            : DiabloMelee.LeapDistance;
        leapStart = transform.position;
        leapEnd = leapStart + AimDirection * length;
        leapT = 0f;
        leapNet = net;
        leaping = true;
        verticalVelocity = 0f;
        hasDestination = false;
        pendingLoot = null;
        attackTarget = null;
        return DiabloMelee.FindRadiusTargets(leapEnd, melee.attackRange).Count > 0;
    }

    /// <summary>Advance the hop along its arc; land at the end.</summary>
    void TickLeap()
    {
        leapT += Time.deltaTime / DiabloMelee.LeapDuration;
        float t = Mathf.Min(1f, leapT);
        var target = Vector3.Lerp(leapStart, leapEnd, t) + Vector3.up * DiabloMelee.LeapArc(t);
        controller.Move(target - transform.position);
        if (t >= 1f) LandLeap();
    }

    /// <summary>
    /// Touch down and slam: every husk within the melee range of the landing
    /// point takes a hit and is knocked back away from it. Relays per target
    /// via netcode.
    /// </summary>
    void LandLeap()
    {
        if (!leaping) return;
        leaping = false;
        verticalVelocity = 0f;
        // Cut short (re-strike inside the airtime): finish the hop first.
        if (leapT < 1f)
        {
            var rest = leapEnd - transform.position;
            if (rest.sqrMagnitude > 0.000001f) controller.Move(rest);
        }
        if (melee == null) return;
        float range = melee.attackRange;
        var at = transform.position;
        int hits;
        if (leapNet && netPlayer != null)
        {
            var targets = DiabloMelee.FindRadiusTargets(at, range);
            foreach (var t in targets) netPlayer.Attack(t, melee, transform);
            hits = targets.Count;
        }
        else hits = melee.SlamAt(transform);
        MeleeConeVfx.ShowCone(at, AimDirection, range, DiabloMelee.SlamHalfAngle, hits > 0);
        DiabloJuice.AddTrauma(at, hits > 0 ? 0.3f : 0.12f);
    }

    /// <summary>
    /// RMB outreach thrust toward the cursor: narrow cone past husk melee
    /// range. Blocked while blocking. Returns true on a landed hit.
    /// </summary>
    public bool Thrust()
    {
        if (CutsceneDirector.OwnsCamera || IsBlocking() || leaping) return false;
        if (melee == null) melee = GetComponent<DiabloMelee>();
        if (netPlayer == null) netPlayer = GetComponent<DiabloNetworkPlayer>();
        var driver = ResolveAnimator();
        if (driver != null) driver.OnStrike();
        SheatheBow();
        DiabloAudio.PlaySwing();
        var targets = DiabloMelee.FindArcTargets(
            transform, AimDirection, DiabloMelee.OutreachRange, DiabloMelee.OutreachHalfAngle);
        if (targets.Count == 0)
        {
            if (melee != null && melee.ThrustReady && Time.time - lastWhiffThrust >= DiabloMelee.OutreachCooldown)
            {
                lastWhiffThrust = Time.time;
                MeleeConeVfx.ShowCone(transform.position, AimDirection,
                    DiabloMelee.OutreachRange, DiabloMelee.OutreachHalfAngle, false);
            }
            return false;
        }
        var nm = NetworkManager.Singleton;
        if (netPlayer != null && nm != null && nm.IsListening && netPlayer.IsSpawned)
        {
            if (Time.time - lastNetThrust < DiabloMelee.OutreachCooldown) return false;
            lastNetThrust = Time.time;
            MeleeConeVfx.ShowCone(transform.position, AimDirection,
                DiabloMelee.OutreachRange, DiabloMelee.OutreachHalfAngle, true);
            foreach (var t in targets) netPlayer.Attack(t, melee, transform);
            return true;
        }
        return melee != null && melee.TryThrust(transform, AimDirection) > 0;
    }

    void Update()
    {
        // P2 co-op: remote mirrors are driven by NetworkTransform, not input.
        if (IsRemoteMirror || CutsceneDirector.OwnsCamera) return;
        if (!ExternalDrive) PollKeyboard();
        UpdateBlock();

        var cam = ResolveCamera();
        HandleCursorInput(cam);

        if (leaping)
        {
            TickLeap();
            UpdateCamera(cam);
            return;
        }

        float speed = walkSpeed * (IsBlocking() ? DiabloBlock.BlockMoveMultiplier : 1f)
            * HeroDebuffs.MoveFactor(gameObject); // sloplike-boss-signature-fights: Maude's slow fields
        // WASD/arrows win over click orders; facing stays on the cursor.
        if (MoveInput.sqrMagnitude > 0.0001f)
            Move(MoveInput * speed);
        else if (attackTarget != null)
            TickChaseAttack(speed);
        else if (hasDestination)
            TickDestination(speed);

        TickPendingLoot();
        ApplyGravity();
        UpdateCamera(cam);
    }

    void HandleCursorInput(Camera cam)
    {
        var mouse = ExternalDrive ? null : Mouse.current;
        if (mouse == null || cam == null) return;
        // Aim tracks the cursor every frame (twin-stick feel).
        var ray = cam.ScreenPointToRay(mouse.position.ReadValue());
        if (Physics.Raycast(ray, out var aimHit, 200f))
            SetAimPoint(aimHit.point);
        // Modal checks only on click frames (they walk the hero's panels).
        bool clicked = mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame;
        if (!clicked || ShouldBlockClicks(ResolveInventoryUI()) || DiabloUIFactory.IsWorldInputBlocked(gameObject))
            return;
        if (mouse.leftButton.wasPressedThisFrame)
        {
            // Click-to-loot: a click on an item's symbol or name plate picks it up
            // (with the optional loot-key gate); everything else swings as before.
            var drop = LootClick.GateOpen() ? LootClick.DropAt(cam, mouse.position.ReadValue()) : null;
            if (drop != null) OrderPickup(drop);
            else Strike();
        }
        else if (mouse.rightButton.wasPressedThisFrame)
            Thrust();
    }

    // Driver/autoplay seam: approach until in range, then swing (cooldown
    // gates repeats). Unity fake-null: a destroyed husk reads as null
    // here and clears the order. Player clicks never set this.
    void TickChaseAttack(float speed)
    {
        var toTarget = attackTarget.transform.position - transform.position;
        toTarget.y = 0f;
        if (toTarget.magnitude > attackRange)
        {
            Move(toTarget.normalized * speed);
            Face(toTarget);
            return;
        }
        Face(toTarget);
        // Lazy: Awake order vs. sibling AddComponent is not guaranteed.
        if (melee == null) melee = GetComponent<DiabloMelee>();
        if (netPlayer == null) netPlayer = GetComponent<DiabloNetworkPlayer>();
        var driver = ResolveAnimator();
        var nm = NetworkManager.Singleton;
        if (netPlayer != null && nm != null && nm.IsListening && netPlayer.IsSpawned)
        {
            // Same cooldown as local swings: the server does not gate
            // client attack rate, so gate it here (also stops anim spam).
            float cd = melee != null ? melee.cooldown : 0.5f;
            if (Time.time - lastNetSwing >= cd)
            {
                lastNetSwing = Time.time;
                if (driver != null) driver.OnStrike();
                SheatheBow();
                netPlayer.Attack(attackTarget, melee, transform);
            }
            return;
        }
        if (melee != null && melee.TryAttack(attackTarget, transform))
        {
            // Visible swing: chase-kills used to die silently ("despawn").
            if (driver != null) driver.OnStrike();
            SheatheBow();
        }
    }

    void TickDestination(float speed)
    {
        var toDest = destination - transform.position;
        toDest.y = 0f;
        if (toDest.magnitude <= stoppingDistance)
        {
            hasDestination = false;
            return;
        }
        Move(toDest.normalized * speed);
        Face(toDest);
    }

    void ApplyGravity()
    {
        // Gravity (flat dungeon, no jump in P1).
        if (controller.isGrounded)
        {
            if (verticalVelocity < 0f) verticalVelocity = -2f;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);
    }

    /// <summary>WASD/arrows drive MoveInput; held keys cancel click orders.</summary>
    public void PollKeyboard()
    {
        var kb = Keyboard.current;
        if (kb == null) return; // headless/tests: keep programmatic input
        MoveInput = Vector3.zero;
        float ix = (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1f : 0f)
                 - (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1f : 0f);
        float iy = (kb.wKey.isPressed || kb.upArrowKey.isPressed ? 1f : 0f)
                 - (kb.sKey.isPressed || kb.downArrowKey.isPressed ? 1f : 0f);
        if (ix == 0f && iy == 0f) return;
        MoveInput = MapInput(new Vector2(ix, iy), yaw);
        hasDestination = false;
        pendingLoot = null;
        attackTarget = null;
    }

    /// <summary>Shift hold drives the block (programmatic Held survives headless).</summary>
    void UpdateBlock()
    {
        if (block == null) block = GetComponent<DiabloBlock>();
        if (block == null) return;
        if (ExternalDrive) return;
        var kb = Keyboard.current;
        if (kb == null) return; // headless/tests: API only
        block.Held = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
    }

    /// <summary>Melee swings put the bow away so the sword shows again.</summary>
    void SheatheBow()
    {
        var skills = ResolveSkills();
        if (skills != null && skills.BowDrawn) skills.ExitBowStance();
    }

    void Move(Vector3 planar)
    {
        controller.Move(planar * Time.deltaTime);
        stepAccum += planar.magnitude * Time.deltaTime;
        if (stepAccum >= StepStride)
        {
            stepAccum = 0f;
            DiabloAudio.PlayFootstep(transform.position);
        }
    }

    void Face(Vector3 planar)
    {
        if (planar.sqrMagnitude < 0.0001f) return;
        transform.rotation = Quaternion.Slerp(transform.rotation,
            Quaternion.LookRotation(planar), 14f * Time.deltaTime);
    }

    void UpdateCamera(Camera cam)
    {
        if (cam == null) return;
        if (CutsceneDirector.OwnsCamera) return; // boss intro frames the boss; follow resumes after
        var pivot = transform.position + Vector3.up * 1f;
        var rot = Quaternion.Euler(pitch, yaw, 0f);
        cam.transform.position = pivot - rot * Vector3.forward * distance + DiabloJuice.ShakeOffset;
        cam.transform.rotation = rot;
    }
}
