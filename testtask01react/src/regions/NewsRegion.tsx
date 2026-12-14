import { useEffect, useState } from "react";
import "./Region.css";
import "./NewsRegion.css";

type Interest = {
    id: number;
    title: string;
    priority: number;
};

type UserData = {
    id: number;
    birthday: string;
    interests: Interest[];
    newsUrlsMarkedUninteresting: string[];
};

type AlgoliaHit = {
    objectID: string;
    story_id?: number | null;
    title: string | null;
    url: string | null;
};

type NewsItem = {
    interestId: number;
    interestTitle: string;
    title: string;
    storyId: string;
    url: string;
};

const USER_DATA_URL = "http://localhost:5000/api/UserData";
const INTERESTS_API_URL = "http://localhost:5000/api/Interest";
const ALGOLIA_SEARCH_URL = "https://hn.algolia.com/api/v1/search";
const NEWS_COUNT = 3;
const QUERY_DELAY_MS = 500;

const sleep = (ms: number) => new Promise<void>((resolve) => setTimeout(resolve, ms));

// Weighted random selection with replacement, using each interest's priority as its weight.
function pickWeightedInterests(interests: Interest[], count: number): Interest[] {
    const weights = interests.map((interest) => Math.max(interest.priority, 0));
    const total = weights.reduce((sum, weight) => sum + weight, 0);

    // If every priority is zero, fall back to equal weights.
    const effectiveWeights = total > 0 ? weights : interests.map(() => 1);
    const effectiveTotal = total > 0 ? total : interests.length;

    const picked: Interest[] = [];
    for (let n = 0; n < count && interests.length > 0; n++) {
        let roll = Math.random() * effectiveTotal;
        let index = 0;
        for (; index < interests.length - 1; index++) {
            roll -= effectiveWeights[index];
            if (roll < 0) break;
        }
        picked.push(interests[index]);
    }

    return picked;
}

async function fetchUserData(): Promise<UserData> {
    const response = await fetch(USER_DATA_URL, { credentials: "include" });
    if (!response.ok) {
        throw new Error(`Could not load your interests (${response.status}).`);
    }
    return (await response.json()) as UserData;
}

// Returns the topmost story hit that has a URL and is not marked as uninteresting.
async function searchStories(
    title: string,
    excludedUrls: Set<string>
): Promise<AlgoliaHit | null> {
    const params = new URLSearchParams({ query: title, tags: "story" });
    const response = await fetch(`${ALGOLIA_SEARCH_URL}?${params.toString()}`);
    if (!response.ok) {
        throw new Error(`Could not search stories for "${title}" (${response.status}).`);
    }

    const data = (await response.json()) as { hits: AlgoliaHit[] };
    const hit = data.hits.find((candidate) => {
        return candidate.url !== null && !excludedUrls.has(candidate.url);
    });

    return hit ?? null;
}

export default function NewsRegion() {
    const [items, setItems] = useState<NewsItem[]>([]);
    const [status, setStatus] = useState<"loading" | "ready" | "error">("loading");
    const [errorMessage, setErrorMessage] = useState<string | null>(null);
    const [reloadKey, setReloadKey] = useState(1);

    useEffect(() => {
        let cancelled = false;

        setStatus("loading");
        setItems([]);
        setErrorMessage(null);

        const load = async () => {
            try {
                const userData = await fetchUserData();
                const chosen = pickWeightedInterests(userData.interests, NEWS_COUNT);
                const blockedUrls = new Set(userData.newsUrlsMarkedUninteresting);
                const results: NewsItem[] = [];

                for (let i = 0; i < chosen.length; i++) {
                    if (i > 0) {
                        await sleep(QUERY_DELAY_MS);
                    }
                    if (cancelled) return;

                    const interest = chosen[i];
                    const hit = await searchStories(interest.title, blockedUrls);
                    if (cancelled) return;

                    if (hit && hit.url) {
                        blockedUrls.add(hit.url);
                        results.push({
                            interestId: interest.id,
                            interestTitle: interest.title,
                            title: hit.title ?? "Untitled story",
                            storyId: String(hit.story_id ?? hit.objectID),
                            url: hit.url,
                        });
                    }
                }

                if (!cancelled) {
                    setItems(results);
                    setStatus("ready");
                }
            } catch (err) {
                if (!cancelled) {
                    setErrorMessage(err instanceof Error ? err.message : "Could not load news.");
                    setStatus("error");
                }
            }
        };

        load();

        return () => {
            cancelled = true;
        };
    }, [reloadKey]);

    const sendFeedback = async (item: NewsItem, action: "like" | "dislike") => {
        setErrorMessage(null);

        try {
            const init: RequestInit = { method: "POST", credentials: "include" };

            let url: string = "";
            if (action === "dislike")
                url = `/?url=${item.url}`;

            const response = await fetch(`${INTERESTS_API_URL}/${item.interestId}/${action}${url}`, init);
            if (!response.ok) {
                throw new Error(`Could not save your feedback (${response.status}).`);
            }

            // Clears the list, reloads user data, and fetches news again.
            setReloadKey((key) => -key);
        } catch (err) {
            setErrorMessage(err instanceof Error ? err.message : "Could not save your feedback.");
        }
    };

    return (
        <section className="region__panel news-region">
            <h3 className="region__title">News</h3>

            {status === "loading" && <p className="region__loading">Loading news...</p>}

            {status === "error" && errorMessage && (
                <p className="region__error">{errorMessage}</p>
            )}

            {status === "ready" && items.length === 0 && (
                <p className="region__empty">No stories found for your interests.</p>
            )}

            {items.length > 0 && (
                <ul className="region__list">
                    {items.map((item, index) => (
                        <li key={`${index}-${item.storyId}`} className="region__list-item news-region__item">
                            <p className="news-region__title">{item.title}</p>
                            <p className="region__meta">Interest: {item.interestTitle}</p>

                            <p className="region__meta">
                                URL:{" "}
                                <a
                                    className="region__link"
                                    href={`https://news.ycombinator.com/item?id=${item.storyId}`}
                                    target="_blank"
                                    rel="noopener noreferrer"
                                >
                                    https://news.ycombinator.com/item?id={item.storyId}
                                </a>
                            </p>

                            <p className="region__meta">
                                Source:{" "}
                                <a
                                    className="region__link"
                                    href={item.url}
                                    target="_blank"
                                    rel="noopener noreferrer"
                                >
                                    {item.url}
                                </a>
                            </p>

                            <div className="news-region__actions">
                                <button
                                    type="button"
                                    className="region__button"
                                    onClick={() => sendFeedback(item, "like")}
                                >
                                    Show more like this
                                </button>
                                <button
                                    type="button"
                                    className="region__button region__button--plain"
                                    onClick={() => sendFeedback(item, "dislike")}
                                >
                                    Show less like this
                                </button>
                            </div>
                        </li>
                    ))}
                </ul>
            )}
        </section>
    );
}