// WSU-COS 108 Application Design and Software Productivity Laboratory
// FixIt  |  Program.cs: where the program starts. All the work is in Shell, so that tests can drive it too.
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
using FixIt.App;

// When the input comes from a file (fixit < script.txt), each command is printed after its prompt, so the output
// reads like a session typed at the keyboard.
return Shell.Run(args, Console.In, Console.Out, echo: Console.IsInputRedirected);
