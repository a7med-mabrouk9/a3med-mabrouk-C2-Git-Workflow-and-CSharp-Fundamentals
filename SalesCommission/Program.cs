
// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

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

// ========== REPORT ==========
Console.WriteLine($"Employee Name: {employeeName}");
Console.WriteLine($"Net Sales: {netSales:N2}");
Console.WriteLine($"Target Achievement: {achievement:N2}%");
Console.WriteLine($"Commission Rate: {commissionRate:N2}%");
Console.WriteLine($"Original Commission: {originalCommission:N2}");
