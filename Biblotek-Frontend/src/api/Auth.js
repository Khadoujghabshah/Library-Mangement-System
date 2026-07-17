import axios from "axios";
const API_URL = "https://localhost:7293"; 
export async function loginUser(username, password) {
  const response = await axios.post(`${API_URL}/api/Auth/login`, {
    UserName: username,
    PassWord: password,
  });

  return response.data;
}
