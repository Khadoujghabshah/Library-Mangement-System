import { useState, useEffect } from "react";
import { Link } from "react-router-dom";
import { Updatebook } from "../api/Updatebook";
import { useNavigate } from "react-router-dom";
import { useParams } from "react-router-dom";
import axios from "axios";

function UpdateBook() {
  const { id } = useParams();
  const [title, settitle] = useState("");
  const [author, setauthor] = useState("");
  const [publisher, setpublisher] = useState("");
  const [quantity, setquantity] = useState(0);
  const [publishTime, setpublishTime] = useState("");
  const [imageUrl, setimageUrl] = useState(null);
  const [preview, setpreview] = useState("");
  const navigate = useNavigate();
  useEffect(() => {
    const fetchBook = async () => {
      const res = await axios.get(`https://localhost:7293/api/Books/${id}`);

      const book = res.data;

      settitle(book.title || "");
      setauthor(book.author || "");
      setpublisher(book.publisher || "");
      setquantity(book.quantity || 0);
      setpublishTime(book.publishTime || "");

      setpreview(book.imageUrl);
    };

    fetchBook();
  }, [id]);

  async function handelsubmit(e) {
    e.preventDefault();
    try {
      const token = localStorage.getItem("token");
      if (token != null) {
        const data = await Updatebook(
          id,
          title,
          author,
          publisher,
          quantity,
          publishTime,
          imageUrl,
        );

        alert("Updated successfly");
        navigate("/GetBooks");
      } else {
        navigate("/Login");
        return;
      }
    } catch (e) {
      console.log(e);
    }
  }

  return (
    <>
      <h1>Update Book</h1>

      <form onSubmit={handelsubmit}>
        <input
          type="text"
          placeholder="Title"
          value={title}
          onChange={(e) => settitle(e.target.value)}
        />
        <input
          type="text"
          placeholder="Author"
          value={author}
          onChange={(e) => setauthor(e.target.value)}
        />
        <input
          type="text"
          placeholder="Publisher"
          value={publisher}
          onChange={(e) => setpublisher(e.target.value)}
        />
        <input
          type="number"
          placeholder="Quantity"
          value={quantity}
          onChange={(e) => setquantity(e.target.value)}
        />
        <input
          type="datetime-local"
          placeholder="PublishTime"
          value={publishTime}
          onChange={(e) => setpublishTime(e.target.value)}
        />
        <input
          type="file"
          accept="image/*"
          onChange={(e) => setimageUrl(e.target.files[0])}
        />
        <button type="submit">Update Book</button>
      </form>
    </>
  );
}
export default UpdateBook;
