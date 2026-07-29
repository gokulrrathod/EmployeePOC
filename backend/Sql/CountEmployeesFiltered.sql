SELECT COUNT(*)
FROM Employees
WHERE (@search IS NULL OR Name LIKE @search OR Email LIKE @search OR Department LIKE @search);
