import { FormEvent, useState } from 'react';
import { Suggestion, suggestSeats } from '../services/api';

interface Props {
    suggestion: Suggestion | null;
    onSuggest: (s: Suggestion | null) => void;
}

const EXAMPLES = ['Arkadaşımla 2 saat Valorant oynayacağız', 'GTA V için güçlü ekran kartı olsun', '3 kişi yan yana oturalım'];

const SeatAdvisor = ({ suggestion, onSuggest }: Props) => {
    const [text, setText] = useState('');
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState('');

    const ask = async (request: string) => {
        if (!request.trim() || loading) return;
        setText(request);
        setError('');
        setLoading(true);
        onSuggest(null);
        try {
            onSuggest(await suggestSeats(request.trim()));
        } catch (err: any) {
            setError(typeof err.response?.data === 'string' && err.response.data ? err.response.data : 'Öneri alınamadı. Birazdan yeniden dene.');
        } finally {
            setLoading(false);
        }
    };

    return (
        <section aria-labelledby="advisor-title" className="mb-8 rounded-2xl bg-room p-5 sm:p-7">
            <h2 id="advisor-title" className="font-display text-lg font-semibold">Masanı yapay zeka bulsun</h2>
            <form className="mt-4 flex flex-col gap-3 sm:flex-row" onSubmit={(e: FormEvent) => { e.preventDefault(); ask(text); }}>
                <input
                    className="field min-h-[52px] flex-1 text-base"
                    aria-label="Nasıl bir masa istiyorsun?"
                    placeholder="Ne oynayacaksın, kaç kişisiniz, kaç saat?"
                    maxLength={300}
                    value={text}
                    onChange={e => setText(e.target.value)}
                />
                <button type="submit" disabled={loading || !text.trim()} className="min-h-[52px] rounded-lg bg-lamp px-6 font-semibold text-night transition-colors hover:bg-[#ffdd8a] disabled:opacity-60">
                    {loading ? 'Masalara bakılıyor…' : 'Masa öner'}
                </button>
            </form>
            {!suggestion && !loading && !error && (
                <div className="mt-3 flex flex-wrap gap-x-5 text-sm">
                    {EXAMPLES.map(x => (
                        <button key={x} type="button" onClick={() => ask(x)} className="min-h-[40px] text-left text-haze underline decoration-line underline-offset-4 hover:text-star">{x}</button>
                    ))}
                </div>
            )}
            {error && <p role="alert" className="mt-4 font-medium text-flare">{error}</p>}
            {suggestion && (
                <div role="status" className="mt-4 flex flex-wrap items-center justify-between gap-3">
                    <p className="max-w-[75ch]">{suggestion.reason}</p>
                    <button type="button" className="chip" onClick={() => { onSuggest(null); setText(''); }}>Öneriyi kaldır</button>
                </div>
            )}
        </section>
    );
};

export default SeatAdvisor;
