import axios from "axios";
const API_URL = "https://localhost:7293";
export async function GetAllBooks() {
  const response = await axios.get(`${API_URL}/api/Books/AllBooks`);
  return response.data || [];
}
