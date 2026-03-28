# Как это работает: Azure OpenAI и чат-завершения

## Что такое Azure OpenAI

**Azure OpenAI Service** предоставляет модели семейства GPT (и др.) **внутри вашей подписки Azure**: данные обрабатываются в соответствии с регионом и соглашениями Microsoft. Доступ к модели идёт не напрямую к «OpenAI.com», а через **endpoint** вида  
`https://<ресурс>.openai.azure.com/`  
и **deployment** — именованное развёртывание выбранной модели в вашем ресурсе.

## Chat Completions

Скрипт использует API **chat completions**:

- **`system`** — инструкция модели (формат ответа: переказ + три питання).  
- **`user`** — текст пользователя.  
- Параметр **`model`** в Azure — это **имя deployment**, а не обязательно «gpt-4» как у OpenAI API.

Вызов через официальную библиотеку **`openai`** с классом **`AzureOpenAI`**: подставляются endpoint, ключ и `api-version`.

## Переменные окружения

- **`AZURE_OPENAI_ENDPOINT`** — URL без ошибок (со схемой `https://`).  
- **`AZURE_OPENAI_API_KEY`** — ключ из портала.  
- **`AZURE_OPENAI_DEPLOYMENT`** — имя deployment в Azure.

Скрипт опционально читает **`.env`** из папки (простой парсер), чтобы не экспортировать переменные вручную при каждом запуске.

## Почему температура и max_tokens

- **`temperature`** — случайность; для фактического пересказу берут низкое значение (напр. 0.3–0.5).  
- **`max_tokens`** — ограничение длины ответа.

Дальше: [`INSTRUCTIONS.md`](INSTRUCTIONS.md), скрипт [`samples/summarize_azure_openai.py`](samples/summarize_azure_openai.py).
