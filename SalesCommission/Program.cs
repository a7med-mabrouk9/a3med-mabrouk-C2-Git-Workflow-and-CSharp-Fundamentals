// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========

// ========== CALCULATIONS ==========
// Net sales
decimal netSales = grossSales - returnedProducts;

// ========== REPORT ==========
Console.WriteLine($"Employee Name: {employeeName}");
Console.WriteLine($"Basic Salary: {basicSalary:N2}");
Console.WriteLine($"Gross Sales: {grossSales:N2}");
Console.WriteLine($"Returned Products: {returnedProducts:N2}");
Console.WriteLine($"Net Sales: {netSales:N2}");
Console.WriteLine($"Monthly Target: {monthlyTarget:N2}");