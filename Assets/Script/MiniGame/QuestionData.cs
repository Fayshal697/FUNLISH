using UnityEngine;

[CreateAssetMenu(fileName = "NewQuestion", menuName = "Minigame/Question Data")]
public class QuestionData : ScriptableObject
{
    [Header("Soal")]
    public Sprite questionImage;         // Gambar objek yang ditampilkan

    [Header("Pilihan Jawaban (isi 4)")]
    public string[] choices = new string[4]; // 4 pilihan teks

    [Header("Jawaban Benar")]
    [Range(0, 3)]
    public int correctAnswerIndex;       // Index jawaban benar (0-3)
}