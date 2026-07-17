import { useState } from "react";
import { Link } from "react-router-dom";
import { AddB } from "../api/AddBook";
import { useNavigate } from "react-router-dom";

function AddBooks() {
  const [title, settitle] = useState("");
  const [author, setauthor] = useState("");
  const [publisher, setpublisher] = useState("");
  const [quantity, setquantity] = useState(0);
  const [publishTime, setpublishTime] = useState("");
  const [imageUrl, setimageUrl] = useState(null);
  const navigate = useNavigate();
  async function handelsubmit(e) {
    e.preventDefault();
    try {
      const token = localStorage.getItem("token");
      if (token != null) {
        const data = await AddB(
          title,
          author,
          publisher,
          quantity,
          publishTime,
          imageUrl,
        );

        alert("Added successfly");
        navigate("/GetBooks");
      } else {
        navigate("/Login");
      }
    } catch (e) {
      console.log(e);
    }

    settitle("");
    setauthor("");
    setpublisher("");
    setquantity("");
    setpublishTime("");
    setimageUrl(null);
  }

  return (
    <>
      <h1>Add Book</h1>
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
          type="date"
          placeholder="PublishTime"
          value={publishTime}
          onChange={(e) => setpublishTime(e.target.value)}
        />
        <input
          type="file"
          accept="image/*"
          onChange={(e) => setimageUrl(e.target.files[0])}
        />
        <button type="submit">Add Book</button>
      </form>
    </>
  );
}
export default AddBooks;
