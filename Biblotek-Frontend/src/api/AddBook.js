import axios from "axios";
const API_URL = "https://localhost:7293";

export async function AddB(
  title,
  author,
  publisher,
  quantity,
  publishTime,
  imageUrl,
) {
  const token = localStorage.getItem("token");
  const formData = new FormData();

  formData.append("Title", title);
  formData.append("Author", author);
  formData.append("Publisher", publisher);
  formData.append("Quantity", quantity);
  formData.append("PublishTime", publishTime);
  formData.append("Image", imageUrl);
  const response = await axios.post(`${API_URL}/api/Books/AddBook`, formData, {
    headers: {
      Authorization: `Bearer ${token}`,
    },
  });
  return response.data;
}
