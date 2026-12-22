import React, { useState, useRef, useEffect } from 'react';
import { Calendar, ChevronLeft, ChevronRight, X } from 'lucide-react';

export interface DateRange {
  from: string; // YYYY-MM-DD
  to: string;   // YYYY-MM-DD
}

interface DateRangeCalendarProps {
  value: DateRange;
  onChange: (range: DateRange) => void;
}

const PRESETS: Array<{ label: string; from: string; to: string }> = [
  { label: 'Сен–Дек (весь)', from: '2026-09-01', to: '2026-12-22' },
  { label: 'Сентябрь', from: '2026-09-01', to: '2026-09-30' },
  { label: 'Октябрь', from: '2026-10-01', to: '2026-10-31' },
  { label: 'Ноябрь', from: '2026-11-01', to: '2026-11-30' },
  { label: 'Декабрь', from: '2026-12-01', to: '2026-12-22' },
];

const MONTHS_RU = [
  { month: 9, name: 'Сентябрь', short: 'Сен' },
  { month: 10, name: 'Октябрь', short: 'Окт' },
  { month: 11, name: 'Ноябрь', short: 'Ноя' },
  { month: 12, name: 'Декабрь', short: 'Дек' },
];

const WEEKDAYS = ['Пн', 'Вт', 'Ср', 'Чт', 'Пт', 'Сб', 'Вс'];

const toIso = (year: number, month: number, day: number): string =>
  `${year}-${String(month).padStart(2, '0')}-${String(day).padStart(2, '0')}`;

const formatDisplayDate = (iso: string): string => {
  const [y, m, d] = iso.split('-');
  return `${d}.${m}.${y}`;
};

const countDays = (from: string, to: string): number => {
  const a = new Date(from + 'T00:00:00Z').getTime();
  const b = new Date(to + 'T00:00:00Z').getTime();
  return Math.max(1, Math.round((b - a) / 86400000) + 1);
};

export const DateRangeCalendar: React.FC<DateRangeCalendarProps> = ({ value, onChange }) => {
  const [isOpen, setIsOpen] = useState(false);
  const [viewMonth, setViewMonth] = useState<number>(11); // 9..12 (11 = ноябрь+декабрь на десктопе)
  const [draftStart, setDraftStart] = useState<string | null>(null);
  const [hoverDate, setHoverDate] = useState<string | null>(null);

  const containerRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    const handleOutside = (e: MouseEvent) => {
      if (containerRef.current && !containerRef.current.contains(e.target as Node)) {
        setIsOpen(false);
        setDraftStart(null);
        setHoverDate(null);
      }
    };
    const handleEsc = (e: KeyboardEvent) => {
      if (e.key === 'Escape') {
        setIsOpen(false);
        setDraftStart(null);
        setHoverDate(null);
      }
    };
    document.addEventListener('mousedown', handleOutside);
    document.addEventListener('keydown', handleEsc);
    return () => {
      document.removeEventListener('mousedown', handleOutside);
      document.removeEventListener('keydown', handleEsc);
    };
  }, []);

  const handleDayClick = (iso: string) => {
    if (iso > '2026-12-22') return;

    if (!draftStart) {
      setDraftStart(iso);
      setHoverDate(iso);
    } else {
      const from = draftStart <= iso ? draftStart : iso;
      const to = draftStart <= iso ? iso : draftStart;
      onChange({ from, to });
      setDraftStart(null);
      setHoverDate(null);
      setIsOpen(false);
    }
  };

  const renderMonthGrid = (monthNum: number) => {
    const year = 2026;
    const daysInMonth = new Date(year, monthNum, 0).getDate();
    const firstDayJs = new Date(year, monthNum - 1, 1).getDay(); // 0=Sun..6=Sat
    const offset = firstDayJs === 0 ? 6 : firstDayJs - 1; // Mon=0..Sun=6
    const monthTitle = MONTHS_RU.find((m) => m.month === monthNum)?.name ?? '';

    const activeStart = draftStart
      ? hoverDate && hoverDate < draftStart
        ? hoverDate
        : draftStart
      : value.from;

    const activeEnd = draftStart
      ? hoverDate && hoverDate >= draftStart
        ? hoverDate
        : draftStart
      : value.to;

    const cells: React.ReactNode[] = [];

    for (let e = 0; e < offset; e++) {
      cells.push(<div key={`empty-${monthNum}-${e}`} className="h-8 sm:h-9" />);
    }

    for (let day = 1; day <= daysInMonth; day++) {
      const iso = toIso(year, monthNum, day);
      const isDisabled = iso > '2026-12-22';
      const isStart = iso === activeStart;
      const isEnd = iso === activeEnd;
      const inRange = iso > activeStart && iso < activeEnd;
      const isToday = iso === '2026-12-22';

      cells.push(
        <button
          key={iso}
          type="button"
          disabled={isDisabled}
          onClick={() => handleDayClick(iso)}
          onMouseEnter={() => draftStart && !isDisabled && setHoverDate(iso)}
          className={`relative h-8 sm:h-9 w-full text-xs font-semibold transition-all flex items-center justify-center select-none ${
            isDisabled
              ? 'text-slate-300 cursor-not-allowed'
              : isStart || isEnd
              ? 'bg-sky-600 text-white rounded-xl shadow-xs font-bold z-10 cursor-pointer'
              : inRange
              ? 'bg-sky-50 text-sky-800 hover:bg-sky-100 cursor-pointer'
              : 'text-slate-700 hover:bg-slate-100 rounded-xl cursor-pointer'
          }`}
        >
          <span>{day}</span>
          {isToday && !isStart && !isEnd && (
            <span className="absolute bottom-1 w-1 h-1 rounded-full bg-sky-600" />
          )}
        </button>
      );
    }

    return (
      <div className="w-full">
        <div className="text-center font-bold text-slate-800 text-xs sm:text-sm mb-2.5">
          {monthTitle} 2026
        </div>
        <div className="grid grid-cols-7 gap-0.5 text-center text-[10px] font-bold text-slate-400 uppercase mb-1.5">
          {WEEKDAYS.map((wd) => (
            <div key={wd} className="py-1">
              {wd}
            </div>
          ))}
        </div>
        <div className="grid grid-cols-7 gap-y-1">{cells}</div>
      </div>
    );
  };

  const daysSelected = countDays(value.from, value.to);
  const leftMonthDesktop = Math.min(11, Math.max(9, viewMonth));
  const rightMonthDesktop = leftMonthDesktop + 1;

  return (
    <div ref={containerRef} className="relative bg-white rounded-2xl border border-slate-200/90 p-3 sm:p-3.5 shadow-xs flex flex-col lg:flex-row lg:items-center justify-between gap-3">
      {/* Быстрые пресеты периода */}
      <div className="flex items-center gap-1.5 bg-slate-100 p-1 rounded-xl text-xs font-semibold overflow-x-auto max-w-full">
        {PRESETS.map((preset) => {
          const isActive = value.from === preset.from && value.to === preset.to;
          return (
            <button
              key={preset.label}
              type="button"
              onClick={() => {
                onChange({ from: preset.from, to: preset.to });
                setDraftStart(null);
                setHoverDate(null);
                setIsOpen(false);
              }}
              className={`px-3 py-1.5 rounded-lg transition-all cursor-pointer whitespace-nowrap active:scale-95 ${
                isActive
                  ? 'bg-white text-slate-800 shadow-xs font-bold'
                  : 'text-slate-500 hover:text-slate-900'
              }`}
            >
              {preset.label}
            </button>
          );
        })}
      </div>

      {/* Кнопка открытия кастомного календаря */}
      <div className="flex items-center justify-between sm:justify-end gap-2">
        <button
          type="button"
          onClick={() => {
            setIsOpen((prev) => !prev);
            setDraftStart(null);
            setHoverDate(null);
          }}
          className={`w-full sm:w-auto flex items-center justify-between sm:justify-center gap-2.5 px-3.5 py-2 rounded-xl border text-xs font-semibold transition cursor-pointer active:scale-[0.98] ${
            isOpen
              ? 'border-sky-500 bg-sky-50 text-sky-800 shadow-xs'
              : 'border-slate-200 bg-slate-50 hover:bg-slate-100 text-slate-700'
          }`}
        >
          <span className="flex items-center gap-2">
            <Calendar className="w-4 h-4 text-sky-600 shrink-0" />
            <span>
              {formatDisplayDate(value.from)} — {formatDisplayDate(value.to)}
            </span>
          </span>
          <span className="px-2 py-0.5 rounded-md bg-white border border-slate-200 text-[10px] font-bold text-sky-700">
            {daysSelected} дн.
          </span>
        </button>
      </div>

      {/* Выпадающий кастомный календарь */}
      {isOpen && (
        <div className="absolute right-0 top-full mt-2 z-50 w-full sm:w-[340px] md:w-[620px] bg-white rounded-2xl border border-slate-200 shadow-2xl p-4 sm:p-5 animate-in fade-in zoom-in-95 duration-150">
          {/* Шапка календаря */}
          <div className="flex items-center justify-between pb-3 mb-3 border-b border-slate-100 gap-2">
            <div className="flex items-center gap-1.5">
              <button
                type="button"
                onClick={() => setViewMonth((m) => Math.max(9, m - 1))}
                disabled={viewMonth <= 9}
                className="p-1.5 rounded-lg border border-slate-200 hover:bg-slate-100 disabled:opacity-40 text-slate-600 cursor-pointer disabled:cursor-not-allowed"
              >
                <ChevronLeft className="w-4 h-4" />
              </button>

              <div className="flex items-center gap-1 bg-slate-100 p-0.5 rounded-lg text-[11px] font-semibold">
                {MONTHS_RU.map((m) => (
                  <button
                    key={m.month}
                    type="button"
                    onClick={() => setViewMonth(m.month)}
                    className={`px-2 py-1 rounded-md cursor-pointer transition ${
                      viewMonth === m.month
                        ? 'bg-white text-sky-700 shadow-xs font-bold'
                        : 'text-slate-500 hover:text-slate-800'
                    }`}
                  >
                    {m.short}
                  </button>
                ))}
              </div>

              <button
                type="button"
                onClick={() => setViewMonth((m) => Math.min(12, m + 1))}
                disabled={viewMonth >= 12}
                className="p-1.5 rounded-lg border border-slate-200 hover:bg-slate-100 disabled:opacity-40 text-slate-600 cursor-pointer disabled:cursor-not-allowed"
              >
                <ChevronRight className="w-4 h-4" />
              </button>
            </div>

            <button
              type="button"
              onClick={() => {
                setIsOpen(false);
                setDraftStart(null);
                setHoverDate(null);
              }}
              className="p-1.5 rounded-lg text-slate-400 hover:text-slate-600 hover:bg-slate-100 cursor-pointer"
            >
              <X className="w-4 h-4" />
            </button>
          </div>

          {/* Сетка: 1 месяц на мобилке, 2 месяца рядом на планшете/десктопе */}
          <div className="block md:hidden">{renderMonthGrid(viewMonth)}</div>
          <div className="hidden md:grid md:grid-cols-2 gap-6">
            {renderMonthGrid(leftMonthDesktop)}
            {renderMonthGrid(rightMonthDesktop)}
          </div>

          {/* Подсказка внизу */}
          <div className="mt-4 pt-3 border-t border-slate-100 flex flex-col sm:flex-row sm:items-center justify-between gap-2 text-[11px] text-slate-500">
            <span>
              {draftStart
                ? `Начало: ${formatDisplayDate(draftStart)} — выберите конечную дату`
                : 'Нажмите на две даты, чтобы выбрать любой интервал (Сен–Дек 2026)'}
            </span>
            {draftStart && (
              <button
                type="button"
                onClick={() => {
                  onChange({ from: draftStart, to: draftStart });
                  setDraftStart(null);
                  setHoverDate(null);
                  setIsOpen(false);
                }}
                className="text-sky-600 hover:text-sky-700 font-bold cursor-pointer self-start sm:self-auto"
              >
                Выбрать только 1 день ({formatDisplayDate(draftStart)})
              </button>
            )}
          </div>
        </div>
      )}
    </div>
  );
};