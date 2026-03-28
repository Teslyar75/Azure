# Задание (07.03.2026): скрипт + Azure OpenAI — переказ і 3 запитання

**Концепції та як це працює:** [HOW_IT_WORKS.md](HOW_IT_WORKS.md)

## Умова

Написати **скрипт**, який:

1. Отримує від користувача **текст** (з консолі).
2. Надсилає його в **Azure OpenAI** (модель / deployment обираєте **самостійно** у порталі).
3. Модель повертає **короткий переказ** та **3 запитання** до тексту.
4. Результат виводиться **у консоль**.

У прикладі наведено **Python** (`samples/summarize_azure_openai.py`). Можна зробити аналог на PowerShell / C# — логіка та вимоги ті самі.

---

## Передумови в Azure

1. Ресурс **Azure OpenAI** (або проєкт у **Azure AI Foundry** з deployment чат-моделі).
2. У розділі **Model deployments** створіть deployment (наприклад **gpt-4o-mini**, **gpt-4o**, **gpt-35-turbo** — залежить від квоти та регіону).
3. Запишіть:
   - **Endpoint** (наприклад `https://your-resource.openai.azure.com/`)
   - **Key** (ключ API)
   - **Ім’я deployment** (як у порталі — воно передається як «модель» у виклику API).

**API version** для REST/SDK періодично оновлюється; у скрипті за замовчуванням використано актуальну для Azure OpenAI стабільну версію (див. `summarize_azure_openai.py`). При помилці 400 про `api-version` — підставте версію з [документації](https://learn.microsoft.com/azure/ai-services/openai/reference) для вашого регіону.

---

## Налаштування прикладу (Python)

```bash
cd samples
python -m venv .venv
.venv\Scripts\activate          # Windows
# source .venv/bin/activate     # Linux / macOS

pip install -r requirements.txt
```

Скопіюйте `.env.example` → `.env` і заповніть змінні **або** задайте їх у системі.

Запуск:

```bash
python summarize_azure_openai.py
```

Введіть текст кількома рядками; **порожній рядок** завершує ввід. Далі у консолі з’являться переказ і три питання.

---

## Змінні середовища

| Змінна | Опис |
|--------|------|
| `AZURE_OPENAI_ENDPOINT` | URL кінцевої точки (зазвичай закінчується на `.openai.azure.com`) |
| `AZURE_OPENAI_API_KEY` | Ключ 1 або 2 з порталу |
| `AZURE_OPENAI_DEPLOYMENT` | Ім’я deployment (наприклад `gpt-4o-mini`) |
| `AZURE_OPENAI_API_VERSION` | Необов’язково; значення за замовчуванням у скрипті |

Не публікуйте ключі в репозиторії.

---

## Що здати

- Текст скрипта (або посилання на репозиторій).
- Скріншот консолі з прикладом вводу та виводу (за вимогою викладача).

---

## Після здачі

Вимкніть або видаліть непотрібні ресурси Azure OpenAI / resource group, щоб не витрачати квоту та гроші.

---

## Структура

```
06-azure-openai-summary-2026-03-07/
  INSTRUCTIONS.md
  artifacts/
  samples/
    summarize_azure_openai.py
    requirements.txt
    .env.example
```
