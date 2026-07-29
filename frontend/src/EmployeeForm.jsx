import { useEffect, useState } from "react";

const emptyEmployee = { name: "", email: "", department: "", salary: "" };

export default function EmployeeForm({ editingEmployee, onSave, onCancel }) {
  const [form, setForm] = useState(emptyEmployee);

  useEffect(() => {
    setForm(editingEmployee ?? emptyEmployee);
  }, [editingEmployee]);

  function handleChange(e) {
    const { name, value } = e.target;
    setForm((f) => ({ ...f, [name]: value }));
  }

  function handleSubmit(e) {
    e.preventDefault();
    onSave({ ...form, salary: Number(form.salary) });
  }

  return (
    <form className="card" onSubmit={handleSubmit}>
      <h2>{editingEmployee ? "Edit Employee" : "Add Employee"}</h2>
      <label>
        Name
        <input name="name" value={form.name} onChange={handleChange} required />
      </label>
      <label>
        Email
        <input
          type="email"
          name="email"
          value={form.email}
          onChange={handleChange}
          required
        />
      </label>
      <label>
        Department
        <input
          name="department"
          value={form.department}
          onChange={handleChange}
          required
        />
      </label>
      <label>
        Salary
        <input
          type="number"
          name="salary"
          value={form.salary}
          onChange={handleChange}
          required
          min="0"
        />
      </label>
      <div className="row">
        <button type="submit">{editingEmployee ? "Update" : "Create"}</button>
        {editingEmployee && (
          <button type="button" className="secondary" onClick={onCancel}>
            Cancel
          </button>
        )}
      </div>
    </form>
  );
}
