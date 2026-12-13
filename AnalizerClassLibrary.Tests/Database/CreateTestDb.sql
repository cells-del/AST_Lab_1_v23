-- ============================================================
-- Лабораторна робота №1, варіант 23
-- Тестові дані для методів InsertSymbol та IsOperator
-- (бібліотека AnalaizerClassLibrary)
-- Скрипт можна запускати повторно: таблиці перестворюються.
-- Не-ASCII символи задані через NCHAR(код), щоб не залежати від кодування.
-- ============================================================
IF DB_ID(N'CalcTestsDb') IS NULL
    CREATE DATABASE CalcTestsDb;
GO

USE CalcTestsDb;
GO

IF OBJECT_ID(N'dbo.IsOperatorTestData', N'U') IS NOT NULL DROP TABLE dbo.IsOperatorTestData;
IF OBJECT_ID(N'dbo.InsertSymbolTestData', N'U') IS NOT NULL DROP TABLE dbo.InsertSymbolTestData;
GO

-- Дані для IsOperator(string s): Input -> Expected (BIT)
CREATE TABLE dbo.IsOperatorTestData
(
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    TestCase  NVARCHAR(100) NOT NULL,   -- опис тестового випадку
    Input     NVARCHAR(50)  NOT NULL,   -- вхідний рядок s
    Expected  BIT           NOT NULL    -- очікуваний результат
);
GO

-- Дані для InsertSymbol(string input, char symbol, int position)
CREATE TABLE dbo.InsertSymbolTestData
(
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    TestCase  NVARCHAR(100) NOT NULL,   -- опис тестового випадку
    Input     NVARCHAR(100) NOT NULL,   -- вхідний рядок input
    Symbol    NCHAR(1)      NOT NULL,   -- символ symbol
    Position  INT           NOT NULL,   -- позиція position
    Expected  NVARCHAR(100) NOT NULL    -- очікуваний результат
);
GO

INSERT INTO dbo.IsOperatorTestData (TestCase, Input, Expected) VALUES
    (N'Допустимий оператор: плюс', N'+', 1),
    (N'Допустимий оператор: мінус', N'-', 1),
    (N'Допустимий оператор: множення', N'*', 1),
    (N'Допустимий оператор: ділення', N'/', 1),
    (N'Допустимий оператор: залишок (mod)', N'%', 1),
    (N'Допустимий оператор: відкриваюча дужка', N'(', 1),
    (N'Допустимий оператор: закриваюча дужка', N')', 1),
    (N'Допустимий оператор: унарний мінус (m)', N'm', 1),
    (N'Допустимий оператор: унарний плюс (p)', N'p', 1),
    (N'Цифра 0', N'0', 0),
    (N'Цифра 1', N'1', 0),
    (N'Цифра 5', N'5', 0),
    (N'Цифра 9', N'9', 0),
    (N'Мала літера a', N'a', 0),
    (N'Велика літера M (регістр)', N'M', 0),
    (N'Велика літера P (регістр)', N'P', 0),
    (N'Літера x', N'x', 0),
    (N'Пробіл', N' ', 0),
    (N'Крапка', N'.', 0),
    (N'Кома', N',', 0),
    (N'Дорівнює', N'=', 0),
    (N'Степінь ^', N'^', 0),
    (N'Квадратна дужка [', N'[', 0),
    (N'Фігурна дужка {', N'{', 0),
    (N'Апостроф', N'''', 0),
    (N'Символ × (U+00D7)', NCHAR(215), 0),
    (N'Символ ÷ (U+00F7)', NCHAR(247), 0),
    (N'Символ − (U+2212)', NCHAR(8722), 0),
    (N'Кирилична літера м', NCHAR(1084), 0),
    (N'Порожній рядок', N'', 0),
    (N'Два оператори ++', N'++', 0),
    (N'Дужки ()', N'()', 0),
    (N'Число 12', N'12', 0),
    (N'Слово mod', N'mod', 0),
    (N'Оператор з пробілом після', N'+ ', 0),
    (N'Оператор з пробілом перед', N' +', 0),
    (N'Унарний оператор з цифрою', N'p1', 0),
    (N'Два унарних mm', N'mm', 0),
    (N'Довгий рядок з операторів', N'+-*/%()mp', 0);
GO

INSERT INTO dbo.InsertSymbolTestData (TestCase, Input, Symbol, Position, Expected) VALUES
    (N'Заміна першого символу', N'abc', N'X', 0, N'Xbc'),
    (N'Заміна середнього символу', N'abc', N'X', 1, N'aXc'),
    (N'Заміна останнього символу', N'abc', N'X', 2, N'abX'),
    (N'Позиція дорівнює довжині (за межами)', N'abc', N'X', 3, N'abc'),
    (N'Позиція набагато більша за довжину', N'abc', N'X', 10, N'abc'),
    (N'Від''ємна позиція -1', N'abc', N'X', -1, N'abc'),
    (N'Позиція Int32.MinValue', N'abc', N'X', -2147483648, N'abc'),
    (N'Позиція Int32.MaxValue', N'abc', N'X', 2147483647, N'abc'),
    (N'Порожній рядок, позиція 0', N'', N'X', 0, N''),
    (N'Порожній рядок, позиція 5', N'', N'X', 5, N''),
    (N'Один символ, заміна', N'a', N'p', 0, N'p'),
    (N'Один символ, позиція за межами', N'a', N'p', 1, N'a'),
    (N'Заміна ''+'' на унарний плюс', N'2+3', N'p', 1, N'2p3'),
    (N'Заміна ''-'' на унарний мінус на початку', N'-5', N'm', 0, N'm5'),
    (N'Заміна ''-'' на унарний мінус у дужках', N'(-5)', N'm', 1, N'(m5)'),
    (N'Заміна ''-'' у складному виразі', N'1+(2-3)', N'm', 4, N'1+(2m3)'),
    (N'Той самий символ (без змін)', N'aaa', N'a', 1, N'aaa'),
    (N'Заміна цифри цифрою', N'123', N'9', 1, N'193'),
    (N'Заміна символу пробілом', N'abc', N' ', 1, N'a c'),
    (N'Пробіл замінюється символом', N'a c', N'X', 1, N'aXc'),
    (N'Кириличний символ', N'abc', NCHAR(1103), 1, N'a' + NCHAR(1103) + N'c'),
    (N'Символ ''%''', N'a+b', N'%', 1, N'a%b'),
    (N'Символ ''(''', N'12', N'(', 0, N'(2'),
    (N'Довший вираз, заміна в кінці', N'1+2*3-4', N'm', 5, N'1+2*3m4'),
    (N'Довший вираз, заміна на початку', N'1+2*3-4', N'p', 0, N'p+2*3-4'),
    (N'Два однакових символи, заміна лише за позицією', N'++', N'p', 1, N'+p'),
    (N'Рядок із пробілами', N'  ', N'X', 0, N'X ');
GO

SELECT COUNT(*) AS IsOperatorRows FROM dbo.IsOperatorTestData;
SELECT COUNT(*) AS InsertSymbolRows FROM dbo.InsertSymbolTestData;
GO
