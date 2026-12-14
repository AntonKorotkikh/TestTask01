import { useCallback, useEffect, useState, type ReactElement } from "react";
import "./Region.css";
import "./GamesRegion.css";
import emperor from "../assets/emperor.png";
import tower from "../assets/tower.png";
import death from "../assets/death.png";
import hermit from "../assets/hermit.png";

const API_BASE = "http://localhost:5000/api";
const HOUR_MS = 60 * 60 * 1000;
const DAY_MS = 24 * HOUR_MS;

// Tarot values 1-4 map to these cards in the order they were listed.
const TAROT_CARDS: Record<number, { src: string; name: string }> = {
    1: { src: emperor, name: "The Emperor" },
    2: { src: tower, name: "The Tower" },
    3: { src: death, name: "Death" },
    4: { src: hermit, name: "The Hermit" },
};

const DICE_FACES: Record<number, ReactElement> = {
    1: (
        <svg viewBox="0 0 100 100" role="img" aria-label="Die showing 1">
            <rect className="games-region__die-face" x="4" y="4" width="92" height="92" rx="14" />
            <circle className="games-region__pip" cx="50" cy="50" r="8" />
        </svg>
    ),
    2: (
        <svg viewBox="0 0 100 100" role="img" aria-label="Die showing 2">
            <rect className="games-region__die-face" x="4" y="4" width="92" height="92" rx="14" />
            <circle className="games-region__pip" cx="30" cy="30" r="8" />
            <circle className="games-region__pip" cx="70" cy="70" r="8" />
        </svg>
    ),
    3: (
        <svg viewBox="0 0 100 100" role="img" aria-label="Die showing 3">
            <rect className="games-region__die-face" x="4" y="4" width="92" height="92" rx="14" />
            <circle className="games-region__pip" cx="30" cy="30" r="8" />
            <circle className="games-region__pip" cx="50" cy="50" r="8" />
            <circle className="games-region__pip" cx="70" cy="70" r="8" />
        </svg>
    ),
    4: (
        <svg viewBox="0 0 100 100" role="img" aria-label="Die showing 4">
            <rect className="games-region__die-face" x="4" y="4" width="92" height="92" rx="14" />
            <circle className="games-region__pip" cx="30" cy="30" r="8" />
            <circle className="games-region__pip" cx="70" cy="30" r="8" />
            <circle className="games-region__pip" cx="30" cy="70" r="8" />
            <circle className="games-region__pip" cx="70" cy="70" r="8" />
        </svg>
    ),
    5: (
        <svg viewBox="0 0 100 100" role="img" aria-label="Die showing 5">
            <rect className="games-region__die-face" x="4" y="4" width="92" height="92" rx="14" />
            <circle className="games-region__pip" cx="30" cy="30" r="8" />
            <circle className="games-region__pip" cx="70" cy="30" r="8" />
            <circle className="games-region__pip" cx="50" cy="50" r="8" />
            <circle className="games-region__pip" cx="30" cy="70" r="8" />
            <circle className="games-region__pip" cx="70" cy="70" r="8" />
        </svg>
    ),
    6: (
        <svg viewBox="0 0 100 100" role="img" aria-label="Die showing 6">
            <rect className="games-region__die-face" x="4" y="4" width="92" height="92" rx="14" />
            <circle className="games-region__pip" cx="30" cy="30" r="8" />
            <circle className="games-region__pip" cx="70" cy="30" r="8" />
            <circle className="games-region__pip" cx="30" cy="50" r="8" />
            <circle className="games-region__pip" cx="70" cy="50" r="8" />
            <circle className="games-region__pip" cx="30" cy="70" r="8" />
            <circle className="games-region__pip" cx="70" cy="70" r="8" />
        </svg>
    ),
};

// Zodiac sign start dates, sorted from January. Capricorn covers Jan 1-19 by default.
const ZODIAC_STARTS = [
    { month: 1, day: 20, index: 10 }, // Aquarius
    { month: 2, day: 19, index: 11 }, // Pisces
    { month: 3, day: 21, index: 0 }, // Aries
    { month: 4, day: 20, index: 1 }, // Taurus
    { month: 5, day: 21, index: 2 }, // Gemini
    { month: 6, day: 21, index: 3 }, // Cancer
    { month: 7, day: 23, index: 4 }, // Leo
    { month: 8, day: 23, index: 5 }, // Virgo
    { month: 9, day: 23, index: 6 }, // Libra
    { month: 10, day: 23, index: 7 }, // Scorpio
    { month: 11, day: 22, index: 8 }, // Sagittarius
    { month: 12, day: 22, index: 9 }, // Capricorn
];

const ZODIAC_BASE_CODE_POINT = 0x2648; // Aries, U+2648

type Stamped<T> = { value: T; lastModifiedAt: string | number };

type UserData = {
    id: number;
    birthday: string; // yyyy-mm-dd
    dice?: Stamped<number> | null;
    tarotCard?: Stamped<number> | null;
};

function toMs(stamp: string | number): number {
    return new Date(stamp).getTime();
}

function getZodiacSignCodePoint(birthday: string): number {
    const [, month, day] = birthday.split("-").map(Number);
    const key = month * 100 + day;
    let index = 9; // Capricorn, for dates before the first January start
    for (const start of ZODIAC_STARTS) {
        if (key >= start.month * 100 + start.day) {
            index = start.index;
        }
    }
    return ZODIAC_BASE_CODE_POINT + index;
}

function formatDate(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");
    return `${year}-${month}-${day}`;
}

function getHoroscope(codePoint: number, today: Date): string {
    const score = (codePoint + today.getDate()) % 3;
    const verdict = score === 0 || score === 1 ? "a good day" : "a bad day";
    return `${formatDate(today)} is ${verdict} for you`;
}

export default function GamesRegion() {
    const [userData, setUserData] = useState<UserData | null>(null);
    const [loading, setLoading] = useState(true);
    const [busy, setBusy] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [now, setNow] = useState(() => Date.now());
    const [selectedDate, setSelectedDate] = useState(() => formatDate(new Date()));

    const loadUserData = useCallback(async () => {
        const res = await fetch(`${API_BASE}/UserData`, { credentials: "include" });
        if (!res.ok) {
            throw new Error(`Failed to load user data (${res.status})`);
        }
        setUserData((await res.json()) as UserData);
    }, []);

    useEffect(() => {
        loadUserData()
            .catch(() => setError("Could not load your games. Try again later."))
            .finally(() => setLoading(false));
    }, [loadUserData]);

    // Keeps the cooldown state current without a page reload.
    useEffect(() => {
        const timer = window.setInterval(() => setNow(Date.now()), 1000);
        return () => window.clearInterval(timer);
    }, []);

    const runAction = async (path: string) => {
        setBusy(true);
        setError(null);
        try {
            const res = await fetch(`${API_BASE}${path}`, {
                method: "POST",
                credentials: "include",
            });
            // 409 means the cooldown is still running on the server, so re-sync the state.
            if (res.status !== 409 && !res.ok) {
                throw new Error(`Request failed (${res.status})`);
            }
            await loadUserData();
        } catch {
            setError("Something went wrong. Try again.");
        } finally {
            setBusy(false);
        }
    };

    const diceStamp = userData?.dice ?? null;
    const tarotStamp = userData?.tarotCard ?? null;

    const nextThrowAt = diceStamp ? toMs(diceStamp.lastModifiedAt) + HOUR_MS : 0;
    const nextCardAt = tarotStamp ? toMs(tarotStamp.lastModifiedAt) + DAY_MS : 0;

    const canRoll = !busy && now >= nextThrowAt;
    const canPick = !busy && now >= nextCardAt;

    const today = new Date(now);
    const selected = selectedDate
        ? (() => {
            const [year, month, day] = selectedDate.split("-").map(Number);
            return new Date(year, month - 1, day);
        })()
        : today;
    const zodiacCodePoint = userData ? getZodiacSignCodePoint(userData.birthday) : null;

    const tarotCard = tarotStamp ? TAROT_CARDS[tarotStamp.value] : null;

    return (
        <div className="region__panel">
            <h2 className="region__title">Entertainment</h2>

            {loading && <p className="region__loading">Loading...</p>}
            {error && <p className="region__error">{error}</p>}

            {userData && (
                <>
                    <section className="games-region__pair">
                        <div className="games-region__column">
                            <button
                                type="button"
                                className={`games-region__die ${diceStamp ? "games-region__die--rolled" : "region__placeholder"}`}
                                disabled={!canRoll}
                                onClick={() => runAction("/UserDice/roll")}
                                aria-label={diceStamp ? "Roll the dice" : "Roll the dice for the first time"}
                            >
                                {diceStamp ? DICE_FACES[diceStamp.value] : "Click here"}
                            </button>
                            {diceStamp && (
                                <p className="region__caption">
                                    Next throw: {new Date(nextThrowAt).toLocaleString()}
                                </p>
                            )}
                        </div>

                        <div className="games-region__column">
                            <button
                                type="button"
                                className={`games-region__tarot ${tarotCard ? "games-region__tarot--drawn" : "region__placeholder"}`}
                                disabled={!canPick}
                                onClick={() => runAction("/UserTarotCard/pickRandomCard")}
                                aria-label={tarotCard ? "Pick another tarot card" : "Pick a tarot card for the first time"}
                            >
                                {tarotCard ? <img src={tarotCard.src} alt={tarotCard.name} /> : "Click here"}
                            </button>
                            {tarotStamp && (
                                <p className="region__caption">
                                    Next card: {new Date(nextCardAt).toLocaleString()}
                                </p>
                            )}
                        </div>
                    </section>

                    {zodiacCodePoint !== null && (
                        <section className="games-region__astrology">
                            <p className="games-region__sign" aria-hidden="true">
                                {String.fromCodePoint(zodiacCodePoint)}
                            </p>
                            <p className="games-region__horoscope">
                                {getHoroscope(zodiacCodePoint, selected)}
                            </p>
                            <label className="games-region__date">
                                <input
                                    type="date"
                                    className="region__input"
                                    value={selectedDate}
                                    onChange={(e) => setSelectedDate(e.target.value)}
                                />
                            </label>
                        </section>
                    )}
                </>
            )}
        </div>
    );
}