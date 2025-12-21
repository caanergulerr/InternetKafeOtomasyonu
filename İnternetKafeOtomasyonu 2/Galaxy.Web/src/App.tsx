import { useEffect, useState } from 'react';
import { Computer, fetchComputers } from './services/api';
import ComputerCard from './components/ComputerCard';
import ReservationModal from './components/ReservationModal';
import { Gamepad2, RefreshCw, Filter, Monitor, Cpu, X, Eraser } from 'lucide-react';

function App() {
    const [computers, setComputers] = useState<Computer[]>([]);
    const [loading, setLoading] = useState(true);
    const [selectedComputer, setSelectedComputer] = useState<Computer | null>(null);

    // Filters
    const [selectedCpu, setSelectedCpu] = useState<string | null>(null);
    const [selectedGpu, setSelectedGpu] = useState<string | null>(null);
    const [selectedGame, setSelectedGame] = useState<string | null>(null);

    // UI State
    const [isSidebarOpen, setIsSidebarOpen] = useState(false); // Default closed

    const loadData = async () => {
        setLoading(true);
        try {
            const data = await fetchComputers();
            setComputers(data);
        } catch (err) {
            console.error(err);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        loadData();
        const interval = setInterval(loadData, 30000);
        return () => clearInterval(interval);
    }, []);

    // Filter Logic
    const uniqueCpus = [...new Set(computers.map(c => c.specs.cpu || 'N/A'))].filter(x => x !== 'N/A');
    const uniqueGpus = [...new Set(computers.map(c => c.specs.gpu || 'N/A'))].filter(x => x !== 'N/A');
    const uniqueGames = [...new Set(computers.flatMap(c => c.games || []))];

    const filteredComputers = computers.filter(c => {
        const cpuMatch = !selectedCpu || c.specs.cpu === selectedCpu;
        const gpuMatch = !selectedGpu || c.specs.gpu === selectedGpu;
        const gameMatch = !selectedGame || (c.games && c.games.includes(selectedGame));
        return cpuMatch && gpuMatch && gameMatch;
    });

    const clearFilters = () => {
        setSelectedCpu(null);
        setSelectedGpu(null);
        setSelectedGame(null);
    };

    return (
        <div className="min-h-screen bg-[#020617] text-white flex transition-all duration-300 relative">

            {/* Mobile Overlay */}
            {isSidebarOpen && (
                <div
                    className="fixed inset-0 bg-black/50 z-30 lg:hidden"
                    onClick={() => setIsSidebarOpen(false)}
                />
            )}

            {/* Sidebar */}
            <aside
                className={`fixed top-0 left-0 h-screen bg-slate-900 border-r border-slate-800 z-40 transition-transform duration-300 w-80 shadow-2xl
            ${isSidebarOpen ? 'translate-x-0' : '-translate-x-full'}
        `}
            >
                <div className="p-6 h-full overflow-y-auto">
                    <div className="flex justify-between items-center mb-8 border-b border-slate-800 pb-4">
                        <div className="flex items-center gap-2 text-brand-neon">
                            <Filter size={20} />
                            <h2 className="text-xl font-bold">Filtrele</h2>
                        </div>
                        <button width={24} onClick={() => setIsSidebarOpen(false)} className="text-slate-400 hover:text-white">
                            <X />
                        </button>
                    </div>

                    <div className="mb-6 flex justify-end">
                        <button
                            onClick={clearFilters}
                            className="text-xs text-slate-400 hover:text-white flex items-center gap-1 bg-slate-800 px-3 py-1.5 rounded transition-colors"
                        >
                            <Eraser size={12} /> Temizle
                        </button>
                    </div>

                    {/* GPU Filter */}
                    <div className="mb-6">
                        <h3 className="text-sm font-semibold text-slate-400 mb-3 flex items-center gap-2">
                            <Monitor size={16} /> Ekran Kartı
                        </h3>
                        <div className="space-y-2">
                            {uniqueGpus.map(gpu => (
                                <label key={gpu} className="flex items-center gap-2 cursor-pointer hover:text-white text-slate-400 text-sm transition-colors group">
                                    <div className={`w-4 h-4 rounded border flex items-center justify-center transition-colors ${selectedGpu === gpu ? 'bg-brand-neon border-brand-neon' : 'border-slate-600 group-hover:border-slate-400'}`}>
                                        {selectedGpu === gpu && <div className="w-2 h-2 bg-white rounded-full" />}
                                    </div>
                                    <input
                                        type="radio"
                                        name="gpu"
                                        checked={selectedGpu === gpu}
                                        onClick={() => setSelectedGpu(selectedGpu === gpu ? null : gpu)}
                                        readOnly
                                        className="hidden"
                                    />
                                    {gpu}
                                </label>
                            ))}
                        </div>
                    </div>

                    {/* CPU Filter */}
                    <div className="mb-6">
                        <h3 className="text-sm font-semibold text-slate-400 mb-3 flex items-center gap-2">
                            <Cpu size={16} /> İşlemci
                        </h3>
                        <div className="space-y-2">
                            {uniqueCpus.map(cpu => (
                                <label key={cpu} className="flex items-center gap-2 cursor-pointer hover:text-white text-slate-400 text-sm transition-colors group">
                                    <div className={`w-4 h-4 rounded border flex items-center justify-center transition-colors ${selectedCpu === cpu ? 'bg-brand-neon border-brand-neon' : 'border-slate-600 group-hover:border-slate-400'}`}>
                                        {selectedCpu === cpu && <div className="w-2 h-2 bg-white rounded-full" />}
                                    </div>
                                    <input
                                        type="radio"
                                        name="cpu"
                                        checked={selectedCpu === cpu}
                                        onClick={() => setSelectedCpu(selectedCpu === cpu ? null : cpu)}
                                        readOnly
                                        className="hidden"
                                    />
                                    {cpu}
                                </label>
                            ))}
                        </div>
                    </div>

                    {/* Game Filter */}
                    <div className='pb-10'>
                        <h3 className="text-sm font-semibold text-slate-400 mb-3 flex items-center gap-2">
                            <Gamepad2 size={16} /> Oyun
                        </h3>
                        <div className="space-y-2">
                            {uniqueGames.map(game => (
                                <label key={game} className="flex items-center gap-2 cursor-pointer hover:text-white text-slate-400 text-sm transition-colors group">
                                    <div className={`w-4 h-4 rounded border flex items-center justify-center transition-colors ${selectedGame === game ? 'bg-brand-neon border-brand-neon' : 'border-slate-600 group-hover:border-slate-400'}`}>
                                        {selectedGame === game && <div className="w-2 h-2 bg-white rounded-full" />}
                                    </div>
                                    <input
                                        type="radio"
                                        name="game"
                                        checked={selectedGame === game}
                                        onClick={() => setSelectedGame(selectedGame === game ? null : game)}
                                        readOnly
                                        className="hidden"
                                    />
                                    {game}
                                </label>
                            ))}
                        </div>
                    </div>
                </div>
            </aside>

            <div className="flex-1 p-6 w-full">
                <header className="max-w-7xl mx-auto mb-10 border-b border-slate-800 pb-6 flex flex-col sm:flex-row justify-between items-center gap-4">
                    <div className="flex items-center gap-3 self-start sm:self-auto">
                        <div className="bg-brand-neon p-2 rounded-lg shadow-[0_0_20px_rgba(59,130,246,0.5)]">
                            <Gamepad2 className="text-white" size={32} />
                        </div>
                        <div>
                            <h1 className="text-3xl font-black tracking-tight text-white">GALAXY <span className="text-brand-neon">NET</span></h1>
                            <p className="text-slate-400 text-sm">Premium Gaming Experience</p>
                        </div>
                    </div>

                    <div className="flex items-center gap-3 w-full sm:w-auto">
                        <button
                            onClick={() => setIsSidebarOpen(true)}
                            className="flex-1 sm:flex-none flex items-center justify-center gap-2 bg-slate-800 hover:bg-slate-700 text-white px-4 py-2 rounded-lg transition-colors border border-slate-700 group"
                        >
                            <Filter size={20} className="text-slate-400 group-hover:text-brand-neon transition-colors" />
                            <span>Filtrele</span>
                        </button>

                        <button
                            onClick={loadData}
                            className="flex-1 sm:flex-none flex items-center justify-center gap-2 bg-slate-900 hover:bg-slate-800 text-slate-400 hover:text-brand-neon px-4 py-2 rounded-lg transition-colors border border-slate-800"
                        >
                            <RefreshCw size={20} className={loading ? 'animate-spin' : ''} />
                            <span>Yenile</span>
                        </button>
                    </div>
                </header>

                <main className="max-w-7xl mx-auto">
                    <div className="mb-6 flex flex-wrap justify-between items-center gap-4">
                        <div className="text-slate-400 text-sm">
                            Toplam <span className="text-white font-bold">{filteredComputers.length}</span> bilgisayar bulundu.
                        </div>

                        {/* Active Filters Summary */}
                        <div className="flex flex-wrap gap-2">
                            {selectedCpu && <span className="text-xs bg-slate-800 px-2 py-1 rounded text-slate-300 border border-slate-700">CPU: {selectedCpu}</span>}
                            {selectedGpu && <span className="text-xs bg-slate-800 px-2 py-1 rounded text-slate-300 border border-slate-700">GPU: {selectedGpu}</span>}
                            {selectedGame && <span className="text-xs bg-slate-800 px-2 py-1 rounded text-slate-300 border border-slate-700">Oyun: {selectedGame}</span>}
                            {(selectedCpu || selectedGpu || selectedGame) && (
                                <button onClick={clearFilters} className="text-xs text-red-400 hover:text-red-300 ml-2">Temizle</button>
                            )}
                        </div>
                    </div>

                    {filteredComputers.length === 0 ? (
                        <div className="text-center py-20 bg-slate-900/50 rounded-xl border border-dashed border-slate-800">
                            <p className="text-slate-500 text-lg">Bu kriterlere uygun bilgisayar bulunamadı.</p>
                            <button onClick={clearFilters} className="mt-4 text-brand-neon hover:underline">Filtreleri Temizle</button>
                        </div>
                    ) : (
                        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 2xl:grid-cols-4 gap-6">
                            {filteredComputers.map(c => (
                                <ComputerCard
                                    key={c.id}
                                    computer={c}
                                    onReserveClick={setSelectedComputer}
                                />
                            ))}
                        </div>
                    )}
                </main>
            </div>

            {selectedComputer && (
                <ReservationModal
                    computerId={selectedComputer.id}
                    computerName={selectedComputer.name}
                    onClose={() => setSelectedComputer(null)}
                    onSuccess={loadData}
                />
            )}
        </div>
    );
}

export default App;
