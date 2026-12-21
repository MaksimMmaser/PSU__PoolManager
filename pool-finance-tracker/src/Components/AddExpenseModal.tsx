import React, { useState } from 'react';
import { X, ReceiptText } from 'lucide-react';
import { API_BASE } from '../config';
import { useToast } from '../context/ToastContext';

interface AddExpenseModalProps {
  isOpen: boolean;
  onClose: () => void;
  onExpenseCreated: () => void;
}

const EXPENSE_CATEGORIES = [
  'Коммунальные услуги',
  'Зарплаты и ФСЗН',
  'Капремонт и ТО',
  'Химия и водоподготовка',
  'Прочее',
];

const POOL_ZONES = [
  'Весь комплекс УСК «Волна»',
  'Большой бассейн (50 м)',
  'Малый бассейн (25 м)',
];

export const AddExpenseModal: React.FC<AddExpenseModalProps> = ({
  isOpen,
  onClose,
  onExpenseCreated,
}) => {
  const { showToast } = useToast();

  const [title, setTitle] = useState('');
  const [category, setCategory] = useState('Коммунальные услуги');
  const [amount, setAmount] = useState<number>(500);
  const [poolZone, setPoolZone] = useState('Весь комплекс УСК «Волна»');
  const [vendor, setVendor] = useState('');
  const [description, setDescription] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);

  if (!isOpen) return null;

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!title.trim() || amount <= 0 || isSubmitting) return;

    setIsSubmitting(true);
    try {
      const response = await fetch(API_BASE + '/api/expenses', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'Bypass-Tunnel-Reminder': 'true',
        },
        body: JSON.stringify({
          title: title.trim(),
          category,
          amount: Number(amount),
          poolZone,
          vendor: vendor.trim() || null,
          description: description.trim() || null,
        }),
      });

      if (response.ok) {
        showToast(
          `Расход «${title.trim()}» на ${Number(amount).toFixed(2)} BYN проведён!`,
          'success'
        );
        setTitle('');
        setVendor('');
        setDescription('');
        setAmount(500);
        onExpenseCreated();
        onClose();
      } else {
        const err = await response.json();
        showToast(err.message || 'Ошибка при добавлении расхода', 'error');
      }
    } catch (err) {
      console.error('Ошибка создания расхода:', err);
      showToast('Ошибка связи с сервером', 'error');
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center p-3 sm:p-4 bg-slate-900/50 backdrop-blur-sm animate-in fade-in duration-150 overflow-y-auto">
      <div className="bg-white rounded-2xl border border-slate-200 shadow-2xl w-full max-w-md max-h-[92vh] flex flex-col overflow-hidden animate-in zoom-in-95 duration-150 select-none">
        <div className="p-4 sm:p-5 border-b border-slate-100 flex items-center justify-between shrink-0">
          <div className="flex items-center gap-2.5">
            <div className="w-8 h-8 rounded-lg bg-rose-50 text-rose-600 flex items-center justify-center">
              <ReceiptText className="w-4 h-4" />
            </div>
            <div>
              <h3 className="font-bold text-slate-800 text-base sm:text-lg">
                Новый расход бассейна
              </h3>
              <p className="text-[11px] sm:text-xs text-slate-500 mt-0.5">
                Учёт коммуналки, капремонта, ФОТ и реагентов ПолесГУ
              </p>
            </div>
          </div>
          <button
            onClick={onClose}
            className="text-slate-400 hover:text-slate-600 p-2 rounded-xl hover:bg-slate-100 active:scale-95 transition cursor-pointer"
          >
            <X className="w-5 h-5" />
          </button>
        </div>

        <form
          onSubmit={handleSubmit}
          className="p-4 sm:p-5 space-y-3.5 overflow-y-auto flex-1 text-xs"
        >
          <div>
            <label className="block font-semibold text-slate-700 mb-1.5">
              Назначение расхода
            </label>
            <input
              type="text"
              required
              placeholder="Например: Текущий ремонт фильтров или Подогрев воды"
              value={title}
              onChange={(e) => setTitle(e.target.value)}
              className="w-full px-3.5 py-2.5 sm:py-2 bg-slate-50 border border-slate-200 rounded-xl text-slate-800 text-sm sm:text-xs focus:outline-none focus:border-rose-500 focus:bg-white transition"
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label className="block font-semibold text-slate-700 mb-1.5">
                Статья затрат
              </label>
              <select
                value={category}
                onChange={(e) => setCategory(e.target.value)}
                className="w-full px-3.5 py-2.5 sm:py-2 bg-slate-50 border border-slate-200 rounded-xl text-slate-800 text-sm sm:text-xs focus:outline-none focus:border-rose-500 focus:bg-white transition cursor-pointer"
              >
                {EXPENSE_CATEGORIES.map((cat) => (
                  <option key={cat} value={cat}>
                    {cat}
                  </option>
                ))}
              </select>
            </div>

            <div>
              <label className="block font-semibold text-slate-700 mb-1.5">
                Сумма (BYN)
              </label>
              <input
                type="number"
                step="0.01"
                min="0.01"
                required
                value={amount}
                onChange={(e) => setAmount(parseFloat(e.target.value) || 0)}
                className="w-full px-3.5 py-2.5 sm:py-2 bg-slate-50 border border-slate-200 rounded-xl text-slate-800 text-sm sm:text-xs font-bold focus:outline-none focus:border-rose-500 focus:bg-white transition"
              />
            </div>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label className="block font-semibold text-slate-700 mb-1.5">
                Объект / Чаша
              </label>
              <select
                value={poolZone}
                onChange={(e) => setPoolZone(e.target.value)}
                className="w-full px-3.5 py-2.5 sm:py-2 bg-slate-50 border border-slate-200 rounded-xl text-slate-800 text-sm sm:text-xs focus:outline-none focus:border-rose-500 focus:bg-white transition cursor-pointer"
              >
                {POOL_ZONES.map((z) => (
                  <option key={z} value={z}>
                    {z}
                  </option>
                ))}
              </select>
            </div>

            <div>
              <label className="block font-semibold text-slate-700 mb-1.5">
                Получатель / Контрагент
              </label>
              <input
                type="text"
                placeholder="Например: РУП «Брестэнерго»"
                value={vendor}
                onChange={(e) => setVendor(e.target.value)}
                className="w-full px-3.5 py-2.5 sm:py-2 bg-slate-50 border border-slate-200 rounded-xl text-slate-800 text-sm sm:text-xs focus:outline-none focus:border-rose-500 focus:bg-white transition"
              />
            </div>
          </div>

          <div>
            <label className="block font-semibold text-slate-700 mb-1.5">
              Комментарий (опционально)
            </label>
            <textarea
              rows={2}
              placeholder="Основание платежа, акт или номер счёта..."
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              className="w-full px-3.5 py-2.5 sm:py-2 bg-slate-50 border border-slate-200 rounded-xl text-slate-800 text-xs focus:outline-none focus:border-rose-500 focus:bg-white transition resize-none"
            />
          </div>

          <div className="pt-2 flex items-center justify-end gap-2 shrink-0">
            <button
              type="button"
              onClick={onClose}
              disabled={isSubmitting}
              className="flex-1 sm:flex-none px-4 py-2.5 sm:py-2 rounded-xl text-slate-600 hover:bg-slate-100 font-medium transition active:scale-[0.98] cursor-pointer"
            >
              Отмена
            </button>
            <button
              type="submit"
              disabled={isSubmitting}
              className="flex-1 sm:flex-none px-5 py-2.5 sm:py-2 rounded-xl bg-rose-600 hover:bg-rose-700 text-white font-semibold shadow-sm transition active:scale-[0.98] cursor-pointer disabled:opacity-50"
            >
              {isSubmitting ? 'Проведение...' : 'Провести расход'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};