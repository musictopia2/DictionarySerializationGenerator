namespace DictionarySerializationGenerator.SimpleDictionaries;
internal record CompleteModel(
    string AssemblyName,
    ImmutableArray<ResultsModel> Results
);