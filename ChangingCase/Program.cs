using System;

class Program
{
	static void Main()
	{
		string mixedCase = "Hello World! C# Programming.";

		// Convert to uppercase
		string upperCase = mixedCase.ToUpper();
		Console.WriteLine($"Uppercase: {upperCase}");
		// Output: Uppercase: HELLO WORLD! C# PROGRAMMING.

		// Convert to lowercase
		string lowerCase = mixedCase.ToLower();
		Console.WriteLine($"Lowercase: {lowerCase}");
		// Output: Lowercase: hello world! c# programming.
	}
}
