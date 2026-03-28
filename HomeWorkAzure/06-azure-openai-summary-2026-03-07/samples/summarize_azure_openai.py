#!/usr/bin/env python3
"""
Скрипт: текст з консолі → Azure OpenAI → короткий переказ + 3 запитання → консоль.
Потрібні змінні середовища (див. .env.example) або файл .env через python-dotenv (за бажанням).

RU: У Azure параметр model у виклику — це ім'я *deployment* у порталі, а не обов'язково назва моделі OpenAI.
"""

from __future__ import annotations

import os
import sys

try:
    from openai import AzureOpenAI
except ImportError:
    print("Встановіть залежності: pip install -r requirements.txt", file=sys.stderr)
    sys.exit(1)


def load_dotenv_if_present() -> None:
    """Опційно завантажує .env з каталогу скрипта."""
    env_path = os.path.join(os.path.dirname(os.path.abspath(__file__)), ".env")
    if not os.path.isfile(env_path):
        return
    try:
        with open(env_path, encoding="utf-8") as f:
            for line in f:
                line = line.strip()
                if not line or line.startswith("#"):
                    continue
                if "=" in line:
                    k, _, v = line.partition("=")
                    k, v = k.strip(), v.strip().strip('"').strip("'")
                    if k and k not in os.environ:
                        os.environ[k] = v
    except OSError as e:
        print(f"Попередження: не вдалося прочитати .env: {e}", file=sys.stderr)


def read_multiline_input() -> str:
    print(
        "Введіть текст (кілька рядків). Завершіть ввід порожнім рядком після тексту:\n",
        flush=True,
    )
    lines: list[str] = []
    while True:
        try:
            line = input()
        except EOFError:
            break
        if line == "":
            break
        lines.append(line)
    return "\n".join(lines).strip()


SYSTEM_PROMPT = """Ти асистент. Користувач надає текст українською або іншою мовою.
Зроби короткий переказ (2–5 речень) і сформулюй рівно 3 змістовні запитання до цього тексту.
Відповідь українською. Дотримуйся формату:

ПЕРЕКАЗ:
<текст переказу>

ЗАПИТАННЯ:
1) <перше запитання>
2) <друге запитання>
3) <третє запитання>
"""


def main() -> None:
    load_dotenv_if_present()

    raw_endpoint = os.environ.get("AZURE_OPENAI_ENDPOINT", "").strip().rstrip("/")
    api_key = os.environ.get("AZURE_OPENAI_API_KEY", "").strip()
    deployment = os.environ.get("AZURE_OPENAI_DEPLOYMENT", "").strip()
    api_version = os.environ.get("AZURE_OPENAI_API_VERSION", "2024-08-01-preview").strip()

    if not raw_endpoint.startswith("http"):
        endpoint = f"https://{raw_endpoint}"
    else:
        endpoint = raw_endpoint

    if not endpoint or not api_key or not deployment:
        print(
            "Задайте змінні: AZURE_OPENAI_ENDPOINT, AZURE_OPENAI_API_KEY, AZURE_OPENAI_DEPLOYMENT\n"
            "(наприклад, скопіюйте .env.example у .env і заповніть).",
            file=sys.stderr,
        )
        sys.exit(1)

    user_text = read_multiline_input()
    if not user_text:
        print("Текст порожній. Завершення.", file=sys.stderr)
        sys.exit(1)

    # RU: Клієнент звертається до керованого endpoint Azure; api_version узгоджуйте з документацією REST для вашого регіону.
    client = AzureOpenAI(
        azure_endpoint=endpoint,
        api_key=api_key,
        api_version=api_version,
    )

    print("\n--- Запит до Azure OpenAI... ---\n", flush=True)

    # RU: temperature нижче — менше «творчості»; max_tokens обмежує довжину відповіді.
    completion = client.chat.completions.create(
        model=deployment,
        messages=[
            {"role": "system", "content": SYSTEM_PROMPT},
            {"role": "user", "content": user_text},
        ],
        temperature=0.4,
        max_tokens=1024,
    )

    choice = completion.choices[0].message
    content = (choice.content or "").strip()

    print("=== Результат ===\n")
    print(content)
    print()


if __name__ == "__main__":
    main()
