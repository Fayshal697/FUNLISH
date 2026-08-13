using UnityEngine;

// Script kecil ini ditempel di setiap Button jawaban
// Fungsinya menyimpan index asli pilihan setelah diacak
public class AnswerButtonData : MonoBehaviour
{
    [HideInInspector]
    public int originalIndex = 0;
}