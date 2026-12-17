// The module system implementation moved from Prism.Wpf to Prism.Core.
// These forwards keep assemblies compiled against Prism.Wpf working.
using System.Runtime.CompilerServices;

[assembly: TypeForwardedTo(typeof(Prism.Modularity.ModuleInfo))]
[assembly: TypeForwardedTo(typeof(Prism.Modularity.ModuleInfoGroup))]
[assembly: TypeForwardedTo(typeof(Prism.Modularity.ModuleInfoGroupExtensions))]
[assembly: TypeForwardedTo(typeof(Prism.Modularity.ModuleInitializer))]
[assembly: TypeForwardedTo(typeof(Prism.Modularity.ModuleManager))]
[assembly: TypeForwardedTo(typeof(Prism.Modularity.IModuleTypeLoader))]
[assembly: TypeForwardedTo(typeof(Prism.Modularity.IModuleGroupsCatalog))]
[assembly: TypeForwardedTo(typeof(Prism.Modularity.IModuleCatalogExtensions))]
[assembly: TypeForwardedTo(typeof(Prism.Modularity.ModuleTypeLoaderNotFoundException))]
[assembly: TypeForwardedTo(typeof(Prism.Modularity.FileModuleTypeLoader))]
[assembly: TypeForwardedTo(typeof(Prism.Modularity.AssemblyResolver))]
[assembly: TypeForwardedTo(typeof(Prism.Modularity.IAssemblyResolver))]
[assembly: TypeForwardedTo(typeof(Prism.Modularity.ModuleAttribute))]
[assembly: TypeForwardedTo(typeof(Prism.Modularity.ModuleCatalog))]
[assembly: TypeForwardedTo(typeof(Prism.Modularity.DirectoryModuleCatalog))]
[assembly: TypeForwardedTo(typeof(System.Collections.ObjectModel.CollectionExtensions))]
