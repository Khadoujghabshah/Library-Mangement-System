import axios from "axios";

const API_URL = "https://localhost:7293";

export async function Updatebook(
  id,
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
  if (imageUrl) {
    formData.append("Image", imageUrl);
  }
  const response = await axios.put(`${API_URL}/api/Books/${id}`, formData, {
    headers: {
      Authorization: `Bearer ${token}`,
    },
  });
  return response.data;
}
