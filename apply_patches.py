#!/usr/bin/env python3
"""
apply_patches.py — заменяет существующие методы в .cs по патчам.

Использование:
    python apply_patches.py [--dry-run] patches/ file1.cs [file2.cs ...]

Имя патча: <TargetWithoutExt>__<MethodSig>.txt
Пример:     WeaponScriptNEW__Start.txt

Поведение:
  - метод не найден  → предупреждение, пропуск
  - найдено 2+ методов → предупреждение (вероятно дубликат), пропуск
  - патч валиден и метод найден 1 раз → замена + .bak
"""

import sys
import shutil
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from cs_parser import (
    normalize_ws,
    find_matches,
    extract_signature_from_patch,
    validate_patch,
)


def apply_patch(target_path: Path, patch_path: Path, dry_run: bool) -> bool:
    if not target_path.exists():
        print(f"  [!] нет файла: {target_path}")
        return False
    if not patch_path.exists():
        print(f"  [!] нет патча: {patch_path}")
        return False

    target_lines = target_path.read_text(encoding="utf-8").splitlines()
    patch_text = patch_path.read_text(encoding="utf-8")

    ok, err = validate_patch(patch_text)
    if not ok:
        print(f"  [!] {patch_path.name}: {err}")
        return False

    sig = extract_signature_from_patch(patch_text)
    if not sig:
        print(f"  [!] {patch_path.name}: не удалось извлечь сигнатуру")
        return False

    matches = find_matches(target_lines, sig)

    if not matches:
        print(f"  [!] {target_path.name}: метод не найден «{sig}»")
        return False
    if len(matches) > 1:
        print(f"  [!] {target_path.name}: найдено {len(matches)} вхождений «{sig}» — пропуск (похоже на дубликат)")
        for s, e in matches:
            print(f"        строки {s + 1}..{e + 1 if e else '?'}")
        return False

    start, end = matches[0]
    if end is None:
        print(f"  [!] {target_path.name}: не найдена закрывающая }} для «{sig}»")
        return False

    if dry_run:
        print(f"  [dry] {target_path.name}: заменил бы «{sig}» (строки {start + 1}..{end + 1})")
        return True

    backup = target_path.with_suffix(target_path.suffix + ".bak")
    if not backup.exists():
        shutil.copy2(target_path, backup)
        print(f"  → бэкап: {backup.name}")

    new_lines = target_lines[:start] + patch_text.splitlines() + target_lines[end + 1:]
    new_text = "\n".join(new_lines)
    if target_path.read_text(encoding="utf-8").endswith("\n"):
        new_text += "\n"
    target_path.write_text(new_text, encoding="utf-8")

    print(f"  ✓ {target_path.name}: заменён «{sig}» (строки {start + 1}..{end + 1})")
    return True


def main():
    args = sys.argv[1:]
    dry_run = False
    if "--dry-run" in args:
        dry_run = True
        args.remove("--dry-run")

    if len(args) < 2:
        print("Использование: python apply_patches.py [--dry-run] patches/ file1.cs [file2.cs ...]")
        sys.exit(1)

    patches_dir = Path(args[0])
    targets = [Path(a) for a in args[1:]]

    if not patches_dir.is_dir():
        print(f"Ошибка: {patches_dir} — не папка")
        sys.exit(1)

    by_target: dict = {}
    for pf in sorted(patches_dir.glob("*.txt")):
        name = pf.stem
        if "__" not in name:
            print(f"[!] пропуск (нет __ в имени): {pf.name}")
            continue
        target_base, _ = name.split("__", 1)
        for tf in targets:
            if tf.stem == target_base:
                by_target.setdefault(str(tf), []).append(pf)
                break
        else:
            print(f"[!] патч {pf.name} не соответствует ни одному целевому файлу")

    total_ok = total_fail = 0
    for tf in targets:
        patches = by_target.get(str(tf), [])
        if not patches:
            print(f"\n=== {tf.name} — патчей нет ===")
            continue
        print(f"\n=== {tf.name} ({len(patches)} патч(ей)) ===")
        for pf in patches:
            if apply_patch(tf, pf, dry_run):
                total_ok += 1
            else:
                total_fail += 1

    print(f"\nИтого: успешно {total_ok}, провалов {total_fail}")
    if total_fail:
        sys.exit(1)


if __name__ == "__main__":
    main()