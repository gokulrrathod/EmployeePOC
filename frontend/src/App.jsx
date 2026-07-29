import { useState } from "react";
import LoginForm from "./LoginForm";
import EmployeeDashboard from "./EmployeeDashboard";
import "./App.css";

export default function App() {
  const [loggedIn, setLoggedIn] = useState(!!localStorage.getItem("token"));

  return (
    <div className="app">
      {loggedIn ? (
        <EmployeeDashboard onLogout={() => setLoggedIn(false)} />
      ) : (
        <LoginForm onLoggedIn={() => setLoggedIn(true)} />
      )}
    </div>
  );
}
