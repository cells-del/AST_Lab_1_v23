using System;
using System.Reflection;

namespace AnalaizerClassLibrary.Tests
{
    /// <summary>
    /// Методи IsOperator та InsertSymbol оголошені як private static,
    /// тому тести викликають їх через Reflection.
    /// Винятки, викинуті самими методами, розгортаються з TargetInvocationException.
    /// </summary>
    internal static class AnalyzerAccessor
    {
        private static readonly MethodInfo IsOperatorMethod =
            Find("IsOperator", typeof(string));

        private static readonly MethodInfo InsertSymbolMethod =
            Find("InsertSymbol", typeof(string), typeof(char), typeof(int));

        private static MethodInfo Find(string name, params Type[] parameters)
        {
            MethodInfo method = typeof(AnalaizerClass).GetMethod(
                name,
                BindingFlags.NonPublic | BindingFlags.Static,
                null,
                parameters,
                null);

            if (method == null)
                throw new MissingMethodException(typeof(AnalaizerClass).FullName, name);

            return method;
        }

        public static bool IsOperator(string s)
        {
            try
            {
                return (bool)IsOperatorMethod.Invoke(null, new object[] { s });
            }
            catch (TargetInvocationException ex)
            {
                throw ex.InnerException;
            }
        }

        public static string InsertSymbol(string input, char symbol, int position)
        {
            try
            {
                return (string)InsertSymbolMethod.Invoke(null, new object[] { input, symbol, position });
            }
            catch (TargetInvocationException ex)
            {
                throw ex.InnerException;
            }
        }
    }
}
