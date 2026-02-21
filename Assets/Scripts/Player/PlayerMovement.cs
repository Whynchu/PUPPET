using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    PlayerInput input;
    private float moveY, moveX;
    [HideInInspector] public float roundY, roundX;
    [HideInInspector] public int lastDir;

    [SerializeField] private float movSpd = 1.5f;
    [SerializeField] private float CurSpd;
    private float accel;

    AttackMgr atkMgr;
    AtkState atkState;
    PlayerAnimation pAnim;
    public Transform target;

    // IMPORTANT: keep this name for PlayerAnimation's bool checks
    public bool atkMove;

    // Attack-move tuning (same semantics as your base)
    public int travelTime = 8;     // default ticks if we trigger without args
    public int atkTravelSpd = 12;  // “speed x10”  (fAtSpd = atkTravelSpd / 10f)

    float fAtSpd;
    StateMgr steMgr;

    public GameObject SpecialSounds;
    AudioSource audioSource;
    audio Audio;

    // Keep your public timers for inspector/debug
    public int comboTimer, audioTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        accel = movSpd * 22;
        atkMgr = FindFirstObjectByType<AttackMgr>();
        pAnim = FindFirstObjectByType<PlayerAnimation>();
        input = FindFirstObjectByType<PlayerInput>();
        atkState = FindFirstObjectByType<AtkState>();
        steMgr = FindFirstObjectByType<StateMgr>();
        Audio = SpecialSounds.GetComponent<audio>();
        audioSource = SpecialSounds.GetComponent<AudioSource>();
    }

    private void FixedUpdate()
    {
        fAtSpd = atkTravelSpd / 10f;

        // Original 5.4f dash trigger (kept) — now calls our API
        if (steMgr.State == 5.4f)
        {
            if (!input.release && atkMgr.targetEnemy != null)
            {
                StartAttackMove(travelTime, atkTravelSpd);
            }
        }

        // --------- Attack-move lane (unchanged feel) ---------
        if (atkMove)
        {
            if (atkMgr.targetEnemy != null)
            {
                target = atkMgr.targetEnemy.transform;

                if (target != null)
                {
                    moveX = (target.position.x - transform.position.x) * movSpd * fAtSpd;
                    moveY = (target.position.y - transform.position.y) * movSpd * fAtSpd;
                    rb.linearVelocity = new Vector2(moveX, moveY);
                    audioTimer = 0;
                }
                else
                {
                    target = null;
                    atkMove = false;
                }
            }
            else
            {
                moveX = roundX * (movSpd * CurSpd * fAtSpd);
                moveY = roundY * ((movSpd / 2f) * CurSpd * fAtSpd);
                rb.linearVelocity = new Vector2(moveX, moveY);
            }
        }
        else
        {
            if (atkState.comboState == 0)
            {
                moveX = roundX * (movSpd * CurSpd);
                moveY = roundY * ((movSpd / 2f) * CurSpd);
                rb.linearVelocity = new Vector2(moveX, moveY);
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
            }
        }

        // One-shot audio
        if (audioTimer == 1)
        {
            audioSource.clip = Audio.clips[0];
            audioSource.PlayOneShot(audioSource.clip);
            audioSource.Play();
            audioTimer = 0;
        }

        Vector2 direction = new Vector2(moveX, moveY);

        roundY = Mathf.RoundToInt(input.yInput);
        roundX = Mathf.RoundToInt(input.xInput);

        lastDir = pAnim.lastDirection;

        spdInfo();

        if (!atkMgr.enemyTargeted) pAnim.SetDirection(direction);
        else pAnim.SetDirection(atkMgr.Enemydir);

        // Drive the bool the same way your original did
        if (comboTimer > 0)
        {
            atkMove = true;
            comboTimer -= 1;
        }
        else
        {
            atkMove = false;
        }
    }

    // -------- Public API (call from AttackMgr or Animation) --------
    public void StartAttackMove(int durationTicks, int speedX10)
    {
        atkTravelSpd = speedX10;
        comboTimer = durationTicks; // use your existing timer
        audioTimer = 1;             // play whoosh
        atkMove = true;          // enable lane immediately this frame
    }

    // Handy default trigger (optional)
    public void StartAttackMove() => StartAttackMove(travelTime, atkTravelSpd);

    public void spdInfo()
    {
        if ((input.yInput != 0f) || (input.xInput != 0f))
        {
            if (pAnim.Run)
            {
                if (CurSpd == 1) CurSpd += ((accel / 100f) + (accel / 150f));
                if (CurSpd < movSpd) CurSpd += ((accel * Time.deltaTime) / 100f);
                else CurSpd = movSpd + (movSpd / 4.5f);
            }
            else
            {
                if (CurSpd > 1) CurSpd -= (((accel * Time.deltaTime) / 100f) * 8f);
                if (CurSpd < 1) CurSpd = 1;
            }
        }
        else
        {
            if (CurSpd > 1) CurSpd -= (((accel * Time.deltaTime) / 100f) * 8f);
            if (CurSpd < 1) CurSpd = 1;
        }
    }
}
