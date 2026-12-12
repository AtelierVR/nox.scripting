using System;
using System.Collections.Generic;

namespace Nox.Scripting {
	public interface IScriptEvent {
		string Name { get; }

		void On(Action<object[]> handler);

		void Once(Action<object[]> handler);

		void Off(Action<object[]> handler = null);

		void Emit(params object[] args);
	}

	public interface IScript {
		string Name { get; }

		IReadOnlyList<string> EventNames { get; }

		bool HasEvent(string name);

		IScriptEvent GetEvent(string name);

		IScriptEvent this[string name] { get; }
	}
}
