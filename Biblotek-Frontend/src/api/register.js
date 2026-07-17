import axios from "axios";
const API_URL = "https://localhost:7293";
export async function RegisterUser(
  fname,
  lname,
  username,
  password,
  email,
  phone,
) {
  const response = await axios.post(`${API_URL}/api/Auth/register`, {
    FirstName: fname,
    LastName: lname,
    UserName: username,
    PassWord: password,

    Phone: phone,
    Email: email,
  });
  return response.data;
}
