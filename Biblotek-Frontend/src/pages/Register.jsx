import { Link } from "react-router-dom";
import { useState } from "react";
import axios from "axios";
import { useNavigate } from "react-router-dom";
import { RegisterUser } from "../api/register";

function Register() {
  const [fname, setfirstname] = useState("");
  const [lname, setlastname] = useState("");
  const [username, setusername] = useState("");
  const [password, setpassword] = useState("");
  const [email, setemail] = useState("");
  const [phone, setphone] = useState("");
  const navigate = useNavigate();
  async function HandelSubmit(e) {
    e.preventDefault();
    navigate("/Login");
    try {
      const data = await RegisterUser(
        fname,
        lname,
        username,
        password,
        email,
        phone,
      );
      console.log("response", data);
    } catch (e) {
      console.log(e);
    }
  }
  return (
    <div>
      <h1>Register Page</h1>

      <form onSubmit={HandelSubmit}>
        <input
          type="text"
          placeholder="First Name"
          value={fname}
          onChange={(e) => setfirstname(e.target.value)}
        />
        <input
          type="text"
          placeholder="Last Name"
          value={lname}
          onChange={(e) => setlastname(e.target.value)}
        />
        <input
          type="text"
          placeholder="user Name"
          value={username}
          onChange={(e) => setusername(e.target.value)}
        />
        <input
          type="password"
          placeholder="password"
          value={password}
          onChange={(e) => setpassword(e.target.value)}
        />
        <input
          type="text"
          placeholder="Email"
          value={email}
          onChange={(e) => setemail(e.target.value)}
        />
        <input
          type="text"
          placeholder="Phone Number"
          value={phone}
          onChange={(e) => setphone(e.target.value)}
        />
        <button type="submit">Register</button>
      </form>
      <p>
        Har Account <Link to="/login"> Login </Link>
      </p>
    </div>
  );
}

export default Register;
