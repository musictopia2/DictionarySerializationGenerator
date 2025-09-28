namespace DictionarySerializationGenerator.SimpleDictionaries;
internal static class SourceBuilderExtensions
{
    public static void WriteGlobalClass(this SourceCodeStringBuilder builder, string ns, Action<ICodeBlock> action)
    {
        builder.WriteLine("#nullable enable")
                .WriteLine(w =>
                {
                    w.Write("namespace ")
                    .Write($"{ns}.DictionaryRegistrations")
                    .Write(";");
                })
                .WriteLine(w =>
                {
                    w.Write($"public static class SimpleDictionaryRegistrationClass");
                })
                .WriteCodeBlock(w =>
                {
                    w.WriteLine("public static void RegisterSimpleDictionaryClasses()")
                    .WriteCodeBlock(x =>
                    {
                        action.Invoke(x);
                    });
                });
    }
    public static void WriteSimpleDictionaryClass(this SourceCodeStringBuilder builder, string ns, Action<ICodeBlock> action, ResultsModel result)
    {
        builder.WriteLine("#nullable enable")
                .WriteLine(w =>
                {
                    w.Write("namespace ")
                    .Write($"{ns}.SimpleDictionaryImplementations")
                    .Write(";");
                })
                .WriteLine(w =>
                {
                    w.Write($"internal class {result.ResultingClassName}Generator")
                    .Write($": global::DictionarySerializationLibrary.SimpleDataHelpers.IFlatSimpleDictionaryProvider<{result.KeyGeneric}, {result.ValueGeneric}>");
                })
                .WriteCodeBlock(action.Invoke);
    }
    public static void WriteTestClass(this SourceCodeStringBuilder builder, string ns, Action<ICodeBlock> action, ResultsModel result)
    {
        builder.WriteLine("#nullable enable")
               .WriteLine(w =>
               {
                   w.Write("namespace ")
                   .Write($"{ns}.TestHelpers")
                   .Write(";");
               })
               .WriteLine(w =>
               {
                   w.Write($"internal class Test{result.ResultingClassName}");
               })
               .WriteCodeBlock(action.Invoke);
    }



}