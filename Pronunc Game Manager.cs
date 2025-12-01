using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class PronuncGameManager : MonoBehaviour
{
    [Header("MODE SETTINGS")]
    // ✅ BU TİK İŞARETLİYSE: Kendi başına bir oyun gibi davranır (Level 1, Level 2 vs.)
    // ❌ İŞARETSİZSE: QuizManager'ın emrine girer, sadece çağrılınca çalışır.
    public bool isStandalone = true;

    [Header("Game Configuration")]
    public List<LevelSO> allLevels; // Standalone ise burayı kullanır
    public VoiceChecker voiceChecker;
    public AudioSource audioSource;

    [Header("UI Elements")]
    public GameObject mainUIPanel;   // Tüm UI'ı açıp kapatmak için (Panel içine al hepsini)
    public Image displayImage;
    public TextMeshProUGUI sentenceText;
    public TextMeshProUGUI userSpokenText;
    public Image feedbackOverlay;
    public Button recordButton;
    public Button replayButton;

    [Header("Runtime Status")]
    [SerializeField] private int currentLevelIndex = 0;
    [SerializeField] private int currentWordIndex = 0;

    private bool isBusy = false;

    // Quiz Modu için özel değişkenler
    private string externalTargetSentence;
    private Action<bool> externalCallback;

    void Start()
    {
        if (feedbackOverlay != null)
            feedbackOverlay.color = new Color(0, 0, 0, 0);

        userSpokenText.text = "...";

        if (isStandalone)
        {
            // Eskisi gibi normal başla
            if (mainUIPanel) mainUIPanel.SetActive(true);
            LoadCurrentWord();
        }
        else
        {
            // Quiz modundaysak bekle, UI'ı gizle
            if (mainUIPanel) mainUIPanel.SetActive(false);
        }
    }

    // --- QUIZ MANAGER TARAFINDAN ÇAĞRILACAK FONKSİYON ---
    public void StartQuizSession(string sentence, Action<bool> onComplete)
    {
        // Modu geçici olarak Quiz moduna al
        isStandalone = false;
        externalTargetSentence = sentence;
        externalCallback = onComplete;

        // UI'ı aç ve ayarla
        if (mainUIPanel) mainUIPanel.SetActive(true);
        if (displayImage) displayImage.gameObject.SetActive(false); // Quizde resim yok
        if (sentenceText) sentenceText.gameObject.SetActive(true);

        sentenceText.text = sentence;
        userSpokenText.text = "Listen & Speak";

        // TTS'i başlat
        PlayCurrentWordAudio();
    }
    // -----------------------------------------------------

    public void StartVoiceRecording()
    {
        if (isBusy) return;

        // Standalone ise listeden, Quiz ise dışarıdan gelen cümleyi al
        string targetText = "";

        if (isStandalone)
        {
            if (allLevels.Count == 0) return;
            targetText = allLevels[currentLevelIndex].words[currentWordIndex].wordText;
        }
        else
        {
            targetText = externalTargetSentence;
        }

        isBusy = true;
        UpdateButtonStates(false);
        userSpokenText.text = "🎤 Listening...";

        voiceChecker.CheckWord(targetText, OnProcessComplete);
    }

    public void PlayCurrentWordAudio()
    {
        if (isBusy) return;

        string textToRead = "";

        if (isStandalone)
        {
            textToRead = allLevels[currentLevelIndex].words[currentWordIndex].wordText;
        }
        else
        {
            textToRead = externalTargetSentence;
        }

        StartCoroutine(PlayTTS(textToRead));
    }

    private void OnProcessComplete(bool isCorrect, string spokenText)
    {
        userSpokenText.text = $"You said: \"{spokenText}\"";

        if (isCorrect)
        {
            StartCoroutine(HandleCorrectAnswer());
        }
        else
        {
            StartCoroutine(HandleWrongAnswer());
        }
    }

    private IEnumerator HandleCorrectAnswer()
    {
        yield return FlashEffect(Color.green);
        yield return new WaitForSeconds(1.0f);

        isBusy = false;

        if (isStandalone)
        {
            // Normal oyun akışı: Sonraki kelimeye geç
            ProceedToNextWord();
        }
        else
        {
            // Quiz Modu: QuizManager'a haber ver ve kendini kapat
            if (mainUIPanel) mainUIPanel.SetActive(false);
            externalCallback?.Invoke(true);
        }
    }

    private IEnumerator HandleWrongAnswer()
    {
        yield return FlashEffect(Color.red);
        isBusy = false;
        UpdateButtonStates(true);
        // Quiz modundaysak da tekrar denesin, callback göndermiyoruz.
    }

    // ... (TTS, FlashEffect, UpdateButtonStates ve ProceedToNextWord aynı kalacak) ...
    // Sadece ProceedToNextWord'ün içine "if (!isStandalone) return;" ekleyebilirsin ama gerek yok,
    // çünkü Quiz modunda burası çağrılmıyor.

    private IEnumerator PlayTTS(string text)
    {
        isBusy = true;
        UpdateButtonStates(false);
        string encodedText = UnityWebRequest.EscapeURL(text);
        string url = $"https://translate.google.com/translate_tts?ie=UTF-8&q={encodedText}&tl=en&client=tw-ob";
        using (UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(url, AudioType.MPEG))
        {
            yield return request.SendWebRequest();
            if (request.result == UnityWebRequest.Result.Success)
            {
                AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
                if (clip != null && audioSource != null)
                {
                    audioSource.clip = clip;
                    audioSource.Play();
                    yield return new WaitForSeconds(clip.length + 0.2f);
                }
            }
        }
        isBusy = false;
        UpdateButtonStates(true);
    }

    private IEnumerator FlashEffect(Color flashColor)
    {
        if (feedbackOverlay == null) yield break;
        flashColor.a = 0.4f;
        feedbackOverlay.color = flashColor;
        yield return new WaitForSeconds(0.5f);
        feedbackOverlay.color = new Color(0, 0, 0, 0);
    }

    private void ProceedToNextWord()
    {
        currentWordIndex++;
        LevelSO activeLevel = allLevels[currentLevelIndex];
        if (currentWordIndex >= activeLevel.words.Count)
        {
            currentLevelIndex++;
            currentWordIndex = 0;
            if (currentLevelIndex >= allLevels.Count) return;
        }
        LoadCurrentWord();
    }

    private void LoadCurrentWord()
    {
        isBusy = false;
        UpdateButtonStates(true);
        LevelSO level = allLevels[currentLevelIndex];
        WordSO word = level.words[currentWordIndex];

        // Resim mi Yazı mı kontrolü (Basitçe)
        if (displayImage) displayImage.gameObject.SetActive(word.wordImage != null);
        if (sentenceText) sentenceText.gameObject.SetActive(word.wordImage == null);

        if (word.wordImage != null) displayImage.sprite = word.wordImage;
        if (word.wordImage == null) sentenceText.text = word.wordText;

        PlayCurrentWordAudio();
    }

    private void UpdateButtonStates(bool interactable)
    {
        if (recordButton) recordButton.interactable = interactable;
        if (replayButton) replayButton.interactable = interactable;
    }
}
