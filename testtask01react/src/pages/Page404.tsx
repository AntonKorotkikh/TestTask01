import { Link } from "react-router-dom";

export default function Page404() {
    return (
        <>
            <h1>404: Page not found</h1>
            <Link to="/">Return to the home page</Link>
        </>
    );
}