using UnityEngine;

// One answer gate. Shows one answer number on its front and back.
// When the player walks into it, it tells the QuestionManager which gate was chosen.
// Text is readable when the player walks toward +Z of the gate (the gate's forward).
public class AnswerGate : MonoBehaviour
{
    [Tooltip("Position of this gate: 0, 1 or 2. Matches Question.answers[index].")]
    public int index;
    public Color gateColor = new Color(0.2f, 0.55f, 0.9f, 1f);
    public Color textColor = Color.white;
    [Tooltip("Multiplier for the answer text size.")]
    public float textScale = 1f;

    public TextMesh[] labels;     // [0] = front, [1] = back
    public int Value { get; private set; }

    Renderer panelRenderer;

    void Awake()
    {
        EnsureLabels();
        if (panelRenderer == null)
        {
            var panel = transform.Find("Panel");
            if (panel != null) panelRenderer = panel.GetComponent<Renderer>();
        }
        if (panelRenderer != null && Application.isPlaying)
            panelRenderer.material.color = gateColor;
    }

    // Builds the visible gate: a panel, a trigger collider and the two answer labels.
    public void Build(Vector3 size)
    {
        var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        panel.name = "Panel";
        panel.transform.SetParent(transform, false);
        panel.transform.localPosition = new Vector3(0f, size.y * 0.5f, 0f);
        panel.transform.localScale = size;
        Remove(panel.GetComponent<Collider>());
        panelRenderer = panel.GetComponent<Renderer>();

        var box = GetComponent<BoxCollider>();
        if (box == null) box = gameObject.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.center = new Vector3(0f, size.y * 0.5f, 0f);
        box.size = new Vector3(size.x, size.y, Mathf.Max(size.z, 1.5f));

        EnsureLabels();
        float depth = size.z * 0.5f + 0.02f;
        labels[0].transform.localPosition = new Vector3(0f, size.y * 0.5f, -depth);
        labels[1].transform.localPosition = new Vector3(0f, size.y * 0.5f, depth);
        if (Application.isPlaying) panelRenderer.material.color = gateColor;
        SetText("?");
    }

    // Creates the front and back labels if they are missing.
    void EnsureLabels()
    {
        if (labels != null && labels.Length == 2 && labels[0] != null && labels[1] != null) return;

        float height = 1.75f;
        float depth = 0.25f;
        var box = GetComponent<BoxCollider>();
        if (box != null)
        {
            height = box.center.y;
            depth = box.size.z * 0.5f;
            var panel = transform.Find("Panel");
            if (panel != null) depth = panel.localScale.z * 0.5f + 0.02f;
        }

        labels = new TextMesh[2];
        labels[0] = MakeLabel("Label_Front", new Vector3(0f, height, -depth), Quaternion.identity);
        labels[1] = MakeLabel("Label_Back", new Vector3(0f, height, depth), Quaternion.Euler(0f, 180f, 0f));
    }

    TextMesh MakeLabel(string labelName, Vector3 localPos, Quaternion localRot)
    {
        var go = new GameObject(labelName);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = localRot;

        var tm = go.AddComponent<TextMesh>();
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.fontSize = 100;
        tm.characterSize = 0.1f * textScale;
        tm.color = textColor;
        tm.text = "?";

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Font.CreateDynamicFontFromOSFont("Arial", 100);
        if (font != null)
        {
            tm.font = font;
            go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        }
        return tm;
    }

    // The QuestionManager calls this to give the gate its answer.
    public void SetAnswer(int value)
    {
        Value = value;
        SetText(value.ToString());
    }

    void SetText(string text)
    {
        EnsureLabels();
        for (int i = 0; i < labels.Length; i++)
            if (labels[i] != null) labels[i].text = text;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (QuestionManager.Instance != null) QuestionManager.Instance.SubmitAnswer(this);
    }

    static void Remove(Object obj)
    {
        if (obj == null) return;
        if (Application.isPlaying) Destroy(obj);
        else DestroyImmediate(obj);
    }
}
