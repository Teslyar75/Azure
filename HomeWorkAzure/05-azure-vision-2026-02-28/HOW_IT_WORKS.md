# Как это работает: Azure AI Vision (анализ изображения)

## Что такое Image Analysis

**Azure AI Vision** (ранее Computer Vision) умеет по изображению строить **подпись (caption)** — текстовое описание сцены — и извлекать **теги** (объекты, действия, атрибуты) с оценкой уверенности.

Доступ возможен через **REST API** или SDK. В примере используется **REST**: универсально и наглядно в учебных целях.

## Запрос к API

1. **Endpoint** ресурса Cognitive Services, например:  
   `https://<имя>.cognitiveservices.azure.com`
2. Путь анализа:  
   `/computervision/imageanalysis:analyze`
3. Параметры запроса: **`api-version`**, **`features=caption,tags`** — какие возможности включить.
4. Заголовок **`Ocp-Apim-Subscription-Key`** — ключ подписки.
5. Тело запроса — **сырые байты** изображения, `Content-Type: application/octet-stream`.

Ответ — JSON с полями вроде **`captionResult`** (текст, confidence) и **`tagsResult.values`** (массив тегов).

## Как устроено приложение

**`VisionAnalysisService`** отправляет `HttpRequestMessage` с потоком файла, парсит JSON через **`JsonDocument`** и заполняет модель для отображения.

**Страница Index** — форма с `enctype="multipart/form-data"` для загрузки файла; после POST показываются caption и список тегов.

## Безопасность

Ключ храните в конфигурации или секретах, не коммитьте в git. Публичная демонстрация изображений в облаке должна учитывать политику данных.

Дальше: [`INSTRUCTIONS.md`](INSTRUCTIONS.md), код в [`samples/VisionImageApp/`](samples/VisionImageApp/).
