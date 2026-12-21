import { Computer } from './services/api';

export type SeatState = 'free' | 'busy' | 'reserved' | 'off';

// Reservation times come from the API in UTC but without the "Z" suffix.
export const parseUtc = (d: string) => new Date(d.endsWith('Z') ? d : d + 'Z');

export const hhmm = (d: Date) => d.toLocaleTimeString('tr-TR', { hour: '2-digit', minute: '2-digit' });

export const dayLabel = (d: Date) => {
    const today = new Date();
    const tomorrow = new Date();
    tomorrow.setDate(today.getDate() + 1);
    if (d.toDateString() === today.toDateString()) return 'Bugün';
    if (d.toDateString() === tomorrow.toDateString()) return 'Yarın';
    return d.toLocaleDateString('tr-TR', { day: 'numeric', month: 'long' });
};

export const seatState = (c: Computer): SeatState =>
    c.status === 'Available' ? 'free' : c.status === 'Occupied' ? 'busy' : c.status === 'Reserved' ? 'reserved' : 'off';

export const stateText = (c: Computer) =>
    ({ Available: 'Boş', Occupied: 'Dolu', Reserved: 'Rezerve', Off: 'Kapalı', Maintenance: 'Bakımda' })[c.status];

export const upcoming = (c: Computer) =>
    c.reservations
        .map(r => ({ start: parseUtc(r.startTime), end: parseUtc(r.endTime) }))
        .sort((a, b) => a.start.getTime() - b.start.getTime());

// Session end times are stored in local time, so they are parsed as-is.
export const sessionEnd = (c: Computer) => {
    if (c.status !== 'Occupied' || !c.busyUntil) return null;
    const end = new Date(c.busyUntil);
    return end > new Date() ? end : null;
};
