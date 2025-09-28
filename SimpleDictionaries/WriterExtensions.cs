namespace DictionarySerializationGenerator.SimpleDictionaries;
internal static class WriterExtensions
{
    private static string GetInterfacePrefix(ResultsModel result)
    {
        return $"global::DictionarySerializationLibrary.SimpleDataHelpers.IFlatSimpleDictionaryProvider<{result.KeyGeneric}, {result.ValueGeneric}>.";
    }
    private static ICodeBlock PrivateReturnBlank(this ICodeBlock w)
    {
        w.WriteLine("""
            return "";
            """);
        return w;
    }
    public static ICodeBlock AppendSerializeValue(this ICodeBlock w, ResultsModel result)
    {
        w.WriteLine($"string {GetInterfacePrefix(result)}SerializeValue({result.ValueGeneric} value)")
            .WriteCodeBlock(w =>
            {
                if (result.ValueNullable)
                {
                    //this means its nullable.
                    if (result.ValueCategory == EnumSimpleTypeCategory.String)
                    {
                        w.WriteLine("if (value is null)")
                            .WriteCodeBlock(w =>
                            {
                                w.PrivateReturnBlank();
                            });
                    }
                    else
                    {
                        w.WriteLine("if (value.HasValue == false)")
                            .WriteCodeBlock(w =>
                            {
                                w.PrivateReturnBlank();
                            });
                    }
                }
                if (result.ValueCategory == EnumSimpleTypeCategory.String)
                {
                    w.WriteLine("return value;");
                }
                else if (result.ValueCategory == EnumSimpleTypeCategory.CustomEnum)
                {
                    if (result.ValueNullable == false)
                    {
                        w.WriteLine("return value.Name;");
                    }
                    else
                    {
                        w.WriteLine("return value.Value.Name;");
                    }
                }
                else
                {
                    w.WriteLine("return value.ToString()!;"); //just in case.
                }
            });
        return w;
    }
    public static ICodeBlock AppendSerializeKey(this ICodeBlock w, ResultsModel result)
    {
        w.WriteLine($"string {GetInterfacePrefix(result)}SerializeKey({result.KeyGeneric} key)")
            .WriteCodeBlock(w =>
            {
                if (result.KeyCategory == EnumSimpleTypeCategory.String)
                {
                    w.WriteLine("return key;");
                }
                else if (result.KeyCategory == EnumSimpleTypeCategory.CustomEnum)
                {
                    w.WriteLine("return key.Name;");
                }
                else
                {
                    w.WriteLine("return key.ToString();");
                }
            });
        return w;
    }
    private static ICodeBlock ValidateNullValues(this ICodeBlock w, ResultsModel result, string usedName)
    {
        if (result.ValueNullable == false)
        {
            return w;
        }
        w.WriteLine("if (string.IsNullOrWhiteSpace(value))")
            .WriteCodeBlock(w =>
            {
                w.WriteLine($"dictionary.Add({usedName}, null);")
                .WriteLine("errorMessage = null;")
                .WriteLine("return true;");
            });
        return w;
    }
    public static ICodeBlock AppendTryAddItem(this ICodeBlock w, ResultsModel result)
    {
        w.WriteLine($"bool {GetInterfacePrefix(result)}TryAddItem(Dictionary<{result.KeyGeneric}, {result.ValueGeneric}> dictionary, string key, string value, out string? errorMessage)")
            .WriteCodeBlock(w =>
            {
                w.PrivateValidateKeyValues(result.KeyCategory, result.KeyGeneric, EnumCategory.Key, result.ValueEnumClassName);
                string finalKeyUsed;
                if (result.KeyCategory == EnumSimpleTypeCategory.String)
                {
                    finalKeyUsed = "key";
                }
                else
                {
                    finalKeyUsed = "keyUsed";
                }
                w.PrivateCheckDictionary(finalKeyUsed);
                w.ValidateNullValues(result, finalKeyUsed);
                w.PrivateValidateKeyValues(result.ValueCategory, result.ValueGeneric, EnumCategory.Value, result.ValueEnumClassName);
                string finalValueUsed;
                if (result.ValueCategory == EnumSimpleTypeCategory.String)
                {
                    finalValueUsed = "value";
                }
                else
                {
                    finalValueUsed = "valueUsed";
                }
                w.PrivateAddDictionary(finalKeyUsed, finalValueUsed);
            });
        return w;
    }
    private static ICodeBlock PrivateValidateKeyValues(this ICodeBlock w, EnumSimpleTypeCategory type, string genericType, EnumCategory category, string enumName)
    {
        if (type == EnumSimpleTypeCategory.String)
        {
            return w; //do nothing because no validations are needed for strings.
        }
        string used = GetVariableUsed(category);
        string start;
        if (category == EnumCategory.Key)
        {
            start = "key";
        }
        else
        {
            start = "value";
        }
        string fins = genericType.Replace("?", "");
        if (type == EnumSimpleTypeCategory.CustomEnum)
        {
            w.WriteLine($"{genericType} {used};");
            w.WriteLine("try")
                .WriteCodeBlock(w =>
                {
                    
                    w.WriteLine($"{used} = {fins}.FromName({start}, true);");
                })
                .WriteLine("catch (global::System.Exception)")
                .WriteCodeBlock(w =>
                {
                    w.WriteLine($$"""
                        errorMessage = $"Invalid enum {{start}} for {{enumName}}.  Trying to use {{{start}}}"; 
                        """);
                    w.WriteLine("return false;");
                });
            return w;
        }
        if (type == EnumSimpleTypeCategory.StandardEnum)
        {
            w.WriteLine($"if (Enum.TryParse({start}, out {fins} {used}) == false)")
                .WriteCodeBlock(w =>
                {
                    w.WriteLine($$"""
                        errorMessage = $"Invalid enum {{start}} for {{enumName}}.  Trying to use {{{start}}}"; 
                        """);
                    w.WriteLine("return false;");
                });
            return w;
        }
        //now we know its a standard type.
        w.WriteLine($"if ({type.GetParseMethodName()}.TryParse(value, out {type.GetParseMethodName()} {used}) == false)")
            .WriteCodeBlock(w =>
            {
                w.WriteLine($$"""
                    errorMessage = $"Invalid {{type.ToString().ToLower()}} {{start}}.  Trying to use {{{start}}}"; 
                    """)
                .WriteLine("return false;");
            });
        return w;
    }
    private static string GetVariableUsed(EnumCategory category)
    {
        return category == EnumCategory.Key ? "keyUsed" : "valueUsed";
    }
    private static ICodeBlock PrivateCheckDictionary(this ICodeBlock w, string variableUsed)
    {
        w.WriteLine($"if (dictionary.ContainsKey({variableUsed}))")
            .WriteCodeBlock(w =>
            {
                w.WriteLine("""
                   errorMessage = $"The key '{key}' already exists.";
                   """)
                .WriteLine("return false;");
            });
        return w;
    }
    private static ICodeBlock PrivateAddDictionary(this ICodeBlock w, string keyUsed, string valueUsed)
    {
        w.WriteLine($"dictionary.Add({keyUsed}, {valueUsed});")
            .WriteLine("errorMessage = null;")
            .WriteLine("return true;")
            ;
        return w;
    }
}