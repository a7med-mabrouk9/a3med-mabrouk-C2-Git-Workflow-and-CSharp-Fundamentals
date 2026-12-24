
// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}

if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedProducts;
    decimal achievement = netSales / monthlyTarget * 100;

    decimal commissionRate;

    if (achievement < 50)
    {
        commissionRate = 0;
    }
    else if (achievement < 100)
    {
        commissionRate = 2;
    }
    else if (achievement < 150)
    {
        commissionRate = 5;
    }
    else
    {
        commissionRate = 8;
    }

    decimal originalCommission = netSales * commissionRate / 100;

    decimal returnRate = 0;

    if (grossSales > 0)
    {
        returnRate = returnedProducts / grossSales * 100;
    }

    decimal deduction = 0;

    if (returnRate > 10)
    {
        deduction = originalCommission * 50 / 100;
    }

    decimal finalCommission = originalCommission - deduction;

    // ========== PERFORMANCE BONUS ==========
    decimal performanceBonus = 0;

    if (achievement >= 150 && returnRate <= 5)
    {
        performanceBonus = 3000;
    }

    // ========== FINAL COMPENSATION ==========
    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;

    // ========== PERFORMANCE STATUS ==========
    string performanceStatus;

    if (achievement >= 150)
    {
        performanceStatus = "Outstanding";
    }
    else if (achievement >= 100)
    {
        performanceStatus = "Target Achieved";
    }
    else if (achievement >= 50)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }

    // ========== REPORT ==========
    Console.WriteLine("MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine($"Employee Name: {employeeName}");
    Console.WriteLine($"Basic Salary: {basicSalary:N2}");
    Console.WriteLine($"Gross Sales: {grossSales:N2}");
    Console.WriteLine($"Returned Products: {returnedProducts:N2}");
    Console.WriteLine($"Net Sales: {netSales:N2}");
    Console.WriteLine($"Monthly Target: {monthlyTarget:N2}");
    Console.WriteLine($"Target Achievement: {achievement:N2}%");
    Console.WriteLine($"Return Rate: {returnRate:N2}%");
    Console.WriteLine($"Commission Rate: {commissionRate:N2}%");
    Console.WriteLine($"Original Commission: {originalCommission:N2}");
    Console.WriteLine($"Deduction: {deduction:N2}");
    Console.WriteLine($"Final Commission: {finalCommission:N2}");
    Console.WriteLine($"Performance Bonus: {performanceBonus:N2}");
    Console.WriteLine($"Final Monthly Compensation: {finalCompensation:N2}");
    Console.WriteLine($"Performance Status: {performanceStatus}");
}
else
{
    Console.WriteLine(errorMessage);
}
