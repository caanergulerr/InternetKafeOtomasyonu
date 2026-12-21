import { FormEvent, useState } from 'react';
import { X } from 'lucide-react';
import { Computer, createReservation } from '../services/api';
import { Account } from '../services/account';
import { dayLabel, hhmm, sessionEnd, stateText, upcoming } from '../lib';

interface Props {
    computer: Computer;
    initialHours?: number;
    account: Account | null;
    onShowAccount: () => void;
    onClose: () => void;
    onReserved: () => void;
}

const HOURS = [1, 2, 3, 4, 5, 6];
const pad = (n: number) => String(n).padStart(2, '0');
const toDateInput = (d: Date) => `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;

// Next quarter hour from now, or from the end of the running session.
const firstStart = (c: Computer) => {
    const d = new Date(Math.max(Date.now(), sessionEnd(c)?.getTime() ?? 0));
    if (c.status === 'Occupied' && !sessionEnd(c)) d.setMinutes(d.getMinutes() + 30);
    d.setMinutes(Math.floor(d.getMinutes() / 15) * 15 + 15, 0, 0);
    return d;
};

const errorText = (err: any) => {
    if (typeof err.response?.data === 'string' && err.response.data) return err.response.data;
    if (err.response) return 'Rezervasyon yapılamadı. Bilgileri kontrol edip yeniden dene.';
    return 'Sunucuya ulaşılamadı. Birazdan yeniden dene.';
};

const DeskPanel = ({ computer, initialHours, account, onClose, onReserved, onShowAccount }: Props) => {
    const [initial] = useState(() => firstStart(computer));
    const [name, setName] = useState('');
    const [date, setDate] = useState(toDateInput(initial));
    const [time, setTime] = useState(`${pad(initial.getHours())}:${pad(initial.getMinutes())}`);
    const [hours, setHours] = useState(initialHours ?? 2);
    const [error, setError] = useState('');
    const [sending, setSending] = useState(false);
    const [done, setDone] = useState<{ start: Date; end: Date } | null>(null);

    const start = new Date(`${date}T${time}`);
    const end = new Date(start.getTime() + hours * 3600_000);
    const valid = !isNaN(start.getTime());
    const closed = computer.status === 'Off' || computer.status === 'Maintenance';
    const reservations = upcoming(computer);

    const submit = async (e: FormEvent) => {
        e.preventDefault();
        setError('');
        if (!account && !name.trim()) return setError('Rezervasyon için adını yaz.');
        if (!valid) return setError('Geçerli bir tarih ve saat seç.');
        if (start.getTime() < Date.now()) return setError('Başlangıç saati geçmişte kalıyor. Daha ileri bir saat seç.');

        setSending(true);
        try {
            await createReservation({
                computerId: computer.id,
                customerName: account ? undefined : name.trim(),
                startTime: start.toISOString(),
                endTime: end.toISOString(),
            });
            setDone({ start, end });
            onReserved();
        } catch (err) {
            setError(errorText(err));
        } finally {
            setSending(false);
        }
    };

    const specs = [
        ['Ekran kartı', computer.specs.gpu],
        ['İşlemci', computer.specs.cpu],
        ['Bellek', computer.specs.ram],
        ['Monitör', computer.specs.monitor],
        ['Ekipman', computer.specs.mouseKeyboard],
    ].filter(([, v]) => v);

    return (
        <section aria-label={computer.name} className="p-6">
            <div className="flex items-start justify-between gap-4">
                <div>
                    <h2 className="font-display text-2xl font-semibold">{computer.name}</h2>
                    <p className={`mt-1 font-semibold ${computer.status === 'Available' ? 'text-lamp' : computer.status === 'Reserved' ? 'text-flare' : 'text-haze'}`}>
                        {stateText(computer)}
                        {sessionEnd(computer) && `, oturum ${hhmm(sessionEnd(computer)!)} saatinde bitiyor`}
                    </p>
                </div>
                <button type="button" onClick={onClose} aria-label="Kapat" className="-mr-2 -mt-1 grid h-11 w-11 place-items-center rounded-full text-haze hover:bg-desk hover:text-star">
                    <X size={22} />
                </button>
            </div>

            {specs.length > 0 && (
                <dl className="mt-5 grid grid-cols-[auto_1fr] gap-x-5 gap-y-1.5 text-sm">
                    {specs.map(([k, v]) => (
                        <div key={k} className="contents">
                            <dt className="text-haze">{k}</dt>
                            <dd className="font-medium">{v}</dd>
                        </div>
                    ))}
                </dl>
            )}

            {computer.games.length > 0 && <p className="mt-4 text-sm leading-relaxed"><span className="text-haze">Yüklü oyunlar: </span>{computer.games.join(', ')}</p>}

            {reservations.length > 0 && (
                <div className="mt-4 rounded-lg border border-flare/50 px-4 py-3 text-sm">
                    <p className="font-semibold text-flare">Ayrılmış saatler</p>
                    <ul className="mt-1 tabular-nums">
                        {reservations.map(r => <li key={r.start.getTime()}>{dayLabel(r.start)} {hhmm(r.start)} – {hhmm(r.end)}</li>)}
                    </ul>
                </div>
            )}

            <div className="mt-6 border-t border-line pt-6">
                {done ? (
                    <div role="status">
                        <p className="font-display text-lg font-semibold text-lamp">Masan ayrıldı</p>
                        <p className="mt-2">{computer.name}, {dayLabel(done.start).toLocaleLowerCase('tr-TR')} {hhmm(done.start)} – {hhmm(done.end)}.</p>
                        <p className="mt-1 text-sm text-haze">Geldiğinde kasada adını söylemen yeterli. Başlangıçtan 30 dakika sonra gelinmeyen rezervasyon iptal edilir.</p>
                        <div className="mt-5 flex flex-wrap gap-2"><button type="button" onClick={onClose} className="chip">Salona dön</button>
                            {account && <button type="button" onClick={onShowAccount} className="chip">Rezervasyonlarım</button>}
                        </div>
                    </div>
                ) : closed ? (
                    <p className="text-haze">Bu masa şu an kullanıma kapalı. Salondan başka bir masa seç.</p>
                ) : (
                    <form onSubmit={submit} noValidate className="space-y-4">
                        {account ? (
                            <p className="rounded-lg bg-desk px-4 py-3 text-sm">Rezervasyon <span className="font-semibold">{account.name}</span> adına, hesabına kaydedilecek.</p>
                        ) : (
                            <label className="block text-sm font-medium">
                                Ad soyad
                                <input className="field mt-1.5 text-base" value={name} onChange={e => setName(e.target.value)} autoComplete="name" />
                                <span className="mt-1 block text-xs font-normal text-haze">Hesabınla giriş yaparsan rezervasyonlarını tek yerden takip edersin.</span>
                            </label>
                        )}
                        <div className="grid grid-cols-2 gap-3">
                            <label className="block text-sm font-medium">
                                Gün
                                <input type="date" className="field mt-1.5 text-base" value={date} min={toDateInput(new Date())} onChange={e => setDate(e.target.value)} />
                            </label>
                            <label className="block text-sm font-medium">
                                Başlangıç
                                <input type="time" step={900} className="field mt-1.5 text-base" value={time} onChange={e => setTime(e.target.value)} />
                            </label>
                        </div>
                        <fieldset>
                            <legend className="text-sm font-medium">Kaç saat?</legend>
                            <div className="mt-1.5 grid grid-cols-6 gap-2">
                                {HOURS.map(h => (
                                    <button key={h} type="button" className="chip px-0 tabular-nums" aria-label={`${h} saat`} aria-pressed={hours === h} onClick={() => setHours(h)}>{h}</button>
                                ))}
                            </div>
                        </fieldset>
                        {error && <p role="alert" className="text-sm font-medium text-flare">{error}</p>}
                        <button type="submit" disabled={sending} className="min-h-[52px] w-full rounded-lg bg-lamp px-4 font-semibold text-night transition-colors hover:bg-[#ffdd8a] disabled:opacity-60">
                            {sending ? 'Ayrılıyor…' : valid ? `Masayı ayır, ${hhmm(start)} – ${hhmm(end)}` : 'Masayı ayır'}
                        </button>
                    </form>
                )}
            </div>
        </section>
    );
};

export default DeskPanel;
