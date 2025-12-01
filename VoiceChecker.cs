using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class VoiceChecker : MonoBehaviour
{
    // API URL 
    public string apiUrl = "http://localhost:3000/check-voice";

    // Callback action to return the result to GameManager
    public void CheckWord(string targetWord, Action<bool, string> onResultReceived)
    {
        StartCoroutine(RecordAndSend(targetWord, onResultReceived));
    }


    private IEnumerator RecordAndSend(string targetWord, Action<bool, string> callback)
    {
        // 1. Start Recording
        var clip = Microphone.Start(null, false, 5, 44100);
        Debug.Log($"Recording started for word: '{targetWord}'...");

        yield return new WaitForSeconds(5);

        Microphone.End(null);
        Debug.Log("Recording finished. Sending to server...");

        // 2. Convert to WAV
        byte[] wavBytes;
        WavUtility.FromAudioClip(clip, out wavBytes);

        // 3. Prepare Form
        WWWForm form = new WWWForm();
        form.AddField("text", targetWord); // "text" key matches Node.js req.body.text
        form.AddBinaryData("file", wavBytes, "audio.wav", "audio/wav");

        // 4. Send Request
        using (UnityWebRequest www = UnityWebRequest.Post(apiUrl, form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("API Error: " + www.error);
                callback(false, "Error");
            }
            else
            {
                var response = JsonUtility.FromJson<VoiceResponse>(www.downloadHandler.text);

                callback(response.success, response.recognizedText);
            }
        }
    }
}

// JSON Response Wrapper
[System.Serializable]
public class VoiceResponse
{
    public bool success;        // Did the words match?
    public string recognizedText; // Text returned by Whisper
}