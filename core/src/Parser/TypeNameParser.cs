using RonCS;
using RonCS.AST;
using Superpower;
using Superpower.Parsers;

/// <summary>
/// Possibly generic type name
/// </summary>
/// <param name="name"></param>
/// <param name="genericArgs"></param>
public class TypeName(string name, params TypeName[] genericArgs)
{
  /// <summary>
  /// Name of the type
  /// </summary>
  public string name = name;

  /// <summary>
  /// Generic type arguments
  /// </summary>
  public TypeName[] genericArgs = genericArgs ?? [];

  /// <inheritdoc/>
  public override bool Equals(object? obj)
  {
    return obj is TypeName name
      && this.name == name.name
      && EqualityComparer<TypeName[]>.Default.Equals(genericArgs, name.genericArgs);
  }

  /// <inheritdoc/>
  public override int GetHashCode()
  {
    return HashCode.Combine(name, genericArgs);
  }

  public Type? Resolve(HashSet<Type> knownTypes)
  {
    if (genericArgs.Length == 0)
    {
      return knownTypes.FirstOrDefault(x => x.ShortName() == name);
    }
    var baseType = knownTypes.FirstOrDefault(x => x.ShortName() == name);
    var args = genericArgs.Select(x => x.Resolve(knownTypes));
    if (genericArgs.Any(x => x == null))
    {
      return null;
    }
    return baseType?.MakeGenericType(args.ToArray()!);
  }
}

/// <summary>
/// Used to parse type names from raw strings
/// </summary>
public class TypeNameParser
{
  /// <summary>
  /// Fixed number of arguments started by +n and separated by .
  /// </summary>
  public static TextParser<TypeName[]> TypeNameGenericArgument_Parser =
    from plus in Character.EqualTo('+')
    from count in Numerics.NaturalUInt32.Select(x => (int)x).OptionalOrDefault(1)
    from list in TypeName_Parser.NotNull().SeparatedByExactly(Character.EqualTo('.'), count)
    select list.ToArray();

  /// <summary>
  /// A list of arguments or none
  /// </summary>
  public static TextParser<TypeName[]> MaybeTypeNameGenericParser_Parser =
    TypeNameGenericArgument_Parser.OptionalOrDefault([]);

  /// <summary>
  /// Type name string
  /// </summary>
  public static TextParser<TypeName> TypeName_Parser = Parse.Ref(() =>
    from ident in Identifier.CStyle.AsString()
    from generic in MaybeTypeNameGenericParser_Parser
    select new TypeName(ident, generic)
  );
}
