import axios from "axios";
import { GetAllBooks } from "../api/GetAllBooks";
import { useState, useEffect } from "react";
import { Link } from "react-router-dom";

function GetBooks() {
  const [books, setbooks] = useState([]);
  useEffect(() => {
    async function fetchData() {
      try {
        const data = await GetAllBooks();
        console.log("response", data);

        setbooks(data || []);
      } catch (e) {
        console.log(e);
      }
    }
    fetchData();
  }, []);

  return (
    <div>
      <h1>Books pages</h1>
      <table border="1">
        <thead>
          <tr>
            <th>Title</th>
            <th>Author</th>
            <th>Publisher</th>
            <th>Quantity</th>
            <th>Publish Time</th>
            <th>Image</th>
            <th>edit</th>
          </tr>
        </thead>

        <tbody>
          {books.map((book) => (
            <tr key={book.id}>
              <td>{book.title}</td>
              <td>{book.author}</td>
              <td>{book.publisher}</td>
              <td>{book.quantity}</td>
              <td>{new Date(book.publishTime).toLocaleDateString("sv-SE")}</td>
              <td>
                <img src={book.imageUrl} width="80" height="80" />
              </td>
              <td>
                <Link to={`/UpdateBook/${book.id}`}>Update Book</Link>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
      <Link to="/AddBooks">Add Book</Link>
    </div>
  );
}
export default GetBooks;
