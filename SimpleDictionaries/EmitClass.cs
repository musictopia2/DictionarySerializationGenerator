namespace DictionarySerializationGenerator.SimpleDictionaries;
internal class EmitClass(CompleteModel complete, SourceProductionContext context)
{
    public void Emit()
    {
        foreach (var item in complete.Results)
        {
            WriteItem(item);
        }
        WriteGlobal();
    }
    private void WriteGlobal()
    {
        //now i have to do the global one.
        SourceCodeStringBuilder builder = new();
        builder.WriteGlobalClass(complete.AssemblyName, w =>
        {
            foreach (var item in complete.Results)
            {
                w.WriteLine($"global::DictionarySerializationLibrary.SimpleDataHelpers.CustomDictionarySimpleHelpers<{item.KeyGeneric},{item.ValueGeneric}>.MasterContext = new global::{complete.AssemblyName}.SimpleDictionaryImplementations.{item.ResultingClassName}Generator();");
            }
        });
        context.AddSource("SimpleDictionaryRegistrations.g.cs", builder.ToString());
    }
    private void WriteItem(ResultsModel item)
    {
        SourceCodeStringBuilder builder = new();
        builder.WriteSimpleDictionaryClass(complete.AssemblyName, w =>
        {
            PopulateDetails(w, item);
        }, item);
        context.AddSource($"{item.ResultingClassName}.Generator.g.cs", builder.ToString()); //change sample to what you want.
    }
    private void PopulateDetails(ICodeBlock w, ResultsModel result)
    {
        w.AppendSerializeValue(result)
            .AppendSerializeKey(result)
            .AppendTryAddItem(result);
    }
}