import { useActionState } from "react";
import { useNavigate, Link } from "react-router-dom";
import "./Login.css";

const LOGIN_URL = "http://localhost:5000/api/Account/login";

type LoginState = {
    userName: string;
    error: string | null;
};

const initialState: LoginState = { userName: "", error: null };

export default function Login() {
    const navigate = useNavigate();

    const [state, formAction, isPending] = useActionState(
        async (_previous: LoginState, formData: FormData): Promise<LoginState> => {
            const userName = String(formData.get("userName") ?? "");
            const password = String(formData.get("password") ?? "");

            try {
                const response = await fetch(LOGIN_URL, {
                    method: "POST",
                    credentials: "include", // lets the browser store the Set-Cookie from the server
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify({ UserName: userName, Password: password }),
                });

                if (!response.ok) {
                    return {
                        userName,
                        error:
                            response.status === 401
                                ? "Incorrect username or password."
                                : `Sign-in failed (error ${response.status}).`,
                    };
                }

                navigate("/");
                return { userName, error: null };
            } catch {
                return {
                    userName,
                    error: "Could not reach the server.",
                };
            }
        },
        initialState
    );

    return (
        <main className="login">
            <h1 className="login__title">Sign in</h1>

            <form className="login__form" action={formAction}>
                <div className="login__field">
                    <label className="login__label" htmlFor="userName">
                        Username
                    </label>
                    <input
                        className="login__input"
                        id="userName"
                        name="userName"
                        type="text"
                        autoComplete="username"
                        defaultValue={state.userName}
                        required
                    />
                </div>

                <div className="login__field">
                    <label className="login__label" htmlFor="password">
                        Password
                    </label>
                    <input
                        className="login__input"
                        id="password"
                        name="password"
                        type="password"
                        autoComplete="current-password"
                        required
                    />
                </div>

                {state.error && (
                    <p className="login__error" role="alert">
                        {state.error}
                    </p>
                )}

                <button className="login__button" type="submit" disabled={isPending}>
                    {isPending ? "Signing in..." : "Sign in"}
                </button>

                <p className="login__signup">
                    Don't have an account yet? <Link to="/signup">Sign up</Link>
                </p>
            </form>
        </main>
    );
}