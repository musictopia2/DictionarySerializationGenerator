namespace DictionarySerializationGenerator.SimpleDictionaries;
internal class ParserClass(ClassDeclarationSyntax ourClass, Compilation compilation)
{
    public BasicList<ResultsModel> GetResults()
    {
        BasicList<ResultsModel> output = [];
        output = GetFluentResults(ourClass);
        return output;
    }
    private BasicList<ResultsModel> GetFluentResults(ClassDeclarationSyntax classDeclaration)
    {
        ParseContext context = new(compilation, classDeclaration);
        var members = classDeclaration.DescendantNodes().OfType<MethodDeclarationSyntax>();
        foreach (var m in members)
        {
            var symbol = context.SemanticModel.GetDeclaredSymbol(m) as IMethodSymbol;
            if (symbol is not null && symbol.Name == "Configure") //has to be magic strings now.
            {
                BasicList<ResultsModel> output = [];
                ParseSettings(output, context, m);
                return output;
            }
        }
        return [];
    }
    private void ParseSettings(BasicList<ResultsModel> results, ParseContext context, MethodDeclarationSyntax syntax)
    {
        var makeCalls = ParseUtils.FindCallsOfMethodWithName(context, syntax, "Make");
        foreach (CallInfo make in makeCalls)
        {
            ResultsModel result = new();
            results.Add(result);
            INamedTypeSymbol keyType = (INamedTypeSymbol)make.MethodSymbol.TypeArguments[0]!;
            INamedTypeSymbol valueType = (INamedTypeSymbol)make.MethodSymbol.TypeArguments[1]!;
            result.KeyCategory = keyType.GetVariableCategory();
            result.ValueCategory = valueType.GetVariableCategory();
            if (valueType.NullableAnnotation == NullableAnnotation.Annotated)
            {
                result.ValueNullable = true;
            }
            if (result.KeyCategory == EnumSimpleTypeCategory.CustomEnum || result.KeyCategory == EnumSimpleTypeCategory.StandardEnum)
            {
                result.KeyEnumClassName = keyType.Name;
                result.KeyEnumNamespace = keyType.ContainingNamespace.ToDisplayString();
            }
            if (result.ValueCategory == EnumSimpleTypeCategory.CustomEnum || result.ValueCategory == EnumSimpleTypeCategory.StandardEnum)
            {
                if (result.ValueNullable == false)
                {
                    result.ValueEnumClassName = valueType.Name;
                    result.ValueEnumNamespace = valueType.ContainingNamespace.ToDisplayString();
                }
                else
                {
                    var temps = (INamedTypeSymbol)valueType.TypeArguments[0];
                    result.ValueEnumClassName = temps.Name;
                    result.ValueEnumNamespace = temps.ContainingNamespace.ToDisplayString();
                }
            }
            if (result.ValueNullable)
            {
                result.ResultingClassName = $"DictionarySimpleData{result.KeyCategory}{result.KeyEnumClassName}Nullable{result.ValueCategory}{result.ValueEnumClassName}";
            }
            else
            {
                result.ResultingClassName = $"DictionarySimpleData{result.KeyCategory}{result.KeyEnumClassName}{result.ValueCategory}{result.ValueEnumClassName}";
            }
            results.Add(result);
        }
    }
}