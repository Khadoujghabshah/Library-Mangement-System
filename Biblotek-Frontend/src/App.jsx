import { Routes, Route } from "react-router-dom";
import Login from "./pages/Login";
import Register from "./pages/Register";
import GetBooks from "./pages/GetBooks";
import AddBooks from "./pages/AddBooks";
import UpdateBook from "./pages/UpdateBook";
function App() {
  return (
    <Routes>
      <Route path="/" element={<Login />} />
      <Route path="/Login" element={<Login />} />
      <Route path="/GetBooks" element={<GetBooks />} />
      <Route path="/AddBooks" element={<AddBooks />} />
      <Route path="/Register" element={<Register />} />
      <Route path="/UpdateBook/:id" element={<UpdateBook />} />
    </Routes>
  );
}

export default App;
