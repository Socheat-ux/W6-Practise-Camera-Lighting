using UnityEngine;

// Creates random addition questions (a + b), builds three answer choices
// (one correct, two wrong), and shows one choice on each of three AnswerGates.
//
// Setup: Unity menu  Tools > Question Manager > Create Question Manager With 3 Gates
// (or add this script to an empty object and press Play: missing gates are created).
public class QuestionManager : MonoBehaviour
{
    public static QuestionManager Instance { get; private set; }

    [Header("Addition range (each number)")]
    public int minNumber = 1;
    public int maxNumber = 20;

    [Header("Gates (exactly 3)")]
    public AnswerGate[] gates = new AnswerGate[3];
    public float gateSpacing = 4f;
    public Vector3 gateSize = new Vector3(3f, 3.5f, 0.4f);

    [Header("Progress (read only)")]
    public int score;
    public int questionsAsked;

    public Question Current { get; private set; }

    string feedback = "";
    float feedbackUntil;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        CreateGates();
        NextQuestion();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // Builds any gate that is missing. Safe to call more than once.
    [ContextMenu("Create Gates")]
    public void CreateGates()
    {
        if (gates == null || gates.Length != 3) gates = new AnswerGate[3];

        for (int i = 0; i < 3; i++)
        {
            if (gates[i] != null) continue;

            var go = new GameObject("AnswerGate_" + (i + 1));
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3((i - 1) * gateSpacing, 0f, 0f);
            go.transform.localRotation = Quaternion.identity;

            var gate = go.AddComponent<AnswerGate>();
            gate.index = i;
            gate.Build(gateSize);
            gates[i] = gate;
        }
    }

    // Makes a new random addition question and shows its answers on the gates.
    [ContextMenu("Next Question")]
    public void NextQuestion()
    {
        Current = GenerateQuestion();
        questionsAsked++;
        ShowAnswers();
    }

    // Random addition question with three different answers. One is correct.
    public Question GenerateQuestion()
    {
        int lo = Mathf.Max(0, Mathf.Min(minNumber, maxNumber));
        int hi = Mathf.Max(0, Mathf.Max(minNumber, maxNumber));

        var q = new Question();
        q.a = Random.Range(lo, hi + 1);
        q.b = Random.Range(lo, hi + 1);
        int correct = q.a + q.b;

        // Wrong answers: close to the correct one, never equal to it, never negative,
        // never equal to each other. Offsets +1..+5 are always valid, so this cannot fail.
        int[] offsets = { -5, -4, -3, -2, -1, 1, 2, 3, 4, 5 };
        for (int i = offsets.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int tmp = offsets[i];
            offsets[i] = offsets[j];
            offsets[j] = tmp;
        }

        int[] wrong = new int[2];
        int count = 0;
        for (int i = 0; i < offsets.Length && count < 2; i++)
        {
            int value = correct + offsets[i];
            if (value < 0) continue;
            wrong[count++] = value;
        }

        q.correctIndex = Random.Range(0, 3);
        int w = 0;
        for (int i = 0; i < 3; i++)
            q.answers[i] = (i == q.correctIndex) ? correct : wrong[w++];

        return q;
    }

    // One answer per gate.
    void ShowAnswers()
    {
        for (int i = 0; i < 3; i++)
            if (gates[i] != null) gates[i].SetAnswer(Current.answers[i]);
    }

    // Called by an AnswerGate when the player walks into it.
    public void SubmitAnswer(AnswerGate gate)
    {
        if (Current == null || gate == null) return;

        if (Current.IsCorrect(gate.index))
        {
            score++;
            SetFeedback("Correct!");
            NextQuestion();
        }
        else
        {
            SetFeedback("Wrong, try again!");
        }
    }

    void SetFeedback(string message)
    {
        feedback = message;
        feedbackUntil = Time.time + 1.5f;
    }

    void OnGUI()
    {
        if (Current == null) return;

        var big = new GUIStyle(GUI.skin.label)
        {
            fontSize = 34,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        big.normal.textColor = Color.white;

        var small = new GUIStyle(GUI.skin.label)
        {
            fontSize = 18,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        small.normal.textColor = Color.white;

        float w = 420f;
        float h = 110f;
        float x = (Screen.width - w) * 0.5f;

        GUI.Box(new Rect(x, 10f, w, h), GUIContent.none);
        GUI.Label(new Rect(x, 14f, w, 50f), Current.Text, big);
        GUI.Label(new Rect(x, 66f, w, 24f), "Score: " + score, small);
        if (Time.time < feedbackUntil)
            GUI.Label(new Rect(x, 90f, w, 24f), feedback, small);
    }
}
