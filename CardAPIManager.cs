using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class CardAPIManager : MonoBehaviour
{
    public static CardAPIManager Instance;
    
    private const string API_URL = "https://cdn.mindoland.com/api/cards";
    private const string TOKEN = "f3d9a1b4c5e6f7890ab12cd34ef56ab78cd90ef12ab34cd56ef78ab90cd12ef34ab56cd78ef90ab12cd34ef56ab78cd90ef12ab34cd56ef78ab90cd12ef34ab56cd78ef90";

    private List<CardData> allCards = new List<CardData>();
    public List<CardData> AllCards => allCards;

    public event System.Action<bool, string> OnCardsLoaded;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoadCardsFromAPI()
    {
        StartCoroutine(LoadCardsRoutine());
    }

    private IEnumerator LoadCardsRoutine()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(API_URL))
        {
            request.SetRequestHeader("token", TOKEN);
            
            Debug.Log("Kartlar API'den yükleniyor...");
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string jsonResponse = request.downloadHandler.text;
                Debug.Log($"API Yanıtı Alındı. Uzunluk: {jsonResponse.Length} karakter");
                ProcessCardData(jsonResponse);
            }
            else
            {
                string errorMsg = $"API Hatası: {request.error} (Code: {request.responseCode})";
                Debug.LogError(errorMsg);
                OnCardsLoaded?.Invoke(false, errorMsg);
            }
        }
    }

    private void ProcessCardData(string jsonData)
    {
        try
        {
            // JSON bir dizi olarak geliyor: [ {...}, {...} ]
            // JsonUtility dizileri direkt desteklemez, bu yüzden wrapper kullanıyoruz
            string wrappedJson = "{\"cards\":" + jsonData + "}";
            CardListWrapper wrapper = JsonUtility.FromJson<CardListWrapper>(wrappedJson);
            
            if (wrapper.cards != null && wrapper.cards.Length > 0)
            {
                allCards.Clear();
                allCards.AddRange(wrapper.cards);
                
                Debug.Log($" {allCards.Count} kart başarıyla yüklendi!");
                OnCardsLoaded?.Invoke(true, $"{allCards.Count} kart yüklendi");
                
                // İlk kartı debug et
                if (allCards.Count > 0)
                {
                    CardData firstCard = allCards[0];
                    Debug.Log($"İlk Kart: {firstCard.word} -> {firstCard.target_word}, Resim: {firstCard.card_image_tr}");
                }
            }
            else
            {
                string errorMsg = "Kartlar yüklenemedi: wrapper.cards null veya boş";
                Debug.LogError(errorMsg);
                OnCardsLoaded?.Invoke(false, errorMsg);
            }
        }
        catch (System.Exception e)
        {
            string errorMsg = $"JSON Parse Hatası: {e.Message}";
            Debug.LogError(errorMsg);
            OnCardsLoaded?.Invoke(false, errorMsg);
        }
    }
}

// JSON dizisini sarmalamak için wrapper sınıfı
[System.Serializable]
public class CardListWrapper
{
    public CardData[] cards;
}