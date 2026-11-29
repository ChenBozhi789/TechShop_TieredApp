<!-- Source: https://nmit-github.github.io/SDV701/docs/resources/comment-guide (saved 2026-11-25) -->

# Comment Guide

Comments play an integral role in determining an application’s readability, documenting classes and methods and inline comments to explain code.

In a software development lifecycle, there comes a phase where every application needs to be maintained. With time, developers change and the application needs to be handled by a new set of people. Having a code that is easily understandable, makes life much easier.

The fundamental principles of commenting your code are simple:

✔️ Follow the C# style guide and use meaningful, readable naming to reduce the need to explain functionality in comments.

✔️ Make the comments concise and relevant.

✔️ Use XML comments - the comments are used by Visual Studio for generating intellisense, supporting developers to have a better understanding of the code. XML comments can use used to generate documentation with tools such as [Doxygen](https://www.doxygen.nl)

❌ DO NOT over comment - this can indicate a [code smell](https://refactoring.guru/smells/comments) if the code fragment can’t be understood without comments, try to change the code structure in a way that makes the code easier to understand.

## Types

XML Comments

In C#, you can create documentation for your code by including XML elements in special comment fields (indicated by triple slashes) in the source code directly before the code block to which the comments refer.

The documentation must be well-formed XML. If the XML is not well-formed, a warning is generated and the documentation file will contain a comment that says that an error was encountered.

Developers are free to create their own set of tags. There is a [recommended set of tags](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/xmldoc/recommended-tags-for-documentation-comments). Some of the recommended tags have special meanings:
- The `<param>` tag is used to describe parameters. If used, the compiler verifies that the parameter exists and that all parameters are described in the documentation. If the verification fails, the compiler issues a warning.
- The `cref` attribute can be attached to any tag to reference a code element. The compiler verifies that this code element exists. If the verification fails, the compiler issues a warning. The compiler respects any `using` statements when it looks for a type described in the `cref` attribute.
- The `<summary>` tag is used by IntelliSense inside Visual Studio to display additional information about a type or member.

In Visual Studio type three forward slashes (///) before a class, property or method and Visual Studio will insert the relevant empty structure for you to fill in.

```csharp
/// <summary>
///
/// </summary>
/// <value>
///
/// </value>
public IEnumerable<T> List { get => _list; }
```

### Single Line Comments

Usually used to explain the functionality of the code.

```csharp
public void ExecuteStrategy()
{
	// The work of sorting is delegated to the strategy object
	_list.Sort(_strategy);
}
```

### Multi-Line Comments

Usually used to explain the functionality of the code.

```csharp
public void ExecuteStrategy()
{
    /*
    The work of sorting is delegated to the strategy object in this case
    through the implementation of Compare(string x, string y)
    */
	_list.Sort(_strategy);
}
```

### TODO Comments

TODO comments allow you to tell Visual Studio to maintain a central list of tasks, which it reads from many different places in your code. The Task List is a floating window that shows all the TODO comments in your project.

```csharp
context1.SetStrategy(new DescendingComparer());
context1.ExecuteStrategy();
context1.PrintList();
//TODO: Add and example using List.Reverse
```

![](data:image/png;base64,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)

## Usage[#](#usage)

### File Header[#](#file-header)

Many companies or open source projects will include copyright notices in their files, commonly pointing to a license file. The example below is from the [Button](https://github.com/dotnet/winforms/blob/main/src/System.Windows.Forms/src/System/Windows/Forms/Button.cs) class in the .NET Framework opensource project we used in the course.

Depending on the project or company the header comment may also contain information such as the original author, last modification date, changes or updates.

```csharp
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

#nullable disable

using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;

namespace System.Windows.Forms
{
	// etc ....
}
```

### Class

The class documentation should explain the purpose of the class and supporting information.

```csharp
/// <summary>
/// The Context class is used to demonstrate the strategy pattern. The strategy pattern
/// can be recognized by a method that lets a nested object do the actual work, as well
/// as the setter that allows replacing that object with a different one. The context
/// isn’t responsible for selecting an appropriate algorithm for the job. Instead, the
/// client passes the desired strategy to the context.
/// </summary>
public class Context<T>
{
	// etc ...
}
```

### Property

The property documentation should give further information about the property that may not be clear from the name.

```csharp
public class Pet
{
    /// <summary>
    /// The age of the pet in years
    /// </summary>
    public int Age { get; set; }

	// etc...
}
```

### Method

```csharp
/// <summary>
/// Compares two objects and returns a value indicating whether one is less than, equal to,
/// or greater than the other.
/// </summary>
/// <param name="x">The first object to compare.</param>
/// <param name="y">The second object to compare.</param>
/// <returns>
/// A signed integer that indicates the relative values of <paramref name="x" />
/// and <paramref name="y" />, as shown in the following table.
/// <paramref name="x" /> is less than <paramref name="y" />.
/// Zero
/// <paramref name="x" /> equals <paramref name="y" />.
/// Greater than zero
/// <paramref name="x" /> is greater than <paramref name="y" />.
/// </returns>
public int Compare(Pet x, Pet y)
{
	return x.Name.CompareTo(y.Name);
}
```

## Generating Documentation[#](#generating-documentation)

[Doxygen](https://www.doxygen.nl) is a common documentation generator and static analysis tool for software source trees. When used as a documentation generator, Doxygen extracts information from XML comments within the code.

The documentation output from the [SDV601-Sorting project](https://nmit-github.github.io/SDV601/files/doxygen/sorting/namespace_sorting.html)
