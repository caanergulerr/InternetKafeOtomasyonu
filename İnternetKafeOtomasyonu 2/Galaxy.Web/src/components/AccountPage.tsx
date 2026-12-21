import { FormEvent, useState } from 'react';
import { AccountState, apiError } from '../services/account';
import { dayLabel, hhmm, parseUtc } from '../lib';

interface Props {
    state: AccountState;
    onBrowse: () => void;
}

const money = (v: number) => v.toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 }) + ' TL';
// Session times are stored by the desktop app in local time
const local = (d: string) => new Date(d.replace(/Z$/, ''));

const SignIn = ({ state }: { state: AccountState }) => {
    const [mode, setMode] = useState<'login' | 'register'>('login');
    const [form, setForm] = useState({ name: '', phone: '', username: '', password: '' });
    const [error, setError] = useState('');
    const [sending, setSending] = useState(false);
    const set = (k: keyof typeof form) => (e: { target: { value: string } }) => setForm({ ...form, [k]: e.target.value });

    const submit = async (e: FormEvent) => {
        e.preventDefault();
        setError('');
        if (!form.username.trim() || !form.password) return setError('Kullanıcı adını ve şifreni yaz.');
        if (mode === 'register' && !form.name.trim()) return setError('Adını ve soyadını yaz.');
        setSending(true);
        try {
            await state.signIn(mode, mode === 'login' ? { username: form.username, password: form.password } : form);
        } catch (err) {
            setError(apiError(err, mode === 'login' ? 'Giriş yapılamadı.' : 'Hesap oluşturulamadı.'));
        } finally {
            setSending(false);
        }
    };

    return (
        <div className="mx-auto max-w-md py-6 sm:py-12">
            <h1 className="font-display text-3xl font-bold sm:text-4xl">{mode === 'login' ? 'Hesabına gir' : 'Hesap oluştur'}</h1>
            <p className="mt-3 text-haze">Rezervasyonlarını, bakiyeni ve oynadığın oturumları buradan takip edersin.</p>
            <form onSubmit={submit} noValidate className="mt-8 space-y-4 rounded-2xl bg-room p-6">
                {mode === 'register' && (
                    <>
                        <label className="block text-sm font-medium">Ad soyad
                            <input className="field mt-1.5 text-base" value={form.name} onChange={set('name')} autoComplete="name" />
                        </label>
                        <label className="block text-sm font-medium">Telefon <span className="font-normal text-haze">(isteğe bağlı)</span>
                            <input className="field mt-1.5 text-base" type="tel" value={form.phone} onChange={set('phone')} autoComplete="tel" />
                        </label>
                    </>
                )}
                <label className="block text-sm font-medium">Kullanıcı adı
                    <input className="field mt-1.5 text-base" value={form.username} onChange={set('username')} autoComplete="username" autoCapitalize="none" />
                </label>
                <label className="block text-sm font-medium">Şifre
                    <input className="field mt-1.5 text-base" type="password" value={form.password} onChange={set('password')} autoComplete={mode === 'login' ? 'current-password' : 'new-password'} />
                    {mode === 'register' && <span className="mt-1 block text-xs font-normal text-haze">En az 6 karakter.</span>}
                </label>
                {error && <p role="alert" className="text-sm font-medium text-flare">{error}</p>}
                <button type="submit" disabled={sending} className="min-h-[52px] w-full rounded-lg bg-lamp px-4 font-semibold text-night hover:bg-[#ffdd8a] disabled:opacity-60">
                    {sending ? 'Bekle…' : mode === 'login' ? 'Giriş yap' : 'Hesabı oluştur'}
                </button>
            </form>
            <p className="mt-5 text-center text-sm text-haze">
                {mode === 'login' ? 'Hesabın yok mu?' : 'Zaten hesabın var mı?'}{' '}
                <button type="button" className="min-h-[44px] font-semibold text-star underline underline-offset-4" onClick={() => { setMode(mode === 'login' ? 'register' : 'login'); setError(''); }}>
                    {mode === 'login' ? 'Hesap oluştur' : 'Giriş yap'}
                </button>
            </p>
        </div>
    );
};

const AccountPage = ({ state, onBrowse }: Props) => {
    const { account, checking, signOut, cancelReservation } = state;
    const [error, setError] = useState('');
    const [cancelling, setCancelling] = useState<number | null>(null);

    if (checking) return <p className="py-16 text-haze" role="status">Hesabın yükleniyor…</p>;
    if (!account) return <SignIn state={state} />;

    const cancel = async (id: number) => {
        if (!confirm('Bu rezervasyonu iptal etmek istiyor musun?')) return;
        setError('');
        setCancelling(id);
        try { await cancelReservation(id); } catch (err) { setError(apiError(err, 'Rezervasyon iptal edilemedi.')); } finally { setCancelling(null); }
    };

    const stats = [['Bakiye', money(account.balance)], ['Oynanan oturum', String(account.sessionCount)], ['Toplam süre', `${account.totalHours.toLocaleString('tr-TR')} saat`], ['Toplam harcama', money(account.totalSpent)]];

    return (
        <div className="py-6 sm:py-10">
            <div className="flex flex-wrap items-end justify-between gap-4">
                <div>
                    <h1 className="font-display text-[clamp(2rem,5vw,3.25rem)] font-bold leading-tight">Merhaba, {account.name.split(' ')[0]}</h1>
                    <p className="mt-2 text-haze">@{account.username}</p>
                </div>
                <button type="button" onClick={signOut} className="chip">Çıkış yap</button>
            </div>

            <dl className="mt-8 grid grid-cols-2 gap-3 lg:grid-cols-4">
                {stats.map(([k, v], i) => (
                    <div key={k} className={`rounded-2xl p-5 ${i === 0 ? 'bg-lamp text-night' : 'bg-room'}`}>
                        <dt className={`text-sm ${i === 0 ? 'text-night/75' : 'text-haze'}`}>{k}</dt>
                        <dd className="mt-1 font-display text-xl font-semibold tabular-nums sm:text-2xl">{v}</dd>
                    </div>
                ))}
            </dl>
            <p className="mt-3 text-sm text-haze">Bakiye yüklemek için kasaya uğrayabilirsin.</p>

            <section className="mt-10" aria-labelledby="res-title">
                <h2 id="res-title" className="font-display text-xl font-semibold">Rezervasyonlarım</h2>
                {error && <p role="alert" className="mt-3 font-medium text-flare">{error}</p>}
                {account.reservations.length === 0 ? (
                    <div className="mt-4 rounded-2xl border-2 border-dashed border-line p-6 text-haze">
                        Yaklaşan rezervasyonun yok.{' '}
                        <button type="button" onClick={onBrowse} className="min-h-[44px] font-semibold text-star underline underline-offset-4">Masa seç</button>
                    </div>
                ) : (
                    <ul className="mt-4 space-y-3">
                        {account.reservations.map(r => {
                            const start = parseUtc(r.startTime), end = parseUtc(r.endTime);
                            return (
                                <li key={r.id} className="flex flex-wrap items-center justify-between gap-3 rounded-2xl bg-room px-5 py-4">
                                    <div>
                                        <p className="font-semibold">{r.computer}</p>
                                        <p className="text-haze tabular-nums">{dayLabel(start)} {hhmm(start)} – {hhmm(end)}{!r.canCancel && ' · şu an sürüyor'}</p>
                                    </div>
                                    {r.canCancel && (
                                        <button type="button" className="chip" disabled={cancelling === r.id} onClick={() => cancel(r.id)}>
                                            {cancelling === r.id ? 'İptal ediliyor…' : 'İptal et'}
                                        </button>
                                    )}
                                </li>
                            );
                        })}
                    </ul>
                )}
            </section>

            <section className="mt-10" aria-labelledby="hist-title">
                <h2 id="hist-title" className="font-display text-xl font-semibold">Geçmiş oturumlarım</h2>
                {account.sessions.length === 0 ? (
                    <p className="mt-4 text-haze">Hesabına kayıtlı bir oturum yok. Rezervasyonla başlayan oturumların burada görünür.</p>
                ) : (
                    <div className="mt-4 overflow-x-auto rounded-2xl bg-room">
                        <table className="w-full min-w-[480px] text-left">
                            <thead className="text-sm text-haze">
                                <tr className="border-b border-line"><th className="px-5 py-3 font-medium">Tarih</th><th className="px-5 py-3 font-medium">Masa</th><th className="px-5 py-3 font-medium">Süre</th><th className="px-5 py-3 text-right font-medium">Tutar</th></tr>
                            </thead>
                            <tbody className="tabular-nums">
                                {account.sessions.map(s => {
                                    const start = local(s.startTime), mins = Math.round((local(s.endTime).getTime() - start.getTime()) / 60000);
                                    return (
                                        <tr key={s.id} className="border-b border-line last:border-0">
                                            <td className="px-5 py-3">{start.toLocaleDateString('tr-TR')} {hhmm(start)}</td>
                                            <td className="px-5 py-3">{s.computer}</td>
                                            <td className="px-5 py-3">{mins >= 60 ? `${Math.floor(mins / 60)} sa ${mins % 60} dk` : `${mins} dk`}</td>
                                            <td className="px-5 py-3 text-right">{money(s.totalPrice)}</td>
                                        </tr>
                                    );
                                })}
                            </tbody>
                        </table>
                    </div>
                )}
            </section>
        </div>
    );
};

export default AccountPage;
