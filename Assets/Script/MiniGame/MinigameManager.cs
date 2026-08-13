using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class MinigameManager : MonoBehaviour
{
    // ─────────────────────────────────────────
    // INSPECTOR REFERENCES
    // ─────────────────────────────────────────

    [Header("== PANEL ==")]
    [SerializeField] private GameObject readyPanel;         // Panel "Are you ready?"
    [SerializeField] private GameObject gamePanel;          // Panel permainan utama
    [SerializeField] private GameObject finalResultPanel;   // Panel hasil akhir

    [Header("== READY PANEL ==")]
    [SerializeField] private Button readyButton;            // Tombol "Yes, I'm ready!"

    [Header("== GAME UI ==")]
    [SerializeField] private Image questionImage;           // Gambar soal
    [SerializeField] private Button[] answerButtons;        // 4 tombol jawaban
    [SerializeField] private TextMeshProUGUI scoreText;     // Teks skor live
    [SerializeField] private TextMeshProUGUI timerText;     // Teks timer

    [Header("== FINAL RESULT PANEL ==")]
    [SerializeField] private TextMeshProUGUI finalScoreText;    // Teks skor akhir
    [SerializeField] private Button retryButton;                // Tombol retry
    [SerializeField] private Button backToMainMenuButton;       // Tombol back to main menu

    [Header("== DATA SOAL ==")]
    [SerializeField] private QuestionData[] allQuestions;   // Semua soal (drag dari Project)

    [Header("== SETTING ==")]
    [SerializeField] private float gameDuration = 60f;      // Durasi dalam detik
    [SerializeField] private string mainMenuSceneName = "MainMenu"; // Nama scene main menu

    [Header("== FEEDBACK WARNA ==")]
    [SerializeField] private Color correctColor = new Color(0.2f, 0.8f, 0.2f);   // Hijau
    [SerializeField] private Color wrongColor   = new Color(0.9f, 0.2f, 0.2f);   // Merah
    [SerializeField] private Color normalColor  = new Color(0.3f, 0.75f, 0.93f); // Biru default

    [Header("== SFX ==")]
    [SerializeField] private AudioSource audioSource;  // AudioSource di GameObject ini
    [SerializeField] private AudioClip correctSFX;     // Suara jawaban benar
    [SerializeField] private AudioClip wrongSFX;       // Suara jawaban salah

    // ─────────────────────────────────────────
    // PRIVATE VARIABLES
    // ─────────────────────────────────────────

    private int  currentScore    = 0;
    private float timeRemaining  = 0f;
    private bool isGameRunning   = false;

    private List<QuestionData> questionPool = new List<QuestionData>();
    private QuestionData currentQuestion;

    // ─────────────────────────────────────────
    // UNITY LIFECYCLE
    // ─────────────────────────────────────────

    private void Start()
    {
        // Tampilkan hanya Ready Panel saat pertama load
        ShowReadyPanel();

        // Daftarkan tombol ready
        readyButton.onClick.AddListener(StartGame);

        // Daftarkan tombol jawaban (0-3)
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i; // closure fix
            answerButtons[i].onClick.AddListener(() => OnAnswerSelected(index));
        }

        // Daftarkan tombol final result
        retryButton.onClick.AddListener(RetryGame);
        backToMainMenuButton.onClick.AddListener(BackToMainMenu);
    }

    private void Update()
    {
        if (!isGameRunning) return;

        timeRemaining -= Time.deltaTime;
        UpdateTimerUI();

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndGame();
        }
    }

    // ─────────────────────────────────────────
    // PANEL MANAGEMENT
    // ─────────────────────────────────────────

    private void ShowReadyPanel()
    {
        readyPanel.SetActive(true);
        gamePanel.SetActive(false);
        finalResultPanel.SetActive(false);
    }

    private void ShowGamePanel()
    {
        readyPanel.SetActive(false);
        gamePanel.SetActive(true);
        finalResultPanel.SetActive(false);
    }

    private void ShowFinalResultPanel()
    {
        readyPanel.SetActive(false);
        gamePanel.SetActive(false);
        finalResultPanel.SetActive(true);

        finalScoreText.text = "Your Score: " + currentScore.ToString();
    }

    // ─────────────────────────────────────────
    // GAME FLOW
    // ─────────────────────────────────────────

    private void StartGame()
    {
        currentScore    = 0;
        timeRemaining   = gameDuration;
        isGameRunning   = true;

        // Buat pool soal teracak
        questionPool = new List<QuestionData>(allQuestions);
        ShufflePool();

        ShowGamePanel();
        UpdateScoreUI();
        LoadNextQuestion();
    }

    private void RetryGame()
    {
        StartGame();
    }

    private void EndGame()
    {
        isGameRunning = false;
        ShowFinalResultPanel();
    }

    private void BackToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // ─────────────────────────────────────────
    // SOAL & JAWABAN
    // ─────────────────────────────────────────

    private void LoadNextQuestion()
    {
        // Jika pool habis, shuffle ulang agar soal tidak berhenti
        if (questionPool.Count == 0)
        {
            questionPool = new List<QuestionData>(allQuestions);
            ShufflePool();
        }

        // Ambil soal pertama dari pool
        currentQuestion = questionPool[0];
        questionPool.RemoveAt(0);

        // Tampilkan gambar soal
        questionImage.sprite = currentQuestion.questionImage;

        // Acak urutan pilihan agar jawaban benar tidak selalu di posisi sama
        int[] shuffledIndices = GetShuffledIndices(4);
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int originalIndex = shuffledIndices[i];
            TextMeshProUGUI btnText = answerButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            btnText.text = currentQuestion.choices[originalIndex];

            // Simpan index asli di button untuk dicek saat dijawab
            answerButtons[i].GetComponent<AnswerButtonData>().originalIndex = originalIndex;

            // Reset warna tombol
            SetButtonColor(answerButtons[i], normalColor);
            answerButtons[i].interactable = true;
        }
    }

    private void OnAnswerSelected(int buttonIndex)
    {
        // Ambil index jawaban asli dari button yang ditekan
        int selectedOriginalIndex = answerButtons[buttonIndex].GetComponent<AnswerButtonData>().originalIndex;
        bool isCorrect = (selectedOriginalIndex == currentQuestion.correctAnswerIndex);

        if (isCorrect)
        {
            currentScore += 20;
            SetButtonColor(answerButtons[buttonIndex], correctColor);
            PlaySFX(correctSFX);
        }
        else
        {
            currentScore -= 10;
            SetButtonColor(answerButtons[buttonIndex], wrongColor);
            PlaySFX(wrongSFX);

            // Tunjukkan jawaban yang benar
            HighlightCorrectButton();
        }

        UpdateScoreUI();

        // Nonaktifkan semua tombol sementara
        SetAllButtonsInteractable(false);

        // Jeda sebentar lalu lanjut soal berikutnya
        StartCoroutine(NextQuestionDelay(0.6f));
    }

    private void HighlightCorrectButton()
    {
        foreach (Button btn in answerButtons)
        {
            int idx = btn.GetComponent<AnswerButtonData>().originalIndex;
            if (idx == currentQuestion.correctAnswerIndex)
            {
                SetButtonColor(btn, correctColor);
                break;
            }
        }
    }

    private IEnumerator NextQuestionDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (isGameRunning)
        {
            SetAllButtonsInteractable(true);
            LoadNextQuestion();
        }
    }

    // ─────────────────────────────────────────
    // UI HELPERS
    // ─────────────────────────────────────────

    private void UpdateScoreUI()
    {
        scoreText.text = currentScore.ToString();
    }

    private void UpdateTimerUI()
    {
        int seconds = Mathf.CeilToInt(timeRemaining);
        timerText.text = seconds.ToString();
    }

    private void PlaySFX(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }

    private void SetButtonColor(Button btn, Color color)
    {
        ColorBlock cb = btn.colors;
        cb.normalColor      = color;
        cb.highlightedColor = color * 1.1f;
        cb.pressedColor     = color * 0.9f;
        btn.colors = cb;
    }

    private void SetAllButtonsInteractable(bool state)
    {
        foreach (Button btn in answerButtons)
            btn.interactable = state;
    }

    // ─────────────────────────────────────────
    // RANDOMIZER
    // ─────────────────────────────────────────

    private void ShufflePool()
    {
        for (int i = questionPool.Count - 1; i > 0; i--)
        {
            int rand = Random.Range(0, i + 1);
            QuestionData temp   = questionPool[i];
            questionPool[i]     = questionPool[rand];
            questionPool[rand]  = temp;
        }
    }

    private int[] GetShuffledIndices(int count)
    {
        int[] indices = new int[count];
        for (int i = 0; i < count; i++) indices[i] = i;

        for (int i = count - 1; i > 0; i--)
        {
            int rand    = Random.Range(0, i + 1);
            int temp    = indices[i];
            indices[i]  = indices[rand];
            indices[rand] = temp;
        }
        return indices;
    }
}