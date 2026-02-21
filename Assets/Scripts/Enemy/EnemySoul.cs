using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySoul : MonoBehaviour
{
    Rigidbody2D rBody;
    Transform target;
    private GameObject Player;

    public bool playerSpotted, inRange, Atk, isHit, Stunned, isDying;

    public string Name;
    public int baseDmg, Dmg, AutoAtkTime, accuracy;

    float moveSpeed = 1;
    float xyMod = 0.8f;
    public GameObject threatLevel;

    Sprite threatlvl1, threatlvl2;
    AttackMgr atkMgr;
    HpMgr playerHp;
    HitTxt hitTxt;
    EnemyHpMgr enHpMgr;
    combatSounds puppetSnd;
    public AudioSource hitsource;
    AudioSource enemyAudio;
    audio Audio;

    public GameObject targetMarker, hitanim;
    HitAnim hitanimator;
    Animator anim;

    public Vector2 velocity, tempVel;

    [HideInInspector] public GenericTimer Timer;
    [HideInInspector] public float moveH;
    [HideInInspector] public float moveV;
    [SerializeField] float mySpeed;
    [SerializeField] float maxSpeed;
    public float RandomDirX, RandomDirY;
    int soundTimer;

    // ---------- Knockback tuning ----------
    [Header("Knockback")]
    [SerializeField] float kbSpeed1 = 4f;     // stage 1
    [SerializeField] float kbSpeed2 = 5.5f;   // stage 2
    [SerializeField] float kbSpeed3 = 8f;     // stage 3 (finisher strongest)
    [SerializeField] int hitLagTicks = 0;   // 0 = most responsive; 1-2 adds micro impact freeze
    [SerializeField] float kbDampPerTick = 0.96f; // 1.0 = constant shove; <1 = ease-out each tick
    [SerializeField] float isoXWeight = 2f;   // bias X more for your pseudo-isometric read
    [SerializeField] float isoYWeight = 1f;   // Y bias
    [SerializeField] bool useSnappedLegacyDir = false; // true = revert to old 8-way knockback dir

    Vector2 _kbVel;    // cached knockback velocity for this stun
    int _kbLag;        // remaining hit-lag ticks
    AtkState atkState; // to read combo stage (1..3)

    // Use this for initialization
    void Start()
    {
        enemyAudio = GetComponent<AudioSource>();

        Audio = GetComponent<audio>();
        hitanimator = hitanim.GetComponent<HitAnim>();
        threatlvl1 = threatLevel.GetComponent<GameobjectHolder>().sprites[0];
        threatlvl2 = threatLevel.GetComponent<GameobjectHolder>().sprites[1];

        Player = GameObject.FindWithTag("Player");
        target = Player.transform;
        atkMgr = Player.GetComponentInChildren<AttackMgr>();

        hitTxt = GetComponentInChildren<HitTxt>();

        Timer = GetComponent<GenericTimer>();

        rBody = GetComponent<Rigidbody2D>();

        playerHp = FindFirstObjectByType<HpMgr>();

        anim = GetComponent<Animator>();

        enHpMgr = GetComponentInChildren<EnemyHpMgr>();

        puppetSnd = FindFirstObjectByType<combatSounds>();
        hitsource = FindFirstObjectByType<hitSource>().source;

        // cache combo state source
        atkState = FindFirstObjectByType<AtkState>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Timer.timer4 == 0)
        {
            if (rBody.bodyType != RigidbodyType2D.Static)
            {
                RandomDirX = (int)Random.Range(-1, 2);
                RandomDirY = (int)Random.Range(-1, 2);
                Timer.timer4 += 60;
            }
        }

        if (!Stunned)
        {
            if (Timer.timer2 < 0) Timer.timer2 = 0;

            if (playerSpotted)
            {
                if (threatLevel != null)
                {
                    threatLevel.GetComponent<SpriteRenderer>().sprite = threatlvl1;
                }

                // Your iso chase tempVel (quantized + x weighted)
                moveH = (target.position.x - transform.position.x) * moveSpeed;
                moveV = (target.position.y - transform.position.y) * moveSpeed;
                tempVel = new Vector2(moveH, moveV);
                tempVel = tempVel.normalized;
                tempVel.y = (Mathf.RoundToInt(tempVel.y));
                tempVel.x = (Mathf.RoundToInt(tempVel.x) * 2);

                if (!isHit)
                {
                    if (Timer.timer3 > 0) Timer.timer3 -= 1;

                    if (!inRange)
                    {
                        Atk = false;
                        if (Timer.timer1 == 0)
                        {
                            if (mySpeed < maxSpeed)
                            {
                                mySpeed += 2;
                                Timer.timer1 += 1;
                            }
                        }
                        if (Timer.timer1 > 10) Timer.timer1 = 10;

                        moveH = (target.position.x - transform.position.x) * moveSpeed;
                        moveV = (target.position.y - transform.position.y) * moveSpeed;
                        velocity = new Vector2(moveH, moveV);
                        velocity = velocity.normalized;
                        velocity.y = (Mathf.RoundToInt(velocity.y));
                        velocity.x = (Mathf.RoundToInt(velocity.x) * 2);
                        if (rBody.bodyType != RigidbodyType2D.Static)
                        {
                            rBody.linearVelocity = (velocity * Time.deltaTime) * mySpeed;

                            if (velocity.x >= 2 && velocity.y == 1)
                                rBody.linearVelocity = (velocity * Time.deltaTime) * (mySpeed * (xyMod - 0.1f));
                            if (velocity.x == 2 && velocity.y == -1)
                                rBody.linearVelocity = (velocity * Time.deltaTime) * (mySpeed * (xyMod - 0.1f));
                            if (velocity.x == -2 && velocity.y == 1)
                                rBody.linearVelocity = (velocity * Time.deltaTime) * (mySpeed * (xyMod - 0.1f));
                            if (velocity.x == -2 && velocity.y == -1)
                                rBody.linearVelocity = (velocity * Time.deltaTime) * (mySpeed * (xyMod - 0.1f));
                            if (velocity.x == -2 && velocity.y == 0)
                                rBody.linearVelocity = (velocity * Time.deltaTime) * (mySpeed * xyMod);
                            if (velocity.x == 2 && velocity.y == 0)
                                rBody.linearVelocity = (velocity * Time.deltaTime) * (mySpeed * xyMod);
                            if (velocity.x == 0 && velocity.y == 1)
                                rBody.linearVelocity = (velocity * Time.deltaTime) * (mySpeed * xyMod);
                            if (velocity.x == 0 && velocity.y == -1)
                                rBody.linearVelocity = (velocity * Time.deltaTime) * (mySpeed * xyMod);
                        }
                    }
                    else
                    {
                        if (Atk)
                        {
                            if (Timer.timer1 == 0)
                            {
                                Attack();
                                playerHp.Hit = true;

                                if (rBody.bodyType != RigidbodyType2D.Static)
                                {
                                    rBody.linearVelocity = new Vector2(0, 0);
                                }
                            }
                        }

                        if (!Atk)
                        {
                            if (mySpeed <= 0 && Timer.timer1 == 0)
                            {
                                moveH = 0;
                                moveV = 0;
                                if (rBody.bodyType != RigidbodyType2D.Static)
                                {
                                    rBody.linearVelocity = new Vector2(0, 0);
                                }
                                mySpeed = 0;
                                Atk = true;
                                Timer.timer1 = 8;
                            }
                            if (mySpeed != 0)
                            {
                                if (rBody.bodyType != RigidbodyType2D.Static)
                                {
                                    rBody.linearVelocity = (velocity * Time.deltaTime) * (mySpeed * xyMod);
                                }
                                mySpeed -= 6;
                                Timer.timer1 += 1;
                            }
                        }
                    }
                }
                else
                {
                    // enter stun/knockback
                    Stunned = true;
                    Timer.timer3 = 14;
                    isHit = false;
                }
            }
            else
            {
                if (rBody.bodyType != RigidbodyType2D.Static)
                {
                    rBody.linearVelocity = new Vector2(RandomDirX / 2, RandomDirY / 2);
                }
                threatLevel.GetComponent<SpriteRenderer>().sprite = threatlvl2;
            }
        }
        else
        {
            if (enHpMgr.dmgDealt > 0)
            {
                Stun();
            }
            else
            {
                Stunned = false;
            }
        }

        if (Timer.timer4 > 0) Timer.timer4 -= 1;

        if (isDying)
        {
            if (rBody.bodyType != RigidbodyType2D.Static)
            {
                rBody.linearVelocity = new Vector2(0, 0);
            }
            hitanimator.enabled = false;
            Dmg = 0;
            Atk = false;

            if (Audio != null)
            {
                enemyAudio.clip = Audio.clips[0];
                enemyAudio.PlayOneShot(enemyAudio.clip);
                enemyAudio.Play();
            }
        }
    }

    void Attack()
    {
        anim.SetBool("atk", true);
        Dmg = baseDmg + (Random.Range(-baseDmg, baseDmg));
        playerHp.dmgTaken = Dmg;
        hitTxt.dmgTaken = Dmg;
        hitTxt.hit = true;
        Timer.timer1 = AutoAtkTime;
        return;
    }
    void animationbool()
    {
        anim.SetBool("atk", false);
    }

    // --------- Upgraded knockback / stun ----------
    void Stun()
    {
        // First frame of stun
        if (Timer.timer3 == 14)
        {
            soundTimer = 1;

            // Direction away from player with iso bias (continuous, not snapped)
            Vector2 away;
            if (!useSnappedLegacyDir)
            {
                Vector2 toPlayer = (Player != null)
                    ? ((Vector2)Player.transform.position - (Vector2)transform.position)
                    : -tempVel; // fallback

                if (toPlayer.sqrMagnitude < 0.0001f)
                    toPlayer = -tempVel; // final fallback

                // Iso weighting (x emphasized), then normalize
                Vector2 biased = new Vector2(toPlayer.x * isoXWeight, toPlayer.y * isoYWeight);
                away = (-biased).normalized;
            }
            else
            {
                // Legacy: flipped tempVel (already quantized + x weighted)
                away = (-tempVel).normalized;
            }

            // Strength by combo stage (finisher strongest)
            int stage = (atkState != null) ? Mathf.Clamp(atkState.comboState, 1, 3)
                       : ((atkMgr != null && atkMgr.comboAtk) ? 2 : 1);

            float speed = (stage == 1) ? kbSpeed1
                       : (stage == 2) ? kbSpeed2
                       : kbSpeed3;

            _kbVel = away * speed;

            // Optional micro hit-lag for extra punch
            _kbLag = Mathf.Max(0, hitLagTicks);

            // Crisp start
            if (rBody.bodyType != RigidbodyType2D.Static)
            {
                rBody.linearVelocity = Vector2.zero;
            }
        }

        if (Timer.timer3 > 0)
        {
            Timer.timer3 -= 1;

            // Hit-lag: freeze a couple of ticks (0 = skipped)
            if (_kbLag > 0)
            {
                _kbLag--;
                if (rBody.bodyType != RigidbodyType2D.Static)
                    rBody.linearVelocity = Vector2.zero;

                hitSourceSounds();
                return;
            }

            // Apply cached knockback
            if (rBody.bodyType != RigidbodyType2D.Static)
                rBody.linearVelocity = _kbVel;

            // Optional ease-out
            if (kbDampPerTick < 1f && kbDampPerTick > 0f)
                _kbVel *= kbDampPerTick;

            hitSourceSounds();
            return;
        }
        else
        {
            Stunned = false;
            if (rBody.bodyType != RigidbodyType2D.Static)
                rBody.linearVelocity = Vector2.zero;
        }
    }

    void hitSourceSounds()
    {
        if (!isDying)
        {
            if (soundTimer == 1)
            {
                if (puppetSnd.SoundtoPlay == 1)
                {
                    hitsource.clip = puppetSnd.contactAudio[0];
                    hitsource.PlayOneShot(hitsource.clip);
                    hitsource.Play();
                    enemySounds();
                    soundTimer = 0;
                }
                if (puppetSnd.SoundtoPlay == 2)
                {
                    hitsource.clip = puppetSnd.contactAudio[1];
                    hitsource.PlayOneShot(hitsource.clip);
                    hitsource.Play();
                    enemySounds();
                    soundTimer = 0;
                }
                if (puppetSnd.SoundtoPlay == 3)
                {
                    hitsource.clip = puppetSnd.contactAudio[2];
                    hitsource.PlayOneShot(hitsource.clip);
                    hitsource.Play();
                    enemySounds();
                    soundTimer = 0;
                }
            }
        }
        return;
    }

    void enemySounds()
    {
        if (Audio != null)
        {
            enemyAudio.clip = Audio.clips[0];
            enemyAudio.PlayOneShot(enemyAudio.clip);
            enemyAudio.Play();
        }
        else
        {
            return;
        }
    }
}
