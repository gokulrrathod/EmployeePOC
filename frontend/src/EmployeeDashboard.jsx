import { useEffect, useState } from "react";
import {
  createEmployee,
  deleteEmployee,
  getEmployees,
  updateEmployee,
} from "./api";
import EmployeeForm from "./EmployeeForm";

const PAGE_SIZE = 5;

export default function EmployeeDashboard({ onLogout }) {
  const [employees, setEmployees] = useState([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [search, setSearch] = useState("");
  const [editingEmployee, setEditingEmployee] = useState(null);
  const [error, setError] = useState("");
  const [formKey, setFormKey] = useState(0);

  const totalPages = Math.max(1, Math.ceil(totalCount / PAGE_SIZE));

  async function load() {
    try {
      const result = await getEmployees(page, PAGE_SIZE, search);
      setEmployees(result.items);
      setTotalCount(result.totalCount);
    } catch (err) {
      setError(err.message);
    }
  }

  useEffect(() => {
    load();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [page, search]);

  async function handleSave(employee) {
    setError("");
    try {
      if (editingEmployee) {
        await updateEmployee(editingEmployee.id, employee);
      } else {
        await createEmployee(employee);
      }
      setEditingEmployee(null);
      setFormKey((k) => k + 1);
      await load();
    } catch (err) {
      setError(err.message);
    }
  }

  async function handleDelete(id) {
    if (!confirm("Delete this employee?")) return;
    setError("");
    try {
      await deleteEmployee(id);
      await load();
    } catch (err) {
      setError(err.message);
    }
  }

  function handleLogout() {
    localStorage.removeItem("token");
    onLogout();
  }

  return (
    <div className="dashboard">
      <div className="header">
        <h1>Employees</h1>
        <button className="secondary" onClick={handleLogout}>
          Logout
        </button>
      </div>

      {error && <p className="error">{error}</p>}

      <EmployeeForm
        key={formKey}
        editingEmployee={editingEmployee}
        onSave={handleSave}
        onCancel={() => setEditingEmployee(null)}
      />

      <div className="card">
        <input
          className="search"
          placeholder="Search by name, email, or department..."
          value={search}
          onChange={(e) => {
            setPage(1);
            setSearch(e.target.value);
          }}
        />

        <table>
          <thead>
            <tr>
              <th>Name</th>
              <th>Email</th>
              <th>Department</th>
              <th>Salary</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {employees.map((emp) => (
              <tr key={emp.id}>
                <td>{emp.name}</td>
                <td>{emp.email}</td>
                <td>{emp.department}</td>
                <td>{emp.salary.toLocaleString()}</td>
                <td className="actions">
                  <button onClick={() => setEditingEmployee(emp)}>Edit</button>
                  <button className="danger" onClick={() => handleDelete(emp.id)}>
                    Delete
                  </button>
                </td>
              </tr>
            ))}
            {employees.length === 0 && (
              <tr>
                <td colSpan={5} className="empty">
                  No employees found.
                </td>
              </tr>
            )}
          </tbody>
        </table>

        <div className="pagination">
          <button disabled={page <= 1} onClick={() => setPage((p) => p - 1)}>
            Previous
          </button>
          <span>
            Page {page} of {totalPages} ({totalCount} total)
          </span>
          <button
            disabled={page >= totalPages}
            onClick={() => setPage((p) => p + 1)}
          >
            Next
          </button>
        </div>
      </div>
    </div>
  );
}
