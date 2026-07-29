INSERT INTO Employees (Name, Email, Department, Salary)
VALUES (@name, @email, @department, @salary);
SELECT last_insert_rowid();
