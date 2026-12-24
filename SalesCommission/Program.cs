
// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// ========== CALCULATIONS ==========
decimal netSales = grossSales - returnedProducts;
decimal achievement = netSales / monthlyTarget * 100;

// ========== REPORT ==========
Console.WriteLine($"Employee Name: {employeeName}");
Console.WriteLine($"Net Sales: {netSales:N2}");
Console.WriteLine($"Target Achievement: {achievement:N2}%");
