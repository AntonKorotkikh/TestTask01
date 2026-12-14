import {useActionState, useEffect, useState} from "react";
import "./Region.css";
import "./InfoRegion.css";

const API_BASE_URL = "http://localhost:5000/api";

interface UserData {
    id: number;
    birthday: string; // "yyyy-mm-dd"
}

/** Parses a "yyyy-mm-dd" string as a local date, avoiding UTC day shifts. */
function parseIsoDate(value: string): Date | null {
    const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(value);
    if (!match) return null;

    const year = Number(match[1]);
    const monthIndex = Number(match[2]) - 1;
    const day = Number(match[3]);
    const date = new Date(year, monthIndex, day);

    // Reject impossible dates such as 2026-02-31.
    if (date.getMonth() !== monthIndex || date.getDate() !== day) return null;
    return date;
}

function formatIsoDate(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");
    return `${year}-${month}-${day}`;
}

function calculateAge(birthDate: Date, today: Date = new Date()): number {
    let age = today.getFullYear() - birthDate.getFullYear();
    const hasHadBirthdayThisYear =
        today.getMonth() > birthDate.getMonth() ||
        (today.getMonth() === birthDate.getMonth() &&
            today.getDate() >= birthDate.getDate());

    if (!hasHadBirthdayThisYear) {
        age -= 1;
    }
    return age;
}

function CheckIcon() {
    return (
        <svg
            width="16"
            height="16"
            viewBox="0 0 24 24"
            fill="none"
            stroke="currentColor"
            strokeWidth="2"
            strokeLinecap="round"
            strokeLinejoin="round"
            aria-hidden="true"
            focusable="false"
        >
            <polyline points="20 6 9 17 4 12"/>
        </svg>
    );
}

interface InfoRegionProps {
    onReloadGames?: () => void
}

export default function InfoRegion({onReloadGames}: InfoRegionProps) {
    const [username, setUsername] = useState("");
    const [savedBirthday, setSavedBirthday] = useState("");
    const [draftBirthday, setDraftBirthday] = useState("");
    const [isLoading, setIsLoading] = useState(true);
    const [loadError, setLoadError] = useState<string | null>(null);

    const maxBirthday = formatIsoDate(new Date());

    async function saveBirthday(
        _previousError: string | null,
        formData: FormData,
    ): Promise<string | null> {
        const newBirthday = String(formData.get("birthday") ?? "");

        if (newBirthday === "" || newBirthday === savedBirthday) {
            return null;
        }

        try {
            const response = await fetch(
                `${API_BASE_URL}/UserData/updateBirthday?newBirthday=${encodeURIComponent(newBirthday)}`,
                {
                    method: "POST",
                    credentials: "include",
                },
            );

            if (!response.ok) {
                throw new Error("Failed to update birthday.");
            }

            setSavedBirthday(newBirthday);
            onReloadGames?.();
            return null;
        } catch {
            return "Could not save your birthday. Try again.";
        }
    }

    const [error, submitBirthday, isSaving] = useActionState<
        string | null,
        FormData
    >(saveBirthday, null);

    useEffect(() => {
        const controller = new AbortController();
        const {signal} = controller;

        async function loadData() {
            try {
                const [userResponse, usernameResponse] = await Promise.all([
                    fetch(`${API_BASE_URL}/UserData`, {
                        credentials: "include",
                        signal,
                    }),
                    fetch(`${API_BASE_URL}/Account/username`, {
                        credentials: "include",
                        signal,
                    }),
                ]);

                if (!userResponse.ok || !usernameResponse.ok) {
                    throw new Error("Failed to load user information.");
                }

                const userData: UserData = await userResponse.json();
                const fetchedUsername = await usernameResponse.text();

                setUsername(fetchedUsername);
                setSavedBirthday(userData.birthday);
                setDraftBirthday(userData.birthday);
            } catch {
                if (!signal.aborted) {
                    setLoadError("Could not load your information.");
                }
            } finally {
                if (!signal.aborted) {
                    setIsLoading(false);
                }
            }
        }

        loadData();
        return () => controller.abort();
    }, []);

    const parsedBirthday = parseIsoDate(savedBirthday);
    const age = parsedBirthday ? calculateAge(parsedBirthday) : null;
    const canSave =
        draftBirthday !== "" && draftBirthday !== savedBirthday && !isSaving;

    if (isLoading) {
        return (
            <section className="region__panel" aria-busy="true">
                <p className="region__loading">Loading…</p>
            </section>
        );
    }

    return (
        <section className="region__panel" aria-labelledby="info-region-title">
            <h3 id="info-region-title" className="region__title">
                Welcome, {username}
            </h3>

            <dl className="info-region__details">
                <div className="info-region__row">
                    <dt className="info-region__label">Age</dt>
                    <dd className="info-region__value">{age ?? "Unavailable"}</dd>
                </div>

                <div className="info-region__row">
                    <dt className="info-region__label">Birthday</dt>
                    <dd className="info-region__value">
                        <form className="info-region__birthday-form" action={submitBirthday}>
                            <input
                                id="birthday-input"
                                className="info-region__birthday-input"
                                name="birthday"
                                type="date"
                                aria-label="Birthday"
                                value={draftBirthday}
                                max={maxBirthday}
                                disabled={isSaving}
                                onChange={(event) => setDraftBirthday(event.target.value)}
                            />
                            <button
                                type="submit"
                                className="info-region__save-button"
                                disabled={!canSave}
                                aria-label="Save birthday"
                                title="Save birthday"
                            >
                                <CheckIcon/>
                            </button>
                        </form>
                    </dd>
                </div>
            </dl>

            {loadError && <p role="alert" className="region__error">{loadError}</p>}
            {error && <p role="alert" className="region__error">{error}</p>}
        </section>
    );
}
