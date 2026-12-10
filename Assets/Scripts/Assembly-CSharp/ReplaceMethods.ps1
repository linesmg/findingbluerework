# Скрипт для замены методов в C# файлах
param(
    [string]$FilePath = "WeaponScriptNEW.cs"
)

function Replace-Method {
    param(
        [string]$Content,
        [string]$MethodName,
        [string]$NewMethod
    )
    
    # Ищем начало метода
    $pattern = "(?s)(private|public|protected|internal)\s+[\w<>\[\],\s]+\s+$MethodName\s*\([^)]*\)\s*\{"
    $match = [regex]::Match($Content, $pattern)
    
    if (-not $match.Success) {
        Write-Host "Метод $MethodName не найден в $FilePath" -ForegroundColor Red
        return $Content
    }
    
    $startIndex = $match.Index
    $braceCount = 0
    $endIndex = $startIndex
    
    # Ищем конец метода, считая скобки
    for ($i = $match.Index; $i -lt $Content.Length; $i++) {
        if ($Content[$i] -eq '{') {
            $braceCount++
        }
        elseif ($Content[$i] -eq '}') {
            $braceCount--
            if ($braceCount -eq 0) {
                $endIndex = $i
                break
            }
        }
    }
    
    # Заменяем метод
    $before = $Content.Substring(0, $startIndex)
    $after = $Content.Substring($endIndex + 1)
    
    return $before + $NewMethod + $after
}

# Загружаем файл
$content = Get-Content -Path $FilePath -Raw -Encoding UTF8

# Заменяем fireOneBullet
$newFireOneBullet = @'
public virtual IEnumerator fireOneBullet()
{
    if (nextFireTime > Time.time || draw) { 
        if (item != null && item.a1 <= 0 && !NoLimits) StartCoroutine(OutOfAmmo()); 
        yield break; 
    }
    float spreadMultiplier = GetSpreadMultiplier();
    Camera cam = GetMainCamera();
    Vector3 forward = cam != null ? cam.transform.forward : transform.forward;
    Vector3 direction = transform.TransformDirection(new Vector3(
        UnityEngine.Random.Range(-0.01f, 0.01f) * triggerTime * spreadMultiplier, 
        UnityEngine.Random.Range(-0.01f, 0.01f) * triggerTime * spreadMultiplier, 1f));
    
    Vector3 position = cam != null ? cam.transform.position : transform.position; 
    
    Vector3 contact = Vector3.zero; 
    Quaternion rotation = Quaternion.identity; 
    bool enemyHit = false; 
    RaycastHit hit;

    if (Physics.Raycast(position, direction, out hit, range, layerMask.value))
    {
        contact = hit.point + hit.normal * 0.015f; 
        rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
        if (hit.rigidbody != null && hit.transform.tag != "Player") 
            hit.rigidbody.AddForceAtPosition(force * direction, hit.point);
        string tag = hit.transform.tag; 
        GameObject decal = null;
        if (tag == "Untagged") decal = untagged; 
        else if (tag == "Concrete") decal = Concrete; 
        else if (tag == "Wood") decal = Wood; 
        else if (tag == "Metal" || tag == "Vehicle") decal = Metal; 
        else if (tag == "Dirt") decal = Dirt;
        if (decal != null) { 
            GameObject hole = UnityEngine.Object.Instantiate(decal, contact, rotation); 
            if (hit.collider != null) hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver); 
            hole.transform.parent = hit.transform; 
        }
        else if (tag == "canBeUsed") { 
            if (hit.collider != null) hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver); 
        }
        else if (tag == "Enemy") { 
            if (hit.collider != null) hit.collider.SendMessageUpwards("ApplyDamage", damage, SendMessageOptions.DontRequireReceiver); 
            enemyHit = true; 
        }
    }
    SpawnTracer(direction, hit);
    if (enemyHit) { 
        yield return new WaitForSeconds(0.01f); 
        if (Blood != null) UnityEngine.Object.Instantiate(Blood, contact, rotation); 
        RaycastHit hit2; 
        if (Physics.Raycast(position, direction, out hit2, range, layerMask.value) && hit2.rigidbody != null) 
            hit2.rigidbody.AddForceAtPosition(force * direction, hit2.point); 
    }
    if (SoundOn) PlayAudioClip(soundFire, transform.position, 0.7f);
    m_LastFrameShot = Time.frameCount; 
    PlayWeaponAnimation("Fire", true); 
    KickBack();
    if (item != null && !NoLimits) { 
        item.a1 = Mathf.Max(0, item.a1 - 1); 
        bulletsLeft = item.a1; 
    }
}
'@

$content = Replace-Method -Content $content -MethodName "fireOneBullet" -NewMethod $newFireOneBullet

# Заменяем SpawnTracer
$newSpawnTracer = @'
private void SpawnTracer(Vector3 direction, RaycastHit hit)
{
    Camera cam = GetMainCamera();
    if (cam == null || weaponCam == null) return;
    
    Transform muzzle = transform.Find("muzzle_flash");
    if (muzzle == null) muzzle = transform.Find("muzzleFlash");
    if (muzzle == null) {
        foreach(Transform t in GetComponentsInChildren<Transform>(true)) {
            if (t.name == "muzzle_flash" || t.name == "muzzleFlash") { muzzle = t; break; }
        }
    }

    Vector3 start = cam.transform.position;
    if (muzzle != null) {
        Vector3 screenPos = weaponCam.WorldToScreenPoint(muzzle.position);
        screenPos.z = 0.7f;
        start = cam.ScreenToWorldPoint(screenPos);
    }
    
    Vector3 end = hit.collider != null ? hit.point : start + direction * 60f;
    
    GameObject lineObj = new GameObject("Tracer");
    LineRenderer lr = lineObj.AddComponent<LineRenderer>();
    lr.material = new Material(Shader.Find("Sprites/Default"));
    lr.startColor = new Color(1f, 0.94f, 0.72f, 0.22f); 
    lr.endColor = new Color(1f, 0.94f, 0.72f, 0.22f);
    lr.startWidth = 0.012f; 
    lr.endWidth = 0.004f; 
    lr.positionCount = 2;
    lr.SetPosition(0, start); 
    lr.SetPosition(1, end);
    UnityEngine.Object.Destroy(lineObj, 0.055f);
}
'@

$content = Replace-Method -Content $content -MethodName "SpawnTracer" -NewMethod $newSpawnTracer

# Заменяем GetSpreadMultiplier
$newGetSpreadMultiplier = @'
private float GetSpreadMultiplier() { 
    if (aiming) return 0.5f;
    Rigidbody rb = player != null ? player.GetComponent<Rigidbody>() : null; 
    if (rb != null) { 
        if (Mathf.Abs(rb.velocity.y) > 0.5f) return 2.8f;
        if (rb.velocity.magnitude > 1f) return 1.7f;
    } 
    return 1f;
}
'@

$content = Replace-Method -Content $content -MethodName "GetSpreadMultiplier" -NewMethod $newGetSpreadMultiplier

# Сохраняем файл
Set-Content -Path $FilePath -Value $content -Encoding UTF8
Write-Host "Файл $FilePath успешно обновлён" -ForegroundColor Green