import { useActionState, useState } from "react";
import { Link } from "react-router-dom";
import "./Signup.css";

const REGISTER_URL = "http://localhost:5000/api/Account/register";

type SignupState = {
    status: "idle" | "success";
    userName: string;
    email: string;
    error: string | null;
};

const initialState: SignupState = {
    status: "idle",
    userName: "",
    email: "",
    error: null,
};

const passwordRules = [
    {
        test: (value: string) => value.length >= 6,
        message: "The password must be at least 6 characters.",
    },
    {
        test: (value: string) => /[^A-Za-z0-9]/.test(value),
        message:
            "The password must have at least one special (non-alphanumeric) character.",
    },
    {
        test: (value: string) => /[a-z]/.test(value),
        message:
            "The password must have at least one lowercase ('a'-'z') letter.",
    },
    {
        test: (value: string) => /[A-Z]/.test(value),
        message:
            "The password must have at least one uppercase ('A'-'Z') letter.",
    },
];

function getUnmetPasswordRules(value: string): string[] {
    return passwordRules
        .filter((rule) => !rule.test(value))
        .map((rule) => rule.message);
}

const maxBirthday = formatIsoDate(new Date());

function formatIsoDate(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");
    return `${year}-${month}-${day}`;
}

// Checks the shape and that the date exists (rejects values like 2000-02-30).
function isValidBirthday(value: string): boolean {
    const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(value);
    if (!match) return false;

    const year = Number(match[1]);
    const month = Number(match[2]);
    const day = Number(match[3]);
    const date = new Date(Date.UTC(year, month - 1, day));

    return (
        date.getUTCFullYear() === year &&
        date.getUTCMonth() === month - 1 &&
        date.getUTCDate() === day
    );
}

export default function Signup() {
    const [birthday, setBirthday] = useState("");
    const [password, setPassword] = useState("");

    const unmetPasswordRules = getUnmetPasswordRules(password);
    const isPasswordStrong = unmetPasswordRules.length === 0;

    const [state, formAction, isPending] = useActionState(
        async (_previous: SignupState, formData: FormData): Promise<SignupState> => {
            const userName = String(formData.get("userName") ?? "");
            const email = String(formData.get("email") ?? "");
            const passwordValue = String(formData.get("password") ?? "");
            const birthdayValue = String(formData.get("birthday") ?? "");

            if (getUnmetPasswordRules(passwordValue).length > 0) {
                return {
                    status: "idle",
                    userName,
                    email,
                    error: "The password does not meet the requirements.",
                };
            }

            if (!isValidBirthday(birthdayValue)) {
                return {
                    status: "idle",
                    userName,
                    email,
                    error: "Enter a real date in yyyy-mm-dd format.",
                };
            }

            try {
                const response = await fetch(REGISTER_URL, {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify({
                        UserName: userName,
                        Email: email,
                        Password: passwordValue,
                        Birthday: birthdayValue,
                    }),
                });

                if (!response.ok) {
                    return {
                        status: "idle",
                        userName,
                        email,
                        error:
                            `Sign-up failed (error ${response.status}).`,
                    };
                }

                return { status: "success", userName, email, error: null };
            } catch {
                return {
                    status: "idle",
                    userName,
                    email,
                    error: "Could not reach the server.",
                };
            }
        },
        initialState
    );

    if (state.status === "success") {
        return (
            <main className="signup">
                <h1 className="signup__title">Account created</h1>
                <p className="signup__success">
                    You can now <Link className="signup__link" to="/login">sign in</Link>.
                </p>
            </main>
        );
    }

    return (
        <main className="signup">
            <h1 className="signup__title">Create account</h1>

            <form className="signup__form" action={formAction}>
                <div className="signup__field">
                    <label className="signup__label" htmlFor="userName">
                        Username
                    </label>
                    <input
                        className="signup__input"
                        id="userName"
                        name="userName"
                        type="text"
                        autoComplete="username"
                        defaultValue={state.userName}
                        required
                    />
                </div>

                <div className="signup__field">
                    <label className="signup__label" htmlFor="email">
                        Email
                    </label>
                    <input
                        className="signup__input"
                        id="email"
                        name="email"
                        type="email"
                        autoComplete="email"
                        defaultValue={state.email}
                        required
                    />
                </div>

                <div className="signup__field">
                    <label className="signup__label" htmlFor="password">
                        Password
                    </label>
                    <input
                        className="signup__input"
                        id="password"
                        name="password"
                        type="password"
                        autoComplete="new-password"
                        value={password}
                        onChange={(event) => setPassword(event.target.value)}
                        required
                    />
                </div>

                <div className="signup__field">
                    <label className="signup__label" htmlFor="birthday">
                        Birthday
                    </label>
                    <input
                        className="signup__input"
                        id="birthday"
                        name="birthday"
                        type="date"
                        value={birthday}
                        max={maxBirthday}
                        onChange={(event) => setBirthday(event.target.value)}
                        required
                    />
                </div>

                {password.length > 0 && unmetPasswordRules.length > 0 && (
                    <ul className="signup__rules" aria-live="polite">
                        {unmetPasswordRules.map((message) => (
                            <li key={message}>{message}</li>
                        ))}
                    </ul>
                )}

                {state.error && (
                    <p className="signup__error" role="alert">
                        {state.error}
                    </p>
                )}

                <button
                    className="signup__button"
                    type="submit"
                    disabled={isPending || !isPasswordStrong}
                >
                    {isPending ? "Creating account..." : "Create account"}
                </button>
            </form>
        </main>
    );
}