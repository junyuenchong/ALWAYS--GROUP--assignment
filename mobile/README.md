# Mobile App

Flutter app for merchandisers — login, run surveys, view reports.

**Start backend first:** `cd backend && .\run-api.ps1`

Login: **`alice`** / **`password123`**

---

## Quick start

```powershell
cd mobile
flutter pub get
flutter run
```

| Key | Action |
|-----|--------|
| `r` | Hot reload |
| `R` | Hot restart |
| `q` | Quit |

---

## API URL

Default: `http://10.0.2.2:5000` (Android emulator → PC localhost)

| Device | Command |
|--------|---------|
| Android emulator | `flutter run` |
| Windows / iOS | `flutter run --dart-define=API_BASE_URL=http://127.0.0.1:5000` |
| Physical phone | `flutter run --dart-define=API_BASE_URL=http://<LAN_IP>:5000` |

Set in `lib/core/constants/api_constants.dart`.

---

## User flow

```
Splash → Login → Home → Survey List → Respondent form
  → Questionnaire → Review → Submit → Success
Home → Reports
```

Routes: `lib/app/router.dart`

---

## Project structure

```
mobile/lib/
├── main.dart              Entry point
├── app/                   Router, theme, logout helper
├── core/                  Dio, API client, storage, errors
├── features/
│   ├── auth/              Login
│   ├── dashboard/         Splash + home
│   ├── surveys/           Full survey flow
│   └── reports/           Report cards
└── shared/                Cursor list + pagination
```

---

## Riverpod (state)

Pages use **`ref.watch()`** to display data and **`ref.read()`** for actions (login, submit, load more).

| Provider | What it holds |
|----------|---------------|
| `authProvider` | Logged-in user |
| `surveyListProvider` | Survey list (paginated) |
| `surveyQuestionsProvider(id)` | Questions for one survey |
| `respondentFormProvider` | Respondent form fields |
| `answerSelectionProvider` | Selected answers (questionId → optionId) |
| `outletsProvider` | Outlet dropdown list |
| `reportSummaryProvider(id)` | Report data (loads when card expands) |

Lists use **cursor pagination** (page size 15) — scroll or pull to load more.

---

## Flutter commands

```powershell
flutter doctor              # Check setup
flutter devices             # List devices
flutter analyze             # Lint
flutter test                # Run tests
flutter clean && flutter pub get   # Fix build issues
flutter build apk --release # Release APK
```

First time (no platform folders): `flutter create .`

---

## Related

- [backend/README.md](../backend/README.md)
- [document/02-design.md](../document/02-design.md) — GUI wireframes
