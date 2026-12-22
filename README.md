# Запис на консультації

Навчальний Web API на ASP.NET Core (.NET 10), EF Core і SQLite. Лабораторні роботи №13-15, варіант 3.

**Виконавець:** Степаненко Андрій Єгорович, група 401 дТК (індивідуально)

## Функціональність

- створення консультації, перегляд списку та однієї консультації;
- запис студента: без повторів і понад місткість не можна;
- закриття запису.

Модель даних, правила та опис маршрутів: [docs/project-plan.md](docs/project-plan.md).

## Структура

| Папка | Вміст |
|---|---|
| `src/MiniProject.Domain` | Предметна модель і бізнес-правила, без залежностей |
| `src/MiniProject.Api` | Маршрути, DTO, прикладний сервіс, `DbContext`, міграції |
| `tests/MiniProject.Tests` | Тести предметної логіки (xUnit) |

## Запуск

Потрібні [.NET SDK 10](https://dotnet.microsoft.com/download) та інструмент `dotnet-ef`:

```bash
dotnet tool install --global dotnet-ef --version "10.*"
```

З кореня репозиторію:

```bash
dotnet restore
dotnet ef database update --project src/MiniProject.Api
dotnet run --project src/MiniProject.Api
```

API доступний на `http://localhost:5080`. Дані зберігаються у `src/MiniProject.Api/consultations.db`; файл не потрапляє до Git.

## Тести

```bash
dotnet test
```

## Приклади запитів

Створити консультацію (201):

```bash
curl -i http://localhost:5080/consultations \
  -H "Content-Type: application/json" \
  -d '{"subject":"Бази даних","teacher":"Коваленко О. П.","startsAt":"2027-06-15T14:00:00+03:00","capacity":2}'
```

Далі підставте `id` з відповіді:

```bash
ID=...

# записати студента: 201, повторний такий самий запит: 409
curl -i http://localhost:5080/consultations/$ID/bookings \
  -H "Content-Type: application/json" \
  -d '{"studentNumber":"AB-101","studentName":"Іваненко Іван"}'

# переглянути: 200
curl -i http://localhost:5080/consultations/$ID

# закрити запис: 200, удруге: 409
curl -i -X POST http://localhost:5080/consultations/$ID/close

# список відкритих: 200
curl -i "http://localhost:5080/consultations?status=open"
```

Помилки повертаються у форматі ProblemDetails:

| Код | Коли |
|---|---|
| 400 | порожнє поле, місткість поза межами 1-100, час у минулому, некоректний JSON |
| 404 | консультації з таким `id` немає |
| 409 | повторний запис, немає місць, запис закрито, консультація вже почалася |

## Обмеження v1.0.0

- немає авторизації, скасування запису та редагування консультації;
- повторний запис при одночасних запитах відсікає унікальний індекс, але місткість перевіряється лише в коді: два різні студенти, що одночасно беруть останнє місце, теоретично можуть записатися обидва.
