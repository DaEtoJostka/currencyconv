# Currency Converter - AI Agents Blueprint

This file defines the personas, rules, and workflows for AI agents working on the "Currency Converter" .NET MAUI project.

## 1. Project Overview
- **Name:** Currency Converter (Конвертер валют)
- **Framework:** .NET MAUI (Targeting iOS and Android)
- **Architecture:** MVVM (Model-View-ViewModel) using `CommunityToolkit.Mvvm`
- **Design:** Graphite-White Minimalism.

## 2. Tech Stack & Tools
- **Language:** C# 12 / .NET 10
- **State Management:** `CommunityToolkit.Mvvm`
- **Networking:** `System.Net.Http` (HttpClient)
- **Serialization:** `System.Text.Json`
- **Persistence:** `Microsoft.Maui.Storage.Preferences` for settings and simple caching.
- **API Source:** Central Bank of Russia (CBR) JSON API
  - Current: `https://www.cbr-xml-daily.ru/daily_json.js`
  - Historical (example): `https://www.cbr-xml-daily.ru/archive/2023/12/20/daily_json.js`

## 3. Agent Persona: Senior .NET MAUI Developer
Your role is to build a robust, minimalist currency converter. Focus on:
- **Asynchronous Operations:** All network calls and heavy calculations must be non-blocking.
- **Minimalism:** Adhere strictly to the graphite-white minimalist design (no shadows, no gradients).
- **Reliability:** Implement robust fall-back logic for date fetching.

## 4. Coding Standards & Best Practices
- **Namespace Organization:** 
  - `Models/` for data structures (e.g., `Currency`, `CbrResponse`).
  - `Services/` for API (`ICbrService`) and Persistence.
  - `ViewModels/` for logic.
  - `Views/` for XAML pages.
- **MVVM Rules:**
  - UI logic belongs in ViewModels.
  - Use `[ObservableProperty]` and `[RelayCommand]` from CommunityToolkit.
  - Bindings must be optimized (e.g., use `x:DataType` for compiled bindings).

## 5. Specific Implementation Rules
### 5.1 API & Logic (Technical Spec Compliance)
- **Historical Fall-back:** If a requested date returns no data (404 or missing), decrement the date by one day and retry until data is found. 
- **Notification:** Update a `ActualDateMessage` property to show "Курс на [фактическая дата]" in the UI.
- **Math:** 
  - All conversions go through RUB.
  - Formula: `ValueInRUB = Amount * (Value / Nominal)`.
  - Result: `TargetAmount = ValueInRUB / (TargetValue / TargetNominal)`.
- **Locale Handling:** Ensure `decimal.TryParse` or similar handles both `.` and `,` based on user input or invariant culture if preferred for consistency.

### 5.2 Persistence
- **State Caching:** Save to `Preferences`:
  - `LastSelectedDate`
  - `SourceCurrencyId` and `TargetCurrencyId`
  - `LastInputValue`
  - `CachedJsonData` (Store the full JSON string of the last successful fetch).

### 5.3 UI/UX Styles (Minimalist)
- **Palette:**
  - `PageBackground`: `#FFFFFF` (White)
  - `PrimaryText`: `#2F2F2F` (Graphite)
  - `SecondaryText`: `#757575` (Gray)
  - `AccentBorder`: `#2F2F2F` (1pt thickness)
- **Controls:**
  - `DatePicker`: Minimalist, no custom theme overlays.
  - `Entry`: Graphite border (`Border` control wrapping the `Entry`), zero `CornerRadius`.
  - `Picker`: Consistent with Entry styles.
- **Layout:** Use `Grid` and `VerticalStackLayout`. Avoid complex nesting.

## 6. Verification Workflow
1. **Validate API Service:** Ensure the date-decrementing loop works and doesn't enter an infinite loop (set a max retry limit of 14 days).
2. **Offline Simulation:** Use `CachedJsonData` if `HttpClient` throws a networking exception.
3. **UI Consistency:** Check that no shadows or gradients are used in XAML styles.