using System.Collections.Generic;
using UnityEngine;

public class AttackMgr : MonoBehaviour
{
    public GameObject Player, closestEnemy, targetEnemy, lastTarget;

    public PlayerLevelMgr LvlMgr;
    PlayerSight sight;
    public PuppetWeapon weapon;
    Soul soul;

    GenericTimer Timer;
    PlayerMovement pMove;
    StateMgr sMan;
    Collider2D wpnCol;
    CameraController cam;
    PlayerAnimation pAnim;
    PlayerInput input;
    combatSounds sound;
    AtkState atkState;

    public int listCount, inSight, knockback;
    public int DmgCalc;
    public bool enemyTargeted, comboAtk, atkTrue;
    public int atkSpeed, atkRandomRange, missChance;
    public bool missed;

    [HideInInspector] public Vector2 Enemydir;
    [HideInInspector] public float H, V;
    [HideInInspector] public Vector2 RoundenemyDir;

    int hitrate;

    // ---- Hit timing (ticks) ----
    [Header("Hit Timing (ticks @ FixedUpdate)")]
    public int startupTicks1 = 4, activeTicks1 = 6;
    public int startupTicks2 = 5, activeTicks2 = 6;
    public int startupTicks3 = 6, activeTicks3 = 8;

    [Header("Recovery (ticks @ FixedUpdate)")]
    public int recoveryTicks1 = 6, recoveryTicks2 = 8, recoveryTicks3 = 12;

    int swingStartup, swingActive, swingRecovery;
    bool swingInProgress;
    int _pendingStage = 0;

    // ---- Buffering ----
    [Header("Combo Buffering")]
    public int bufferOpenTicks = 6;
    public int bufferTicks = 10;
    int bufferTimer = 0;
    bool nextQueued = false;

    // One-hit-per-swing
    readonly HashSet<Collider2D> hitThisSwing = new HashSet<Collider2D>();

    // ---- Hitbox offsets (your numbers) ----
    static readonly Vector2[] Offsets = new Vector2[]
    {
        new Vector2( 0.0f,  0.25f), // 0 up
        new Vector2(-0.5f,  0.00f), // 1 left
        new Vector2(-0.5f, -0.35f), // 2 down-left
        new Vector2(-0.5f, -0.50f), // 3 down-left
        new Vector2( 0.0f, -0.75f), // 4 down
        new Vector2( 0.5f, -0.35f), // 5 down-right
        new Vector2( 0.5f, -0.35f), // 6 down-right
        new Vector2( 0.5f,  0.00f), // 7 right
    };

    // ---- D-pad cycling ----
    [Header("Target Switching (D-pad)")]
    public float dpadThreshold = 0.6f;
    float _prevDX = 0f, _prevDY = 0f;

    // ---- Attack-move handoff (to PlayerMovement) ----
    [Header("Attack Move (PlayerMovement trigger)")]
    public bool moveOnStartup = true;   // fire dash when swing starts
    public bool moveOnActive = false;  // or when hitbox opens
    public int moveDuration1 = 6, moveDuration2 = 6, moveDuration3 = 8;   // ticks
    public int moveSpeed10_1 = 12, moveSpeed10_2 = 12, moveSpeed10_3 = 14;  // “speed x10”

    private void Awake()
    {
        GetComponent<Collider2D>().enabled = false;
        sight = FindFirstObjectByType<PlayerSight>();
        weapon = GetComponentInChildren<PuppetWeapon>();
        Timer = GetComponent<GenericTimer>();
        pMove = FindFirstObjectByType<PlayerMovement>();
        sMan = FindFirstObjectByType<StateMgr>();
        wpnCol = GetComponent<Collider2D>();
        cam = FindFirstObjectByType<CameraController>();
        pAnim = FindFirstObjectByType<PlayerAnimation>();
        input = FindFirstObjectByType<PlayerInput>();
        LvlMgr = FindFirstObjectByType<PlayerLevelMgr>();
        soul = FindFirstObjectByType<Soul>();
        atkState = FindFirstObjectByType<AtkState>();
        sound = FindFirstObjectByType<combatSounds>();
    }

    private void FixedUpdate()
    {
        if (comboAtk) atkTrue = false;
        if (atkTrue) comboAtk = false;

        hitrate = soul.accuracy * 10;
        inSight = sight.enemyCount;

        // Damage calc
        int baseDmg = (weapon.dmg / 2) + (soul.str * 2) + atkRandomRange;
        DmgCalc = atkState.comboState switch
        {
            2 => baseDmg + (weapon.dmg / 2),
            3 => baseDmg + weapon.dmg + (weapon.dmg / 2),
            _ => baseDmg
        };
        if (missed) DmgCalc = 0;

        // Timers
        if (Timer.timer4 > 0) Timer.timer4 -= 1;
        if (Timer.timer2 > 0) Timer.timer2 -= 1;
        if (Timer.timer1 > 0) Timer.timer1 -= 1;

        // ---- Phases ----
        if (swingStartup > 0)
        {
            swingStartup -= 1;
        }
        else if (swingActive > 0)
        {
            swingActive -= 1;

            if (swingActive == 0)
            {
                bool chained = false;

                if (nextQueued && Timer.timer1 == 0 && atkState.comboState < 3)
                {
                    nextQueued = false;
                    bufferTimer = 0;
                    swingRecovery = 0;
                    chained = true;
                    comboatk();
                }

                if (!chained)
                {
                    switch (Mathf.Clamp(atkState.comboState, 1, 3))
                    {
                        case 1: swingRecovery = recoveryTicks1; break;
                        case 2: swingRecovery = recoveryTicks2; break;
                        case 3:
                            swingRecovery = recoveryTicks3;
                            atkState.comboState = 0;
                            atkState.comboAtk = false;
                            break;
                    }
                }

                wpnCol.enabled = false;
                if (hitThisSwing.Count > 0) hitThisSwing.Clear();
            }
        }
        else if (swingRecovery > 0)
        {
            swingRecovery -= 1;
        }

        swingInProgress = (swingStartup > 0) || (swingActive > 0) || (swingRecovery > 0);
        wpnCol.enabled = swingActive > 0;

        if (!swingInProgress && hitThisSwing.Count > 0) hitThisSwing.Clear();

        // ---- Buffer window (tail of active/recovery) ----
        if (atkState.comboState < 3)
        {
            int remaining = (swingActive > 0) ? swingActive : (swingRecovery > 0 ? swingRecovery : 0);
            if (remaining > 0 && remaining <= bufferOpenTicks && !input.release)
            {
                nextQueued = true;
                int mustLast = remaining + 2;
                bufferTimer = Mathf.Max(bufferTimer, Mathf.Max(mustLast, bufferTicks));
            }
        }

        if (bufferTimer > 0) bufferTimer -= 1;
        if (bufferTimer == 0) nextQueued = false;

        // Hitbox position
        int dir = Mathf.Clamp(FindFirstObjectByType<PlayerMovement>().lastDir, 0, 7);
        transform.position = (Vector2)Player.transform.position + Offsets[dir];

        // ---- Input & gating ----
        if (sMan.State == 3)
        {
            if (!swingInProgress && Timer.timer1 == 0 && !input.release) atk();
            else if (swingInProgress && wpnCol.enabled && swingActive == 0) wpnCol.enabled = false;
        }
        else
        {
            if (!swingInProgress) wpnCol.enabled = false;
            if (Timer.timer2 == 0) atkTrue = false;
        }

        if (sMan.State == 5.3f)
        {
            if (!swingInProgress && Timer.timer1 == 0 && !input.release)
            {
                if (atkState.comboState != 3) comboatk();
            }
        }

        if (Timer.timer2 == 0)
        {
            comboAtk = false;
            if (!swingInProgress) wpnCol.enabled = false;
        }

        // ---- Targeting (with D-pad L/R cycling) ----
        if (sight.EnemySpotted)
        {
            closestEnemy = FindClosestEnemy();

            if (sMan.State >= 5 && sMan.State < 6)
            {
                if (closestEnemy != null)
                {
                    if (Timer.timer4 == 0 && input.LRDown)
                    {
                        if (targetEnemy != null && targetEnemy != closestEnemy)
                        {
                            var lastSoul = targetEnemy.GetComponent<EnemySoul>();
                            if (lastSoul != null && lastSoul.targetMarker != null)
                                lastSoul.targetMarker.gameObject.SetActive(false);
                        }

                        targetEnemy = closestEnemy;
                        Timer.timer4 += 24;
                    }

                    // D-pad cycle (left prev / right next)
                    if (Timer.timer4 == 0)
                    {
                        float dx = input.DX_dir;
                        bool leftPressed = (dx < -dpadThreshold) && (_prevDX >= -dpadThreshold);
                        bool rightPressed = (dx > dpadThreshold) && (_prevDX <= dpadThreshold);

                        if (leftPressed) CycleTarget(-1);
                        else if (rightPressed) CycleTarget(+1);
                    }

                    _prevDX = input.DX_dir; _prevDY = input.DY_dir;

                    if (targetEnemy != null)
                    {
                        if (sight.enemies.Contains(targetEnemy))
                        {
                            cam.targetPlayer = false;
                            cam.target = targetEnemy.transform;

                            var es = targetEnemy.GetComponent<EnemySoul>();
                            if (es != null && es.targetMarker != null)
                                es.targetMarker.gameObject.SetActive(true);

                            Enemydir = (targetEnemy.transform.position - Player.transform.position).normalized;
                            H = Mathf.RoundToInt((int)(Enemydir.x * 100) / 100f);
                            V = Mathf.RoundToInt((int)(Enemydir.y * 100) / 100f);
                            RoundenemyDir = new Vector2(H, V);

                            enemyTargeted = true;
                            lastTarget = targetEnemy;
                        }
                        else ClearTargeting();
                    }
                    else enemyTargeted = false;
                }
            }
            else ClearTargeting();
        }
        else
        {
            cam.targetPlayer = true;
            enemyTargeted = false;

            if (targetEnemy != null && !sight.enemies.Contains(targetEnemy))
            {
                if (lastTarget != null)
                {
                    var es = lastTarget.GetComponent<EnemySoul>();
                    if (es != null && es.targetMarker != null)
                        es.targetMarker.gameObject.SetActive(false);
                    lastTarget = null;
                }
                targetEnemy = null;
            }
            if (targetEnemy != null) targetEnemy = null;
        }
    }

    private void LateUpdate()
    {
        // Open ACTIVE when STARTUP finishes — optionally fire attack-move here
        if (_pendingStage != 0 && swingStartup == 0 && swingActive == 0)
        {
            int stage = _pendingStage;
            swingActive = stage == 1 ? activeTicks1 : stage == 2 ? activeTicks2 : activeTicks3;
            _pendingStage = 0;

            if (moveOnActive) TriggerAttackMoveForStage(stage);
        }
    }

    void ClearTargeting()
    {
        cam.targetPlayer = true;
        enemyTargeted = false;

        if (targetEnemy != null)
        {
            var es = targetEnemy.GetComponent<EnemySoul>();
            if (es != null && es.targetMarker != null)
                es.targetMarker.gameObject.SetActive(false);
        }
        targetEnemy = null;
    }

    // ---- Hit application (once per swing) ----
    public void OnTriggerEnter2D(Collider2D enemyCol)
    {
        if (swingActive <= 0) return;
        if (!enemyCol.CompareTag("Enemy")) return;
        if (!hitThisSwing.Add(enemyCol)) return;

        var es = enemyCol.GetComponent<EnemySoul>(); if (es != null) es.isHit = true;
        var ha = enemyCol.GetComponentInChildren<HitAnim>(); if (ha != null) ha.hit = true;
    }

    public void OnTriggerStay2D(Collider2D enemyCol)
    {
        if (swingActive <= 0) return;
        if (!enemyCol.CompareTag("Enemy")) return;
        if (!hitThisSwing.Add(enemyCol)) return;

        var es = enemyCol.GetComponent<EnemySoul>(); if (es != null) es.isHit = true;
        var ha = enemyCol.GetComponentInChildren<HitAnim>(); if (ha != null) ha.hit = true;
    }

    // Prefer PlayerSight’s list; fallback to tag scan
    public GameObject FindClosestEnemy()
    {
        GameObject closest = null; float best = Mathf.Infinity; Vector3 pos = transform.position;

        if (sight != null && sight.enemies != null && sight.enemies.Count > 0)
        {
            foreach (var go in sight.enemies)
            {
                if (go == null) continue;
                float d = (go.transform.position - pos).sqrMagnitude;
                if (d < best) { best = d; closest = go; }
            }
            return closest;
        }

        foreach (var go in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (go == null) continue;
            float d = (go.transform.position - pos).sqrMagnitude;
            if (d < best) { best = d; closest = go; }
        }
        return closest;
    }

    // ---- Attack starters ----
    void atk()
    {
        if (swingInProgress) return;

        missedme();
        BeginSwingForStage(atkState.comboState + 1);

        atkState.comboState += 1;
        atkState.comboAtk = true;
        atkTrue = true;
        sounds();

        Timer.timer1 = atkSpeed;
        SetComboWindowForCurrentStage();
    }

    void comboatk()
    {
        if (swingInProgress) return;

        missedme();
        BeginSwingForStage(atkState.comboState + 1);

        atkState.comboState += 1;
        atkState.comboAtk = true;
        comboAtk = true;
        sounds();

        Timer.timer1 = atkSpeed;
        SetComboWindowForCurrentStage();
    }

    void BeginSwingForStage(int stage)
    {
        hitThisSwing.Clear();

        swingStartup = stage == 1 ? startupTicks1 : stage == 2 ? startupTicks2 : startupTicks3;
        swingActive = 0;
        swingRecovery = 0;
        _pendingStage = Mathf.Clamp(stage, 1, 3);

        if (moveOnStartup) TriggerAttackMoveForStage(_pendingStage);
    }

    void SetComboWindowForCurrentStage()
    {
        int s = Mathf.Clamp(atkState.comboState, 1, 3);
        int startup = (s == 1) ? startupTicks1 : (s == 2) ? startupTicks2 : startupTicks3;
        int active = (s == 1) ? activeTicks1 : (s == 2) ? activeTicks2 : activeTicks3;
        int recovery = (s == 1) ? recoveryTicks1 : (s == 2) ? recoveryTicks2 : recoveryTicks3;
        Timer.timer2 = startup + active + recovery + bufferOpenTicks + 2;
    }

    void TriggerAttackMoveForStage(int stage)
    {
        if (pMove == null) return;

        int dur = stage == 1 ? moveDuration1 : stage == 2 ? moveDuration2 : moveDuration3;
        int spd10 = stage == 1 ? moveSpeed10_1 : stage == 2 ? moveSpeed10_2 : moveSpeed10_3;

        pMove.StartAttackMove(dur, spd10);
    }

    void missedme()
    {
        int cap = Mathf.Clamp(hitrate, 0, 100);
        int roll = Random.Range(0, 100);
        missed = roll >= cap;
        missChance = roll;
    }

    void sounds()
    {
        if (atkState.comboState == 1) { sound.SoundtoPlay = 1; sound.playSound(); }
        else if (atkState.comboState == 2) { sound.SoundtoPlay = 2; sound.playSound(); }
        else if (atkState.comboState == 3) { sound.SoundtoPlay = 3; sound.playSound(); }
    }

    // ---- Target helpers ----
    List<GameObject> GetVisibleEnemies()
    {
        var list = new List<GameObject>();
        if (sight != null && sight.enemies != null)
            foreach (var e in sight.enemies) if (e != null) list.Add(e);
        return list;
    }

    void CycleTarget(int step)
    {
        var list = GetVisibleEnemies();
        if (list.Count == 0) { ClearTargeting(); return; }

        int idx = 0;
        if (targetEnemy != null)
        {
            idx = list.IndexOf(targetEnemy);
            if (idx < 0) idx = 0;
        }
        idx = (idx + step) % list.Count;
        if (idx < 0) idx += list.Count;

        SetTarget(list[idx]);
    }

    void SetTarget(GameObject newTarget)
    {
        if (newTarget == targetEnemy) return;

        if (targetEnemy != null)
        {
            var oldSoul = targetEnemy.GetComponent<EnemySoul>();
            if (oldSoul != null && oldSoul.targetMarker != null)
                oldSoul.targetMarker.gameObject.SetActive(false);
        }

        targetEnemy = newTarget;
        lastTarget = newTarget;

        if (targetEnemy != null)
        {
            var es = targetEnemy.GetComponent<EnemySoul>();
            if (es != null && es.targetMarker != null)
                es.targetMarker.gameObject.SetActive(true);

            cam.targetPlayer = false;
            cam.target = targetEnemy.transform;

            Enemydir = (targetEnemy.transform.position - Player.transform.position).normalized;
            H = Mathf.RoundToInt((int)(Enemydir.x * 100) / 100f);
            V = Mathf.RoundToInt((int)(Enemydir.y * 100) / 100f);
            RoundenemyDir = new Vector2(H, V);
            enemyTargeted = true;
        }
        else
        {
            cam.targetPlayer = true;
            enemyTargeted = false;
        }

        Timer.timer4 = 20; // debounce
    }
}
