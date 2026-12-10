using UnityEngine;

public class TracerRunner : MonoBehaviour
{
    private LineRenderer lr;
    private Vector3 startPos;
    private Vector3 dir;
    private float totalDistance;
    private float tracerSpeed;
    private float tracerLength;
    private float fadeTime;
    
    private float spawnTime;
    private float travelTime;

    private Color headColor = new Color(1f, 0.94f, 0.72f, 1f);
    private Color tailColor = new Color(1f, 0.94f, 0.72f, 0.85f);

    private static Material cachedTracerMaterial;
    private static Material GetTracerMaterial()
    {
        if (cachedTracerMaterial == null)
        {
            Shader s = Shader.Find("Sprites/Default");
            if (s == null) s = Shader.Find("Unlit/Color");
            cachedTracerMaterial = new Material(s);
        }
        return cachedTracerMaterial;
    }

        public static TracerRunner Spawn(Vector3 start, Vector3 end, float tracerLength = 2f, float tracerSpeed = 220f, float fadeTime = 0.06f)
    {
        float dist = Vector3.Distance(start, end);
        if (dist < 0.01f) return null;

        GameObject go = new GameObject("BulletTracer");
        go.transform.SetParent(null); // ОТВЯЗЫВАЕМ ОТ ОРУЖИЯ! Теперь при свапе не зависнет.
        
        TracerRunner runner = go.AddComponent<TracerRunner>();
        runner.Init(start, end, tracerLength, tracerSpeed, fadeTime);
        return runner;
    }

    private void Init(Vector3 start, Vector3 end, float length, float speed, float fade)
    {
        startPos = start;
        tracerLength = length;
        tracerSpeed = speed;
        fadeTime = fade;
        
        dir = (end - start).normalized;
        totalDistance = Vector3.Distance(start, end);
        travelTime = totalDistance / tracerSpeed;
        
        // Используем реальное время, чтобы трассер летел даже при Time.timeScale = 0
        spawnTime = Time.realtimeSinceStartup;

        lr = gameObject.AddComponent<LineRenderer>();
        lr.material = GetTracerMaterial();
        lr.startColor = headColor;
        lr.endColor = tailColor;
        lr.startWidth = 0.015f;
        lr.endWidth = 0.005f;
        lr.positionCount = 2;
        lr.useWorldSpace = true;
        
        UpdateLine(0f);
    }

    private void Update()
    {
        float elapsed = Time.realtimeSinceStartup - spawnTime;

        // Страховка: если что-то пошло не так и прошло больше 5 секунд — удаляем
        if (elapsed > 5f || elapsed >= travelTime + fadeTime)
        {
            Destroy(gameObject);
            return;
        }

        if (elapsed >= travelTime)
        {
            float fadeElapsed = elapsed - travelTime;
            float a = 1f - Mathf.Clamp01(fadeElapsed / fadeTime);
            lr.startColor = new Color(headColor.r, headColor.g, headColor.b, headColor.a * a);
            lr.endColor = new Color(tailColor.r, tailColor.g, tailColor.b, tailColor.a * a);
            
            lr.SetPosition(0, startPos + dir * Mathf.Max(0, totalDistance - tracerLength));
            lr.SetPosition(1, startPos + dir * totalDistance);
        }
        else
        {
            UpdateLine(elapsed);
        }
    }

    private void UpdateLine(float elapsed)
    {
        float currentDistance = elapsed * tracerSpeed;
        float headDist = Mathf.Min(currentDistance, totalDistance);
        float tailDist = Mathf.Max(0, headDist - tracerLength);

        lr.SetPosition(0, startPos + dir * tailDist);
        lr.SetPosition(1, startPos + dir * headDist);
    }
}