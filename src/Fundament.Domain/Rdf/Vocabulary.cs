using System.Text;
using Varve.Rdf;

namespace Fundament.Domain.Rdf;

/// <summary>The terms Fundament reads and writes. Ids are the local name of an IRI in this namespace.</summary>
public static class Vocabulary
{
    public const string Namespace = "https://example.org/fundament#";
    public const string RdfNamespace = "http://www.w3.org/1999/02/22-rdf-syntax-ns#";
    public const string XsdNamespace = "http://www.w3.org/2001/XMLSchema#";

    public static readonly RdfTerm Type = Iri(RdfNamespace + "type");
    public static readonly RdfTerm First = Iri(RdfNamespace + "first");
    public static readonly RdfTerm Rest = Iri(RdfNamespace + "rest");
    public static readonly RdfTerm Nil = Iri(RdfNamespace + "nil");

    public static RdfTerm Term(string localName) => Iri(Namespace + localName);

    public static RdfTerm Iri(string value) => RdfTerm.Iri(Encoding.UTF8.GetBytes(value));

    public static RdfTerm Text(string value) => RdfTerm.Literal(Encoding.UTF8.GetBytes(value));

    public static RdfTerm Typed(string value, string xsdType) =>
        RdfTerm.Literal(Encoding.UTF8.GetBytes(value), Iri(XsdNamespace + xsdType));

    public static string Value(this RdfTerm term) => Encoding.UTF8.GetString(term.Lexical);

    /// <summary>The id of a Fundament IRI, or null when the term is something else.</summary>
    public static string? LocalName(this RdfTerm term)
    {
        if (term.Kind != RdfTermKind.Iri)
        {
            return null;
        }

        string value = term.Value();
        return value.Length > Namespace.Length && value.StartsWith(Namespace, StringComparison.Ordinal)
            ? value[Namespace.Length..]
            : null;
    }
}
