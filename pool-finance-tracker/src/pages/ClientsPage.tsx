import React, { useState, useEffect } from 'react';
import { UserCheck, Search, Plus, RotateCcw, Calendar } from 'lucide-react';
import { API_BASE } from '../config';
import { AddClientModal } from '../Components/AddClientModal';
import { TableRowSkeleton, MobileCardSkeleton, Skeleton } from '../Components/Skeleton';
import { useTransactions } from '../context/TransactionContext';
import { useToast } from '../context/ToastContext';

interface BookedSession {
  id: number;
  poolType: string;
  laneNumber: number;
  dayOfWeek: string;
  timeSlot: string;
  activity: string;
}

interface Client {
  id: number;
  fullName: string;
  category: string;
  phone?: string;
  email?: string;
  visitsLeft: number;
  createdAt: string;
  bookedSessions?: BookedSession[];
}

const DAY_SHORT: Record<string, string> = {
  Monday: 'Пн',
  Tuesday: 'Вт',
  Wednesday: 'Ср',
  Thursday: 'Чт',
  Friday: 'Пт',
  Saturday: 'Сб',
  Sunday: 'Вс',
};

const getCategoryLabel = (category: string) => {
  switch (category) {
    case 'Students PGU':
      return 'Студент ПолесГУ';
    case 'Staff PGU':
      return 'Сотрудник ПолесГУ';
    case 'External':
      return 'Внешний';
    default:
      return category;
  }
};

export const ClientsPage: React.FC = () => {
  const [clients, setClients] = useState<Client[]>([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');
  const [visibleCount, setVisibleCount] = useState(50);
  const [isModalOpen, setIsModalOpen] = useState(false);

  const { openModal, transactions } = useTransactions();
  const { showToast } = useToast();

  const fetchClients = async () => {
    try {
      if (clients.length === 0) {
        setLoading(true);
      }

      const response = await fetch(API_BASE + '/api/clients', {
        headers: { 'Bypass-Tunnel-Reminder': 'true' },
      });
      if (response.ok) {
        const data: Client[] = await response.json();
        setClients(data);
      }
    } catch (err) {
      console.error('Ошибка загрузки клиентов:', err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchClients();
  }, [transactions.length]);

  const handleCheckIn = async (clientId: number, clientName: string) => {
    try {
      const response = await fetch(API_BASE + '/api/clients/' + clientId + '/check-in', {
        method: 'POST',
        headers: { 'Bypass-Tunnel-Reminder': 'true' },
      });

      if (response.ok) {
        const updatedClient = await response.json();
        setClients((prev) =>
          prev.map((c) =>
            c.id === clientId ? { ...c, visitsLeft: updatedClient.visitsLeft } : c
          )
        );
        showToast(
          `Визит списан у ${clientName}! Осталось: ${updatedClient.visitsLeft} зан.`,
          'success'
        );
      } else {
        const err = await response.json();
        showToast(err.message || 'Ошибка списания визита', 'error');
      }
    } catch (err) {
      console.error('Ошибка чек-ина:', err);
      showToast('Ошибка сервера', 'error');
    }
  };

  const filteredClients = clients.filter(
    (c) =>
      c.fullName.toLowerCase().includes(search.toLowerCase()) ||
      (c.phone && c.phone.includes(search))
  );

  const displayedClients = filteredClients.slice(0, visibleCount);

  const renderBookings = (bookings?: BookedSession[]) => {
    if (!bookings || bookings.length === 0) {
      return <span className="text-[11px] text-slate-400">Нет активных броней</span>;
    }

    return (
      <div className="flex flex-wrap gap-1 max-w-[260px]">
        {bookings.slice(0, 2).map((b) => (
          <span
            key={b.id}
            className="inline-flex items-center gap-1 px-2 py-0.5 rounded-md bg-sky-50 text-sky-700 border border-sky-100 text-[10px] font-semibold"
          >
            <Calendar className="w-2.5 h-2.5 shrink-0" />
            Дор.{b.laneNumber} • {DAY_SHORT[b.dayOfWeek] || b.dayOfWeek}{' '}
            {b.timeSlot.split(' - ')[0]}
          </span>
        ))}
        {bookings.length > 2 && (
          <span className="px-1.5 py-0.5 rounded-md bg-slate-100 text-slate-600 text-[10px] font-semibold">
            +{bookings.length - 2}
          </span>
        )}
      </div>
    );
  };

  return (
    <div className="space-y-4 sm:space-y-6">
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3 sm:gap-4">
        <div>
          <h2 className="text-xl sm:text-2xl font-bold text-slate-800 tracking-tight">
            Клиенты и абонементы ПолесГУ
          </h2>
          <p className="text-xs sm:text-sm text-slate-500 mt-0.5 sm:mt-1">
            База посетителей бассейна, записи на дорожки, списание визитов и продление абонементов
          </p>
        </div>
        <button
          onClick={() => setIsModalOpen(true)}
          className="w-full sm:w-auto bg-sky-600 hover:bg-sky-700 active:scale-[0.98] text-white font-semibold py-2.5 px-4 rounded-xl text-xs uppercase tracking-wider flex items-center justify-center gap-2 shadow-sm transition-all cursor-pointer self-start sm:self-auto"
        >
          <Plus className="w-4 h-4 stroke-[2.5]" />
          <span>Новый клиент</span>
        </button>
      </div>

      <div className="bg-white rounded-2xl border border-slate-200/90 shadow-sm overflow-hidden">
        <div className="p-3.5 sm:p-4 border-b border-slate-100 flex flex-col sm:flex-row sm:items-center justify-between gap-2.5 sm:gap-4">
          <div className="relative w-full sm:w-72">
            <Search className="w-4 h-4 text-slate-400 absolute left-3 top-1/2 -translate-y-1/2 pointer-events-none" />
            <input
              type="text"
              placeholder="Поиск по имени или телефону..."
              value={search}
              onChange={(e) => {
                setSearch(e.target.value);
                setVisibleCount(50);
              }}
              className="w-full pl-9 pr-3 py-1.5 bg-slate-50 border border-slate-200 rounded-xl text-xs text-slate-700 placeholder:text-slate-400 focus:outline-none focus:border-sky-500 transition"
            />
          </div>
          <span className="text-[11px] sm:text-xs text-slate-500 font-medium self-end sm:self-auto flex items-center gap-1.5">
            Всего в базе:{' '}
            {loading && clients.length === 0 ? (
              <Skeleton className="w-6 h-4 inline-block" />
            ) : (
              <strong className="text-slate-800 font-bold">{clients.length}</strong>
            )}
          </span>
        </div>

        <div className="block md:hidden divide-y divide-slate-100">
          {loading && clients.length === 0 ? (
            <MobileCardSkeleton count={3} />
          ) : displayedClients.length === 0 ? (
            <div className="py-10 text-center text-xs text-slate-400">
              По вашему запросу клиентов не найдено
            </div>
          ) : (
            displayedClients.map((c) => (
              <div key={c.id} className="p-3.5 space-y-3 hover:bg-slate-50/60 transition">
                <div className="flex items-center justify-between gap-2">
                  <div className="flex items-center gap-2.5 min-w-0">
                    <div className="w-9 h-9 rounded-full bg-sky-100 text-sky-700 flex items-center justify-center font-bold text-xs shrink-0">
                      {c.fullName.charAt(0)}
                    </div>
                    <div className="truncate">
                      <p className="font-bold text-slate-800 text-sm truncate">{c.fullName}</p>
                      <span className="text-[10px] text-slate-400 font-normal">ID: #{c.id}</span>
                    </div>
                  </div>
                  <span
                    className={`inline-flex items-center px-2 py-0.5 rounded-full text-[10px] font-semibold shrink-0 ${
                      c.visitsLeft > 0 ? 'bg-emerald-100 text-emerald-800' : 'bg-rose-100 text-rose-700'
                    }`}
                  >
                    {c.visitsLeft > 0 ? 'Активен' : 'Истёк'}
                  </span>
                </div>

                <div className="flex items-center justify-between text-xs pt-1 border-t border-slate-50">
                  <div className="flex flex-col gap-0.5">
                    <span className="text-[11px] font-medium text-slate-600 bg-slate-100 px-2 py-0.5 rounded-md w-fit">
                      {getCategoryLabel(c.category)}
                    </span>
                    <span className="text-[11px] text-slate-400 font-mono mt-1">{c.phone || '—'}</span>
                  </div>
                  <div className="text-right">
                    <span className={`font-extrabold text-base ${c.visitsLeft > 0 ? 'text-sky-600' : 'text-rose-500'}`}>
                      {c.visitsLeft}
                    </span>
                    <span className="text-slate-400 text-xs ml-1">занятий</span>
                  </div>
                </div>

                <div>{renderBookings(c.bookedSessions)}</div>

                {c.visitsLeft > 0 ? (
                  <button
                    onClick={() => handleCheckIn(c.id, c.fullName)}
                    className="w-full py-2.5 rounded-xl text-xs font-semibold flex items-center justify-center gap-2 shadow-xs active:scale-[0.98] transition-all bg-sky-50 text-sky-700 border border-sky-200 hover:bg-sky-600 hover:text-white cursor-pointer"
                  >
                    <UserCheck className="w-4 h-4" />
                    <span>Отметить визит (-1)</span>
                  </button>
                ) : (
                  <button
                    onClick={() => openModal(c.fullName)}
                    className="w-full py-2.5 rounded-xl text-xs font-semibold flex items-center justify-center gap-2 shadow-xs active:scale-[0.98] transition-all bg-emerald-50 text-emerald-700 border border-emerald-200 hover:bg-emerald-600 hover:text-white cursor-pointer"
                  >
                    <RotateCcw className="w-4 h-4" />
                    <span>Продлить абонемент (пополнить)</span>
                  </button>
                )}
              </div>
            ))
          )}
        </div>

        <div className="hidden md:block overflow-x-auto">
          <table className="w-full text-left border-collapse text-xs">
            <thead>
              <tr className="border-b border-slate-100 bg-slate-50 text-slate-500 font-semibold select-none">
                <th className="py-3 px-5">Клиент</th>
                <th className="py-3 px-5">Категория</th>
                <th className="py-3 px-5">Телефон</th>
                <th className="py-3 px-5">Записи на дорожки</th>
                <th className="py-3 px-5">Остаток визитов</th>
                <th className="py-3 px-5">Статус</th>
                <th className="py-3 px-5 text-right">Действие</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100 text-slate-600">
              {loading && clients.length === 0 ? (
                <TableRowSkeleton rows={5} />
              ) : displayedClients.length === 0 ? (
                <tr>
                  <td colSpan={7} className="py-10 text-center text-slate-400">
                    По вашему запросу клиентов не найдено
                  </td>
                </tr>
              ) : (
                displayedClients.map((c) => (
                  <tr key={c.id} className="hover:bg-slate-50/80 transition">
                    <td className="py-3.5 px-5 font-semibold text-slate-800 flex items-center gap-2.5">
                      <div className="w-8 h-8 rounded-full bg-sky-100 text-sky-700 flex items-center justify-center font-bold text-xs shrink-0">
                        {c.fullName.charAt(0)}
                      </div>
                      <div className="truncate">
                        <p className="truncate">{c.fullName}</p>
                        <span className="text-[10px] text-slate-400 font-normal">ID: #{c.id}</span>
                      </div>
                    </td>
                    <td className="py-3.5 px-5 whitespace-nowrap">
                      <span className="px-2 py-0.5 rounded-md text-[11px] font-medium bg-slate-100 text-slate-700">
                        {getCategoryLabel(c.category)}
                      </span>
                    </td>
                    <td className="py-3.5 px-5 text-slate-500 font-mono text-[11px] whitespace-nowrap">
                      {c.phone || '—'}
                    </td>
                    <td className="py-3.5 px-5">{renderBookings(c.bookedSessions)}</td>
                    <td className="py-3.5 px-5 whitespace-nowrap">
                      <span className={`font-bold text-sm ${c.visitsLeft > 0 ? 'text-sky-600' : 'text-rose-500'}`}>
                        {c.visitsLeft}
                      </span>
                      <span className="text-slate-400 text-[11px] ml-1">занятий</span>
                    </td>
                    <td className="py-3.5 px-5 whitespace-nowrap">
                      <span
                        className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-[11px] font-medium ${
                          c.visitsLeft > 0 ? 'bg-emerald-100 text-emerald-800' : 'bg-rose-100 text-rose-700'
                        }`}
                      >
                        {c.visitsLeft > 0 ? 'Активен' : 'Истёк'}
                      </span>
                    </td>
                    <td className="py-3.5 px-5 text-right whitespace-nowrap">
                      {c.visitsLeft > 0 ? (
                        <button
                          onClick={() => handleCheckIn(c.id, c.fullName)}
                          className="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-lg text-xs font-semibold transition-all shadow-xs active:scale-95 bg-sky-50 text-sky-700 border border-sky-200 hover:bg-sky-600 hover:text-white cursor-pointer"
                          title="Списать 1 занятие"
                        >
                          <UserCheck className="w-3.5 h-3.5" />
                          <span>Отметить визит (-1)</span>
                        </button>
                      ) : (
                        <button
                          onClick={() => openModal(c.fullName)}
                          className="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-lg text-xs font-semibold transition-all shadow-xs active:scale-95 bg-emerald-50 text-emerald-700 border border-emerald-200 hover:bg-emerald-600 hover:text-white cursor-pointer"
                          title="Пополнить абонемент"
                        >
                          <RotateCcw className="w-3.5 h-3.5" />
                          <span>Продлить абонемент</span>
                        </button>
                      )}
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>

        {filteredClients.length > visibleCount && (
          <div className="p-3.5 border-t border-slate-100 bg-slate-50/50 text-center">
            <button
              onClick={() => setVisibleCount((prev) => prev + 50)}
              className="px-4 py-2 rounded-xl bg-white border border-slate-200 hover:bg-slate-50 text-xs font-semibold text-slate-700 transition cursor-pointer"
            >
              Показать ещё ({filteredClients.length - visibleCount} осталось)
            </button>
          </div>
        )}
      </div>

      <AddClientModal
        isOpen={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        onClientCreated={fetchClients}
      />
    </div>
  );
};