using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace TropasComGeneroMisto.Settings
{
    internal static class JsonParser
    {
        public static string Serialize(ModSettings settings)
        {
            var sb = new StringBuilder();
            sb.AppendLine("{");
            var props = typeof(ModSettings).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            for (int i = 0; i < props.Length; i++)
            {
                var prop = props[i];
                if (!prop.CanWrite) continue;
                object value = prop.GetValue(settings);
                sb.Append("  ");
                sb.Append('"').Append(prop.Name).Append("\": ");
                sb.Append(SerializeValue(value));
                if (i < props.Length - 1) sb.Append(',');
                sb.AppendLine();
            }
            sb.AppendLine("}");
            return sb.ToString();
        }

        private static string SerializeValue(object value)
        {
            if (value == null) return "null";
            switch (value)
            {
                case bool b:
                    return b ? "true" : "false";
                case float f:
                    return f.ToString("0.0##", CultureInfo.InvariantCulture);
                case double d:
                    return d.ToString("0.0##", CultureInfo.InvariantCulture);
                case int i:
                    return i.ToString(CultureInfo.InvariantCulture);
                case long l:
                    return l.ToString(CultureInfo.InvariantCulture);
                case string s:
                    return EscapeString(s);
                case List<string> ls:
                    var sb = new StringBuilder("[");
                    for (int j = 0; j < ls.Count; j++)
                    {
                        if (j > 0) sb.Append(", ");
                        sb.Append(EscapeString(ls[j]));
                    }
                    sb.Append(']');
                    return sb.ToString();
                default:
                    return EscapeString(value.ToString());
            }
        }

        private static string EscapeString(string s)
        {
            if (s == null) return "null";
            var sb = new StringBuilder();
            sb.Append('"');
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\f': sb.Append("\\f"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < ' ')
                            sb.AppendFormat("\\u{0:x4}", (int)c);
                        else
                            sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
            return sb.ToString();
        }

        public static ModSettings Parse(string json)
        {
            var settings = new ModSettings();
            if (string.IsNullOrEmpty(json)) return settings;

            int i = 0;
            SkipWhitespace(json, ref i);
            if (i >= json.Length || json[i] != '{') return settings;
            i++;

            var props = typeof(ModSettings).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var propMap = new Dictionary<string, PropertyInfo>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in props) propMap[p.Name] = p;

            while (i < json.Length)
            {
                SkipWhitespace(json, ref i);
                if (i >= json.Length || json[i] == '}') break;

                string key = ReadString(json, ref i);
                SkipWhitespace(json, ref i);
                if (i >= json.Length || json[i] != ':') break;
                i++;
                SkipWhitespace(json, ref i);

                if (propMap.TryGetValue(key, out var prop))
                {
                    object value = ReadValue(json, ref i, prop.PropertyType);
                    if (value != null || !prop.PropertyType.IsValueType)
                    {
                        try { prop.SetValue(settings, value); }
                        catch { }
                    }
                }
                else
                {
                    SkipValue(json, ref i);
                }

                SkipWhitespace(json, ref i);
                if (i < json.Length && json[i] == ',') i++;
            }

            return settings;
        }

        private static void SkipWhitespace(string json, ref int i)
        {
            while (i < json.Length && char.IsWhiteSpace(json[i])) i++;
        }

        private static string ReadString(string json, ref int i)
        {
            if (i >= json.Length || json[i] != '"') return null;
            i++;
            var sb = new StringBuilder();
            while (i < json.Length && json[i] != '"')
            {
                if (json[i] == '\\' && i + 1 < json.Length)
                {
                    i++;
                    switch (json[i])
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
                            if (i + 4 < json.Length)
                            {
                                string hex = json.Substring(i + 1, 4);
                                if (int.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int code))
                                    sb.Append((char)code);
                                i += 4;
                            }
                            break;
                        default: sb.Append(json[i]); break;
                    }
                    i++;
                }
                else
                {
                    sb.Append(json[i]);
                    i++;
                }
            }
            if (i < json.Length) i++;
            return sb.ToString();
        }

        private static object ReadValue(string json, ref int i, Type targetType)
        {
            SkipWhitespace(json, ref i);
            if (i >= json.Length) return null;
            char c = json[i];

            if (c == '"')
            {
                return ReadString(json, ref i);
            }
            if (c == 't' || c == 'f')
            {
                bool boolVal = c == 't';
                while (i < json.Length && char.IsLetter(json[i])) i++;
                return boolVal;
            }
            if (c == 'n')
            {
                while (i < json.Length && char.IsLetter(json[i])) i++;
                return null;
            }
            if (c == '[')
            {
                var list = new List<string>();
                i++;
                while (i < json.Length)
                {
                    SkipWhitespace(json, ref i);
                    if (i >= json.Length || json[i] == ']') break;
                    if (json[i] == '"')
                        list.Add(ReadString(json, ref i));
                    else
                        SkipValue(json, ref i);
                    SkipWhitespace(json, ref i);
                    if (i < json.Length && json[i] == ',') i++;
                }
                if (i < json.Length) i++;
                return list;
            }
            if (c == '-' || char.IsDigit(c))
            {
                int start = i;
                if (json[i] == '-') i++;
                while (i < json.Length && (char.IsDigit(json[i]) || json[i] == '.' || json[i] == 'e' || json[i] == 'E' || json[i] == '+' || json[i] == '-')) i++;
                string num = json.Substring(start, i - start);
                if (targetType == typeof(int))
                {
                    if (int.TryParse(num, NumberStyles.Integer, CultureInfo.InvariantCulture, out int iv)) return iv;
                    if (double.TryParse(num, NumberStyles.Float, CultureInfo.InvariantCulture, out double dv)) return (int)dv;
                    return 0;
                }
                if (targetType == typeof(float))
                {
                    return float.TryParse(num, NumberStyles.Float, CultureInfo.InvariantCulture, out float fv) ? fv : 0f;
                }
                if (targetType == typeof(double))
                {
                    return double.TryParse(num, NumberStyles.Float, CultureInfo.InvariantCulture, out double dv) ? dv : 0.0;
                }
                if (double.TryParse(num, NumberStyles.Float, CultureInfo.InvariantCulture, out double generic)) return generic;
                return null;
            }
            SkipValue(json, ref i);
            return null;
        }

        private static void SkipValue(string json, ref int i)
        {
            SkipWhitespace(json, ref i);
            if (i >= json.Length) return;
            char c = json[i];
            if (c == '"') { ReadString(json, ref i); return; }
            if (c == '[' || c == '{')
            {
                char open = c, close = c == '[' ? ']' : '}';
                int depth = 1;
                i++;
                while (i < json.Length && depth > 0)
                {
                    if (json[i] == '"') { ReadString(json, ref i); continue; }
                    if (json[i] == open) depth++;
                    else if (json[i] == close) depth--;
                    i++;
                }
                return;
            }
            while (i < json.Length && json[i] != ',' && json[i] != '}' && json[i] != ']') i++;
        }
    }
}
