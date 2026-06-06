using InterpreterSample;

Context context = new();
context.Assign("basePrice", 120);
context.Assign("serviceFee", 15);
context.Assign("discount", 20);

// Interprets the expression: (basePrice + serviceFee) - discount
IExpression expression = new SubtractExpression(
    new AddExpression(
        new VariableExpression("basePrice"),
        new VariableExpression("serviceFee")),
    new VariableExpression("discount"));

int finalPrice = expression.Interpret(context);

Console.WriteLine("Expression: (basePrice + serviceFee) - discount");
Console.WriteLine($"Final price: {finalPrice}");
