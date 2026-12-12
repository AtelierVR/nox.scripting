using System;
using System.Collections.Generic;
using System.Text;

namespace Nox.CCK.Scripting {
	/// <summary>
	/// Renders script values as the single line a script log entry shows: strings as-is, arrays as
	/// <c>[a, b]</c>, objects as <c>{ key: value }</c> and errors as <c>TypeError: message</c>.
	/// </summary>
	public static class ScriptingLogFormatter {
		public static string Build(object[] args) {
			if (args == null || args.Length == 0)
				return string.Empty;
			if (args.Length == 1)
				return Format(args[0]);

			var builder = new StringBuilder();
			for (var i = 0; i < args.Length; i++) {
				if (i > 0)
					builder.Append(' ');
				builder.Append(Format(args[i]));
			}
			return builder.ToString();
		}

		public static string Format(object arg, int depth = 0) {
			if (arg == null)
				return "null";
			if (depth > 3)
				return arg.ToString();
			if (arg is string text)
				return text;
			if (arg is bool flag)
				return flag ? "true" : "false";
			if (arg is Exception exception)
				return $"{exception.GetType().Name}: {exception.Message}";
			if (arg is object[] array)
				return "[" + Join(array, depth + 1) + "]";
			if (arg is IDictionary<string, object> map)
				return FormatMap(map, depth);

			return arg.ToString();
		}

		private static string Join(object[] array, int depth) {
			var builder = new StringBuilder();
			for (var i = 0; i < array.Length; i++) {
				if (i > 0)
					builder.Append(", ");
				builder.Append(Format(array[i], depth));
			}
			return builder.ToString();
		}

		private static string FormatMap(IDictionary<string, object> map, int depth) {
			if (map.ContainsKey("name") && map.ContainsKey("message") && map.ContainsKey("stack"))
				return $"{Format(map["name"], depth + 1)}: {Format(map["message"], depth + 1)}";

			if (map.Count == 0)
				return "{}";

			var builder = new StringBuilder("{ ");
			var first   = true;
			foreach (var pair in map) {
				if (!first)
					builder.Append(", ");
				first = false;
				builder.Append(pair.Key).Append(": ").Append(Format(pair.Value, depth + 1));
			}
			return builder.Append(" }").ToString();
		}
	}
}
