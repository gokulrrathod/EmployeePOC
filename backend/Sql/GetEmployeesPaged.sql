SELECT Id, Name, Email, Department, Salary
FROM Employees
WHERE (@search IS NULL OR Name LIKE @search OR Email LIKE @search OR Department LIKE @search)
ORDER BY Id
LIMIT @pageSize OFFSET @offset;
