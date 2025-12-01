using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ImageDownloader : MonoBehaviour
{
    public static ImageDownloader Instance;
    
    private Dictionary<string, Sprite> imageCache = new Dictionary<string, Sprite>();
    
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

    public void LoadImage(string url, System.Action<Sprite> onComplete)
    {
        if (string.IsNullOrEmpty(url))
        {
            onComplete?.Invoke(null);
            return;
        }

        // Cache'te varsa direkt dön
        if (imageCache.ContainsKey(url))
        {
            onComplete?.Invoke(imageCache[url]);
            return;
        }

        StartCoroutine(DownloadImageRoutine(url, onComplete));
    }

    private IEnumerator DownloadImageRoutine(string url, System.Action<Sprite> onComplete)
    {
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(url))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Texture2D texture = DownloadHandlerTexture.GetContent(request);
                Sprite sprite = Sprite.Create(texture, 
                    new Rect(0, 0, texture.width, texture.height), 
                    new Vector2(0.5f, 0.5f));
                
                // Cache'e ekle
                if (!imageCache.ContainsKey(url))
                    imageCache.Add(url, sprite);
                
                onComplete?.Invoke(sprite);
            }
            else
            {
                Debug.LogError($"Resim indirme hatası: {url} - {request.error}");
                onComplete?.Invoke(null);
            }
        }
    }

    public void ClearCache()
    {
        imageCache.Clear();
    }
}