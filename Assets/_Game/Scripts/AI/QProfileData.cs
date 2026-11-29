#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DontFeedTheBeast.AI
{
    public enum AIProfileId
    {
        UntrainedPersonal = 0,
        PretrainedPersonal = 1,
        PretrainedBase = 2
    }

    public sealed class QProfileSnapshot
    {
        public const int CurrentSchemaVersion = 1;
        public const string CurrentModelVersion = "54x3-v1";

        public int SchemaVersion { get; set; } = CurrentSchemaVersion;
        public string ModelVersion { get; set; } = CurrentModelVersion;
        public string ProfileId { get; set; } = string.Empty;
        public long TrainingCount { get; set; }
        public double Epsilon { get; set; } = QLearningPolicy.InitialEpsilon;
        public double[] QValues { get; set; } = new double[QLearningPolicy.ValueCount];
        public long[] VisitCounts { get; set; } = new long[QLearningPolicy.ValueCount];

        public static QProfileSnapshot FromPolicy(AIProfileId profileId, QLearningPolicy policy)
        {
            if (policy == null)
                throw new ArgumentNullException(nameof(policy));

            var q = new double[QLearningPolicy.ValueCount];
            var visits = new long[QLearningPolicy.ValueCount];
            policy.CopyValuesTo(q);
            policy.CopyVisitCountsTo(visits);

            return new QProfileSnapshot
            {
                SchemaVersion = CurrentSchemaVersion,
                ModelVersion = CurrentModelVersion,
                ProfileId = GetProfileFileKey(profileId),
                TrainingCount = policy.TrainingCount,
                Epsilon = policy.Epsilon,
                QValues = q,
                VisitCounts = visits
            };
        }

        public QProfileSnapshot CloneFor(AIProfileId targetProfileId)
        {
            var q = new double[QLearningPolicy.ValueCount];
            var visits = new long[QLearningPolicy.ValueCount];
            Array.Copy(QValues, q, QLearningPolicy.ValueCount);
            Array.Copy(VisitCounts, visits, QLearningPolicy.ValueCount);

            return new QProfileSnapshot
            {
                SchemaVersion = CurrentSchemaVersion,
                ModelVersion = CurrentModelVersion,
                ProfileId = GetProfileFileKey(targetProfileId),
                TrainingCount = TrainingCount,
                Epsilon = Epsilon,
                QValues = q,
                VisitCounts = visits
            };
        }

        public void ApplyTo(QLearningPolicy policy)
        {
            if (policy == null)
                throw new ArgumentNullException(nameof(policy));
            policy.LoadState(QValues, VisitCounts, TrainingCount);
        }

        public static string GetProfileFileKey(AIProfileId profileId) => profileId switch
        {
            AIProfileId.UntrainedPersonal => "untrained_personal",
            AIProfileId.PretrainedPersonal => "pretrained_personal",
            AIProfileId.PretrainedBase => "pretrained_base",
            _ => throw new ArgumentOutOfRangeException(nameof(profileId))
        };
    }

    public static class QProfileJsonSerializer
    {
        public static string Serialize(QProfileSnapshot snapshot)
        {
            if (snapshot == null)
                throw new ArgumentNullException(nameof(snapshot));
            if (!TryValidate(snapshot, out string validationError))
                throw new ArgumentException(validationError, nameof(snapshot));

            var sb = new StringBuilder(4096);
            sb.Append("{\n");
            sb.Append("  \"schemaVersion\": ").Append(snapshot.SchemaVersion.ToString(CultureInfo.InvariantCulture)).Append(",\n");
            sb.Append("  \"modelVersion\": \"").Append(EscapeString(snapshot.ModelVersion)).Append("\",\n");
            sb.Append("  \"profileId\": \"").Append(EscapeString(snapshot.ProfileId)).Append("\",\n");
            sb.Append("  \"trainingCount\": ").Append(snapshot.TrainingCount.ToString(CultureInfo.InvariantCulture)).Append(",\n");
            sb.Append("  \"epsilon\": ").Append(snapshot.Epsilon.ToString("R", CultureInfo.InvariantCulture)).Append(",\n");

            sb.Append("  \"qValues\": [");
            for (int i = 0; i < snapshot.QValues.Length; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(snapshot.QValues[i].ToString("R", CultureInfo.InvariantCulture));
            }
            sb.Append("],\n");

            sb.Append("  \"visitCounts\": [");
            for (int i = 0; i < snapshot.VisitCounts.Length; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(snapshot.VisitCounts[i].ToString(CultureInfo.InvariantCulture));
            }
            sb.Append("]\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        public static bool TryDeserialize(string? json, out QProfileSnapshot? snapshot, out string error)
        {
            snapshot = null;
            if (string.IsNullOrWhiteSpace(json))
            {
                error = "JSON content is empty or null.";
                return false;
            }

            try
            {
                var parser = new JsonParser(json!);
                object? root = parser.ParseValue();
                parser.SkipWhitespace();
                if (!parser.IsAtEnd)
                {
                    error = "Unexpected trailing characters after JSON object.";
                    return false;
                }

                if (!(root is Dictionary<string, object?> dict))
                {
                    error = "Root JSON element must be an object.";
                    return false;
                }

                if (!TryGetInt(dict, "schemaVersion", out int schemaVersion))
                {
                    error = "Missing or invalid 'schemaVersion'.";
                    return false;
                }
                if (!TryGetString(dict, "modelVersion", out string modelVersion))
                {
                    error = "Missing or invalid 'modelVersion'.";
                    return false;
                }
                if (!TryGetString(dict, "profileId", out string profileId))
                {
                    error = "Missing or invalid 'profileId'.";
                    return false;
                }
                if (!TryGetLong(dict, "trainingCount", out long trainingCount))
                {
                    error = "Missing or invalid 'trainingCount'.";
                    return false;
                }
                if (!TryGetDouble(dict, "epsilon", out double epsilon))
                {
                    error = "Missing or invalid 'epsilon'.";
                    return false;
                }
                if (!TryGetDoubleArray(dict, "qValues", out double[]? qValues))
                {
                    error = "Missing or invalid 'qValues' array.";
                    return false;
                }
                if (!TryGetLongArray(dict, "visitCounts", out long[]? visitCounts))
                {
                    error = "Missing or invalid 'visitCounts' array.";
                    return false;
                }

                var candidate = new QProfileSnapshot
                {
                    SchemaVersion = schemaVersion,
                    ModelVersion = modelVersion,
                    ProfileId = profileId,
                    TrainingCount = trainingCount,
                    Epsilon = epsilon,
                    QValues = qValues!,
                    VisitCounts = visitCounts!
                };

                if (!TryValidate(candidate, out error))
                    return false;

                snapshot = candidate;
                error = string.Empty;
                return true;
            }
            catch (FormatException ex)
            {
                error = $"Malformed JSON: {ex.Message}";
                return false;
            }
            catch (OverflowException ex)
            {
                error = $"Numeric overflow in JSON: {ex.Message}";
                return false;
            }
        }

        public static bool TryValidate(QProfileSnapshot snapshot, out string error)
        {
            if (snapshot.SchemaVersion != QProfileSnapshot.CurrentSchemaVersion)
            {
                error = $"Unsupported schemaVersion {snapshot.SchemaVersion} (expected {QProfileSnapshot.CurrentSchemaVersion}).";
                return false;
            }
            if (!string.Equals(snapshot.ModelVersion, QProfileSnapshot.CurrentModelVersion, StringComparison.Ordinal))
            {
                error = $"Unsupported modelVersion '{snapshot.ModelVersion}' (expected '{QProfileSnapshot.CurrentModelVersion}').";
                return false;
            }
            if (string.IsNullOrWhiteSpace(snapshot.ProfileId))
            {
                error = "profileId cannot be empty.";
                return false;
            }
            if (snapshot.TrainingCount < 0)
            {
                error = $"trainingCount cannot be negative ({snapshot.TrainingCount}).";
                return false;
            }
            if (double.IsNaN(snapshot.Epsilon) || double.IsInfinity(snapshot.Epsilon) || snapshot.Epsilon < 0d || snapshot.Epsilon > 1d)
            {
                error = $"epsilon out of range ({snapshot.Epsilon}).";
                return false;
            }
            if (snapshot.QValues == null || snapshot.QValues.Length != QLearningPolicy.ValueCount)
            {
                int len = snapshot.QValues?.Length ?? -1;
                error = $"qValues length mismatch: {len} (expected {QLearningPolicy.ValueCount}).";
                return false;
            }
            if (snapshot.VisitCounts == null || snapshot.VisitCounts.Length != QLearningPolicy.ValueCount)
            {
                int len = snapshot.VisitCounts?.Length ?? -1;
                error = $"visitCounts length mismatch: {len} (expected {QLearningPolicy.ValueCount}).";
                return false;
            }

            for (int i = 0; i < QLearningPolicy.ValueCount; i++)
            {
                double q = snapshot.QValues[i];
                if (double.IsNaN(q) || double.IsInfinity(q))
                {
                    error = $"qValues[{i}] is NaN or Infinity.";
                    return false;
                }
                if (snapshot.VisitCounts[i] < 0)
                {
                    error = $"visitCounts[{i}] cannot be negative.";
                    return false;
                }
            }

            error = string.Empty;
            return true;
        }

        private static string EscapeString(string value) =>
            value.Replace("\\", "\\\\").Replace("\"", "\\\"");

        private static bool TryGetString(Dictionary<string, object?> dict, string key, out string result)
        {
            if (dict.TryGetValue(key, out object? raw) && raw is string s)
            {
                result = s;
                return true;
            }
            result = string.Empty;
            return false;
        }

        private static bool TryGetInt(Dictionary<string, object?> dict, string key, out int result)
        {
            if (TryGetLong(dict, key, out long val) && val >= int.MinValue && val <= int.MaxValue)
            {
                result = (int)val;
                return true;
            }
            result = 0;
            return false;
        }

        private static bool TryGetLong(Dictionary<string, object?> dict, string key, out long result)
        {
            if (dict.TryGetValue(key, out object? raw))
            {
                if (raw is long l) { result = l; return true; }
                if (raw is double d && !double.IsNaN(d) && !double.IsInfinity(d) && Math.Floor(d) == d && d >= long.MinValue && d <= long.MaxValue)
                {
                    result = (long)d;
                    return true;
                }
            }
            result = 0;
            return false;
        }

        private static bool TryGetDouble(Dictionary<string, object?> dict, string key, out double result)
        {
            if (dict.TryGetValue(key, out object? raw))
            {
                if (raw is double d) { result = d; return true; }
                if (raw is long l) { result = l; return true; }
            }
            result = 0d;
            return false;
        }

        private static bool TryGetDoubleArray(Dictionary<string, object?> dict, string key, out double[]? result)
        {
            result = null;
            if (!dict.TryGetValue(key, out object? raw) || !(raw is List<object?> list))
                return false;

            var array = new double[list.Count];
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] is double d) array[i] = d;
                else if (list[i] is long l) array[i] = l;
                else return false;
            }
            result = array;
            return true;
        }

        private static bool TryGetLongArray(Dictionary<string, object?> dict, string key, out long[]? result)
        {
            result = null;
            if (!dict.TryGetValue(key, out object? raw) || !(raw is List<object?> list))
                return false;

            var array = new long[list.Count];
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] is long l) array[i] = l;
                else if (list[i] is double d && !double.IsNaN(d) && !double.IsInfinity(d) && Math.Floor(d) == d && d >= long.MinValue && d <= long.MaxValue)
                    array[i] = (long)d;
                else return false;
            }
            result = array;
            return true;
        }

        private sealed class JsonParser
        {
            private readonly string text;
            private int pos;

            public JsonParser(string text) => this.text = text;
            public bool IsAtEnd => pos >= text.Length;

            public void SkipWhitespace()
            {
                while (pos < text.Length && char.IsWhiteSpace(text[pos]))
                    pos++;
            }

            public object? ParseValue()
            {
                SkipWhitespace();
                if (pos >= text.Length)
                    throw new FormatException("Unexpected end of JSON.");

                char c = text[pos];
                switch (c)
                {
                    case '{': return ParseObject();
                    case '[': return ParseArray();
                    case '"': return ParseString();
                    case 't': ExpectLiteral("true"); return true;
                    case 'f': ExpectLiteral("false"); return false;
                    case 'n': ExpectLiteral("null"); return null;
                    default:
                        if (c == '-' || char.IsDigit(c))
                            return ParseNumber();
                        throw new FormatException($"Unexpected character '{c}' at position {pos}.");
                }
            }

            private Dictionary<string, object?> ParseObject()
            {
                pos++; // '{'
                var dict = new Dictionary<string, object?>(StringComparer.Ordinal);
                SkipWhitespace();
                if (pos < text.Length && text[pos] == '}')
                {
                    pos++;
                    return dict;
                }

                while (true)
                {
                    SkipWhitespace();
                    if (pos >= text.Length || text[pos] != '"')
                        throw new FormatException($"Expected string key at position {pos}.");
                    string key = ParseString();
                    SkipWhitespace();
                    if (pos >= text.Length || text[pos] != ':')
                        throw new FormatException($"Expected ':' at position {pos}.");
                    pos++;
                    object? val = ParseValue();
                    dict[key] = val;

                    SkipWhitespace();
                    if (pos >= text.Length)
                        throw new FormatException("Unterminated JSON object.");
                    if (text[pos] == '}')
                    {
                        pos++;
                        return dict;
                    }
                    if (text[pos] != ',')
                        throw new FormatException($"Expected ',' or '}}' at position {pos}.");
                    pos++;
                }
            }

            private List<object?> ParseArray()
            {
                pos++; // '['
                var list = new List<object?>();
                SkipWhitespace();
                if (pos < text.Length && text[pos] == ']')
                {
                    pos++;
                    return list;
                }

                while (true)
                {
                    list.Add(ParseValue());
                    SkipWhitespace();
                    if (pos >= text.Length)
                        throw new FormatException("Unterminated JSON array.");
                    if (text[pos] == ']')
                    {
                        pos++;
                        return list;
                    }
                    if (text[pos] != ',')
                        throw new FormatException($"Expected ',' or ']' at position {pos}.");
                    pos++;
                }
            }

            private string ParseString()
            {
                pos++; // '"'
                var sb = new StringBuilder();
                while (pos < text.Length)
                {
                    char c = text[pos++];
                    if (c == '"')
                        return sb.ToString();
                    if (c == '\\')
                    {
                        if (pos >= text.Length)
                            throw new FormatException("Unterminated escape sequence.");
                        char esc = text[pos++];
                        switch (esc)
                        {
                            case '"': sb.Append('"'); break;
                            case '\\': sb.Append('\\'); break;
                            case '/': sb.Append('/'); break;
                            case 'b': sb.Append('\b'); break;
                            case 'f': sb.Append('\f'); break;
                            case 'n': sb.Append('\n'); break;
                            case 'r': sb.Append('\r'); break;
                            case 't': sb.Append('\t'); break;
                            case 'u':
                                if (pos + 4 > text.Length)
                                    throw new FormatException("Invalid unicode escape.");
                                string hex = text.Substring(pos, 4);
                                sb.Append((char)Convert.ToInt32(hex, 16));
                                pos += 4;
                                break;
                            default:
                                throw new FormatException($"Invalid escape '\\{esc}'.");
                        }
                    }
                    else
                    {
                        sb.Append(c);
                    }
                }
                throw new FormatException("Unterminated JSON string.");
            }

            private object ParseNumber()
            {
                int start = pos;
                if (text[pos] == '-') pos++;
                if (pos >= text.Length || !char.IsDigit(text[pos]))
                    throw new FormatException($"Invalid number at position {start}.");
                while (pos < text.Length && char.IsDigit(text[pos])) pos++;

                bool isFloat = false;
                if (pos < text.Length && text[pos] == '.')
                {
                    isFloat = true;
                    pos++;
                    if (pos >= text.Length || !char.IsDigit(text[pos]))
                        throw new FormatException($"Invalid fraction at position {pos}.");
                    while (pos < text.Length && char.IsDigit(text[pos])) pos++;
                }
                if (pos < text.Length && (text[pos] == 'e' || text[pos] == 'E'))
                {
                    isFloat = true;
                    pos++;
                    if (pos < text.Length && (text[pos] == '+' || text[pos] == '-')) pos++;
                    if (pos >= text.Length || !char.IsDigit(text[pos]))
                        throw new FormatException($"Invalid exponent at position {pos}.");
                    while (pos < text.Length && char.IsDigit(text[pos])) pos++;
                }

                string token = text.Substring(start, pos - start);
                if (!isFloat && long.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out long longVal))
                    return longVal;

                if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double doubleVal))
                {
                    if (double.IsNaN(doubleVal) || double.IsInfinity(doubleVal))
                        throw new FormatException("Non-finite number in JSON.");
                    return doubleVal;
                }
                throw new FormatException($"Invalid numeric token '{token}'.");
            }

            private void ExpectLiteral(string literal)
            {
                if (pos + literal.Length > text.Length || !string.Equals(text.Substring(pos, literal.Length), literal, StringComparison.Ordinal))
                    throw new FormatException($"Expected '{literal}' at position {pos}.");
                pos += literal.Length;
            }
        }
    }
}
