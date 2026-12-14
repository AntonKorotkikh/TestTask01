import {useCallback, useEffect, useState} from "react";
import "./Region.css";

const API_BASE = "http://localhost:5000/api";

type Interest = {
    id: number;
    title: string;
    priority: number;
};

type UserData = {
    id: number;
    interests: Interest[];
};

interface InterestsRegionProps {
    onReloadNews?: () => void
}

export default function InterestsRegion({onReloadNews}: InterestsRegionProps) {
    const [interests, setInterests] = useState<Interest[]>([]);
    const [newInterest, setNewInterest] = useState("");
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    const loadUserData = useCallback(async () => {
        setIsLoading(true);
        setError(null);
        try {
            const response = await fetch(`${API_BASE}/UserData`, {
                credentials: "include",
            });
            if (!response.ok) {
                throw new Error(`Request failed with status ${response.status}`);
            }
            const data: UserData = await response.json();
            setInterests(data.interests);
        } catch {
            setError("Could not load your interests.");
        } finally {
            setIsLoading(false);
        }
    }, []);

    useEffect(() => {
        loadUserData();
    }, [loadUserData]);

    const resetPreferences = async () => {
        setError(null);
        try {
            const response = await fetch(`${API_BASE}/UserData/resetPreferences`, {
                method: "POST",
                credentials: "include",
            });
            if (!response.ok) {
                throw new Error(`Request failed with status ${response.status}`);
            }
            await loadUserData();
            onReloadNews?.()
        } catch {
            setError("Could not reset preferences.");
        }
    };

    const removeInterest = async (id: number) => {
        setError(null);
        try {
            const response = await fetch(`${API_BASE}/Interest/${id}`, {
                method: "DELETE",
                credentials: "include",
            });
            if (!response.ok) {
                throw new Error(`Request failed with status ${response.status}`);
            }
            setInterests((current) => current.filter((interest) => interest.id !== id));
            onReloadNews?.()
        } catch {
            setError("Could not remove interest.");
        }
    };

    const RemoveIcon = () => (
        <svg width="12" height="12" viewBox="0 0 12 12" aria-hidden="true" focusable="false">
            <path d="M1 1L11 11M11 1L1 11" stroke="currentColor" strokeWidth="1.5" strokeLinecap="round"/>
        </svg>
    );

    const MAX_TITLE_LENGTH = 25;

    const truncateTitle = (title: string) =>
        title.length > MAX_TITLE_LENGTH
            ? `${title.slice(0, MAX_TITLE_LENGTH)}…`
            : title;

    return (
        <section className="region__panel">
            <h3 className="region__title">Interests</h3>

            {isLoading && <p className="region__loading">Loading interests…</p>}

            {!isLoading && interests.length === 0 && (
                <p className="region__empty">No interests yet.</p>
            )}

            {interests.length > 0 && (
                <ul className="region__list">
                    {interests.map((interest) => (
                        <li key={interest.id} className="region__list-item">
                            <span title={interest.title}>{truncateTitle(interest.title)}</span>
                            <button
                                type="button"
                                className="region__button region__button--plain"
                                aria-label={`Remove ${interest.title}`}
                                onClick={() => removeInterest(interest.id)}
                            >
                                <RemoveIcon/>
                            </button>
                        </li>
                    ))}
                </ul>
            )}

            <form
                className="region__form"
                onSubmit={async (event) => {
                    event.preventDefault();
                    const title = newInterest.trim();
                    if (!title) {
                        return;
                    }
                    setError(null);
                    try {
                        const response = await fetch(
                            `${API_BASE}/Interest/?title=${encodeURIComponent(title)}`,
                            {
                                method: "POST",
                                credentials: "include",
                            }
                        );
                        if (!response.ok) {
                            throw new Error(`Request failed with status ${response.status}`);
                        }
                        setNewInterest("");
                        await loadUserData();
                        onReloadNews?.()
                    } catch {
                        setError("Could not add interest.");
                    }
                }}
            >
                <input
                    className="region__input"
                    type="text"
                    placeholder="New interest"
                    aria-label="New interest"
                    value={newInterest}
                    onChange={(event) => setNewInterest(event.target.value)}
                />
                <button type="submit" className="region__button">
                    Add
                </button>
            </form>

            {error && <p className="region__error">{error}</p>}

            <div className="region__actions">
                <button
                    type="button"
                    className="region__button"
                    onClick={resetPreferences}
                >
                    Reset preferences
                </button>
            </div>
        </section>
    );
}