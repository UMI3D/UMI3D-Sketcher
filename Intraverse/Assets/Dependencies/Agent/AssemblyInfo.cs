using System.Runtime.CompilerServices;

#if UNITY_EDITOR
// allows to tests internal methods in test assembly
[assembly: InternalsVisibleTo("com.inetum.agent.tests")]
[assembly: InternalsVisibleTo("DynamicProxyGenAssembly2")]
#endif