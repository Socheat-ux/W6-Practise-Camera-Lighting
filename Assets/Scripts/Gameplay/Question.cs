using UnityEngine;

// Plain data for one addition question: two numbers, three answer choices,
// and which choice is correct. Questions and answers are stored here.
[System.Serializable]
public class Question
{
    public int a;
    public int b;
    public int[] answers = new int[3]; // one value per gate (0, 1, 2)
    public int correctIndex;           // index in answers that equals a + b

    public string Text => a + " + " + b + " = ?";
    public int CorrectAnswer => answers[correctIndex];

    public bool IsCorrect(int answerIndex)
    {
        return answerIndex == correctIndex;
    }
}
