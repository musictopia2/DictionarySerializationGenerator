namespace DictionarySerializationGenerator.SimpleDictionaries;
internal record ResultsModel
{
    public EnumSimpleTypeCategory KeyCategory { get; set; }
    public bool ValueNullable { get; set; }
    public EnumSimpleTypeCategory ValueCategory { get; set; }
    public string KeyEnumNamespace { get; set; } = "";
    public string ValueEnumNamespace { get; set; } = "";
    public string KeyEnumClassName { get; set; } = "";
    public string ValueEnumClassName { get; set; } = "";
    public string ResultingClassName { get; set; } = "";
    public string KeyGeneric
    {
        get
        {
            if (KeyCategory == EnumSimpleTypeCategory.CustomEnum || KeyCategory == EnumSimpleTypeCategory.StandardEnum)
            {
                return $"global::{KeyEnumNamespace}.{KeyEnumClassName}";
            }
            if (KeyCategory == EnumSimpleTypeCategory.String)
            {
                return "string";
            }
            return KeyCategory.GetParseMethodName();
        }
    }
    public string ValueGeneric
    {
        get
        {
            string baseType;
            if (ValueCategory == EnumSimpleTypeCategory.CustomEnum || ValueCategory == EnumSimpleTypeCategory.StandardEnum)
            {
                baseType = $"global::{ValueEnumNamespace}.{ValueEnumClassName}";
            }
            else if (ValueCategory == EnumSimpleTypeCategory.String)
            {
                baseType = "string";
            }
            else
            {
                baseType = ValueCategory.GetParseMethodName();
            }
            if (ValueNullable)
            {
                return $"{baseType}?";
            }
            return baseType;
        }
    }
}