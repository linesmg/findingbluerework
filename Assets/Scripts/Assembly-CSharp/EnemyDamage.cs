using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int blueCount;
    public int addScore;
    public float hp = 100f;
    public float HpPerBar = 100f;
    public Rigidbody deadReplacement;
    public GameObject GOPos;

    public UIProgressBar progressBar;
    public UIProgressBar progressBar2;
    public UIProgressBar progressBar3;
    public UIProgressBar progressBar4;
    public UIProgressBar progressBar5;

    private ScoreManager scoreManager;
    private Transform deadline;
    private Transform myTransform;
    private float totalHp;
    private SaveTool stScript;

    public virtual void Awake()
    {
        myTransform = transform;
        GameObject saveObj = GameObject.Find("SaveTool");
        if (saveObj != null) stScript = saveObj.GetComponent<SaveTool>();
    }

    public virtual void Start()
    {
        float mult = (stScript != null && stScript.enemyE > 0f) ? stScript.enemyE : 1f;
        hp *= mult;
        HpPerBar *= mult;

        GameObject deadObj = GameObject.FindWithTag("deadLine");
        if (deadObj != null) deadline = deadObj.transform;

        GameObject smObj = GameObject.FindWithTag("ScoreManager");
        if (smObj != null) scoreManager = smObj.GetComponent<ScoreManager>();

        totalHp = hp;
    }

    public virtual void Update()
    {
        if (HpPerBar > 0f && totalHp > 0f)
        {
            int bars = Mathf.RoundToInt(totalHp / HpPerBar);
            float segment = totalHp / Mathf.Max(1, bars);
            SetBar(progressBar, hp / segment);
            SetBar(progressBar2, (hp - segment) / segment);
            SetBar(progressBar3, (hp - segment * 2f) / segment);
            SetBar(progressBar4, (hp - segment * 3f) / segment);
            SetBar(progressBar5, (hp - segment * 4f) / segment);
        }

        if (deadline != null && myTransform.position.y < deadline.position.y)
        {
            ApplyDamage(5000f);
        }
    }

    private void SetBar(UIProgressBar bar, float value)
    {
        if (bar != null) bar.Value = Mathf.Clamp01(value);
    }

    public virtual void ApplyDamage(float damage)
    {
        if (hp <= 0f) return;

        hp -= damage;
        if (hp <= 0f)
        {
            Replace();
        }
    }

    public virtual void Replace()
    {
        if (deadReplacement != null)
        {
            Transform spawnTr = GOPos != null ? GOPos.transform : transform;
            Rigidbody body = Instantiate(deadReplacement, spawnTr.position, spawnTr.rotation);

            if (scoreManager != null)
            {
                scoreManager.addScore(addScore);
                scoreManager.addCount(blueCount);
            }

            Rigidbody myRb = GetComponent<Rigidbody>();
            if (myRb != null)
            {
                body.velocity = myRb.velocity;
                body.angularVelocity = myRb.angularVelocity;
            }
        }
        Destroy(gameObject);
    }

    public virtual void Main() { }
}
