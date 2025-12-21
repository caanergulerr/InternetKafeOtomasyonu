import React, { useState } from 'react';
import { createReservation } from '../services/api';
import { X, Calendar } from 'lucide-react';

interface Props {
    computerId: number;
    computerName: string;
    onClose: () => void;
    onSuccess: () => void;
}

const ReservationModal: React.FC<Props> = ({ computerId, computerName, onClose, onSuccess }) => {
    const [customerName, setCustomerName] = useState('');
    const [startTime, setStartTime] = useState('');
    const [endTime, setEndTime] = useState('');
    const [error, setError] = useState('');
    const [loading, setLoading] = useState(false);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError('');
        setLoading(true);

        try {
            if (!customerName || !startTime || !endTime) {
                throw new Error("Lütfen tüm alanları doldurun.");
            }

            const start = new Date(startTime);
            const end = new Date(endTime);

            if (start >= end) {
                throw new Error("Bitiş saati başlangıçtan sonra olmalıdır.");
            }

            await createReservation({
                computerId,
                customerName,
                startTime: start.toISOString(),
                endTime: end.toISOString()
            });

            onSuccess();
            onClose();
        } catch (err: any) {
            setError(err.response?.data || err.message || "Rezervasyon başarısız.");
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="fixed inset-0 bg-black bg-opacity-80 flex items-center justify-center p-4 z-50">
            <div className="bg-slate-900 border border-slate-700 rounded-lg w-full max-w-md p-6 shadow-2xl relative">
                <button onClick={onClose} className="absolute top-4 right-4 text-gray-400 hover:text-white">
                    <X />
                </button>

                <h2 className="text-xl font-bold text-white mb-6 flex items-center gap-2">
                    <Calendar className="text-brand-neon" />
                    Rezervasyon: {computerName}
                </h2>

                {error && (
                    <div className="bg-red-900/50 border border-red-500 text-red-200 p-3 rounded mb-4 text-sm">
                        {error}
                    </div>
                )}

                <form onSubmit={handleSubmit} className="space-y-4">
                    <div>
                        <label className="block text-gray-400 text-sm mb-1">Adınız Soyadınız</label>
                        <input
                            type="text"
                            value={customerName}
                            onChange={(e) => setCustomerName(e.target.value)}
                            className="w-full bg-slate-800 border border-slate-600 rounded p-2 text-white focus:outline-none focus:border-brand-neon"
                            placeholder="Ahmet Yılmaz"
                        />
                    </div>

                    <div className="grid grid-cols-2 gap-4">
                        <div>
                            <label className="block text-gray-400 text-sm mb-1">Başlangıç</label>
                            <input
                                type="datetime-local"
                                value={startTime}
                                onChange={(e) => setStartTime(e.target.value)}
                                className="w-full bg-slate-800 border border-slate-600 rounded p-2 text-white text-sm"
                            />
                        </div>
                        <div>
                            <label className="block text-gray-400 text-sm mb-1">Bitiş</label>
                            <input
                                type="datetime-local"
                                value={endTime}
                                onChange={(e) => setEndTime(e.target.value)}
                                className="w-full bg-slate-800 border border-slate-600 rounded p-2 text-white text-sm"
                            />
                        </div>
                    </div>

                    <button
                        type="submit"
                        disabled={loading}
                        className="w-full bg-brand-neon hover:bg-blue-600 text-white font-bold py-2 rounded transition-colors disabled:opacity-50 mt-4"
                    >
                        {loading ? 'İşleniyor...' : 'Rezerve Et'}
                    </button>
                </form>
            </div>
        </div>
    );
};

export default ReservationModal;
