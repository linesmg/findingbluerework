#!/usr/bin/env python3
"""
add_methods.py — добавляет НОВЫЕ методы в класс (не заменяет существующие).

Использование:
    python add_methods.py [--dry-run] <spec.json>
    python add_methods.py [--dry-run] <class_file.cs> <method_body.txt> [--before <anchor>]

Примеры:
    # Через spec-файл (удобно для нескольких методов сразу):
    python add_methods.py --dry-run add_spec.json

    # Через аргументы:
    python add_methods.py WeaponScriptNEW.cs patches/SetWeaponRenderersEnabled.txt --before "public virtual void Main()"

    # В конец класса (по умолчанию):
    python add_methods.py WeaponScriptNEW.cs method.txt

Поведение:
  - если метод с такой сигнатурой УЖЕ есть в файле → предупреждение, пропуск
  - иначе метод вставляется либо перед указанным anchor-методом, либо перед
    последней закрывающей } класса
  - делается .bak
"""

import sys
import json
import shutil
import re
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from cs_parser import (
    normalize_ws,
    find_matches,
    find_class_body,
    extract_signature_from_patch,
    validate_patch,
)


def method_exists(lines: list, sig: str) -> bool:
    return len(find_matches(lines, sig)) > 0


def insert_method(
    target_path: Path,
    method_text: str,
    anchor_sig: str = None,
    dry_run: bool = False,
) -> bool:
    if not target_path.exists():
        print(f"  [!] нет файла: {target_path}")
        return False

    ok, err = validate_patch(method_text)
    if not ok:
        print(f"  [!] {target_path.name}: {err}")
        return False

    sig = extract_signature_from_patch(method_text)
    if not sig:
        print(f"  [!] {target_path.name}: не удалось извлечь сигнатуру")
        return False

    lines = target_path.read_text(encoding="utf-8").splitlines()

    if method_exists(lines, sig):
        print(f"  [!] {target_path.name}: метод уже существует «{sig}» — пропуск")
        return False

    # определяем точку вставки
    if anchor_sig:
        anchor_matches = find_matches(lines, anchor_sig)
        if len(anchor_matches) != 1:
            print(f"  [!] {target_path.name}: anchor «{anchor_sig}» найден {len(anchor_matches)} раз — вставляю в конец класса")
            anchor_sig = None
        else:
            insert_at = anchor_matches[0][0]
    else:
        insert_at = None

    if insert_at is None:
        # вставляем перед последней } класса
        open_idx, close_idx = find_class_body(lines)
        if close_idx is None:
            print(f"  [!] {target_path.name}: не удалось найти тело класса")
            return False
        insert_at = close_idx

    if dry_run:
        where = f"перед «{anchor_sig}»" if anchor_sig else f"перед закрывающей }} класса (строка {insert_at + 1})"
        print(f"  [dry] {target_path.name}: вставил бы «{sig}» {where}")
        return True

    backup = target_path.with_suffix(target_path.suffix + ".bak")
    if not backup.exists():
        shutil.copy2(target_path, backup)
        print(f"  → бэкап: {backup.name}")

    # нормализуем перевод строк в патче
    method_lines = method_text.splitlines()

    # отступ вставляемого блока = отступ строки-точки-вставки (обычно 4 пробела)
    indent = ""
    if insert_at < len(lines):
        m = re.match(r"^(\s*)", lines[insert_at])
        indent = m.group(1) if m else ""

    # выравниваем базовый отступ метода: если он начинается с 4 пробелов,
    # а indent пустой (вставка в конец класса) — оставляем как есть
    new_block = method_lines + [""]  # пустая строка-разделитель
    new_lines = lines[:insert_at] + new_block + lines[insert_at:]

    target_path.write_text("\n".join(new_lines) + ("\n" if target_path.read_text(encoding="utf-8").endswith("\n") else ""),
                           encoding="utf-8")
    print(f"  ✓ {target_path.name}: добавлен «{sig}» (строка {insert_at + 1})")
    return True


def run_spec(spec_path: Path, dry_run: bool) -> tuple:
    """
    Spec-файл: JSON вида
    {
      "WeaponScriptNEW.cs": [
        { "file": "patches/WeaponScriptNEW__SetWeaponRenderersEnabled.txt",
          "before": "public virtual void Main()" },
        ...
      ]
    }
    Или проще: список операций:
    [
      { "target": "WeaponScriptNEW.cs",
        "method_file": "patches/WeaponScriptNEW__SetWeaponRenderersEnabled.txt",
        "before": "public virtual void Main()" },
      ...
    ]
    """
    data = json.loads(spec_path.read_text(encoding="utf-8"))
    ops = []
    if isinstance(data, list):
        ops = data
    elif isinstance(data, dict):
        for target, items in data.items():
            for item in items:
                ops.append({
                    "target": target,
                    "method_file": item["file"],
                    "before": item.get("before"),
                })
    else:
        print(f"Ошибка: непонятный формат spec-файла {spec_path}")
        return 0, 1

    ok = fail = 0
    for op in ops:
        target = Path(op["target"])
        method_file = Path(op["method_file"])
        before = op.get("before")
        print(f"\n=== {target.name} ← {method_file.name} ===")
        if not method_file.exists():
            print(f"  [!] нет файла метода: {method_file}")
            fail += 1
            continue
        method_text = method_file.read_text(encoding="utf-8")
        if insert_method(target, method_text, before, dry_run):
            ok += 1
        else:
            fail += 1
    return ok, fail


def main():
    args = sys.argv[1:]
    dry_run = False
    if "--dry-run" in args:
        dry_run = True
        args.remove("--dry-run")

    if not args:
        print(__doc__)
        sys.exit(1)

    # режим 1: spec-файл
    if len(args) == 1 and args[0].endswith(".json"):
        ok, fail = run_spec(Path(args[0]), dry_run)
        print(f"\nИтого: успешно {ok}, провалов {fail}")
        sys.exit(0 if fail == 0 else 1)

    # режим 2: <file.cs> <method.txt> [--before <sig>]
    if len(args) < 2:
        print("Использование: python add_methods.py [--dry-run] <file.cs> <method.txt> [--before <anchor>]")
        sys.exit(1)

    target = Path(args[0])
    method_file = Path(args[1])
    anchor = None
    if "--before" in args:
        idx = args.index("--before")
        if idx + 1 < len(args):
            anchor = " ".join(args[idx + 1:])

    if not method_file.exists():
        print(f"Ошибка: нет файла метода {method_file}")
        sys.exit(1)

    method_text = method_file.read_text(encoding="utf-8")
    print(f"=== {target.name} ← {method_file.name} ===")
    ok = insert_method(target, method_text, anchor, dry_run)
    sys.exit(0 if ok else 1)


if __name__ == "__main__":
    main()