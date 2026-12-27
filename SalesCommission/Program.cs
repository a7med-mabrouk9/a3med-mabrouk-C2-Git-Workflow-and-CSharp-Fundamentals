// ========== CONSTANTS ==========
const decimal FIRST_ACHIEVEMENT_LEVEL = 50m;
const decimal SECOND_ACHIEVEMENT_LEVEL = 100m;
const decimal THIRD_ACHIEVEMENT_LEVEL = 150m;

const decimal FIRST_COMMISSION_RATE = 0m;
const decimal SECOND_COMMISSION_RATE = 2m;
const decimal THIRD_COMMISSION_RATE = 5m;
const decimal FOURTH_COMMISSION_RATE = 8m;

const decimal RETURN_DEDUCTION_THRESHOLD = 10m;
const decimal RETURN_DEDUCTION_RATE = 50m;

const decimal BONUS_ACHIEVEMENT_THRESHOLD = 150m;
const decimal BONUS_RETURN_LIMIT = 5m;
const decimal BONUS_AMOUNT = 2000m;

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

    if (achievement < FIRST_ACHIEVEMENT_LEVEL)
    {
        commissionRate = FIRST_COMMISSION_RATE;
    }
    else if (achievement < SECOND_ACHIEVEMENT_LEVEL)
    {
        commissionRate = SECOND_COMMISSION_RATE;
    }
    else if (achievement < THIRD_ACHIEVEMENT_LEVEL)
    {
        commissionRate = THIRD_COMMISSION_RATE;
    }
    else
    {
        commissionRate = FOURTH_COMMISSION_RATE;
    }

    decimal originalCommission = netSales * commissionRate / 100;

    decimal returnRate = 0;

    if (grossSales > 0)
    {
        returnRate = returnedProducts / grossSales * 100;
    }

    decimal deduction = 0;

    if (returnRate > RETURN_DEDUCTION_THRESHOLD)
    {
        deduction = originalCommission * RETURN_DEDUCTION_RATE / 100;
    }

    decimal finalCommission = originalCommission - deduction;

    // ========== PERFORMANCE BONUS ==========
    decimal performanceBonus = 0;

    if (achievement >= BONUS_ACHIEVEMENT_THRESHOLD &&
        returnRate <= BONUS_RETURN_LIMIT)
    {
        performanceBonus = BONUS_AMOUNT;
    }

    // ========== FINAL COMPENSATION ==========
    decimal finalCompensation =
        basicSalary + finalCommission + performanceBonus;

    // ========== PERFORMANCE STATUS ==========
    string performanceStatus;

    if (achievement >= THIRD_ACHIEVEMENT_LEVEL)
    {
        performanceStatus = "Outstanding";
    }
    else if (achievement >= SECOND_ACHIEVEMENT_LEVEL)
    {
        performanceStatus = "Target Achieved";
    }
    else if (achievement >= FIRST_ACHIEVEMENT_LEVEL)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }

    // ========== REPORT ==========
    const string separator = "==================================================";
    const string line = "--------------------------------------------------";

    Console.WriteLine(separator);
    Console.WriteLine("          MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine(separator);

    Console.WriteLine("Employee Name".PadRight(30) + ": " + employeeName);
    Console.WriteLine("Basic Salary".PadRight(30) + $": {basicSalary:N2} EGP");
    Console.WriteLine(line);

    Console.WriteLine("Gross Sales".PadRight(30) + $": {grossSales:N2} EGP");
    Console.WriteLine("Returned Products".PadRight(30) + $": {returnedProducts:N2} EGP");
    Console.WriteLine("Net Sales".PadRight(30) + $": {netSales:N2} EGP");
    Console.WriteLine("Monthly Target".PadRight(30) + $": {monthlyTarget:N2} EGP");
    Console.WriteLine("Target Achievement".PadRight(30) + $": {achievement:N2}%");
    Console.WriteLine("Return Rate".PadRight(30) + $": {returnRate:N2}%");
    Console.WriteLine(line);

    Console.WriteLine("Commission Rate".PadRight(30) + $": {commissionRate:0.##}%");
    Console.WriteLine("Original Commission".PadRight(30) + $": {originalCommission:N2} EGP");
    Console.WriteLine("Commission Deduction".PadRight(30) + $": {deduction:N2} EGP");
    Console.WriteLine("Final Commission".PadRight(30) + $": {finalCommission:N2} EGP");
    Console.WriteLine("Performance Bonus".PadRight(30) + $": {performanceBonus:N2} EGP");
    Console.WriteLine(line);

    Console.WriteLine("Final Compensation".PadRight(30) + $": {finalCompensation:N2} EGP");
    Console.WriteLine("Performance Status".PadRight(30) + ": " + performanceStatus);

    Console.WriteLine(separator);
}
else
{
    Console.WriteLine(errorMessage);
}