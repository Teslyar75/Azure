# Задание (28.02.2026): Azure Cognitive Services — анализ изображения (Vision)

**Концепції та як це працює:** [HOW_IT_WORKS.md](HOW_IT_WORKS.md)

У формулюванні згадуються також **текст** і **мова**; у цьому здаваному мінімумі реалізовано **аналіз зображення** (опис + теги), як у пункті «Аналіз зображення (Vision)». Розширення до Speech / Language — за бажанням окремо.

## Що зробити

1. Створити ресурс **Azure AI** з можливістю **Computer Vision / Image Analysis** (у порталі: *Azure AI services* або *Computer vision*).
2. Запустити приклад **`samples/VisionImageApp`**: завантаження файлу → виклик REST **Image Analysis** → вивід **опису (caption)** і **тегів**.
3. Здати **скріншоти**: робота програми + **фрагменти коду** (наприклад, сервіс виклику API та сторінка з формою).

---

## Створення ресурсу в Azure

1. [Azure Portal](https://portal.azure.com) → **Create a resource** → пошук **Azure AI services** або **Computer vision**.
2. Створіть ресурс (тип **Multi-service** або **Computer Vision** — залежить від регіону та доступних SKU).
3. **Region** — оберіть регіон, де доступний Vision (наприклад *West Europe*, *East US*).
4. **Pricing tier** — для навчання достатньо **Free F0** (якщо доступний) або найнижчий платний.
5. Після створення: **Keys and Endpoint**:
   - **Endpoint** — наприклад `https://your-name.cognitiveservices.azure.com`
   - **KEY 1** — ключ підписки

Скопіюйте endpoint **без** зайвого слеша в кінці або з ним — у прикладі кінцевий слеш обрізається.

---

## Налаштування прикладу

```bash
cd samples/VisionImageApp
```

Відредагуйте **`appsettings.json`**:

```json
"AzureVision": {
  "Endpoint": "https://ВАШ_РЕСУРС.cognitiveservices.azure.com",
  "Key": "ВАШ_КЛЮЧ",
  "ApiVersion": "2024-02-01"
}
```

Якщо API повертає помилку версії, спробуйте **`2023-10-01`** у полі `ApiVersion`.

Запуск:

```bash
dotnet run
```

Відкрийте браузер за адресою з консолі, завантажте JPG/PNG — перевірте опис і теги.

**Безпека:** не комітьте ключ у публічний репозиторій; для локальної роботи використовуйте **User Secrets** або змінні середовища.

```bash
dotnet user-secrets init
dotnet user-secrets set "AzureVision:Key" "ВАШ_КЛЮЧ"
```

---

## Як працює код

- Клас **`VisionAnalysisService`** (`Services/VisionAnalysisService.cs`) відправляє **POST** на шлях  
  `/computervision/imageanalysis:analyze`  
  з параметрами `features=caption,tags`, тіло — **байти зображення**, заголовок **`Ocp-Apim-Subscription-Key`**.
- Сторінка **`Pages/Index`** — форма `multipart/form-data`, вивід результату.

Якщо структура JSON у вашому регіоні/версії трохи відрізняється, можна тимчасово залогувати `json` у сервісі та підлаштувати парсер.

---

## Що прикріпити до звіту

| Скріншот | Зміст |
|----------|--------|
| Програма | Сторінка після успішного аналізу (опис + теги). |
| Код | `VisionAnalysisService.cs` та `Index.cshtml` / `Index.cshtml.cs` (або весь релевантний фрагмент). |

---

## Після здачі

Видаліть ресурс або всю **resource group**, щоб не нараховувалась плата:

```bash
az group delete --name ИМЯ_ГРУППЫ --yes --no-wait
```

---

## Структура папки

```
05-azure-vision-2026-02-28/
  INSTRUCTIONS.md
  artifacts/
  samples/VisionImageApp/
```
