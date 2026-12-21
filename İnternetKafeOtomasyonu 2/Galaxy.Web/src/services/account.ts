import { useCallback, useEffect, useState } from 'react';
import { api } from './api';

const TOKEN_KEY = 'galaxy-token';

export interface AccountReservation { id: number; computer: string; startTime: string; endTime: string; canCancel: boolean; }
export interface AccountSession { id: number; computer: string; startTime: string; endTime: string; totalPrice: number; }
export interface Account {
    name: string;
    username: string;
    phone: string | null;
    balance: number;
    sessionCount: number;
    totalSpent: number;
    totalHours: number;
    reservations: AccountReservation[];
    sessions: AccountSession[];
}

export const getToken = () => localStorage.getItem(TOKEN_KEY);

// Every request carries the customer's token when they are signed in
api.interceptors.request.use(config => {
    const token = getToken();
    if (token) config.headers.Authorization = `Bearer ${token}`;
    return config;
});

export const apiError = (err: any, fallback: string) =>
    typeof err?.response?.data === 'string' && err.response.data ? err.response.data
        : err?.response ? fallback : 'Sunucuya ulaşılamadı. Birazdan yeniden dene.';

/** Signed-in customer state, shared by the header, the account page and the reservation form. */
export const useAccount = () => {
    const [account, setAccount] = useState<Account | null>(null);
    const [checking, setChecking] = useState(!!getToken());

    const refresh = useCallback(async () => {
        if (!getToken()) { setAccount(null); setChecking(false); return; }
        try {
            setAccount((await api.get<Account>('/account/me')).data);
        } catch (err: any) {
            if (err?.response?.status === 401) { localStorage.removeItem(TOKEN_KEY); setAccount(null); }
        } finally {
            setChecking(false);
        }
    }, []);

    useEffect(() => { refresh(); }, [refresh]);

    const signIn = async (path: 'login' | 'register', body: object) => {
        const { data } = await api.post<{ token: string }>(`/account/${path}`, body);
        localStorage.setItem(TOKEN_KEY, data.token);
        await refresh();
    };

    const signOut = () => { localStorage.removeItem(TOKEN_KEY); setAccount(null); };

    const cancelReservation = async (id: number) => {
        await api.delete(`/account/reservations/${id}`);
        await refresh();
    };

    return { account, checking, refresh, signIn, signOut, cancelReservation };
};

export type AccountState = ReturnType<typeof useAccount>;
