import React, { useState } from 'react';
import {
  Calculator,
  Users,
  Zap,
  Flame,
  Droplets,
  FlaskConical,
  Wrench,
  Package,
  RotateCcw,
  CheckCircle2,
  TrendingUp,
  TrendingDown,
} from 'lucide-react';
import { API_BASE } from '../config';
import { useToast } from '../context/ToastContext';

interface ExpenseCalculatorProps {
  totalRevenue: number;
  onApplied: () => void;
}

const MONTH_PRESETS: Record<
  number,
  {
    label: string;
    heatGcal: number;
    electricityKwh: number;
    waterM3: number;
    chemistryAmount: number;
    repairAmount: number;
  }
> = {
  9: { label: 'Сентябрь', heatGcal: 4, electricityKwh: 1300, waterM3: 80, chemistryAmount: 280, repairAmount: 140 },
  10: { label: 'Октябрь', heatGcal: 6, electricityKwh: 1400, waterM3: 90, chemistryAmount: 300, repairAmount: 420 },
  11: { label: 'Ноябрь', heatGcal: 7.5, electricityKwh: 1450, waterM3: 95, chemistryAmount: 300, repairAmount: 450 },
  12: { label: 'Декабрь', heatGcal: 8.5, electricityKwh: 1450, waterM3: 95, chemistryAmount: 300, repairAmount: 480 },
};

const BASE_DEFAULTS = {
  employeesCount: 4,
  avgSalary: 871.25,
  bonusPercent: 0,
  electricityRate: 0.48492,
  heatRate: 229.2656,
  waterRate: 3.4561,
  otherAmount: 90,
};

export const ExpenseCalculator: React.FC<ExpenseCalculatorProps> = ({
  totalRevenue,
  onApplied,
}) => {
  const { showToast } = useToast();

  const [targetMonth, setTargetMonth] = useState<number>(12);
  const [employeesCount, setEmployeesCount] = useState(BASE_DEFAULTS.employeesCount);
  const [avgSalary, setAvgSalary] = useState(BASE_DEFAULTS.avgSalary);
  const [bonusPercent, setBonusPercent] = useState(BASE_DEFAULTS.bonusPercent);

  const [electricityKwh, setElectricityKwh] = useState(MONTH_PRESETS[12].electricityKwh);
  const [electricityRate, setElectricityRate] = useState(BASE_DEFAULTS.electricityRate);

  const [heatGcal, setHeatGcal] = useState(MONTH_PRESETS[12].heatGcal);
  const [heatRate, setHeatRate] = useState(BASE_DEFAULTS.heatRate);

  const [waterM3, setWaterM3] = useState(MONTH_PRESETS[12].waterM3);
  const [waterRate, setWaterRate] = useState(BASE_DEFAULTS.waterRate);

  const [chemistryAmount, setChemistryAmount] = useState(MONTH_PRESETS[12].chemistryAmount);
  const [repairAmount, setRepairAmount] = useState(MONTH_PRESETS[12].repairAmount);
  const [otherAmount, setOtherAmount] = useState(BASE_DEFAULTS.otherAmount);

  const [isApplying, setIsApplying] = useState(false);

  const applyMonthPreset = (month: number) => {
    const p = MONTH_PRESETS[month];
    setTargetMonth(month);
    setEmployeesCount(BASE_DEFAULTS.employeesCount);
    setAvgSalary(BASE_DEFAULTS.avgSalary);
    setBonusPercent(BASE_DEFAULTS.bonusPercent);
    setElectricityKwh(p.electricityKwh);
    setElectricityRate(BASE_DEFAULTS.electricityRate);
    setHeatGcal(p.heatGcal);
    setHeatRate(BASE_DEFAULTS.heatRate);
    setWaterM3(p.waterM3);
    setWaterRate(BASE_DEFAULTS.waterRate);
    setChemistryAmount(p.chemistryAmount);
    setRepairAmount(p.repairAmount);
    setOtherAmount(BASE_DEFAULTS.otherAmount);
  };

  const payrollBase = employeesCount * avgSalary;
  const payrollTotal = Number((payrollBase * (1 + bonusPercent / 100)).toFixed(2));
  const electricityCost = Number((electricityKwh * electricityRate).toFixed(2));
  const heatCost = Number((heatGcal * heatRate).toFixed(2));
  const waterCost = Number((waterM3 * waterRate).toFixed(2));
  const utilitiesTotal = Number((electricityCost + heatCost + waterCost).toFixed(2));
  const operationsTotal = Number((chemistryAmount + repairAmount + otherAmount).toFixed(2));

  const totalCalculatedExpenses = Number(
    (payrollTotal + utilitiesTotal + operationsTotal).toFixed(2)
  );
  const projectedBalance = Number((totalRevenue - totalCalculatedExpenses).toFixed(2));
  const isProfit = projectedBalance >= 0;

  const singleVisitsBreakEven = Math.ceil(totalCalculatedExpenses / 8.5);
  const subscriptions8BreakEven = Math.ceil(totalCalculatedExpenses / 68.0);

  const formatBYN = (val: number) =>
    val.toLocaleString('ru-RU', {
      minimumFractionDigits: 2,
      maximumFractionDigits: 2,
    });

  const handleApplyToDatabase = async () => {
    setIsApplying(true);
    try {
      const res = await fetch(`${API_BASE}/api/expenses/apply-calculator`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'Bypass-Tunnel-Reminder': 'true',
        },
        body: JSON.stringify({
          targetMonth,
          employeesCount,
          avgSalary,
          socialTaxPercent: bonusPercent,
          electricityKwh,
          electricityRate,
          heatGcal,
          heatRate,
          waterM3,
          waterRate,
          chemistryAmount,
          repairAmount,
          otherAmount,
        }),
      });

      if (res.ok) {
        showToast(
          `Траты за ${MONTH_PRESETS[targetMonth].label} обновлены в БД: ${formatBYN(totalCalculatedExpenses)} BYN!`,
          'success'
        );
        onApplied();
      } else {
        const err = await res.json();
        showToast(err.message || 'Ошибка сохранения расчёта', 'error');
      }
    } catch (err) {
      console.error('Ошибка применения калькулятора:', err);
      showToast('Ошибка связи с сервером', 'error');
    } finally {
      setIsApplying(false);
    }
  };

  return (
    <div className="p-4 sm:p-5 grid grid-cols-1 lg:grid-cols-12 gap-5 text-xs">
      <div className="lg:col-span-8 space-y-4">
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
          <div>
            <h4 className="text-sm sm:text-base font-bold text-slate-800 flex items-center gap-2">
              <Calculator className="w-4 h-4 text-amber-600" />
              <span>Калькулятор месячных затрат ПолесГУ</span>
            </h4>
            <p className="text-[11px] text-slate-500 mt-0.5">
              Выберите месяц (Сентябрь–Декабрь) и введите параметры — расчёт обновит именно этот месяц в PostgreSQL.
            </p>
          </div>

          <div className="flex items-center gap-2 flex-wrap">
            <div className="flex items-center gap-1 bg-slate-100 p-1 rounded-xl font-semibold">
              {[9, 10, 11, 12].map((m) => (
                <button
                  key={m}
                  type="button"
                  onClick={() => applyMonthPreset(m)}
                  className={`px-2.5 py-1 rounded-lg transition cursor-pointer ${
                    targetMonth === m
                      ? 'bg-white text-slate-800 shadow-xs font-bold'
                      : 'text-slate-500 hover:text-slate-900'
                  }`}
                >
                  {MONTH_PRESETS[m].label}
                </button>
              ))}
            </div>

            <button
              type="button"
              onClick={() => {
                applyMonthPreset(targetMonth);
                showToast(`Восстановлены нормативы за ${MONTH_PRESETS[targetMonth].label}`, 'info');
              }}
              className="px-3 py-1.5 rounded-xl bg-slate-100 hover:bg-slate-200 text-slate-700 font-semibold flex items-center gap-1.5 transition cursor-pointer"
            >
              <RotateCcw className="w-3.5 h-3.5" />
              <span>Сброс</span>
            </button>
          </div>
        </div>

        <div className="bg-slate-50/80 border border-slate-200/80 rounded-2xl p-4 space-y-3">
          <div className="flex items-center justify-between">
            <span className="font-bold text-slate-800 flex items-center gap-1.5 text-xs sm:text-sm">
              <Users className="w-4 h-4 text-indigo-600" />
              1. Персонал и зарплаты
            </span>
            <span className="font-extrabold text-indigo-700">{formatBYN(payrollTotal)} BYN</span>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
            <div>
              <label className="block font-semibold text-slate-600 mb-1">Сотрудников (ставок)</label>
              <input
                type="number"
                min="0"
                max="100"
                value={employeesCount}
                onChange={(e) => setEmployeesCount(Math.max(0, parseInt(e.target.value, 10) || 0))}
                className="w-full px-3 py-2 bg-white border border-slate-200 rounded-xl font-bold text-slate-800 focus:outline-none focus:border-sky-500"
              />
            </div>

            <div>
              <label className="block font-semibold text-slate-600 mb-1">Ср. зарплата (BYN)</label>
              <input
                type="number"
                min="0"
                step="10"
                value={avgSalary}
                onChange={(e) => setAvgSalary(Math.max(0, parseFloat(e.target.value) || 0))}
                className="w-full px-3 py-2 bg-white border border-slate-200 rounded-xl font-bold text-slate-800 focus:outline-none focus:border-sky-500"
              />
            </div>

            <div>
              <label className="block font-semibold text-slate-600 mb-1">Надбавки / премии (%)</label>
              <input
                type="number"
                min="0"
                max="100"
                step="1"
                value={bonusPercent}
                onChange={(e) => setBonusPercent(Math.max(0, parseFloat(e.target.value) || 0))}
                className="w-full px-3 py-2 bg-white border border-slate-200 rounded-xl font-bold text-slate-800 focus:outline-none focus:border-sky-500"
              />
            </div>
          </div>
        </div>

        <div className="bg-slate-50/80 border border-slate-200/80 rounded-2xl p-4 space-y-3">
          <div className="flex items-center justify-between">
            <span className="font-bold text-slate-800 flex items-center gap-1.5 text-xs sm:text-sm">
              <Zap className="w-4 h-4 text-amber-500" />
              2. Коммунальные ресурсы (тарифы 2026)
            </span>
            <span className="font-extrabold text-amber-700">{formatBYN(utilitiesTotal)} BYN</span>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
            <div className="bg-white border border-slate-200 rounded-xl p-3 space-y-2">
              <div className="flex items-center justify-between">
                <span className="font-bold text-slate-700 flex items-center gap-1">
                  <Zap className="w-3.5 h-3.5 text-amber-500" />
                  Электроэнергия
                </span>
                <span className="font-bold text-slate-800">{formatBYN(electricityCost)} BYN</span>
              </div>
              <div>
                <label className="block text-[10px] text-slate-500 mb-0.5">Потребление (кВт·ч)</label>
                <input
                  type="number"
                  min="0"
                  step="50"
                  value={electricityKwh}
                  onChange={(e) => setElectricityKwh(Math.max(0, parseFloat(e.target.value) || 0))}
                  className="w-full px-2.5 py-1.5 bg-slate-50 border border-slate-200 rounded-lg font-bold text-slate-800 focus:outline-none focus:border-sky-500"
                />
              </div>
              <div>
                <label className="block text-[10px] text-slate-500 mb-0.5">Тариф (BYN/кВт·ч)</label>
                <input
                  type="number"
                  min="0"
                  step="0.001"
                  value={electricityRate}
                  onChange={(e) => setElectricityRate(Math.max(0, parseFloat(e.target.value) || 0))}
                  className="w-full px-2.5 py-1.5 bg-slate-50 border border-slate-200 rounded-lg text-slate-700 focus:outline-none focus:border-sky-500"
                />
              </div>
            </div>

            <div className="bg-white border border-slate-200 rounded-xl p-3 space-y-2">
              <div className="flex items-center justify-between">
                <span className="font-bold text-slate-700 flex items-center gap-1">
                  <Flame className="w-3.5 h-3.5 text-rose-500" />
                  Тепло (подогрев)
                </span>
                <span className="font-bold text-slate-800">{formatBYN(heatCost)} BYN</span>
              </div>
              <div>
                <label className="block text-[10px] text-slate-500 mb-0.5">Расход (Гкал)</label>
                <input
                  type="number"
                  min="0"
                  step="0.5"
                  value={heatGcal}
                  onChange={(e) => setHeatGcal(Math.max(0, parseFloat(e.target.value) || 0))}
                  className="w-full px-2.5 py-1.5 bg-slate-50 border border-slate-200 rounded-lg font-bold text-slate-800 focus:outline-none focus:border-sky-500"
                />
              </div>
              <div>
                <label className="block text-[10px] text-slate-500 mb-0.5">Тариф (BYN/Гкал)</label>
                <input
                  type="number"
                  min="0"
                  step="0.01"
                  value={heatRate}
                  onChange={(e) => setHeatRate(Math.max(0, parseFloat(e.target.value) || 0))}
                  className="w-full px-2.5 py-1.5 bg-slate-50 border border-slate-200 rounded-lg text-slate-700 focus:outline-none focus:border-sky-500"
                />
              </div>
            </div>

            <div className="bg-white border border-slate-200 rounded-xl p-3 space-y-2">
              <div className="flex items-center justify-between">
                <span className="font-bold text-slate-700 flex items-center gap-1">
                  <Droplets className="w-3.5 h-3.5 text-sky-500" />
                  Вода и стоки
                </span>
                <span className="font-bold text-slate-800">{formatBYN(waterCost)} BYN</span>
              </div>
              <div>
                <label className="block text-[10px] text-slate-500 mb-0.5">Объём (м³)</label>
                <input
                  type="number"
                  min="0"
                  step="5"
                  value={waterM3}
                  onChange={(e) => setWaterM3(Math.max(0, parseFloat(e.target.value) || 0))}
                  className="w-full px-2.5 py-1.5 bg-slate-50 border border-slate-200 rounded-lg font-bold text-slate-800 focus:outline-none focus:border-sky-500"
                />
              </div>
              <div>
                <label className="block text-[10px] text-slate-500 mb-0.5">Тариф (вода+канализ.)</label>
                <input
                  type="number"
                  min="0"
                  step="0.01"
                  value={waterRate}
                  onChange={(e) => setWaterRate(Math.max(0, parseFloat(e.target.value) || 0))}
                  className="w-full px-2.5 py-1.5 bg-slate-50 border border-slate-200 rounded-lg text-slate-700 focus:outline-none focus:border-sky-500"
                />
              </div>
            </div>
          </div>
        </div>

        <div className="bg-slate-50/80 border border-slate-200/80 rounded-2xl p-4 space-y-3">
          <div className="flex items-center justify-between">
            <span className="font-bold text-slate-800 flex items-center gap-1.5 text-xs sm:text-sm">
              <Wrench className="w-4 h-4 text-slate-600" />
              3. Водоподготовка, ремонт и хознужды (BYN / мес.)
            </span>
            <span className="font-extrabold text-slate-800">{formatBYN(operationsTotal)} BYN</span>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
            <div>
              <label className="block font-semibold text-slate-600 mb-1 flex items-center gap-1">
                <FlaskConical className="w-3.5 h-3.5 text-emerald-600" />
                Химия и санконтроль
              </label>
              <input
                type="number"
                min="0"
                step="25"
                value={chemistryAmount}
                onChange={(e) => setChemistryAmount(Math.max(0, parseFloat(e.target.value) || 0))}
                className="w-full px-3 py-2 bg-white border border-slate-200 rounded-xl font-bold text-slate-800 focus:outline-none focus:border-sky-500"
              />
            </div>

            <div>
              <label className="block font-semibold text-slate-600 mb-1 flex items-center gap-1">
                <Wrench className="w-3.5 h-3.5 text-rose-600" />
                Капремонт и ТО
              </label>
              <input
                type="number"
                min="0"
                step="25"
                value={repairAmount}
                onChange={(e) => setRepairAmount(Math.max(0, parseFloat(e.target.value) || 0))}
                className="w-full px-3 py-2 bg-white border border-slate-200 rounded-xl font-bold text-slate-800 focus:outline-none focus:border-sky-500"
              />
            </div>

            <div>
              <label className="block font-semibold text-slate-600 mb-1 flex items-center gap-1">
                <Package className="w-3.5 h-3.5 text-slate-500" />
                Прочие хозрасходы
              </label>
              <input
                type="number"
                min="0"
                step="10"
                value={otherAmount}
                onChange={(e) => setOtherAmount(Math.max(0, parseFloat(e.target.value) || 0))}
                className="w-full px-3 py-2 bg-white border border-slate-200 rounded-xl font-bold text-slate-800 focus:outline-none focus:border-sky-500"
              />
            </div>
          </div>
        </div>
      </div>

      <div className="lg:col-span-4 bg-slate-50 border border-slate-200 rounded-2xl p-4 sm:p-5 flex flex-col justify-between space-y-4">
        <div className="space-y-4">
          <div>
            <span className="text-[11px] uppercase font-bold text-slate-400 block">
              Расчёт за {MONTH_PRESETS[targetMonth].label.toLowerCase()}
            </span>
            <div className="text-3xl font-black text-rose-600 mt-1">
              {formatBYN(totalCalculatedExpenses)} BYN
            </div>
          </div>

          <div className="bg-white border border-slate-200/90 rounded-xl p-3.5 space-y-2">
            <div className="flex justify-between">
              <span className="text-slate-500">Зарплаты ({employeesCount} чел.):</span>
              <span className="font-bold text-slate-800">{formatBYN(payrollTotal)} BYN</span>
            </div>
            <div className="flex justify-between">
              <span className="text-slate-500">Коммуналка (свет, тепло, вода):</span>
              <span className="font-bold text-slate-800">{formatBYN(utilitiesTotal)} BYN</span>
            </div>
            <div className="flex justify-between">
              <span className="text-slate-500">Химия, ремонт и хознужды:</span>
              <span className="font-bold text-slate-800">{formatBYN(operationsTotal)} BYN</span>
            </div>
            <div className="pt-2 border-t border-slate-100 flex justify-between">
              <span className="text-slate-500">Выручка за период:</span>
              <span className="font-bold text-sky-600">{formatBYN(totalRevenue)} BYN</span>
            </div>
          </div>

          <div
            className={`p-3.5 rounded-xl border ${
              isProfit
                ? 'bg-emerald-50 border-emerald-200 text-emerald-800'
                : 'bg-rose-50 border-rose-200 text-rose-800'
            }`}
          >
            <div className="flex items-center gap-2 font-bold text-xs mb-1">
              {isProfit ? (
                <TrendingUp className="w-4 h-4 text-emerald-600" />
              ) : (
                <TrendingDown className="w-4 h-4 text-rose-600" />
              )}
              <span>Оценка баланса:</span>
            </div>
            <div className="text-xl font-black">
              {isProfit ? '+' : ''}
              {formatBYN(projectedBalance)} BYN
            </div>
          </div>

          <div className="bg-sky-50/70 border border-sky-200 rounded-xl p-3.5 space-y-1">
            <span className="text-[10px] uppercase font-bold text-sky-700 block">
              Точка безубыточности за месяц:
            </span>
            <p className="text-[11px] text-slate-700">
              • <strong>{singleVisitsBreakEven.toLocaleString('ru-RU')}</strong> разовых посещений (по 8.50 BYN)
            </p>
            <p className="text-[11px] text-slate-700">
              • или <strong>{subscriptions8BreakEven.toLocaleString('ru-RU')}</strong> абонементов на 8 пос. (по 68.00 BYN)
            </p>
          </div>
        </div>

        <button
          type="button"
          onClick={handleApplyToDatabase}
          disabled={isApplying}
          className="w-full py-3 px-4 rounded-xl bg-sky-600 hover:bg-sky-700 active:scale-[0.98] text-white font-bold text-xs uppercase tracking-wider flex items-center justify-center gap-2 shadow-sm transition cursor-pointer disabled:opacity-50"
        >
          <CheckCircle2 className="w-4 h-4" />
          <span>
            {isApplying
              ? 'Сохранение в БД...'
              : `Обновить ${MONTH_PRESETS[targetMonth].label.toLowerCase()} в БД`}
          </span>
        </button>
      </div>
    </div>
  );
};