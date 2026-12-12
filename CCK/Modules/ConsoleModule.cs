using Nox.CCK.Utils;
using Nox.Scripting;
using UnityEngine;
using NoxLogger = Nox.CCK.Utils.Logger;

namespace Nox.CCK.Scripting.Modules {
	/// <summary>
	/// Scripting module <c>"console"</c> — debug logging.
	/// <code>
	/// import { log, warn, error } from 'console';
	/// log("hello", someValue);
	/// </code>
	/// </summary>
	public static class ConsoleModule {
		public static readonly IScriptingModuleDefinition Module =
			ScriptingModuleBuilder.Create("console")
				.WithTags("session")
				.AddMethod("log", (ctx, args) => {
					NoxLogger.Log(
						BuildMessage(args),
						ctx.ScriptObject,
						Tag(ctx.ScriptObject));
					return null;
				})
				.AddMethod("warn", (ctx, args) => {
					NoxLogger.LogWarning(
						BuildMessage(args),
						ctx.ScriptObject,
						Tag(ctx.ScriptObject));
					return null;
				})
				.AddMethod("error", (ctx, args) => {
					NoxLogger.LogError(
						BuildMessage(args),
						ctx.ScriptObject,
						Tag(ctx.ScriptObject));
					return null;
				})
				.Build();

		/// <summary>Builds the log line for the given script arguments.</summary>
		private static string BuildMessage(object[] args)
			=> ScriptingLogFormatter.Build(args);

		private static string Tag(GameObject obj)
			=> obj != null ? $"Script_{obj.GetId()}" : "Script";
	}
}
