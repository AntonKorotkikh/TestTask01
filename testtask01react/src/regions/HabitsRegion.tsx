import { useEffect, useState } from "react";
import "./Region.css";
import "./HabitsRegion.css";

const API_BASE = "http://localhost:5000/api";

type Habit = {
    id: number;
    title: string;
    followedOn: string[];
};

type UserData = {
    id: number;
    habits: Habit[];
};

const RemoveIcon = () => (
    <svg width="12" height="12" viewBox="0 0 12 12" aria-hidden="true" focusable="false">
        <path d="M1 1L11 11M11 1L1 11" stroke="currentColor" strokeWidth="1.5" strokeLinecap="round" />
    </svg>
);

const formatDate = (date: Date) => {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");
    return `${year}-${month}-${day}`;
};

const todayString = () => formatDate(new Date());

export default function HabitsRegion() {
    const [habits, setHabits] = useState<Habit[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [isPending, setIsPending] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [selectedDay, setSelectedDay] = useState<string>(todayString());

    const request = async (url: string, init?: RequestInit) => {
        const response = await fetch(url, { credentials: "include", ...init });
        if (!response.ok) {
            throw new Error(`Request failed with status ${response.status}`);
        }
        return response;
    };

    const loadHabits = async () => {
        try {
            const response = await request(`${API_BASE}/UserData`);
            const data: UserData = await response.json();
            setHabits(data.habits);
            setError(null);
        } catch {
            setError("Could not load habits.");
        } finally {
            setIsLoading(false);
        }
    };

    useEffect(() => {
        loadHabits();
    }, []);

    const runChange = async (url: string, init: RequestInit, failMessage: string) => {
        setIsPending(true);
        try {
            await request(url, init);
            await loadHabits();
        } catch {
            setError(failMessage);
        } finally {
            setIsPending(false);
        }
    };

    const addHabit = async (formData: FormData) => {
        const title = String(formData.get("title") ?? "").trim();
        if (!title) return;
        await runChange(
            `${API_BASE}/Habit/?title=${encodeURIComponent(title)}`,
            { method: "POST" },
            "Could not add habit."
        );
    };

    const removeHabit = (id: number) =>
        runChange(`${API_BASE}/Habit/${id}`, { method: "DELETE" }, "Could not remove habit.");

    const toggleDay = (habit: Habit, followed: boolean) => {
        const action = followed ? "addDateFollowedOn" : "removeDateFollowedOn";
        return runChange(
            `${API_BASE}/Habit/${habit.id}/${action}/?date=${selectedDay}`,
            { method: "POST" },
            "Could not update habit."
        );
    };

    return (
        <section className="region__panel">
            <h3 className="region__title">Habits</h3>

            <label className="habits__day">
                <span>Followed on</span>
                <input
                    type="date"
                    className="region__input"
                    value={selectedDay}
                    disabled={isPending}
                    onChange={(e) => {
                        if (e.target.value) setSelectedDay(e.target.value);
                    }}
                />
            </label>

            {isLoading && <p className="region__loading">Loading habits...</p>}

            {error && <p className="region__error" role="alert">{error}</p>}

            {!isLoading && habits.length === 0 && (
                <p className="region__empty">No habits yet.</p>
            )}

            {habits.length > 0 && (
                <ul className="region__list">
                    {habits.map((habit) => (
                        <li key={habit.id} className="region__list-item">
                            <label className="region__checkbox">
                                <input
                                    type="checkbox"
                                    checked={habit.followedOn.includes(selectedDay)}
                                    disabled={isPending}
                                    onChange={(e) => toggleDay(habit, e.target.checked)}
                                />
                                <span>{habit.title}</span>
                            </label>
                            <button
                                type="button"
                                className="region__button region__button--plain"
                                aria-label={`Remove ${habit.title}`}
                                disabled={isPending}
                                onClick={() => removeHabit(habit.id)}
                            >
                                <RemoveIcon />
                            </button>
                        </li>
                    ))}
                </ul>
            )}

            <form action={addHabit} className="region__form">
                <input
                    name="title"
                    type="text"
                    className="region__input"
                    placeholder="New habit"
                    aria-label="New habit"
                    disabled={isPending}
                />
                <button type="submit" className="region__button" disabled={isPending}>
                    Add
                </button>
            </form>
        </section>
    );
}