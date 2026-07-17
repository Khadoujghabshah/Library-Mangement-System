import { Link } from "react-router-dom";
import { useState } from "react";
import { loginUser } from "../api/auth";
import { useNavigate } from "react-router-dom";
import axios from "axios";
function Login() {
  const [username, setusername] = useState("");
  const [password, setpassword] = useState("");

  const navigate = useNavigate();
  async function handelsubmit(e) {
    e.preventDefault();

    try {
      const data = await loginUser(username, password);

      localStorage.setItem("token", data.token);
      navigate("/GetBooks");
    } catch (error) {
      console.log("Login faild", error);
    }
  }
  return (
    <>
      <h1>Login Page</h1>
      <form onSubmit={handelsubmit}>
        <input
          type="text"
          placeholder="username"
          value={username}
          onChange={(e) => setusername(e.target.value)}
        />
        <input
          type="password"
          placeholder="password"
          value={password}
          onChange={(e) => setpassword(e.target.value)}
        />
        <button type="submit">Login</button>
      </form>
      <Link to="/Register">Create account</Link>
    </>
  );
}
export default Login;
