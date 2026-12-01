using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class InstallTracker : MonoBehaviour
{
    [Header("Настройки трекинга")]
    public string trackingEndpointUrl = "https://example.com/api/install";

    private void Start()
    {
        // 1. Проверяем и генерируем UUID, если его нет
        string uuid = PlayerPrefs.GetString("fb_device_install_uuid", "");
        if (string.IsNullOrEmpty(uuid))
        {
            uuid = Guid.NewGuid().ToString("N");
            PlayerPrefs.SetString("fb_device_install_uuid", uuid);
            PlayerPrefs.Save();
            Debug.Log($"[InstallTracker] Generated new UUID: {uuid}");
        }

        // 2. Проверяем, не отправляли ли уже
        if (PlayerPrefs.GetInt("fb_install_reported", 0) == 1)
        {
            return;
        }

        // 3. Защита от пустого или тестового URL
        if (string.IsNullOrEmpty(trackingEndpointUrl) || 
            trackingEndpointUrl.IndexOf("example.com", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            // Тихо выходим без ошибок в консоль
            return;
        }

        // 4. Отправляем POST-запрос
        StartCoroutine(SendInstallReport(uuid));
    }

    private IEnumerator SendInstallReport(string uuid)
    {
        string platform = Application.platform.ToString();
        string version = Application.version;

        // Формируем JSON вручную, чтобы не тянуть зависимости
        string jsonPayload = $"{{\"uuid\":\"{uuid}\",\"platform\":\"{platform}\",\"version\":\"{version}\"}}";

        using (UnityWebRequest request = new UnityWebRequest(trackingEndpointUrl, "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonPayload);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                // Успешно отправлено — ставим флаг, чтобы больше не спамить
                PlayerPrefs.SetInt("fb_install_reported", 1);
                PlayerPrefs.Save();
                Debug.Log("[InstallTracker] Install report sent successfully.");
            }
            else
            {
                // Ошибку логируем, но флаг не ставим (попробуем в следующий раз при запуске)
                Debug.LogWarning($"[InstallTracker] Failed to send report: {request.error}");
            }
        }
    }
}