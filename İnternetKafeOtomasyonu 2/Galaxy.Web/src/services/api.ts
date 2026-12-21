import axios from 'axios';

const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5000/api';

export interface Computer {
    id: number;
    name: string;
    status: 'Available' | 'Occupied' | 'Reserved' | 'Off' | 'Maintenance';
    busyUntil: string | null;
    specs: {
        cpu: string;
        gpu: string;
        ram: string;
        monitor: string;
        mouseKeyboard: string;
    };
    games: string[];
    reservations: { startTime: string; endTime: string; customerName: string; }[];
}

export const fetchComputers = async () => {
    const response = await axios.get<Computer[]>(`${API_URL}/computers`);
    return response.data;
};

export const createReservation = async (reservation: {
    computerId: number;
    customerName: string;
    startTime: string; // ISO string
    endTime: string;   // ISO string
}) => {
    const response = await axios.post(`${API_URL}/reservations`, reservation);
    return response.data;
};

export interface Suggestion {
    computerIds: number[];
    reason: string;
    hours: number;
    game: string | null;
    usedAi: boolean;
}

export const suggestSeats = async (text: string) => {
    const response = await axios.post<Suggestion>(`${API_URL}/recommendations`, { text });
    return response.data;
};
