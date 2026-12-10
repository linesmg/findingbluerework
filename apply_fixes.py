#!/usr/bin/env python3
"""
apply_fixes.py — точечные замены фрагментов кода (не методов целиком).

Использование:
    python apply_fixes.py [--dry-run]

Что делает:
  1. WeaponScriptNEW.cs — Update(): mainCam -> GetMainCamera() для FOV прицела
  2. WeaponManager.cs   — SelectWeapon(): добавляет реальный слой мешей в CullingMask Weapon Camera

Делает .bak перед правкой. Идемпотентен: если фрагмент уже заменён — пропустит.
"""

import sys
import shutil
from pathlib import Path

NEW_UPDATE_FOV = """        Camera cam = GetMainCamera();
        if (wantAim)
        {
            if (!aiming) { aiming = true; curVect = aimPosition - transform.localPosition; }
            if (cam != null) cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFov, Time.deltaTime * 12f);
        }
        else
        {
            if (aiming) { aiming = false; curVect = hipPosition - transform.localPosition; }
            if (cam != null) cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, 60f, Time.deltaTime * 12f);
        }"""

OLD_UPDATE_FOV = """        if (wantAim)
        {
            if (!aiming) { aiming = true; curVect = aimPosition - transform.localPosition; }
            if (mainCam != null) mainCam.fieldOfView = Mathf.Lerp(mainCam.fieldOfView, targetFov, Time.deltaTime * 12f);
        }
        else
        {
            if (aiming) { aiming = false; curVect = hipPosition - transform.localPosition; }
            if (mainCam != null) mainCam.fieldOfView = Mathf.Lerp(mainCam.fieldOfView, 60f, Time.deltaTime * 12f);
        }"""

NEW_CULLING_MASK = """        GameObject wCamObj = GameObject.Find("Weapon Camera");
        Camera wCam = wCamObj != null ? wCamObj.GetComponent<Camera>() : null;
        if (wCam != null)
        {
            foreach (Renderer r in weaponsInUse[i].GetComponentsInChildren<Renderer>(true))
            {
                if (r != null) wCam.cullingMask |= (1 << r.gameObject.layer);
            }
        }"""

# маркер, что новый код уже вставлен (для идемпотентности)
MARKER_UPDATE = "Camera cam = GetMainCamera();"
MARKER_CULLING = "wCam.cullingMask |= (1 << r.gameObject.layer);"


def replace_fragment(path: Path, old: str, new: str, marker: str, dry_run: bool) -> str:
    if not path.exists():
        return f"[!] нет файла: {path}"
    text = path.read_text(encoding="utf-8")

    if marker in text:
        return f"[=] {path.name}: уже применено — пропуск"

    if old not in text:
        return f"[!] {path.name}: фрагмент для замены не найден (возможно, уже другой). Проверь вручную."

    count = text.count(old)
    if count > 1:
        return f"[!] {path.name}: фрагмент встречается {count} раз — не уверен, какой менять. Пропуск."

    if dry_run:
        return f"[dry] {path.name}: заменил бы {len(old.splitlines())} строк"

    backup = path.with_suffix(path.suffix + ".bak")
    if not backup.exists():
        shutil.copy2(path, backup)
        print(f"  → бэкап: {backup.name}")

    text = text.replace(old, new, 1)
    path.write_text(text, encoding="utf-8")
    return f"  ✓ {path.name}: заменено"


def insert_culling_mask(path: Path, dry_run: bool) -> str:
    """Вставляет блок CullingMask в начало тела SelectWeapon(int i)."""
    if not path.exists():
        return f"[!] нет файла: {path}"
    text = path.read_text(encoding="utf-8")

    if MARKER_CULLING in text:
        return f"[=] {path.name}: уже применено — пропуск"

    # ищем signature SelectWeapon
    import re
    m = re.search(r"public virtual void SelectWeapon\(int i\)\s*\{", text)
    if not m:
        return f"[!] {path.name}: SelectWeapon(int i) не найден"

    # вставляем новый блок сразу после первой { в SelectWeapon
    insert_at = m.end()
    # пропускаем пробелы/переносы до первой непустой строки
    while insert_at < len(text) and text[insert_at] in " \t\r\n":
        insert_at += 1
    # вычислим отступ первой содержательной строки
    line_start = text.rfind("\n", 0, insert_at) + 1
    # проще: вставим с фиксированным отступом 8 пробелов (как в оригинале)
    indent = "        "
    block = NEW_CULLING_MASK + "\n\n"

    if dry_run:
        return f"[dry] {path.name}: вставил бы CullingMask-блок в SelectWeapon"

    backup = path.with_suffix(path.suffix + ".bak")
    if not backup.exists():
        shutil.copy2(path, backup)
        print(f"  → бэкап: {backup.name}")

    new_text = text[:insert_at] + block + text[insert_at:]
    path.write_text(new_text, encoding="utf-8")
    return f"  ✓ {path.name}: CullingMask-блок вставлен"


def main():
    dry_run = "--dry-run" in sys.argv

    root = Path(".")
    weapon_new = root / "Assets/Scripts/Assembly-CSharp/WeaponScriptNEW.cs"
    weapon_mgr = root / "Assets/Scripts/Assembly-CSharp/WeaponManager.cs"

    print("=== Fix 1: WeaponScriptNEW.Update() — FOV через GetMainCamera() ===")
    print(replace_fragment(weapon_new, OLD_UPDATE_FOV, NEW_UPDATE_FOV, MARKER_UPDATE, dry_run))

    print("\n=== Fix 2: WeaponManager.SelectWeapon() — реальный слой в CullingMask ===")
    print(insert_culling_mask(weapon_mgr, dry_run))

    print("\nГотово.")


if __name__ == "__main__":
    main()