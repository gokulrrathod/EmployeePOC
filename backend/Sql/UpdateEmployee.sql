UPDATE Employees
SET Name = @name, Email = @email, Department = @department, Salary = @salary
WHERE Id = @id;
