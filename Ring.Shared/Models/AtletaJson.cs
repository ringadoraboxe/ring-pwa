using System.Text.Json.Serialization;

namespace Ring.Shared.Models;

/// <summary>
/// Serializzazione JSON "precompilata" (source generator): è più veloce e,
/// soprattutto, non viene danneggiata dall'ottimizzazione (trimming) che
/// riduce le dimensioni dell'app quando viene pubblicata.
/// </summary>
[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(Atleta))]
[JsonSerializable(typeof(List<Atleta>))]
[JsonSerializable(typeof(AtletaAggiornamento))]
public partial class AtletaJson : JsonSerializerContext
{
}
