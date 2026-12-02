using UnityEngine;
using UnityEngine.SceneManagement;

// One manager per theme scene: counts items, opens a door, runs an optional timer,
// handles win / fail, respawns the player after a fall, and draws a tiny HUD.
public class StarterGameManager : MonoBehaviour
{
    public static StarterGameManager Instance { get; private set; }

    [Header("Goal")]
    public string itemName = "Relics";
    public int itemsNeeded = 3;
    public SlideDoor doorToOpen;
    public bool winOnComplete = false;
    public string goalHint = "Find the exit!";
    public string winMessage = "You win!";

    [Header("Timer")]
    public float timeLimit = 0f;   // > 0 = countdown, fail at zero
    public bool showTimer = false; // count-up timer (racing)

    [Header("Player")]
    public Transform player;
    public float killY = -15f;

    int found;
    bool won, lost;
    float timer;
    string failMessage;
    Vector3 startPos;
    Quaternion startRot;

    public bool Complete => found >= itemsNeeded;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (player != null)
        {
            startPos = player.position;
            startRot = player.rotation;
        }
    }

    void Update()
    {
        if (won || lost) return;
        timer += Time.deltaTime;
        if (timeLimit > 0f && timer >= timeLimit) Fail("Time's up!");
        if (player != null && player.position.y < killY) Respawn();
    }

    public void Collect()
    {
        if (won || lost) return;
        found++;
        if (!Complete) return;
        if (doorToOpen != null) doorToOpen.SetOpen(true);
        if (winOnComplete) Win();
    }

    public void Win()
    {
        if (!Complete || won || lost) return;
        won = true;
    }

    public void Fail(string message)
    {
        if (won || lost) return;
        lost = true;
        failMessage = message;
        Invoke(nameof(Reload), 2.5f);
    }

    void Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void Respawn()
    {
        var cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        player.SetPositionAndRotation(startPos, startRot);
        if (cc != null) cc.enabled = true;
    }

    void OnGUI()
    {
        var style = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold };
        style.normal.textColor = Color.white;
        GUI.Box(new Rect(10, 10, 480, 96), GUIContent.none);

        float y = 16;
        if (itemsNeeded > 0)
        {
            GUI.Label(new Rect(22, y, 460, 32), $"{itemName}: {Mathf.Min(found, itemsNeeded)} / {itemsNeeded}", style);
            y += 30;
        }
        if (timeLimit > 0f)
        {
            GUI.Label(new Rect(22, y, 460, 32), $"Time left: {Mathf.Max(0f, timeLimit - timer):0}s", style);
            y += 30;
        }
        else if (showTimer)
        {
            GUI.Label(new Rect(22, y, 460, 32), $"Time: {timer:0.0}s", style);
            y += 30;
        }

        string msg = won ? winMessage : lost ? failMessage + "  Restarting..." : Complete ? goalHint : "";
        if (msg.Length > 0) GUI.Label(new Rect(22, y, 460, 32), msg, style);
    }
}
