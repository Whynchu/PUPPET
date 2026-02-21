using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TargetInfo : MonoBehaviour
{
    [Header("References")]
    [SerializeField] public GameObject HPman;           // container for the HP UI
    [SerializeField] public Image targetHP;             // the fill image
    [SerializeField] public GameObject nameTxt;         // TextMeshProUGUI holder
    [SerializeField] public AttackMgr PAtkMan;          // attack manager (lock-on source)
    PlayerSight sight;
    StateMgr steMgr;

    [Header("State (read-only in Inspector)")]
    public GameObject Target;                           // current target (for debug)
    public bool targetAcquired;
    public int Timer;                                   // small debounce/cooldown
    [SerializeField] private int curHP, maxHP;
    float hpPercent;

    void Awake()
    {
        // Auto-wire what we can
        if (PAtkMan == null) PAtkMan = FindFirstObjectByType<AttackMgr>();
        sight = FindFirstObjectByType<PlayerSight>();
        steMgr = FindFirstObjectByType<StateMgr>();

        // Ensure UI hidden at start if unassigned or no target
        SetUIVisible(false);
    }

    void FixedUpdate()
    {
        // If core systems aren’t present, just hide and bail safely.
        if (steMgr == null || sight == null || PAtkMan == null)
        {
            SafeClearAndHide();
            TickTimer();
            return;
        }

        // Do we have enemies around at all?
        bool anyEnemies = sight.enemies != null && sight.enemies.Count > 0;

        // Is there a target from AttackMgr?
        GameObject atkTarget = PAtkMan.targetEnemy;

        // Only allow acquire when in the intended state range AND we have a target AND debounce timer is 0
        bool inLockonState = (steMgr.State >= 5f && steMgr.State <= 5.9f);
        if (anyEnemies && atkTarget != null && Timer == 0 && inLockonState)
        {
            targetAcquired = true;
        }
        else if (atkTarget == null || !anyEnemies)
        {
            targetAcquired = false;
            Target = null;
        }

        if (targetAcquired)
        {
            // Validate target still exists and is in the visible enemies list
            if (atkTarget != null && sight.enemies.Contains(atkTarget))
            {
                Target = atkTarget;

                // Fetch components safely
                var hpMgr = Target.GetComponentInChildren<EnemyHpMgr>();
                var soul = Target.GetComponent<EnemySoul>();

                if (hpMgr != null && soul != null && targetHP != null && nameTxt != null)
                {
                    curHP = Mathf.Max(0, hpMgr.curHP);
                    maxHP = Mathf.Max(1, hpMgr.maxHP); // avoid divide-by-zero
                    hpPercent = Mathf.Clamp01(curHP / (float)maxHP);

                    // Smooth fill in physics step
                    targetHP.fillAmount = Mathf.Lerp(targetHP.fillAmount, hpPercent, 15f * Time.fixedDeltaTime);

                    // Name text
                    var tmp = nameTxt.GetComponent<TMPro.TextMeshProUGUI>();
                    if (tmp != null) tmp.text = string.IsNullOrEmpty(soul.Name) ? "???" : soul.Name;

                    SetUIVisible(true);
                    // Small debounce so we don’t flap when target flickers
                    Timer = 2;
                }
                else
                {
                    // Missing UI refs or enemy components → hide cleanly
                    SafeClearAndHide();
                }
            }
            else
            {
                // Lost target or it left sight
                SafeClearAndHide();
            }
        }
        else
        {
            SafeClearAndHide();
        }

        TickTimer();
    }

    void SetUIVisible(bool on)
    {
        if (HPman != null) HPman.SetActive(on);
    }

    void SafeClearAndHide()
    {
        SetUIVisible(false);
        targetAcquired = false;
        Target = null;
        curHP = 0;
        maxHP = 0;
        // If you want the bar to empty when hidden, uncomment:
        // if (targetHP != null) targetHP.fillAmount = 0f;
    }

    void TickTimer()
    {
        if (Timer > 0) Timer -= 1;
    }
}
