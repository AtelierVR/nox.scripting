using Nox.Scripting;

namespace Nox.CCK.Scripting {
	/// <summary>
	/// Resolves variable names to their corresponding values within the context of a scripting module.
	/// This interface is used by the scripting backend to look up variables when executing scripts.
	/// </summary>
	public class NameResolver : INameResolver {
		public const string DEFAULT_STYLE = snake_case_style;

		public const string camelCaseStyle = "camelCase";
		public const string PascalCaseStyle = "PascalCase";
		public const string snake_case_style = "snake_case";
		public const string UPPER_SNAKE_CASE = "UPPER_SNAKE_CASE";


		public NameResolver(string name)
			=> Name = name;

		public string Name { get; }

		private string _camelCase;
		private string _pascalCase;
		private string _snakeCase;
		private string _upperSnakeCase;

		public string Resolve(string style)
			=> style switch {
				camelCaseStyle   => _camelCase ??= ToCamelCase(Name),
				PascalCaseStyle  => _pascalCase ??= ToPascalCase(Name),
				snake_case_style => _snakeCase ??= ToSnakeCase(Name),
				UPPER_SNAKE_CASE => _upperSnakeCase ??= ToUpperSnakeCase(Name),
				_                => Resolve(DEFAULT_STYLE)
			};

		private static string ToCamelCase(string name) {
			if (string.IsNullOrEmpty(name) || char.IsLower(name[0]))
				return name;

			return char.ToLowerInvariant(name[0]) + name.Substring(1);
		}

		private static string ToPascalCase(string name) {
			if (string.IsNullOrEmpty(name) || char.IsUpper(name[0]))
				return name;

			return char.ToUpperInvariant(name[0]) + name.Substring(1);
		}

		private static string ToSnakeCase(string name) {
			if (string.IsNullOrEmpty(name))
				return name;

			var spaced = name.IndexOf(' ') >= 0 ? name.Replace(' ', '_') : name;
			for (var i = 0; i < spaced.Length; i++)
				if (char.IsUpper(spaced[i]))
					return spaced.ToLowerInvariant();

			return spaced;
		}

		private static string ToUpperSnakeCase(string name)
			=> ToSnakeCase(name).ToUpperInvariant();

		public static implicit operator string(NameResolver resolver)
			=> resolver.Name;

		public static implicit operator NameResolver(string name)
			=> new(name);

		public bool Equals(INameResolver other)
			=> other != null && Resolve(DEFAULT_STYLE) == other.Resolve(DEFAULT_STYLE);

		public override string ToString()
			=> Name;
	}
}
