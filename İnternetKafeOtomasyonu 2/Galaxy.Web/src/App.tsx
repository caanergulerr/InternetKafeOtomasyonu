import { useCallback, useEffect, useMemo, useState } from 'react';
import { RefreshCw } from 'lucide-react';
import { Computer, Suggestion, fetchComputers } from './services/api';
import SeatMap from './components/SeatMap';
import DeskPanel from './components/DeskPanel';
import SeatAdvisor from './components/SeatAdvisor';
import AccountPage from './components/AccountPage';
import { useAccount } from './services/account';
import { hhmm } from './lib';

const unique = (xs: (string | null | undefined)[]) =>
    [...new Set(xs.filter((x): x is string => !!x))].sort((a, b) => a.localeCompare(b, 'tr'));

const LEGEND = [
    ['Boş', 'bg-lamp border-lamp'],
    ['Rezerve', 'bg-desk border-flare'],
    ['Dolu', 'bg-desk border-line'],
    ['Kapalı', 'border-dashed border-line'],
];

function App() {
    const [computers, setComputers] = useState<Computer[]>([]);
    const [loading, setLoading] = useState(true);
    const [failed, setFailed] = useState(false);
    const [updated, setUpdated] = useState<Date | null>(null);
    const [selectedId, setSelectedId] = useState<number | null>(null);

    const [game, setGame] = useState<string | null>(null);
    const [gpu, setGpu] = useState('');
    const [cpu, setCpu] = useState('');
    const [suggestion, setSuggestion] = useState<Suggestion | null>(null);
    const accountState = useAccount();
    const { account } = accountState;

    // Two views: the seat map and the customer's account (#hesap), so the back button works
    const [view, setView] = useState(() => (location.hash === '#hesap' ? 'account' : 'map'));
    useEffect(() => {
        const onHash = () => setView(location.hash === '#hesap' ? 'account' : 'map');
        window.addEventListener('hashchange', onHash);
        return () => window.removeEventListener('hashchange', onHash);
    }, []);
    const go = (v: 'map' | 'account') => {
        location.hash = v === 'account' ? 'hesap' : '';
        setSelectedId(null);
        window.scrollTo(0, 0);
    };

    const loadData = useCallback(async () => {
        setLoading(true);
        try {
            setComputers(await fetchComputers());
            setUpdated(new Date());
            setFailed(false);
        } catch (err) {
            console.error(err);
            setFailed(true);
        } finally {
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        loadData();
        const interval = setInterval(loadData, 30000);
        return () => clearInterval(interval);
    }, [loadData]);

    useEffect(() => {
        const onKey = (e: KeyboardEvent) => e.key === 'Escape' && setSelectedId(null);
        window.addEventListener('keydown', onKey);
        return () => window.removeEventListener('keydown', onKey);
    }, []);

    const games = useMemo(() => unique(computers.flatMap(c => c.games)), [computers]);
    const gpus = useMemo(() => unique(computers.map(c => c.specs.gpu)), [computers]);
    const cpus = useMemo(() => unique(computers.map(c => c.specs.cpu)), [computers]);

    const matches = (c: Computer) =>
        (!game || c.games.includes(game)) && (!gpu || c.specs.gpu === gpu) && (!cpu || c.specs.cpu === cpu);
    const filtering = !!(game || gpu || cpu);
    const matching = computers.filter(matches);
    const free = matching.filter(c => c.status === 'Available').length;
    const selected = computers.find(c => c.id === selectedId) ?? null;

    const suggested = suggestion?.computerIds.length ? suggestion.computerIds : null;

    const showSuggestion = (s: Suggestion | null) => {
        setSuggestion(s);
        setSelectedId(null);
        if (s) clear();
    };

    const clear = () => { setGame(null); setGpu(''); setCpu(''); };

    return (
        <div className="mx-auto max-w-[1400px] px-4 pb-16 sm:px-8">
            <header className="flex items-center justify-between gap-4 py-5">
                <button type="button" onClick={() => go('map')} className="min-h-[44px] font-display text-lg font-bold">Galaxy Net</button>
                <nav className="flex items-center gap-2 sm:gap-4">
                    {view === 'map' && (
                        <button type="button" onClick={loadData} className="flex min-h-[44px] items-center gap-2 text-sm text-haze hover:text-star">
                            <span className="hidden tabular-nums sm:inline">{updated ? `${hhmm(updated)} itibarıyla` : 'Yükleniyor'}</span>
                            <RefreshCw size={18} className={loading ? 'animate-spin' : ''} aria-hidden />
                            <span className="sr-only">Yenile</span>
                        </button>
                    )}
                    {view === 'account'
                        ? <button type="button" onClick={() => go('map')} className="chip">Masalar</button>
                        : <button type="button" onClick={() => go('account')} className="chip">{account ? account.name.split(' ')[0] : 'Giriş yap'}</button>}
                </nav>
            </header>

            {view === 'account' ? <AccountPage state={accountState} onBrowse={() => go('map')} /> : <>

            <div className="pb-8 pt-6 sm:pt-10">
                <h1 className="font-display text-[clamp(2rem,5.5vw,4rem)] font-bold leading-[1.1] [text-wrap:balance]" aria-live="polite">
                    {computers.length === 0
                        ? failed ? 'Salona ulaşılamıyor' : 'Salona bakılıyor'
                        : free > 0 ? <>{game ? `${game} için` : filtering ? 'Seçimine uyan' : 'Şu an'} <span className="whitespace-nowrap text-lamp">{free} masa</span> boş</> : filtering ? 'Bu seçimle boş masa yok' : 'Şu an boş masa yok'}
                </h1>
                <p className="mt-4 max-w-[70ch] text-lg text-haze">Işığı yanan masalar seni bekliyor. Birini seç, saatini ayır, geldiğinde yerin hazır olsun.</p>
            </div>

            {failed && (
                <div role="alert" className="mb-8 flex flex-wrap items-center justify-between gap-3 rounded-lg border border-flare px-5 py-4">
                    <p>{computers.length ? 'Masa durumları güncellenemedi, son bilinen hâli görüyorsun.' : 'Masa bilgileri alınamadı. Sunucu kapalı olabilir.'}</p>
                    <button type="button" className="chip" onClick={loadData}>Yeniden dene</button>
                </div>
            )}

            {computers.length > 0 && <SeatAdvisor suggestion={suggestion} onSuggest={showSuggestion} />}

            {computers.length > 0 && (
                <div className="mb-8">
                    <h2 className="mb-3 font-semibold">Ne oynayacaksın?</h2>
                    <div className="-mx-4 flex gap-2 no-scrollbar overflow-x-auto px-4 pb-2 sm:mx-0 sm:flex-wrap sm:overflow-visible sm:px-0">
                        {games.map(g => (
                            <button key={g} type="button" className="chip" aria-pressed={game === g} onClick={() => { setSuggestion(null); setGame(game === g ? null : g); }}>{g}</button>
                        ))}
                    </div>
                    <div className="mt-3 flex flex-wrap items-center gap-3">
                        <select aria-label="Ekran kartı" className="field w-auto max-w-full text-sm" value={gpu} onChange={e => { setSuggestion(null); setGpu(e.target.value); }}>
                            <option value="">Tüm ekran kartları</option>
                            {gpus.map(x => <option key={x}>{x}</option>)}
                        </select>
                        <select aria-label="İşlemci" className="field w-auto max-w-full text-sm" value={cpu} onChange={e => { setSuggestion(null); setCpu(e.target.value); }}>
                            <option value="">Tüm işlemciler</option>
                            {cpus.map(x => <option key={x}>{x}</option>)}
                        </select>
                        {filtering && <button type="button" onClick={clear} className="min-h-[44px] px-2 text-sm font-medium underline underline-offset-4">Seçimi temizle</button>}
                    </div>
                </div>
            )}

            <div className="grid items-start gap-8 lg:grid-cols-[1fr_380px]">
                <main className="rounded-2xl bg-room p-5 sm:p-9">
                    {computers.length > 0 ? (
                        <SeatMap computers={computers} matches={c => matches(c) && (!suggested || suggested.includes(c.id))} selectedId={selectedId} onSelect={setSelectedId} />
                    ) : (
                        <div className={`grid grid-cols-3 gap-6 sm:grid-cols-4 xl:grid-cols-5 ${failed ? '' : 'animate-pulse'}`} aria-hidden>
                            {Array.from({ length: 20 }, (_, i) => <div key={i} className="aspect-[16/11] rounded-lg bg-desk" />)}
                        </div>
                    )}
                    <ul className="mt-9 flex flex-wrap gap-x-6 gap-y-2 border-t border-line pt-5 text-sm text-haze">
                        {LEGEND.map(([label, cls]) => (
                            <li key={label} className="flex items-center gap-2"><span className={`h-3.5 w-5 rounded-sm border-2 ${cls}`} aria-hidden />{label}</li>
                        ))}
                    </ul>
                </main>

                {selected ? (
                    <>
                        <div className="fixed inset-0 z-10 bg-night/80 lg:hidden" onClick={() => setSelectedId(null)} aria-hidden />
                        <aside className="fixed inset-x-0 bottom-0 z-20 max-h-[90dvh] overflow-y-auto rounded-t-2xl bg-room lg:sticky lg:top-6 lg:z-auto lg:max-h-[calc(100dvh-3rem)] lg:rounded-2xl">
                            <DeskPanel key={`${selected.id}-${suggestion?.hours ?? ''}`} computer={selected} initialHours={suggestion?.hours} account={account}
                                onClose={() => setSelectedId(null)} onReserved={() => { loadData(); accountState.refresh(); }} onShowAccount={() => go('account')} />
                        </aside>
                    </>
                ) : (
                    <aside className="hidden rounded-2xl border-2 border-dashed border-line p-8 text-haze lg:block">
                        <p className="font-display text-lg font-semibold text-star">Masanı seç</p>
                        <p className="mt-2">Donanımı, yüklü oyunlar ve rezervasyon saatleri burada açılır. Dolu masaları da ileri bir saat için ayırabilirsin.</p>
                    </aside>
                )}
            </div>
            </>}
        </div>
    );
}

export default App;
