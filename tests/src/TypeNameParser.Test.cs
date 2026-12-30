using DeepEqual.Syntax;
using Superpower;

namespace RonTests;

public class TypeNameParserTests
{
  public static IEnumerable<object[]> TypeNameParser_TestCases
  {
    get
    {
      yield return ["Object", new TypeName("Object"), typeof(object)];
      yield return ["String", new TypeName("String"), typeof(string)];
      yield return
      [
        "List+String",
        new TypeName("List", new TypeName("String")),
        typeof(List<string>),
      ];
      yield return
      [
        "List+1String",
        new TypeName("List", new TypeName("String")),
        typeof(List<string>),
      ];
      yield return
      [
        "Dictionary+2String.String",
        new TypeName("Dictionary", new TypeName("String"), new TypeName("String")),
        typeof(Dictionary<string, string>),
      ];
      yield return
      [
        "Dictionary+2String.List+String",
        new TypeName(
          "Dictionary",
          new TypeName("String"),
          new TypeName("List", new TypeName("String"))
        ),
        typeof(Dictionary<string, List<string>>),
      ];
      yield return
      [
        "Tuple+2List+String.List+String",
        new TypeName(
          "Tuple",
          new TypeName("List", new TypeName("String")),
          new TypeName("List", new TypeName("String"))
        ),
        typeof(Tuple<List<string>, List<string>>),
      ];
      yield return
      [
        "Tuple+2Dictionary+2String.String.List+String",
        new TypeName(
          "Tuple",
          new TypeName("Dictionary", new TypeName("String"), new TypeName("String")),
          new TypeName("List", new TypeName("String"))
        ),
        typeof(Tuple<Dictionary<string, string>, List<string>>),
      ];
      yield return
      [
        "Tuple+2Dictionary+2String.String.Dictionary+2String.String",
        new TypeName(
          "Tuple",
          new TypeName("Dictionary", new TypeName("String"), new TypeName("String")),
          new TypeName("Dictionary", new TypeName("String"), new TypeName("String"))
        ),
        typeof(Tuple<Dictionary<string, string>, Dictionary<string, string>>),
      ];
    }
  }

  [Test]
  [TestCaseSource(nameof(TypeNameParser_TestCases))]
  public void TypeNameParserWorks(string typeName, TypeName expectedTypeName, Type expectedType)
  {
    var actual = TypeNameParser.TypeName_Parser.Parse(typeName);
    actual.ShouldDeepEqual(expectedTypeName);

    HashSet<Type> knownTypes = new HashSet<Type>()
    {
      typeof(object),
      typeof(string),
      typeof(Tuple<,>),
      typeof(List<>),
      typeof(Dictionary<,>),
    };

    var actualType = actual.Resolve(knownTypes);
    Assert.That(actualType, Is.EqualTo(expectedType));
  }
}
