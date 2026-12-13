using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AnalaizerClassLibrary.Tests
{
    /// <summary>
    /// Лабораторна робота №1, варіант 23.
    /// Модульні тести методів InsertSymbol та IsOperator класу AnalaizerClass.
    /// Основні тестові дані читаються з бази даних MS SQL Server (CalcTestsDb).
    /// </summary>
    [TestClass]
    public class AnalaizerClassTests
    {
        private static readonly char[] ValidOperators = { '+', '-', '*', '/', '%', '(', ')', 'm', 'p' };

        [AssemblyInitialize]
        public static void AssemblyInit(TestContext context)
        {
            // Створює БД та таблиці з тестовими даними (скрипт Database\CreateTestDb.sql)
            TestDatabase.EnsureCreated();
        }

        // ---------------------------------------------------------------
        // IsOperator
        // ---------------------------------------------------------------

        [TestMethod]
        [TestCategory("IsOperator")]
        public void IsOperator_DataFromDatabase_ReturnsExpected()
        {
            List<OperatorCase> cases = TestDatabase.LoadOperatorCases();
            Assert.IsTrue(cases.Count > 0, "У таблиці IsOperatorTestData немає даних.");

            var failures = new List<string>();
            foreach (OperatorCase c in cases)
            {
                bool actual = AnalyzerAccessor.IsOperator(c.Input);
                if (actual != c.Expected)
                {
                    failures.Add(string.Format("Id={0} [{1}] input=\"{2}\": очікувалось {3}, отримано {4}",
                        c.Id, c.TestCase, c.Input, c.Expected, actual));
                }
            }

            Assert.AreEqual(0, failures.Count,
                "Не пройдено " + failures.Count + " з " + cases.Count + ":" + Environment.NewLine +
                string.Join(Environment.NewLine, failures));
        }

        [TestMethod]
        [TestCategory("IsOperator")]
        public void IsOperator_Null_ThrowsNullReferenceException()
        {
            // Метод не перевіряє s на null: s.Length викликає NullReferenceException
            Assert.ThrowsException<NullReferenceException>(() => AnalyzerAccessor.IsOperator(null));
        }

        [TestMethod]
        [TestCategory("IsOperator")]
        public void IsOperator_AllSingleCharStrings_OnlyNineOperatorsRecognized()
        {
            // Повний перебір усіх 65536 односимвольних рядків:
            // оператором мають бути визнані лише символи + - * / % ( ) m p
            var recognized = new List<char>();
            for (int code = char.MinValue; code <= char.MaxValue; code++)
            {
                char ch = (char)code;
                if (AnalyzerAccessor.IsOperator(ch.ToString()))
                    recognized.Add(ch);
            }

            CollectionAssert.AreEquivalent(ValidOperators, recognized);
        }

        [TestMethod]
        [TestCategory("IsOperator")]
        public void IsOperator_StringLongerThanOne_AlwaysFalse()
        {
            foreach (char a in ValidOperators)
            {
                foreach (char b in ValidOperators)
                {
                    string pair = new string(new[] { a, b });
                    Assert.IsFalse(AnalyzerAccessor.IsOperator(pair), "Рядок \"" + pair + "\" не є оператором.");
                }
            }
        }

        // ---------------------------------------------------------------
        // InsertSymbol
        // ---------------------------------------------------------------

        [TestMethod]
        [TestCategory("InsertSymbol")]
        public void InsertSymbol_DataFromDatabase_ReturnsExpected()
        {
            List<InsertSymbolCase> cases = TestDatabase.LoadInsertSymbolCases();
            Assert.IsTrue(cases.Count > 0, "У таблиці InsertSymbolTestData немає даних.");

            var failures = new List<string>();
            foreach (InsertSymbolCase c in cases)
            {
                string actual = AnalyzerAccessor.InsertSymbol(c.Input, c.Symbol, c.Position);
                if (actual != c.Expected)
                {
                    failures.Add(string.Format("Id={0} [{1}] input=\"{2}\", symbol='{3}', position={4}: очікувалось \"{5}\", отримано \"{6}\"",
                        c.Id, c.TestCase, c.Input, c.Symbol, c.Position, c.Expected, actual));
                }
            }

            Assert.AreEqual(0, failures.Count,
                "Не пройдено " + failures.Count + " з " + cases.Count + ":" + Environment.NewLine +
                string.Join(Environment.NewLine, failures));
        }

        [TestMethod]
        [TestCategory("InsertSymbol")]
        public void InsertSymbol_DataFromDatabase_LengthIsPreserved()
        {
            // Метод замінює символ, а не вставляє: довжина рядка не змінюється
            foreach (InsertSymbolCase c in TestDatabase.LoadInsertSymbolCases())
            {
                string actual = AnalyzerAccessor.InsertSymbol(c.Input, c.Symbol, c.Position);
                Assert.AreEqual(c.Input.Length, actual.Length,
                    "Id=" + c.Id + " [" + c.TestCase + "]: довжина рядка змінилась.");
            }
        }

        [TestMethod]
        [TestCategory("InsertSymbol")]
        public void InsertSymbol_Null_ThrowsNullReferenceException()
        {
            Assert.ThrowsException<NullReferenceException>(() => AnalyzerAccessor.InsertSymbol(null, 'X', 0));
        }

        [TestMethod]
        [TestCategory("InsertSymbol")]
        public void InsertSymbol_LongString_ChangesOnlyTargetPosition()
        {
            var sb = new StringBuilder();
            for (int i = 0; i < 10000; i++) sb.Append((char)('a' + i % 26));
            string input = sb.ToString();

            foreach (int position in new[] { 0, 1, 4999, 9998, 9999 })
            {
                string actual = AnalyzerAccessor.InsertSymbol(input, '#', position);

                Assert.AreEqual(input.Length, actual.Length);
                Assert.AreEqual('#', actual[position]);
                for (int i = 0; i < input.Length; i++)
                {
                    if (i != position)
                        Assert.AreEqual(input[i], actual[i], "Змінено символ на позиції " + i);
                }
            }

            // позиція за межами рядка - рядок без змін
            Assert.AreEqual(input, AnalyzerAccessor.InsertSymbol(input, '#', 10000));
            Assert.AreEqual(input, AnalyzerAccessor.InsertSymbol(input, '#', -1));
        }

        [TestMethod]
        [TestCategory("InsertSymbol")]
        public void InsertSymbol_OriginalStringIsNotModified()
        {
            string input = "1+2";
            string result = AnalyzerAccessor.InsertSymbol(input, 'p', 1);

            Assert.AreEqual("1p2", result);
            Assert.AreEqual("1+2", input);
        }
    }
}
