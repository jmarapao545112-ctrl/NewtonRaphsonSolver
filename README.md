# Newton-Raphson Solver

## Project Overview

Newton-Raphson Solver is a Windows desktop application developed using
C# and Windows Forms. 

The application accepts a function, an initial value, and a user-defined
stopping error (Ea). It calculates the first and second derivatives,
performs the convergence test, and displays the iteration process in a
table.

## Technologies Used

-   **Programming language:** C#
-   **GUI framework:** Windows Forms
-   **Target framework:** .NET 8.0 for Windows
-   **Mathematics library:** AngouriMath 2.10.0

AngouriMath is used for parsing mathematical expressions, symbolic
differentiation, and evaluating the function and its derivatives. The
Newton-Raphson iteration and convergence-test logic are implemented in
the application code.

## Main Features

-   Enter a mathematical function using the variable `x`.
-   Automatically calculate and display the first derivative, (f'(x)),
    and second derivative, (f''(x)).
-   Enter an initial value for the convergence test and iteration
    process.
-   Evaluate the convergence condition using the displayed
    convergence-test expression.
-   Enter a stopping error (Ea) to determine when the iteration process
    should stop.
-   Display the iteration number, current approximation, next
    approximation, function value, first derivative, and Ea in an
    iteration table.
-   Clear the inputs and calculated results.
-   Load a sample problem to try the application.

**Stopping condition:** The user-defined Ea is the stopping criterion. A
fixed internal iteration limit is retained only as a safety measure to
prevent the application from running indefinitely; it is not an
additional user input.

## Requirements

-   Windows 10 or later
-   Visual Studio 2022 (or another compatible .NET 8 development
    environment)
-   .NET 8.0 SDK
-   Internet connection for the initial NuGet package restore, if the
    package is not already cached

## How to Open and Run the Project

1.  Extract the project folder.
2.  Open `NewtonRaphsonSolver.sln` in Visual Studio.
3.  Allow Visual Studio to restore the NuGet packages.
4.  Select the `NewtonRaphsonSolver` project as the startup project if
    it is not already selected.
5.  Build the solution.
6.  Press **F5** or select **Start** to run the application.

## How to Use the Application

1.  Enter a mathematical function in the Function field. Use `x` as the
    variable.
2.  Enter the initial value.
3.  Enter the desired stopping error (Ea).
4.  Click **Calculate**.
5.  Review the automatically generated derivatives and convergence-test
    result.
6.  Review the iteration table to follow the successive approximations
    and their corresponding values.
7.  Use **Load Sample** to populate the fields with an example, or
    **Clear** to reset the application.

## Sample Problem

Use the following example to test the application:

  Input                 Value
  --------------------- ---------------
  Function              `x^3 - x - 1`
  Initial value         `1.5`
  Stopping error (Ea)   `0.0001`

The approximate root of this equation is **1.324718**. The displayed
iteration results depend on the stopping-error definition and rounding
implemented in the application.

## Project Structure

``` text
NUMERICAL PROJECT/
├── NewtonRaphsonSolver.sln
└── NewtonRaphsonSolver/
    ├── NewtonRaphsonSolver.csproj
    ├── Program.cs
    ├── Form1.cs
    ├── Form1.Designer.cs
    └── Form1.resx
```

## Dependency

The project uses the NuGet package:

-   `AngouriMath` version `2.10.0`

The package is declared in `NewtonRaphsonSolver.csproj` and is restored
automatically when the solution is opened or built with NuGet enabled.
