# SearchDriver

**SearchDriver** — поиск пяти ближайших водителей к точке заказа.

В проекте реализованы три алгоритма поиска.

## Используемые технологии

- C#
- .NET 8
- NUnit - тестирование
- BenchmarkDotNet — измерение производительности

## Реализованные алгоритмы

### 1. Brute Force

### 2. Priority Queue

### 3. KD-Tree


## Пример работы программы


![Работа программы](Screenshots/SearchDriverConsole.png)

## Тестирование

Проверяются:
- Поиск пяти ближайших водителей.
- Совпадение результатов всех трёх алгоритмов.
- Работа, если водителей меньше пяти.
- Работа с пустым списком водителей.

Все 4 теста успешно пройдены.

![Результаты тестирования](Screenshots/SearchDriverTests.png)

## Производительность

Для сравнения используется BenchmarkDotNet.

![BenchmarkDotNet](Screenshots/SearchDriverBanchmarkRun.png)
![Результаты BenchmarkDotNet](Screenshots/SearchDriverBanchmark.png)
