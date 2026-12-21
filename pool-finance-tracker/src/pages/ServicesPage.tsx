import React, { useState, useEffect } from 'react';
import {
  Plus,
  Tag,
  Trash2,
  Clock,
  CheckCircle,
  X,
  AlertTriangle,
  Waves,
  RefreshCw,
} from 'lucide-react';
import { API_BASE } from '../config';
import { ConfirmModal } from '../Components/ConfirmModal';

interface Service {
  id: number;
  title: string;
  price: number;
  duration: string;
  description?: string;
  visitsLimit: number;
  category?: string;
  poolZone?: string;
  isAvailable?: boolean;
}

const SERVICE_CATEGORIES = [
  'Все',
  'Разовое посещение',
  'Абонемент',
  'Совместный сеанс',
  'Обучение плаванию',
] as const;

export const ServicesPage: React.FC = () => {
  const [services, setServices] = useState<Service[]>([]);
  const [loading, setLoading] = useState(true);
  const [activeCategory, setActiveCategory] = useState<string>('Все');

  const [isModalOpen, setIsModalOpen] = useState(false);
  const [title, setTitle] = useState('');
  const [price, setPrice] = useState<number>(8.5);
  const [duration, setDuration] = useState('45 мин');
  const [visitsLimit, setVisitsLimit] = useState<number>(1);
  const [category, setCategory] = useState('Разовое посещение');
  const [poolZone, setPoolZone] = useState('Большой бассейн (25×50 м)');
  const [isAvailable, setIsAvailable] = useState(true);
  const [description, setDescription] = useState('');

  const [serviceToDelete, setServiceToDelete] = useState<Service | null>(null);
  const [isDeleting, setIsDeleting] = useState(false);

  const fetchServices = async () => {
    try {
      setLoading(true);
      const response = await fetch(API_BASE + '/api/services', {
        headers: { 'Bypass-Tunnel-Reminder': 'true' },
      });
      if (response.ok) {
        const data = await response.json();
        setServices(data);
      }
    } catch (err) {
      console.error('Ошибка загрузки услуг:', err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchServices();
  }, []);

  const handleCreateService = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!title.trim()) return;

    try {
      const response = await fetch(API_BASE + '/api/services', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'Bypass-Tunnel-Reminder': 'true',
        },
        body: JSON.stringify({
          title,
          price: Number(price),
          duration,
          visitsLimit: Number(visitsLimit),
          category,
          poolZone,
          isAvailable,
          description,
        }),
      });

      if (response.ok) {
        const newService = await response.json();
        setServices((prev) => [...prev, newService]);
        setIsModalOpen(false);
        setTitle('');
        setDescription('');
        setPrice(8.5);
        setDuration('45 мин');
        setVisitsLimit(1);
        setCategory('Разовое посещение');
        setPoolZone('Большой бассейн (25×50 м)');
        setIsAvailable(true);
      }
    } catch (err) {
      console.error('Ошибка создания услуги:', err);
    }
  };

  const handleToggleAvailability = async (service: Service) => {
    try {
      const response = await fetch(
        API_BASE + `/api/services/${service.id}/toggle-availability`,
        {
          method: 'PATCH',
          headers: { 'Bypass-Tunnel-Reminder': 'true' },
        }
      );

      if (response.ok) {
        const updated: Service = await response.json();
        setServices((prev) => prev.map((s) => (s.id === updated.id ? updated : s)));
      }
    } catch (err) {
      console.error('Ошибка обновления статуса услуги:', err);
    }
  };

  const handleConfirmDelete = async () => {
    if (!serviceToDelete) return;

    setIsDeleting(true);
    try {
      const response = await fetch(API_BASE + '/api/services/' + serviceToDelete.id, {
        method: 'DELETE',
        headers: { 'Bypass-Tunnel-Reminder': 'true' },
      });

      if (response.ok) {
        setServices((prev) => prev.filter((s) => s.id !== serviceToDelete.id));
        setServiceToDelete(null);
      }
    } catch (err) {
      console.error('Ошибка удаления услуги:', err);
    } finally {
      setIsDeleting(false);
    }
  };

  const filteredServices =
    activeCategory === 'Все'
      ? services
      : services.filter((s) => (s.category || 'Разовое посещение') === activeCategory);

  const hasMaintenanceServices = services.some((s) => s.isAvailable === false);

  return (
    <div className="space-y-4 sm:space-y-6">
      {/* Шапка */}
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3 sm:gap-4">
        <div>
          <h2 className="text-xl sm:text-2xl font-bold text-slate-800 tracking-tight">
            Тарифы и услуги ПолесГУ
          </h2>
          <p className="text-xs sm:text-sm text-slate-500 mt-0.5 sm:mt-1">
            Прейскурант плавательного комплекса УСК «Волна» (г. Пинск): разовые посещения, абонементы, обучение плаванию
          </p>
        </div>
        <button
          onClick={() => setIsModalOpen(true)}
          className="w-full sm:w-auto bg-sky-600 hover:bg-sky-700 active:scale-[0.98] text-white font-semibold py-2.5 px-4 rounded-xl text-xs uppercase tracking-wider flex items-center justify-center gap-2 shadow-sm transition-all cursor-pointer self-start sm:self-auto"
        >
          <Plus className="w-4 h-4 stroke-[2.5]" />
          <span>Новый тариф</span>
        </button>
      </div>

      {/* Информационная плашка по ПолесГУ */}
      <div className="bg-amber-50/90 border border-amber-200 rounded-2xl p-3.5 sm:p-4 flex flex-col sm:flex-row sm:items-center justify-between gap-2.5 text-xs text-amber-900">
        <div className="flex items-start sm:items-center gap-2.5">
          <AlertTriangle className="w-4 h-4 text-amber-600 shrink-0 mt-0.5 sm:mt-0" />
          <div>
            <span className="font-bold">Информация по прейскуранту ПолесГУ: </span>
            <span>
              длительность сеанса — 45 мин, срок действия абонементов — 6 месяцев.{' '}
              {hasMaintenanceServices && (
                <strong className="text-rose-700">
                  Малый бассейн временно закрыт на плановый ремонт.
                </strong>
              )}
            </span>
          </div>
        </div>
        <span className="text-[11px] text-amber-700 font-semibold whitespace-nowrap bg-amber-100 px-2.5 py-1 rounded-lg self-start sm:self-auto">
          Приказ № 366 • BYN
        </span>
      </div>

      {/* Фильтр по категориям услуг */}
      <div className="flex items-center gap-1.5 sm:gap-2 bg-slate-100 p-1.5 rounded-2xl w-full sm:w-fit text-xs font-semibold overflow-x-auto max-w-full">
        {SERVICE_CATEGORIES.map((cat) => (
          <button
            key={cat}
            onClick={() => setActiveCategory(cat)}
            className={`px-3.5 py-2 rounded-xl transition-all cursor-pointer whitespace-nowrap active:scale-95 ${
              activeCategory === cat
                ? 'bg-white text-slate-800 shadow-xs font-bold'
                : 'text-slate-500 hover:text-slate-900'
            }`}
          >
            {cat}
          </button>
        ))}
      </div>

      {/* Карточки тарифов */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-4 sm:gap-5">
        {loading ? (
          Array.from({ length: 4 }).map((_, idx) => (
            <div
              key={idx}
              className="bg-white rounded-2xl border border-slate-200/90 p-4 sm:p-5 shadow-xs flex flex-col justify-between animate-pulse min-h-[220px]"
            >
              <div>
                <div className="flex items-center justify-between mb-3">
                  <div className="w-10 h-10 rounded-xl bg-slate-200" />
                </div>
                <div className="h-4 w-32 bg-slate-200 rounded mb-2.5" />
                <div className="h-3 w-full bg-slate-200/70 rounded mb-1.5" />
                <div className="h-3 w-2/3 bg-slate-200/70 rounded mb-4" />
                <div className="flex gap-2">
                  <div className="h-5 w-16 bg-slate-200/60 rounded-md" />
                  <div className="h-5 w-20 bg-slate-200/60 rounded-md" />
                </div>
              </div>
              <div className="mt-5 pt-3.5 border-t border-slate-100 flex items-baseline justify-between">
                <div className="h-6 w-16 bg-slate-200 rounded" />
                <div className="h-4 w-12 bg-slate-200 rounded-full" />
              </div>
            </div>
          ))
        ) : filteredServices.length === 0 ? (
          <div className="col-span-full py-12 text-center text-xs text-slate-400 bg-white rounded-2xl border border-slate-200/80">
            В выбранной категории пока нет добавленных тарифов
          </div>
        ) : (
          filteredServices.map((s) => {
            const available = s.isAvailable !== false;

            return (
              <div
                key={s.id}
                className={`rounded-2xl border p-4 sm:p-5 shadow-sm hover:shadow-md transition-all flex flex-col justify-between group relative overflow-hidden ${
                  available
                    ? 'bg-white border-slate-200/90'
                    : 'bg-slate-50/80 border-amber-200/90'
                }`}
              >
                <div>
                  <div className="flex items-center justify-between gap-2 mb-3">
                    <div className="flex items-center gap-2 min-w-0">
                      <div
                        className={`w-10 h-10 rounded-xl flex items-center justify-center font-bold shrink-0 ${
                          available
                            ? 'bg-sky-50 text-sky-600'
                            : 'bg-amber-100 text-amber-700'
                        }`}
                      >
                        <Tag className="w-5 h-5" />
                      </div>
                      <span className="text-[10px] font-bold uppercase tracking-wide px-2 py-0.5 rounded-md bg-slate-100 text-slate-600 truncate">
                        {s.category || 'Услуга'}
                      </span>
                    </div>

                    <button
                      onClick={() => setServiceToDelete(s)}
                      title="Удалить тариф"
                      className="text-slate-400 hover:text-rose-600 p-2 rounded-lg hover:bg-rose-50 active:scale-90 transition opacity-100 sm:opacity-0 sm:group-hover:opacity-100 cursor-pointer shrink-0"
                    >
                      <Trash2 className="w-4 h-4" />
                    </button>
                  </div>

                  <h3 className="font-bold text-slate-800 text-sm sm:text-base leading-snug">
                    {s.title}
                  </h3>
                  <p className="text-xs text-slate-500 mt-1.5 sm:mt-2 line-clamp-2">
                    {s.description || 'Стандартное посещение плавательного комплекса ПолесГУ.'}
                  </p>

                  <div className="mt-4 flex flex-wrap items-center gap-1.5 sm:gap-2 text-[11px] text-slate-600 font-medium">
                    <span className="bg-indigo-50 text-indigo-700 px-2 py-0.5 rounded-md flex items-center gap-1">
                      <Waves className="w-3 h-3 text-indigo-500" />
                      {s.poolZone || 'Большой бассейн (25×50 м)'}
                    </span>
                    <span className="bg-slate-100 px-2 py-0.5 rounded-md flex items-center gap-1">
                      <Clock className="w-3 h-3 text-slate-400" />
                      {s.duration}
                    </span>
                    <span className="bg-sky-50 text-sky-700 px-2 py-0.5 rounded-md flex items-center gap-1">
                      <CheckCircle className="w-3 h-3 text-sky-500" />
                      {s.visitsLimit === 1
                        ? '1 посещение'
                        : `${s.visitsLimit} посещения(й)`}
                    </span>
                  </div>
                </div>

                <div className="mt-5 sm:mt-6 pt-3.5 sm:pt-4 border-t border-slate-100 flex items-center justify-between gap-2">
                  <div>
                    <span className="text-xl sm:text-2xl font-bold text-slate-800">
                      {s.price.toFixed(2)} BYN
                    </span>
                  </div>
                  <button
                    type="button"
                    onClick={() => handleToggleAvailability(s)}
                    title="Нажмите, чтобы изменить статус доступности"
                    className={`text-[11px] font-semibold px-2.5 py-1 rounded-full flex items-center gap-1 transition active:scale-95 cursor-pointer ${
                      available
                        ? 'text-emerald-700 bg-emerald-50 hover:bg-emerald-100'
                        : 'text-amber-800 bg-amber-100 hover:bg-amber-200'
                    }`}
                  >
                    <RefreshCw className="w-3 h-3 opacity-70" />
                    <span>{available ? 'Активен' : 'Плановый ремонт'}</span>
                  </button>
                </div>
              </div>
            );
          })
        )}
      </div>

      {/* Модалка создания нового тарифа */}
      {isModalOpen && (
        <div className="fixed inset-0 z-50 flex items-center justify-center p-3 sm:p-4 bg-slate-900/50 backdrop-blur-sm animate-in fade-in duration-150 overflow-y-auto">
          <div className="bg-white rounded-2xl border border-slate-200 shadow-2xl w-full max-w-md max-h-[92vh] flex flex-col overflow-hidden animate-in zoom-in-95 duration-150">
            <div className="p-4 sm:p-5 border-b border-slate-100 flex items-center justify-between shrink-0">
              <div>
                <h3 className="font-bold text-slate-800 text-base sm:text-lg">
                  Новый тариф бассейна
                </h3>
                <p className="text-[11px] sm:text-xs text-slate-500 mt-0.5">
                  Создание новой платной услуги или абонемента ПолесГУ
                </p>
              </div>
              <button
                onClick={() => setIsModalOpen(false)}
                className="text-slate-400 hover:text-slate-600 p-2 rounded-xl hover:bg-slate-100 active:scale-95 transition cursor-pointer"
              >
                <X className="w-5 h-5" />
              </button>
            </div>

            <form
              onSubmit={handleCreateService}
              className="p-4 sm:p-5 space-y-3.5 sm:space-y-4 overflow-y-auto flex-1 text-xs"
            >
              <div>
                <label className="block font-semibold text-slate-700 mb-1.5">
                  Название тарифа
                </label>
                <input
                  type="text"
                  required
                  placeholder="Например: Большой бассейн — Абонемент (8 посещений)"
                  value={title}
                  onChange={(e) => setTitle(e.target.value)}
                  className="w-full px-3.5 py-2.5 sm:py-2 bg-slate-50 border border-slate-200 rounded-xl text-slate-800 text-sm sm:text-xs focus:outline-none focus:border-sky-500 focus:bg-white transition"
                />
              </div>

              <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                <div>
                  <label className="block font-semibold text-slate-700 mb-1.5">
                    Категория
                  </label>
                  <select
                    value={category}
                    onChange={(e) => setCategory(e.target.value)}
                    className="w-full px-3.5 py-2.5 sm:py-2 bg-slate-50 border border-slate-200 rounded-xl text-slate-800 text-sm sm:text-xs focus:outline-none focus:border-sky-500 focus:bg-white transition cursor-pointer"
                  >
                    <option value="Разовое посещение">Разовое посещение</option>
                    <option value="Абонемент">Абонемент</option>
                    <option value="Совместный сеанс">Совместный сеанс</option>
                    <option value="Обучение плаванию">Обучение плаванию</option>
                  </select>
                </div>

                <div>
                  <label className="block font-semibold text-slate-700 mb-1.5">
                    Чаша бассейна
                  </label>
                  <select
                    value={poolZone}
                    onChange={(e) => {
                      setPoolZone(e.target.value);
                      setIsAvailable(e.target.value !== 'Малый бассейн');
                    }}
                    className="w-full px-3.5 py-2.5 sm:py-2 bg-slate-50 border border-slate-200 rounded-xl text-slate-800 text-sm sm:text-xs focus:outline-none focus:border-sky-500 focus:bg-white transition cursor-pointer"
                  >
                    <option value="Большой бассейн (25×50 м)">
                      Большой бассейн (25×50 м)
                    </option>
                    <option value="Малый бассейн">Малый бассейн</option>
                  </select>
                </div>
              </div>

              <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                <div>
                  <label className="block font-semibold text-slate-700 mb-1.5">
                    Стоимость (BYN)
                  </label>
                  <input
                    type="number"
                    step="0.1"
                    min="0.5"
                    required
                    value={price}
                    onChange={(e) => setPrice(parseFloat(e.target.value) || 0)}
                    className="w-full px-3.5 py-2.5 sm:py-2 bg-slate-50 border border-slate-200 rounded-xl text-slate-800 text-sm sm:text-xs font-semibold focus:outline-none focus:border-sky-500 focus:bg-white transition"
                  />
                </div>
                <div>
                  <label className="block font-semibold text-slate-700 mb-1.5">
                    Длительность / срок
                  </label>
                  <input
                    type="text"
                    required
                    placeholder="45 мин или 6 мес."
                    value={duration}
                    onChange={(e) => setDuration(e.target.value)}
                    className="w-full px-3.5 py-2.5 sm:py-2 bg-slate-50 border border-slate-200 rounded-xl text-slate-800 text-sm sm:text-xs focus:outline-none focus:border-sky-500 focus:bg-white transition"
                  />
                </div>
              </div>

              <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 items-end">
                <div>
                  <label className="block font-semibold text-slate-700 mb-1.5">
                    Число посещений
                  </label>
                  <input
                    type="number"
                    min="1"
                    max="100"
                    value={visitsLimit}
                    onChange={(e) => setVisitsLimit(parseInt(e.target.value) || 1)}
                    className="w-full px-3.5 py-2.5 sm:py-2 bg-slate-50 border border-slate-200 rounded-xl text-slate-800 text-sm sm:text-xs focus:outline-none focus:border-sky-500"
                  />
                </div>

                <label className="flex items-center gap-2 px-3 py-2.5 sm:py-2 bg-slate-50 border border-slate-200 rounded-xl cursor-pointer select-none">
                  <input
                    type="checkbox"
                    checked={isAvailable}
                    onChange={(e) => setIsAvailable(e.target.checked)}
                    className="rounded border-slate-300 text-sky-600 focus:ring-0"
                  />
                  <span className="font-semibold text-slate-700">
                    Доступен (не на ремонте)
                  </span>
                </label>
              </div>

              <div>
                <label className="block font-semibold text-slate-700 mb-1.5">
                  Описание (опционально)
                </label>
                <textarea
                  rows={2}
                  placeholder="Краткое описание условий тарифа..."
                  value={description}
                  onChange={(e) => setDescription(e.target.value)}
                  className="w-full px-3.5 py-2.5 sm:py-2 bg-slate-50 border border-slate-200 rounded-xl text-slate-800 text-xs focus:outline-none focus:border-sky-500 focus:bg-white transition resize-none"
                />
              </div>

              <div className="pt-3 sm:pt-4 flex items-center justify-end gap-2 shrink-0">
                <button
                  type="button"
                  onClick={() => setIsModalOpen(false)}
                  className="flex-1 sm:flex-none px-4 py-2.5 sm:py-2 rounded-xl text-slate-600 hover:bg-slate-100 font-medium transition active:scale-[0.98]"
                >
                  Отмена
                </button>
                <button
                  type="submit"
                  className="flex-1 sm:flex-none px-5 py-2.5 sm:py-2 rounded-xl bg-sky-600 hover:bg-sky-700 text-white font-semibold shadow-sm transition active:scale-[0.98]"
                >
                  Добавить в прайс-лист
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      <ConfirmModal
        isOpen={serviceToDelete !== null}
        title={`Удалить тариф "${serviceToDelete?.title}"?`}
        message="Это действие необратимо. Тариф будет полностью удален из базы данных и пропадет из списка доступных для оплаты."
        confirmText="Да, удалить"
        cancelText="Отмена"
        isLoading={isDeleting}
        onConfirm={handleConfirmDelete}
        onClose={() => setServiceToDelete(null)}
      />
    </div>
  );
};