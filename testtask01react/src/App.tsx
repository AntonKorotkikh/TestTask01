import {lazy, useEffect, useState} from "react";
import {Routes, Route, Navigate} from 'react-router-dom';

const Login = lazy(() => import("./pages/Login.tsx"));
const Signup = lazy(() => import("./pages/Signup.tsx"));
const Page404 = lazy(() => import("./pages/Page404.tsx"));
const Home = lazy(() => import("./pages/Home.tsx"));

export default function App() {
    const [authStatus, setAuthStatus] = useState<"checking" | "loggedIn" | "loggedOut" | "unknown">("checking");

    useEffect(() => {
        fetch("http://localhost:5000/api/UserData", { credentials: "include" })
            .then((res) => {
                if (res.status === 401)
                    setAuthStatus("loggedOut");
                else if (res.ok)
                    setAuthStatus("loggedIn");
                else
                    setAuthStatus("unknown");
            })
            .catch(() => setAuthStatus("unknown"));
    }, []);

    if (authStatus === "checking")
        return;

    return (
      <Routes>
          <Route path="/" element={authStatus === "loggedIn" ? <Home /> : <Navigate to="/login" />} />
          <Route path="/login" element={<Login />} />
          <Route path="/signup" element={<Signup />} />
          <Route path="*" element={<Page404 />} />
      </Routes>
  )
}