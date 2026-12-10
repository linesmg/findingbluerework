#!/usr/bin/env python3
"""
cs_parser.py — минимальный парсер C# для поиска границ методов.

Корректно обрабатывает:
  - вложенные { } (методы, if, for, while, try/catch, лямбды)
  - строковые литералы "..." с escape-последовательностями
  - символьные литералы '...'
  - // комментарии
  - /* ... */ блочные комментарии

Ключевой фикс (по сравнению с первой версией):
  - find_matches больше не находит одно и то же вхождение дважды
    из-за перекрытия окон поиска
  - _scan_block_end начинает скан с правильной строки и НЕ путается,
    если на строке старта стоит } от предыдущего метода
"""

import re


def normalize_ws(s: str) -> str:
    """Схлопывает любые пробелы/табы/переносы в один пробел."""
    return re.sub(r"\s+", " ", s).strip()


def strip_line_comment(line: str) -> str:
    """Удаляет // комментарий из строки (с учётом // внутри строк)."""
    i = 0
    in_str = False
    in_chr = False
    while i < len(line):
        c = line[i]
        if in_str:
            if c == "\\":
                i += 2
                continue
            if c == '"':
                in_str = False
        elif in_chr:
            if c == "\\":
                i += 2
                continue
            if c == "'":
                in_chr = False
        else:
            if c == '"':
                in_str = True
            elif c == "'":
                in_chr = True
            elif c == "/" and i + 1 < len(line) and line[i + 1] == "/":
                return line[:i]
        i += 1
    return line


def _scan_block_end(lines: list, start: int):
    """
    Идёт от строки start вниз. Ищет ПЕРВУЮ { и её парную }.
    Если на строке start нет { — идёт дальше, пока не найдёт.
    Возвращает индекс строки с парной }, или None.

    ВАЖНО: } до первой { игнорируются (это может быть } предыдущего метода,
    если сигнатура начинается сразу после него).
    """
    depth = 0
    in_block_comment = False
    seen_open = False

    for j in range(start, len(lines)):
        line = lines[j]
        k = 0
        while k < len(line):
            # блочный комментарий
            if not in_block_comment:
                if line[k:k + 2] == "/*":
                    in_block_comment = True
                    k += 2
                    continue
            else:
                if line[k:k + 2] == "*/":
                    in_block_comment = False
                    k += 2
                    continue
                k += 1
                continue

            # строковый литерал
            if line[k] == '"':
                k += 1
                while k < len(line):
                    if line[k] == "\\":
                        k += 2
                        continue
                    if line[k] == '"':
                        break
                    k += 1
                k += 1
                continue

            # символьный литерал
            if line[k] == "'":
                k += 1
                while k < len(line):
                    if line[k] == "\\":
                        k += 2
                        continue
                    if line[k] == "'":
                        break
                    k += 1
                k += 1
                continue

            # line comment
            if line[k:k + 2] == "//":
                break

            if line[k] == "{":
                depth += 1
                seen_open = True
            elif line[k] == "}":
                # Закрывающая } до открывающей — это чужая }, игнорируем.
                if not seen_open:
                    k += 1
                    continue
                depth -= 1
                if depth == 0:
                    return j
            k += 1

    return None


def find_matches(lines: list, signature: str, window: int = 4) -> list:
    """
    Ищет все вхождения сигнатуры.

    Логика:
      - сигнатура должна присутствовать ЦЕЛИКОМ в одной строке i
        (для наших файлов сигнатуры не многострочные)
      - если сигнатура многострочная, склеиваем окно из window строк,
        но стартовая строка i должна содержать первое слово сигнатуры
      - после нахождения прыгаем на end+1, чтобы не найти то же вхождение снова
    """
    sig_norm = normalize_ws(signature)
    if not sig_norm:
        return []

    sig_first = sig_norm.split()[0] if sig_norm.split() else ""
    matches = []

    i = 0
    while i < len(lines):
        line_norm = normalize_ws(lines[i])

        # 1) быстрый путь: сигнатура целиком в одной строке
        if sig_norm in line_norm:
            end = _scan_block_end(lines, i)
            matches.append((i, end))
            i = (end + 1) if end is not None else (i + 1)
            continue

        # 2) медленный путь: сигнатура может быть разбита на несколько строк,
        #    но только если первое слово есть на строке i и это НЕ строка с }
        if sig_first and sig_first in lines[i] and "}" not in lines[i]:
            chunk = normalize_ws(" ".join(lines[i:i + window]))
            if sig_norm in chunk:
                end = _scan_block_end(lines, i)
                matches.append((i, end))
                i = (end + 1) if end is not None else (i + 1)
                continue

        i += 1

    return matches


def extract_signature_from_patch(patch_text: str) -> str:
    """
    Берёт первую непустую не-комментарийную строку патча,
    отрезает всё после {
    """
    for line in patch_text.splitlines():
        s = line.strip()
        if not s or s.startswith("//"):
            continue
        sig = s.split("{")[0].strip()
        return sig
    return ""


def validate_patch(patch_text: str) -> tuple:
    """
    Проверяет патч. Возвращает (ok: bool, error_msg: str).
    """
    if not patch_text.strip():
        return False, "патч пустой"
    if "_0024" in patch_text:
        return False, "в патче есть '_0024...' — похоже, скопирован не тот фрагмент"

    depth = 0
    in_str = False
    in_chr = False
    for line in patch_text.splitlines():
        i = 0
        while i < len(line):
            c = line[i]
            if in_str:
                if c == "\\":
                    i += 2
                    continue
                if c == '"':
                    in_str = False
            elif in_chr:
                if c == "\\":
                    i += 2
                    continue
                if c == "'":
                    in_chr = False
            else:
                if c == '"':
                    in_str = True
                elif c == "'":
                    in_chr = True
                elif line[i:i + 2] == "//":
                    break
                elif c == "{":
                    depth += 1
                elif c == "}":
                    depth -= 1
            i += 1

    if depth != 0:
        return False, f"дисбаланс скобок в патче (depth={depth})"
    return True, ""


def find_class_body(lines: list) -> tuple:
    """
    Находит тело класса верхнего уровня (первый { ... } после class/struct).
    Возвращает (open_line_idx, close_line_idx) или (None, None).
    """
    for i, line in enumerate(lines):
        if re.search(r"\b(class|struct)\s+\w+", line):
            for j in range(i, min(i + 5, len(lines))):
                if "{" in lines[j]:
                    end = _scan_block_end(lines, j)
                    if end is not None:
                        return j, end
            break
    return None, None