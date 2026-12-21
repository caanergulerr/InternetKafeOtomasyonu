import { Computer } from '../services/api';
import { hhmm, seatState, sessionEnd, stateText, upcoming } from '../lib';

interface Props {
    computers: Computer[];
    matches: (c: Computer) => boolean;
    selectedId: number | null;
    onSelect: (id: number) => void;
}

const note = (c: Computer) => {
    const end = sessionEnd(c);
    if (end) return `${hhmm(end)} bitiş`;
    const next = upcoming(c)[0];
    if (c.status === 'Available' && next && next.start.getTime() - Date.now() < 24 * 3600_000) return `${hhmm(next.start)} rezerve`;
    return stateText(c);
};

const SeatMap = ({ computers, matches, selectedId, onSelect }: Props) => (
    <ul className="grid grid-cols-3 gap-x-4 gap-y-7 sm:grid-cols-4 sm:gap-x-6 xl:grid-cols-5 xl:gap-x-8 xl:gap-y-9">
        {computers.map(c => {
            const match = matches(c);
            return (
                <li key={c.id} className={match ? '' : 'opacity-25'}>
                    <button
                        type="button"
                        className="seat block w-full rounded-lg text-center"
                        data-state={seatState(c)}
                        aria-pressed={selectedId === c.id}
                        aria-label={`${c.name}, ${note(c)}, ${c.specs.gpu ?? ''}${match ? '' : ', filtreye uymuyor'}`}
                        onClick={() => onSelect(c.id)}
                    >
                        <span className="screen">
                            <span className="font-display text-xl font-semibold leading-none sm:text-2xl">
                                {c.name.match(/\d+/)?.[0] ?? c.name}
                            </span>
                            <span className="mt-1.5 text-xs font-semibold">{note(c)}</span>
                        </span>
                        <span className="mt-4 block truncate text-xs text-haze sm:text-sm">{c.specs.gpu ?? '\u00a0'}</span>
                    </button>
                </li>
            );
        })}
    </ul>
);

export default SeatMap;
