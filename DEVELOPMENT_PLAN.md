# 📱 Dzenmoney macOS App — Development Plan

> Последнее обновление: 2026-05-29

---

## 🎯 Цель

macOS-приложение для просмотра финансов из **Дзен-мани** с:
- Авторизацией через OAuth 2.0
- Упрощённым отображением транзакций по категориям
- Красивым и быстрым UI в стиле macOS
- Встроенным AI-чатом (ChatGPT) для анализа трат

---

## 🛠 Технологический стек

| Компонент        | Технология                              |
|------------------|-----------------------------------------|
| UI Framework     | **Avalonia UI** — нативный desktop      |
| Язык             | C# 13 / .NET 8                          |
| Паттерн          | MVVM + DI (CommunityToolkit.Mvvm)       |
| Графики          | LiveChartsCore                          |
| AI               | OpenAI NuGet (GPT-4o)                   |
| Хранение токенов | macOS Keychain                          |
| HTTP             | HttpClient + System.Text.Json           |

---

## 📐 Архитектура проекта

```
dzenmoney.sln
├── dzenmoney/               ← Avalonia UI (главный проект)
│   ├── Views/
│   │   ├── MainWindow.axaml
│   │   ├── LoginView.axaml
│   │   ├── DashboardView.axaml
│   │   ├── TransactionsView.axaml
│   │   └── ChatView.axaml
│   ├── ViewModels/
│   │   ├── MainViewModel.cs
│   │   ├── LoginViewModel.cs
│   │   ├── DashboardViewModel.cs
│   │   ├── TransactionsViewModel.cs
│   │   └── ChatViewModel.cs
│   └── App.axaml
│
└── dzenmoney.Core/          ← Бизнес-логика (отдельный проект)
    ├── Services/
    │   ├── AuthService.cs         (OAuth 2.0 flow)
    │   ├── ZenMoneyApiClient.cs   (REST API клиент)
    │   ├── TransactionClassifier.cs (категоризация)
    │   └── AiChatService.cs       (OpenAI интеграция)
    └── Models/
        ├── Transaction.cs
        ├── Account.cs
        └── Category.cs
```

---

## 🔐 OAuth 2.0 — Авторизация ZenMoney

### Выбранный подход: Localhost listener

1. Приложение запускает мини HTTP-сервер на `http://localhost:8765/callback`
2. Открывает браузер с URL авторизации ZenMoney
3. Пользователь входит → ZenMoney перенаправляет на `http://localhost:8765/callback?code=...`
4. Приложение перехватывает `code`, обменивает на `access_token`
5. Токен сохраняется в macOS Keychain

### Что нужно для регистрации в API
- Зайти на [developer.zenmoney.com](https://developer.zenmoney.com)
- В поле **Redirect URI** указать: `http://localhost:8765/callback`
- Получить: `client_id`, `client_secret`

---

## 📋 Этапы разработки

### Этап 1 — Инфраструктура ✅
- [x] Создать `DzenMoney.App` (Avalonia UI 12, net8.0)
- [x] Создать `DzenMoney.Core` (бизнес-логика, модели, сервисы)
- [x] Добавить `DzenMoney.Tests` (xUnit)
- [x] Настроить DI через App.axaml.cs
- [x] Настроить ViewLocator (ViewModel → View автоматически)

### ✅ Этап 2 — Моковые данные и классификатор
- [x] `MockZenMoneyService` — реалистичные русские транзакции
- [x] `TransactionClassifier` — маппинг по ключевым словам (сортировка по длине → нет ложных совпадений)
- [x] Вычисляемые свойства `DisplayAmount`, `AmountColorHex` на `Transaction`

### ✅ Этап 3 — Загрузка файлов (CSV)
- [x] `IReportImportService` — интерфейс импорта
- [x] `ZenMoneyCsvImportService` — парсер CSV-экспорта Дзен-мани

### ✅ Этап 4 — Unit-тесты (ОБЯЗАТЕЛЬНО для всего функционала)
- [x] `TransactionClassifierTests` — 14 тестов классификатора
- [x] `MockZenMoneyServiceTests` — 9 тестов мок-сервиса
- [x] `CsvImportServiceTests` — 4 теста CSV-импорта
- [x] `TransactionTests` — 4 теста модели Transaction
- **Правило:** каждый новый сервис/логика → тесты перед или сразу после

### ✅ Этап 5 — Полный UI (Avalonia)
- [x] `MainWindow` — боковая панель + навигация
- [x] `DashboardView` — сводка, счета, категории, последние операции
- [x] `TransactionsView` — список с поиском и фильтром по категории
- [x] `ChatView` — AI-чат с историей сообщений
- [x] `SettingsView` — OpenAI API Key + заглушка для ZenMoney API

### Этап 6 — Импорт файлов в UI 🔲
- [ ] Кнопка «Загрузить CSV» в TransactionsView / SettingsView
- [ ] `ImportViewModel` — выбор файла через StorageProvider
- [ ] Отображение импортированных данных на дашборде
- [ ] Поддержка XML-экспорта Дзен-мани (добавить `ZenMoneyXmlImportService`)

### Этап 7 — Реальный ZenMoney API 🔲
- [ ] OAuth 2.0 flow (localhost listener на :8765)
- [ ] `ZenMoneyApiClient` — `/v5/diff` endpoint
- [ ] Сохранение токена в macOS Keychain
- [ ] Refresh token при истечении (TTL неизвестен — уточнить)
- [ ] Тесты для API-клиента (с мок-HTTP)

### Этап 8 — ChatGPT интеграция 🔲
- [ ] `AiChatService` реализован ✅ — нужен реальный API Key для тестирования
- [ ] Экран настроек: ввод и сохранение ключа ✅
- [ ] E2E smoke-тест диалога с GPT

### Этап 9 — Полировка и релиз 🔲
- [ ] Анимации fade-in при загрузке данных
- [ ] Иконка приложения
- [ ] Сборка `.dmg` через `dotnet publish`
- [ ] Light/Dark mode проверка

---

## 🎨 UI/UX Концепция

- Стиль macOS Sonoma: белые/серые карточки, скругления 12px, системный шрифт
- Боковая панель (sidebar): 📊 Dashboard / 💳 Транзакции / 🤖 AI-чат / ⚙️ Настройки
- Цветовая схема по категориям трат (пастельные тона)
- Fade-in анимации при загрузке данных
- Auto light/dark mode через `RequestedThemeVariant`

---

## 📦 NuGet-пакеты

```xml
<!-- UI -->
<PackageReference Include="Avalonia" Version="11.*" />
<PackageReference Include="Avalonia.Desktop" Version="11.*" />
<PackageReference Include="CommunityToolkit.Mvvm" Version="8.*" />
<PackageReference Include="LiveChartsCore.SkiaSharpView.Avalonia" Version="2.*" />

<!-- Core -->
<PackageReference Include="OpenAI" Version="2.*" />
<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="8.*" />
<PackageReference Include="Microsoft.Extensions.Http" Version="8.*" />
```

---

## 🔗 Полезные ссылки

- [ZenMoney API Docs](https://github.com/zenmoney/ZenPlugins/wiki/ZenMoney-API)
- [ZenMoney Developer Portal](https://developer.zenmoney.com)
- [Avalonia UI Docs](https://docs.avaloniaui.net)
- [OpenAI .NET SDK](https://github.com/openai/openai-dotnet)
- [LiveChartsCore](https://livecharts.dev)

