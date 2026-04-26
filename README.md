# Практическая работа №7 Демидова Аполлинария 

## Тема

Отладка программы различными способами в Microsoft Visual Studio.

## Цель работы

Освоить встроенные средства отладки Visual Studio и применить их для поиска и исправления ошибок в консольных приложениях на C#.

## Состав решения

В решении подготовлены три консольных проекта:

- `Fibonacci`
- `Galaxies`
- `Letters`

## Выполнение задания

### 1. Fibonacci

Источник: [Use the Visual Studio debugger](https://learn.microsoft.com/ru-ru/training/modules/dotnet-debug-visual-studio/4-use-visual-studio-debugger)

В приложении выполняется вычисление числа Фибоначчи для значения `5`. Во время отладки было установлено, что ошибка находилась в условии цикла `for`, из-за чего программа возвращала неверный результат.

Исправление:

- условие цикла исправлено с неверной границы на `i <= n`.

После исправления программа выводит корректный результат:

- `5`

- <img width="897" height="178" alt="done1" src="https://github.com/user-attachments/assets/5aa884c6-2282-4139-b209-bf4f77f17e3a" />


Использованные средства отладки:

- точка останова внутри метода `Fibonacci`;
- пошаговое выполнение `Step Over`;
- просмотр значений переменных `n1`, `n2`, `sum` и `i`;
  
- <img width="916" height="227" alt="Locals" src="https://github.com/user-attachments/assets/b71c4b34-e282-44b8-9ab9-bd8f9a614a01" />

- окно `Locals`;
- подсказки `Data Tips`.

### 2. Galaxies

Источник: [Debugging C# code for absolute beginners](https://learn.microsoft.com/ru-ru/visualstudio/debugger/debugging-absolute-beginners?view=vs-2022&source=recommendations&tabs=csharp)

В этом примере в исходном коде было две ошибки.

Первая ошибка:

- свойство `GalaxyType` в классе `Galaxy` имело тип `object`, поэтому при обращении к `MyGType` нельзя было получить нужное значение типа галактики.

Исправление:

- тип свойства `GalaxyType` изменен с `object` на `GType`;
- в выводе в консоль используется `theGalaxy.GalaxyType.MyGType`.

Вторая ошибка:

- в `switch` для неправильной ветки использовался символ `'l'` вместо `'I'`, поэтому для `Small Magellanic Cloud` тип `Irregular` не определялся.

Исправление:

- символ ветки исправлен на `'I'`.

Использованные средства отладки:

- точка останова в методе `IterateThroughList`;

- <img width="1182" height="153" alt="ostanova" src="https://github.com/user-attachments/assets/d4884ca1-6696-47f9-8079-f4f2c8c11c5d" />

- точка останова в конструкторе `GType`;

- <img width="523" height="175" alt="ostanova1" src="https://github.com/user-attachments/assets/10485d2d-bd5c-4e70-b352-7a5641a785f0" />

- `Step Into`;
- `Step Over`;
- просмотр значения параметра `type`;
- повторный запуск после исправления.

- <img width="482" height="232" alt="done2" src="https://github.com/user-attachments/assets/850da1db-df59-46dd-8a65-6b6b186b80b9" />


### 3. Letters

Источник: [Tutorial: Learn to debug C# code by using Visual Studio](https://learn.microsoft.com/ru-ru/visualstudio/get-started/csharp/tutorial-debugger?toc=%2Fvisualstudio%2Fdebugger%2Ftoc.json&view=vs-2022#create-a-project)

В этом примере выполнялась отладка программы, в которой из массива символов `letters` постепенно формируется строка `name`, а затем вызывается метод `SendMessage`.

В ходе отладки были проанализированы:

- работа цикла `for`;
- изменение значения строки `name` на каждой итерации;
- заполнение массива `a`;
- вызов метода `SendMessage(name, a[i])`;
- порядок вывода сообщений в консоль.

Использованные средства отладки:

- точки останова;
  
- <img width="697" height="97" alt="ostanova2" src="https://github.com/user-attachments/assets/85646de4-5b4b-472e-a2e5-c04853a5c0c5" />

- `Step Over`;
- `Step Into`;
- `Step Out`;
- `Run to Click`;
- окна `Autos`, `Locals`, `Watch`;
- окно `Call Stack`.

- <img width="412" height="277" alt="done3" src="https://github.com/user-attachments/assets/50a6dfb3-cf5c-4322-abd0-05f8eda174a9" />


## Вывод

В ходе практической работы были применены основные средства отладки Microsoft Visual Studio: точки останова, пошаговое выполнение, просмотр значений переменных, анализ стека вызовов и повторный запуск приложения после внесения исправлений.
