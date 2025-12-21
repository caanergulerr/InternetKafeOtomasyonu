import React from 'react';
import { Computer } from '../services/api';
import { Monitor, Cpu, Clock, CalendarCheck, Gamepad2, Zap } from 'lucide-react';
import { format } from 'date-fns';
import { tr } from 'date-fns/locale';

interface Props {
    computer: Computer;
    onReserveClick: (c: Computer) => void;
}

const ComputerCard: React.FC<Props> = ({ computer, onReserveClick }) => {
    // Status is returned as string from API
    const isOccupied = computer.status === 'Occupied';
    const isOff = computer.status === 'Off';

    // API returns only reservations where EndTime > Now.
    // So ANY reservation in this list means the computer is either Reserved NOW or in the FUTURE.
    // We sort to find the nearest one.
    const sortedReservations = computer.reservations?.sort((a, b) =>
        new Date(a.startTime).getTime() - new Date(b.startTime).getTime()
    ) || [];

    const effectiveReservation = sortedReservations[0];

    // Status Logic: If there is ANY reservation, show Reserved (unless Occupied/Off)
    const showReserved = !isOccupied && !isOff && !!effectiveReservation;
    const isAvailable = !isOccupied && !showReserved && !isOff; // Explicitly mutually exclusive

    let statusText = "Müsait";
    let statusColor = "text-emerald-400";
    let statusBg = "bg-emerald-500/10 border-emerald-500/20";
    let glowColorClass = "bg-emerald-500";
    let shadowGlowClass = "group-hover:shadow-[0_0_30px_-5px_rgba(52,211,153,0.3)]";

    if (isOccupied) {
        statusText = "DOLU";
        statusColor = "text-red-400";
        statusBg = "bg-red-500/10 border-red-500/20";
        glowColorClass = "bg-red-600";
        shadowGlowClass = "group-hover:shadow-[0_0_30px_-5px_rgba(248,113,113,0.3)]";
    } else if (showReserved) {
        statusText = "REZERVE";
        statusColor = "text-yellow-400";
        statusBg = "bg-yellow-500/10 border-yellow-500/20";
        glowColorClass = "bg-yellow-500";
        shadowGlowClass = "group-hover:shadow-[0_0_30px_-5px_rgba(250,204,21,0.3)]";
    } else if (isOff) { // Off
        statusText = "KAPALI";
        statusColor = "text-slate-500";
        statusBg = "bg-slate-800 border-slate-700";
        glowColorClass = "bg-slate-700";
        shadowGlowClass = "";
    }

    // Append 'Z' to force UTC interpretation if missing.
    // The API returns UTC values (e.g. 14:00) but without 'Z' suffix, causing browser to see it as Local 14:00.
    // Adding 'Z' makes it UTC 14:00, which browser displays as Local 17:00 (TRT).
    const parseDate = (d: string) => d.endsWith('Z') ? new Date(d) : new Date(d + 'Z');

    // Format reservation details
    let reservationDetails = null;
    if (effectiveReservation) {
        const start = parseDate(effectiveReservation.startTime);
        const end = parseDate(effectiveReservation.endTime);

        // Show "Sıradaki" if it hasn't started yet
        // Show regular if it is active
        const now = new Date();
        const isUpcoming = start > now;

        reservationDetails = (
            <div className={`mt-2 text-xs text-center font-mono p-1.5 rounded border ${isUpcoming ? 'text-blue-200/80 bg-blue-900/20 border-blue-500/20' : 'text-yellow-200/80 bg-yellow-900/20 border-yellow-500/20'}`}>
                {isUpcoming && <div className="text-[10px] uppercase text-blue-400 mb-0.5">Sıradaki</div>}
                <div>{effectiveReservation.customerName}</div>
                <div>{start.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })} - {end.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}</div>
            </div>
        );
    }
    return (
        <div className="relative group h-full">
            {/* Glow Effect */}
            <div className={`absolute -inset-0.5 rounded-xl blur opacity-0 group-hover:opacity-40 transition duration-500 ${glowColorClass}`}></div>

            <div className={`relative bg-[#0b1121] border border-slate-800 rounded-xl p-5 h-full flex flex-col hover:border-slate-600 transition-colors ${shadowGlowClass}`}>

                {/* Header */}
                <div className="flex justify-between items-center mb-4">
                    <div className="flex items-center gap-2">
                        <h3 className="text-xl font-bold text-white group-hover:text-brand-neon transition-colors">{computer.name}</h3>
                        {/* Specs Icons */}
                        <div className="flex gap-1">
                            {computer.specs.cpu?.includes('i9') && <Cpu size={14} className="text-brand-neon" />}
                            {computer.specs.gpu?.includes('40') && <Zap size={14} className="text-yellow-400" />}
                        </div>
                    </div>
                    <div className={`px-3 py-1 rounded-full text-xs font-bold border backdrop-blur-sm ${statusBg} ${statusColor} shadow-sm`}>
                        {statusText}
                    </div>
                </div>

                {/* Reservation Info Block */}
                {reservationDetails}

                {/* Specs Grid */}
                <div className="grid grid-cols-2 gap-2 mb-4">
                    <div className="bg-slate-900/80 p-2 rounded border border-slate-800 flex items-center gap-2">
                        <Cpu size={16} className="text-blue-500" />
                        <span className="text-[11px] font-mono text-slate-300 truncate" title={computer.specs.cpu}>{computer.specs.cpu || 'N/A'}</span>
                    </div>
                    <div className="bg-slate-900/80 p-2 rounded border border-slate-800 flex items-center gap-2">
                        <Monitor size={16} className="text-purple-500" />
                        <span className="text-[11px] font-mono text-slate-300 truncate" title={computer.specs.gpu}>{computer.specs.gpu || 'N/A'}</span>
                    </div>
                </div>

                {/* Games Badge */}
                {computer.games && computer.games.length > 0 && (
                    <div className="mb-4 flex flex-wrap gap-1">
                        {computer.games.slice(0, 3).map((g, i) => (
                            <span key={i} className="text-[10px] bg-indigo-950 text-indigo-300 px-2 py-0.5 rounded border border-indigo-900/50">
                                {g}
                            </span>
                        ))}
                        {computer.games.length > 3 && (
                            <span className="text-[10px] bg-slate-800 text-slate-400 px-2 py-0.5 rounded">
                                +{computer.games.length - 3}
                            </span>
                        )}
                    </div>
                )}

            </div>

            {/* Hover Overlay for Details */}
            <div className="absolute inset-0 bg-[#0b1121]/98 rounded-xl border border-blue-500/30 opacity-0 group-hover:opacity-100 transition-opacity duration-300 pointer-events-none group-hover:pointer-events-auto p-4 flex flex-col z-20 overflow-y-auto backdrop-blur-md">
                <h4 className="text-brand-neon font-bold mb-3 text-sm border-b border-white/10 pb-2 text-center">Bilgisayar Detayı</h4>

                {/* Active Session / Reservation Info */}
                <div className="mb-4 space-y-2">
                    {isOccupied && computer.busyUntil ? (
                        <div className="bg-red-900/40 text-red-200 text-xs p-2 rounded border border-red-500/30 flex justify-between items-center shadow-sm">
                            <span className="font-semibold text-red-400">Oturum Bitişi:</span>
                            <span className="font-mono text-white text-sm">{format(new Date(computer.busyUntil), 'HH:mm', { locale: tr })}</span>
                        </div>
                    ) : isOccupied ? (
                        <div className="bg-red-900/40 text-red-200 text-xs p-2 rounded border border-red-500/30 text-center font-bold">Süresiz Oturum</div>
                    ) : null}

                    {effectiveReservation && (
                        <div className="bg-yellow-900/40 text-yellow-200 text-xs p-2 rounded border border-yellow-500/30 shadow-sm">
                            <div className="flex justify-between items-center mb-1">
                                <span className="font-semibold text-yellow-400">Rezervasyon:</span>
                                <span className="text-yellow-100">{effectiveReservation.customerName}</span>
                            </div>
                            <div className="text-right font-mono text-white">{format(parseDate(effectiveReservation.startTime), 'HH:mm')} - {format(parseDate(effectiveReservation.endTime), 'HH:mm')}</div>
                        </div>
                    )}
                </div>

                {/* Hardware Specs */}
                <div className="mb-4">
                    <div className="text-[10px] uppercase text-slate-500 font-bold mb-1 tracking-wider">Donanım</div>
                    <div className="text-xs text-slate-300 space-y-1.5 bg-slate-900/50 p-2 rounded border border-slate-800">
                        <div className="flex justify-between border-b border-slate-800 pb-1"><span>CPU</span> <span className="font-mono text-white text-[11px]">{computer.specs.cpu || '-'}</span></div>
                        <div className="flex justify-between border-b border-slate-800 pb-1"><span>GPU</span> <span className="font-mono text-white text-[11px]">{computer.specs.gpu || '-'}</span></div>
                        <div className="flex justify-between border-b border-slate-800 pb-1"><span>RAM</span> <span className="font-mono text-white text-[11px]">{computer.specs.ram || '-'}</span></div>
                        <div className="flex justify-between border-b border-slate-800 pb-1"><span>Ekran</span> <span className="font-mono text-white text-[10px] text-right max-w-[120px] truncate" title={computer.specs.monitor}>{computer.specs.monitor || '-'}</span></div>
                        <div className="flex justify-between"><span>Ekipman</span> <span className="font-mono text-white text-[10px] text-right max-w-[120px] truncate" title={computer.specs.mouseKeyboard}>{computer.specs.mouseKeyboard || '-'}</span></div>
                    </div>
                </div>

                {/* Full Games List */}
                <div className="flex-1 min-h-0">
                    <div className="text-[10px] uppercase text-slate-500 font-bold mb-1 tracking-wider">Oyunlar ({computer.games?.length || 0})</div>
                    <div className="flex flex-wrap gap-1.5 max-h-[150px] overflow-y-auto pr-1">
                        {computer.games?.map((g, i) => (
                            <span key={i} className="text-[10px] bg-slate-800 hover:bg-slate-700 text-slate-300 px-2 py-1 rounded border border-slate-700 transition-colors cursor-default">
                                {g}
                            </span>
                        ))}
                    </div>
                </div>
            </div>

            {/* Status Details (Original footer, visible when not hovering) */}
            <div className="mt-auto space-y-3 relative z-10">
                <button
                    onClick={() => onReserveClick(computer)}
                    disabled={!isAvailable && !showReserved}
                    className="w-full py-2 rounded-lg bg-gradient-to-r from-brand-neon to-blue-600 hover:to-brand-neon text-white text-xs font-bold shadow-lg shadow-blue-500/20 hover:shadow-blue-500/40 transition-all duration-300 disabled:opacity-50 disabled:cursor-not-allowed disabled:shadow-none border border-white/10 uppercase tracking-wide"
                >
                    Rezervasyon Yap
                </button>
            </div>
        </div>
    );
};

export default ComputerCard;
