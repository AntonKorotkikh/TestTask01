import {useCallback, useState} from "react";
import InfoRegion from "../regions/InfoRegion.tsx"
import InterestsRegion from "../regions/InterestsRegion.tsx";
import HabitsRegion from "../regions/HabitsRegion.tsx";
import GamesRegion from "../regions/GamesRegion.tsx";
import NewsRegion from "../regions/NewsRegion.tsx";

export default function App() {
    const [gamesKey, setGamesKey] = useState(1);
    const [newsKey, setNewsKey] = useState(2);

    const reloadGames = useCallback(() => {
        setGamesKey(key => -key);
    }, []);
    const reloadNews = useCallback(() => {
        setNewsKey(key => -key);
    }, []);

    return (
        <>
            <InfoRegion onReloadGames={reloadGames} />
            <GamesRegion key={gamesKey} />
            <HabitsRegion />
            <InterestsRegion onReloadNews={reloadNews} />
            <NewsRegion key={newsKey} />
        </>
    )
}