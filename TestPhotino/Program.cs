Console.WriteLine("Hello, World!");

var asm = System.Reflection.Assembly.LoadFrom(@"C:\Users\lucas\.nuget\packages\photino.net\4.0.16\lib\net8.0\Photino.NET.dll");
foreach (var type in asm.GetExportedTypes()) {
    if (type.Name.Contains("Window"))
        Console.WriteLine($"{type.Namespace}.{type.Name}");
}
