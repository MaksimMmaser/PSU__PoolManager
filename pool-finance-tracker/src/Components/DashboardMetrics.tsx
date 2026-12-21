import React, { useEffect, useState } from 'react';
import {
  AreaChart,
  Area,
  ResponsiveContainer,
  PieChart,
  Pie,
  Cell,
  BarChart,
  Bar,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  ComposedChart,
  Line,
  ReferenceLine,
  Legend,
} from 'recharts';
import {
  Plus,
  UserPlus,
  FileText,
  Loader2,
  TrendingUp,
  TrendingDown,
  ReceiptText,
  Trash2,
  Scale,
  Wallet,
} from 'lucide-react';
import { useTransactions } from '../context/TransactionContext';
import { useToast } from '../context/ToastContext';
import { API_BASE } from '../config';
import { AddClientModal } from './AddClientModal';
import { ReportsModal } from './ReportsModal';
import { AddExpenseModal } from './AddExpenseModal';

interface IncomeItem {
  name: string;
  value: number;
  amount: number;
}

interface MemberItem {
  name: string;
  value: number;
  count: number;
}

interface DailyItem {
  day: string;
  amount: number;
}

interface FinancialDynamicItem {
  day: string;
  dayLabel: string;
  revenue: number;
  expenses: number;
  balance: number;
}

interface ExpenseItem {
  id: number;
  title: string;
  category: string;
  amount: number;
  poolZone: string;
  vendor?: string;
  description?: string;
  status: string;
  expenseDate: string;
}

interface DashboardSummary {
  totalRevenue: number;
  weeklyRevenue: number;
  totalExpenses: number;
  weeklyExpenses: number;
  netBalance: number;
  weeklyNetBalance: number;
  incomeStructure: IncomeItem[];
  expenseStructure: IncomeItem[];
  totalMembers: number;
  memberCategories: MemberItem[];
  dailyRevenue: DailyItem[];
  financialDynamics: FinancialDynamicItem[];
}

const SERVICE_COLORS = ['#1e40af', '#0284c7', '#10b981', '#f59e0b', '#8b5cf6', '#94a3b8'];
const EXPENSE_COLORS = ['#e11d48', '#f97316', '#f59e0b', '#6366f1', '#64748b'];

const MEMBER_TRANSLATIONS: Record<string, string> = {
  'Students PGU': 'Студенты ПолесГУ',
  'Staff PGU': 'Сотрудники ПолесГУ',
  External: 'Внешние посетители',
};

const MEMBER_COLORS: Record<string, string> = {
  'Students PGU': '#1e40af',
  'Staff PGU': '#0284c7',
  External: '#94a3b8',
};

const EXPENSE_FILTER_TABS = [
  'Все',
  'Зарплаты и ФСЗН',
  'Коммунальные услуги',
  'Капремонт и ТО',
  'Химия и водоподготовка',
  'Прочее',
];

export const DashboardMetrics: React.FC = () => {
  const { openModal, transactions } = useTransactions();
  const { showToast } = useToast();

  const [summary, setSummary] = useState<DashboardSummary | null>(null);
  const [expenses, setExpenses] = useState<ExpenseItem[]>([]);
  const [loading, setLoading] = useState(true);

  // Вкладка прямо под выручкой: 'balance' | 'expenses'
  const [financeTab, setFinanceTab] = useState<'balance' | 'expenses'>('balance');
  const [expenseCategoryFilter, setExpenseCategoryFilter] = useState<string>('Все');

  const [isAddClientModalOpen, setIsAddClientModalOpen] = useState(false);
  const [isReportsModalOpen, setIsReportsModalOpen] = useState(false);
  const [isAddExpenseModalOpen, setIsAddExpenseModalOpen] = useState(false);

  const fetchAllFinanceData = async () => {
    try {
      const [summaryRes, expensesRes] = await Promise.all([
        fetch(`${API_BASE}/api/dashboard/summary`, {
          headers: { 'Bypass-Tunnel-Reminder': 'true' },
        }),
        fetch(`${API_BASE}/api/expenses`, {
          headers: { 'Bypass-Tunnel-Reminder': 'true' },
        }),
      ]);

      if (summaryRes.ok) {
        const data: DashboardSummary = await summaryRes.json();
        setSummary(data);
      }
      if (expensesRes.ok) {
        const expData: ExpenseItem[] = await expensesRes.json();
        setExpenses(expData);
      }
    } catch (err) {
      console.error('Ошибка загрузки финансовой аналитики:', err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchAllFinanceData();
  }, [transactions.length]);

  const handleDeleteExpense = async (expense: ExpenseItem) => {
    try {
      const res = await fetch(`${API_BASE}/api/expenses/${expense.id}`, {
        method: 'DELETE',
        headers: { 'Bypass-Tunnel-Reminder': 'true' },
      });
      if (res.ok) {
        showToast(`Статья «${expense.title}» удалена`, 'info');
        fetchAllFinanceData();
      }
    } catch (err) {
      console.error('Ошибка удаления расхода:', err);
      showToast('Не удалось удалить расход', 'error');
    }
  };

  if (loading && !summary) {
    return (
      <div className="h-56 sm:h-64 bg-white rounded-2xl border border-slate-200/80 flex items-center justify-center text-slate-400 gap-3 shadow-sm">
        <Loader2 className="w-5 h-5 sm:w-6 sm:h-6 animate-spin text-sky-600" />
        <span className="text-xs sm:text-sm">Загрузка финансовой аналитики...</span>
      </div>
    );
  }

  const totalRev = summary?.totalRevenue ?? 0;
  const weeklyRev = summary?.weeklyRevenue ?? 0;
  const totalExp = summary?.totalExpenses ?? 0;
  const netBal = summary?.netBalance ?? totalRev - totalExp;
  const isProfit = netBal >= 0;

  const totalMemb = summary?.totalMembers ?? 0;
  const incomeList = summary?.incomeStructure?.length
    ? summary.incomeStructure
    : [{ name: 'Нет данных', value: 100, amount: 0 }];
  const expenseList = summary?.expenseStructure?.length
    ? summary.expenseStructure
    : [{ name: 'Нет расходов', value: 100, amount: 0 }];
  const memberList = summary?.memberCategories?.length
    ? summary.memberCategories
    : [{ name: 'External', value: 100, count: 0 }];
  const dailyList = summary?.dailyRevenue?.length ? summary.dailyRevenue : [];
  const dynamicsList = summary?.financialDynamics?.length ? summary.financialDynamics : [];

  const trendData = dailyList.map((d) => ({ val: d.amount }));

  const filteredExpenses =
    expenseCategoryFilter === 'Все'
      ? expenses
      : expenses.filter((e) => e.category === expenseCategoryFilter);

  return (
    <>
      <div className="space-y-4 lg:space-y-5">
        {/* ВЕРХНИЙ РЯД: Выручка, Неделя, Клиенты, Быстрые действия */}
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-12 gap-4 lg:gap-5">
          {/* КАРТОЧКА 1: Общая выручка */}
          <div className="md:col-span-1 lg:col-span-6 xl:col-span-4 min-w-0 bg-white rounded-2xl border border-slate-200/80 p-4 sm:p-5 flex flex-col justify-between shadow-sm hover:shadow-md transition-shadow relative overflow-hidden">
            <div>
              <span className="text-xs sm:text-sm font-medium text-slate-500">
                Общая выручка кассы
              </span>
              <div className="flex flex-wrap items-baseline gap-2 sm:gap-2.5 mt-1">
                <span className="text-2xl sm:text-3xl font-bold text-slate-800 tracking-tight">
                  {totalRev.toLocaleString('ru-RU', {
                    minimumFractionDigits: 2,
                    maximumFractionDigits: 2,
                  })}{' '}
                  BYN
                </span>
                <span className="text-[11px] sm:text-xs font-semibold px-2 py-0.5 rounded-full bg-emerald-50 text-emerald-600 border border-emerald-100 whitespace-nowrap">
                  Доходы ПолесГУ
                </span>
              </div>

              <div className="h-12 sm:h-14 -mx-4 sm:-mx-5 mt-2">
                <ResponsiveContainer width="100%" height="100%">
                  <AreaChart
                    data={trendData.length ? trendData : [{ val: 10 }, { val: 25 }, { val: 40 }]}
                  >
                    <defs>
                      <linearGradient id="liveRevGrad" x1="0" y1="0" x2="0" y2="1">
                        <stop offset="5%" stopColor="#0284c7" stopOpacity={0.25} />
                        <stop offset="95%" stopColor="#0284c7" stopOpacity={0.0} />
                      </linearGradient>
                    </defs>
                    <Area
                      type="monotone"
                      dataKey="val"
                      stroke="#0284c7"
                      strokeWidth={2.5}
                      fill="url(#liveRevGrad)"
                    />
                  </AreaChart>
                </ResponsiveContainer>
              </div>
            </div>

            <div className="mt-4 pt-3.5 border-t border-slate-100">
              <span className="text-xs font-semibold text-slate-600 block mb-2.5">
                Структура выручки (по тарифам)
              </span>
              <div className="flex flex-col sm:flex-row items-center sm:items-stretch justify-between gap-3 sm:gap-4">
                <div className="w-24 h-24 shrink-0 relative flex items-center justify-center">
                  <PieChart width={96} height={96}>
                    <Pie
                      data={incomeList}
                      cx={43}
                      cy={43}
                      innerRadius={24}
                      outerRadius={44}
                      dataKey="value"
                      stroke="none"
                    >
                      {incomeList.map((_, index) => (
                        <Cell
                          key={`cell-${index}`}
                          fill={SERVICE_COLORS[index % SERVICE_COLORS.length]}
                        />
                      ))}
                    </Pie>
                  </PieChart>
                </div>

                <div className="w-full sm:flex-1 space-y-1.5 text-xs max-h-28 overflow-y-auto pr-1">
                  {incomeList.map((item, idx) => (
                    <div key={`${item.name}-${idx}`} className="flex items-center justify-between gap-2">
                      <div className="flex items-center gap-1.5 sm:gap-2 truncate">
                        <span
                          className="w-2 h-2 rounded-full shrink-0"
                          style={{
                            backgroundColor: SERVICE_COLORS[idx % SERVICE_COLORS.length],
                          }}
                        />
                        <span className="text-slate-600 truncate text-[11px] sm:text-xs">
                          {item.name}
                        </span>
                      </div>
                      <span className="font-semibold text-slate-800 shrink-0 text-[11px] sm:text-xs">
                        {item.value}%
                      </span>
                    </div>
                  ))}
                </div>
              </div>
            </div>
          </div>

          {/* КАРТОЧКА 2: Выручка за неделю */}
          <div className="md:col-span-1 lg:col-span-6 xl:col-span-3 min-w-0 bg-white rounded-2xl border border-slate-200/80 p-4 sm:p-5 flex flex-col justify-between shadow-sm hover:shadow-md transition-shadow">
            <div>
              <span className="text-xs sm:text-sm font-medium text-slate-500">
                Выручка за неделю
              </span>
              <div className="flex items-baseline gap-2 mt-1">
                <span className="text-2xl sm:text-3xl font-bold text-slate-800 tracking-tight">
                  {weeklyRev.toLocaleString('ru-RU', {
                    minimumFractionDigits: 2,
                    maximumFractionDigits: 2,
                  })}{' '}
                  BYN
                </span>
                <span className="text-[11px] sm:text-xs text-slate-400 font-medium">За 7 дней</span>
              </div>

              <div className="mt-3 sm:mt-4">
                <span className="text-xs font-semibold text-slate-600 block mb-2">
                  Динамика по дням
                </span>
                <div className="h-20 w-full min-w-0">
                  <ResponsiveContainer width="100%" height="100%">
                    <BarChart data={dailyList} barSize={10}>
                      <XAxis
                        dataKey="day"
                        axisLine={false}
                        tickLine={false}
                        tick={{ fontSize: 10, fill: '#94a3b8' }}
                      />
                      <Tooltip
                        formatter={(val: any) => [`${Number(val).toFixed(2)} BYN`, 'Выручка']}
                        contentStyle={{
                          borderRadius: '8px',
                          fontSize: '11px',
                          border: '1px solid #e2e8f0',
                        }}
                      />
                      <Bar dataKey="amount" fill="#0284c7" radius={[3, 3, 0, 0]} />
                    </BarChart>
                  </ResponsiveContainer>
                </div>
              </div>
            </div>

            <div className="mt-4 pt-3.5 border-t border-slate-100">
              <span className="text-xs font-semibold text-slate-600 block mb-2">
                Популярные категории
              </span>
              <div className="space-y-2">
                {incomeList.slice(0, 3).map((item, idx) => (
                  <div key={`${item.name}-${idx}`}>
                    <div className="flex justify-between text-[11px] mb-1 text-slate-600">
                      <span className="truncate pr-2">{item.name}</span>
                      <span className="font-medium text-slate-700 shrink-0">
                        {item.amount.toFixed(2)} BYN
                      </span>
                    </div>
                    <div className="w-full bg-slate-100 rounded-full h-1.5 overflow-hidden">
                      <div
                        className="h-1.5 rounded-full transition-all duration-500"
                        style={{
                          width: `${Math.max(item.value, 8)}%`,
                          backgroundColor: SERVICE_COLORS[idx % SERVICE_COLORS.length],
                        }}
                      />
                    </div>
                  </div>
                ))}
              </div>
            </div>
          </div>

          {/* КАРТОЧКА 3: Активные клиенты */}
          <div className="md:col-span-1 lg:col-span-6 xl:col-span-3 min-w-0 bg-white rounded-2xl border border-slate-200/80 p-4 sm:p-5 flex flex-col justify-between shadow-sm hover:shadow-md transition-shadow">
            <div>
              <span className="text-xs sm:text-sm font-medium text-slate-500">
                Активная база клиентов
              </span>
              <div className="mt-1">
                <span className="text-2xl sm:text-3xl font-bold text-slate-800 tracking-tight">
                  {totalMemb} чел.
                </span>
              </div>

              <div className="mt-3 sm:mt-4">
                <span className="text-xs font-semibold text-slate-600 block mb-2.5">
                  Категории посетителей
                </span>
                <div className="flex flex-col sm:flex-row items-center sm:items-stretch justify-between gap-3 sm:gap-4">
                  <div className="w-24 h-24 shrink-0 relative flex items-center justify-center">
                    <PieChart width={96} height={96}>
                      <Pie
                        data={memberList}
                        cx={43}
                        cy={43}
                        innerRadius={24}
                        outerRadius={44}
                        dataKey="value"
                        stroke="none"
                      >
                        {memberList.map((entry) => (
                          <Cell
                            key={entry.name}
                            fill={MEMBER_COLORS[entry.name] || '#64748b'}
                          />
                        ))}
                      </Pie>
                    </PieChart>
                  </div>

                  <div className="w-full sm:flex-1 space-y-2 text-xs">
                    {memberList.map((item) => (
                      <div key={item.name} className="flex items-center justify-between gap-2">
                        <div className="flex items-center gap-1.5 sm:gap-2 truncate">
                          <span
                            className="w-2.5 h-2.5 rounded-full shrink-0"
                            style={{ backgroundColor: MEMBER_COLORS[item.name] || '#64748b' }}
                          />
                          <span className="text-slate-600 truncate text-[11px] sm:text-xs">
                            {MEMBER_TRANSLATIONS[item.name] || item.name}
                          </span>
                        </div>
                        <span className="font-semibold text-slate-800 shrink-0 text-[11px] sm:text-xs">
                          {item.value}%
                        </span>
                      </div>
                    ))}
                  </div>
                </div>
              </div>
            </div>
          </div>

          {/* КАРТОЧКА 4: Быстрые действия */}
          <div className="md:col-span-1 lg:col-span-6 xl:col-span-2 min-w-0 bg-white rounded-2xl border border-slate-200/80 p-4 sm:p-5 flex flex-col justify-between shadow-sm hover:shadow-md transition-shadow">
            <div>
              <span className="text-xs sm:text-sm font-semibold text-slate-800 block mb-3 sm:mb-4">
                Быстрые действия
              </span>
              <div className="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-1 gap-2.5">
                <button
                  onClick={() => openModal()}
                  className="w-full bg-sky-600 hover:bg-sky-700 active:scale-[0.98] text-white font-semibold py-2.5 px-3 rounded-xl text-xs uppercase tracking-wider flex items-center justify-center gap-2 shadow-sm transition-all cursor-pointer"
                >
                  <Plus className="w-4 h-4 stroke-[2.5]" />
                  <span className="truncate">Новая транзакция</span>
                </button>

                <button
                  onClick={() => setIsAddExpenseModalOpen(true)}
                  className="w-full bg-rose-600 hover:bg-rose-700 active:scale-[0.98] text-white font-semibold py-2.5 px-3 rounded-xl text-xs uppercase tracking-wider flex items-center justify-center gap-2 shadow-sm transition-all cursor-pointer"
                >
                  <ReceiptText className="w-4 h-4 stroke-[2.3]" />
                  <span className="truncate">Новый расход</span>
                </button>

                <button
                  onClick={() => setIsAddClientModalOpen(true)}
                  className="w-full bg-sky-600 hover:bg-sky-700 active:scale-[0.98] text-white font-semibold py-2.5 px-3 rounded-xl text-xs uppercase tracking-wider flex items-center justify-center gap-2 shadow-sm transition-all text-center cursor-pointer"
                >
                  <UserPlus className="w-4 h-4 stroke-[2.5]" />
                  <span className="truncate">Новый клиент</span>
                </button>

                <button
                  onClick={() => setIsReportsModalOpen(true)}
                  className="w-full bg-slate-800 hover:bg-slate-900 active:scale-[0.98] text-white font-semibold py-2.5 px-3 rounded-xl text-xs uppercase tracking-wider flex items-center justify-center gap-2 shadow-sm transition-all text-center cursor-pointer"
                >
                  <FileText className="w-4 h-4 stroke-[2.5]" />
                  <span className="truncate">Отчёт директора</span>
                </button>
              </div>
            </div>
          </div>
        </div>

        {/* НИЖНИЙ БЛОК ПОД ВЫРУЧКОЙ: Вкладки «Баланс (Выручка vs Расходы)» и «Траты бассейна ПолесГУ» */}
        <div className="bg-white rounded-2xl border border-slate-200/90 shadow-sm overflow-hidden">
          {/* Заголовок и переключатель вкладок */}
          <div className="p-4 sm:p-5 border-b border-slate-100 flex flex-col lg:flex-row lg:items-center justify-between gap-3">
            <div className="flex flex-wrap items-center gap-3">
              <div className="flex items-center gap-1.5 bg-slate-100 p-1 rounded-xl text-xs font-semibold">
                <button
                  onClick={() => setFinanceTab('balance')}
                  className={`px-3.5 py-2 rounded-lg transition-all cursor-pointer flex items-center gap-2 active:scale-95 ${
                    financeTab === 'balance'
                      ? 'bg-white text-slate-800 shadow-xs font-bold'
                      : 'text-slate-500 hover:text-slate-900'
                  }`}
                >
                  <Scale className="w-3.5 h-3.5 text-sky-600" />
                  <span>Финансовый баланс (Доходы vs Расходы)</span>
                </button>

                <button
                  onClick={() => setFinanceTab('expenses')}
                  className={`px-3.5 py-2 rounded-lg transition-all cursor-pointer flex items-center gap-2 active:scale-95 ${
                    financeTab === 'expenses'
                      ? 'bg-white text-slate-800 shadow-xs font-bold'
                      : 'text-slate-500 hover:text-slate-900'
                  }`}
                >
                  <Wallet className="w-3.5 h-3.5 text-rose-600" />
                  <span>Траты бассейна ПолесГУ ({expenses.length})</span>
                </button>
              </div>
            </div>

            {/* Итоговый статус: В плюсе или в минусе */}
            <div className="flex flex-wrap items-center gap-2.5 sm:gap-3">
              <div className="text-xs px-3 py-1.5 rounded-xl bg-slate-50 border border-slate-200/80">
                <span className="text-slate-500 mr-1.5">Расходы:</span>
                <strong className="text-rose-600">
                  {totalExp.toLocaleString('ru-RU', {
                    minimumFractionDigits: 2,
                    maximumFractionDigits: 2,
                  })}{' '}
                  BYN
                </strong>
              </div>

              <div
                className={`text-xs px-3.5 py-1.5 rounded-xl border font-bold flex items-center gap-1.5 ${
                  isProfit
                    ? 'bg-emerald-50 border-emerald-200 text-emerald-700'
                    : 'bg-rose-50 border-rose-200 text-rose-700'
                }`}
              >
                {isProfit ? (
                  <TrendingUp className="w-4 h-4 text-emerald-600" />
                ) : (
                  <TrendingDown className="w-4 h-4 text-rose-600" />
                )}
                <span>
                  {isProfit ? 'В плюсе (Профицит): +' : 'В минусе (Дефицит): '}
                  {netBal.toLocaleString('ru-RU', {
                    minimumFractionDigits: 2,
                    maximumFractionDigits: 2,
                  })}{' '}
                  BYN
                </span>
              </div>
            </div>
          </div>

          {/* ВКЛАДКА 1: Объединённая диаграмма + Структура расходов ПолесГУ */}
          {financeTab === 'balance' ? (
            <div className="p-4 sm:p-5 grid grid-cols-1 lg:grid-cols-12 gap-5">
              {/* Левая часть (8 колонок): Объединённая диаграмма Выручка vs Расходы + Баланс */}
              <div className="lg:col-span-8 min-w-0 flex flex-col justify-between">
                <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-2 mb-3">
                  <div>
                    <h4 className="text-sm sm:text-base font-bold text-slate-800">
                      Сопоставление выручки и расходов (УСК «Волна» ПолесГУ)
                    </h4>
                    <p className="text-[11px] sm:text-xs text-slate-500">
                      Столбцы — дневные поступления и траты (BYN), зелёная линия — чистый финансовый результат (+/-)
                    </p>
                  </div>
                  <button
                    onClick={() => setIsAddExpenseModalOpen(true)}
                    className="self-start sm:self-auto px-3 py-1.5 rounded-xl bg-rose-50 text-rose-700 hover:bg-rose-600 hover:text-white border border-rose-200 text-xs font-semibold flex items-center gap-1.5 transition cursor-pointer"
                  >
                    <Plus className="w-3.5 h-3.5" />
                    <span>Добавить расход</span>
                  </button>
                </div>

                <div className="h-64 sm:h-72 w-full min-w-0 bg-slate-50/60 border border-slate-100 rounded-2xl p-2 sm:p-3">
                  <ResponsiveContainer width="100%" height="100%">
                    <ComposedChart
                      data={dynamicsList}
                      margin={{ top: 10, right: 12, left: 0, bottom: 0 }}
                    >
                      <CartesianGrid strokeDasharray="3 3" stroke="#e2e8f0" vertical={false} />
                      <XAxis
                        dataKey="day"
                        tick={{ fontSize: 11, fill: '#64748b' }}
                        axisLine={false}
                        tickLine={false}
                      />
                      <YAxis
                        tick={{ fontSize: 11, fill: '#64748b' }}
                        axisLine={false}
                        tickLine={false}
                        width={56}
                      />
                      <ReferenceLine y={0} stroke="#94a3b8" strokeDasharray="4 4" />
                      <Tooltip
                        formatter={(value: any, name: any) => [
                          `${Number(value).toLocaleString('ru-RU', {
                            minimumFractionDigits: 2,
                            maximumFractionDigits: 2,
                          })} BYN`,
                          name,
                        ]}
                        contentStyle={{
                          borderRadius: '12px',
                          fontSize: '12px',
                          border: '1px solid #e2e8f0',
                          boxShadow: '0 4px 12px rgba(0,0,0,0.06)',
                        }}
                      />
                      <Legend wrapperStyle={{ fontSize: '11px', paddingTop: '8px' }} />
                      <Bar
                        dataKey="revenue"
                        name="Выручка"
                        fill="#0284c7"
                        radius={[4, 4, 0, 0]}
                        barSize={18}
                      />
                      <Bar
                        dataKey="expenses"
                        name="Расходы"
                        fill="#f43f5e"
                        radius={[4, 4, 0, 0]}
                        barSize={18}
                      />
                      <Line
                        type="monotone"
                        dataKey="balance"
                        name="Чистый баланс (+/-)"
                        stroke="#10b981"
                        strokeWidth={2.5}
                        dot={{ r: 4, fill: '#10b981', strokeWidth: 2, stroke: '#fff' }}
                        activeDot={{ r: 6 }}
                      />
                    </ComposedChart>
                  </ResponsiveContainer>
                </div>
              </div>

              {/* Правая часть (4 колонки): Структура трат ПолесГУ */}
              <div className="lg:col-span-4 min-w-0 bg-slate-50/70 rounded-2xl border border-slate-200/70 p-4 flex flex-col justify-between">
                <div>
                  <div className="flex items-center justify-between gap-2">
                    <span className="text-xs font-semibold text-slate-500">
                      Расходы комплекса ПолесГУ
                    </span>
                    <button
                      onClick={() => setFinanceTab('expenses')}
                      className="text-[11px] font-semibold text-sky-600 hover:text-sky-700 cursor-pointer"
                    >
                      Все статьи →
                    </button>
                  </div>

                  <div className="mt-1 flex items-baseline gap-2">
                    <span className="text-2xl font-extrabold text-slate-800">
                      {totalExp.toLocaleString('ru-RU', {
                        minimumFractionDigits: 2,
                        maximumFractionDigits: 2,
                      })}{' '}
                      BYN
                    </span>
                  </div>

                  <div className="flex items-center justify-center my-3">
                    <PieChart width={120} height={120}>
                      <Pie
                        data={expenseList}
                        cx={55}
                        cy={55}
                        innerRadius={32}
                        outerRadius={54}
                        dataKey="value"
                        stroke="none"
                      >
                        {expenseList.map((_, idx) => (
                          <Cell
                            key={`exp-${idx}`}
                            fill={EXPENSE_COLORS[idx % EXPENSE_COLORS.length]}
                          />
                        ))}
                      </Pie>
                    </PieChart>
                  </div>

                  <div className="space-y-2.5 text-xs">
                    {expenseList.map((item, idx) => (
                      <div key={`${item.name}-${idx}`}>
                        <div className="flex items-center justify-between gap-2 mb-1">
                          <div className="flex items-center gap-2 truncate">
                            <span
                              className="w-2.5 h-2.5 rounded-full shrink-0"
                              style={{
                                backgroundColor: EXPENSE_COLORS[idx % EXPENSE_COLORS.length],
                              }}
                            />
                            <span className="text-slate-700 font-medium truncate text-[11px]">
                              {item.name}
                            </span>
                          </div>
                          <span className="font-bold text-slate-800 shrink-0 text-[11px]">
                            {item.amount.toLocaleString('ru-RU', {
                              minimumFractionDigits: 2,
                            })}{' '}
                            BYN ({item.value}%)
                          </span>
                        </div>
                        <div className="w-full bg-slate-200/80 rounded-full h-1.5 overflow-hidden">
                          <div
                            className="h-1.5 rounded-full transition-all duration-500"
                            style={{
                              width: `${Math.max(item.value, 5)}%`,
                              backgroundColor: EXPENSE_COLORS[idx % EXPENSE_COLORS.length],
                            }}
                          />
                        </div>
                      </div>
                    ))}
                  </div>
                </div>

                {/* Итог рентабельности */}
                <div
                  className={`mt-4 pt-3 border-t border-slate-200/80 flex items-center justify-between text-xs font-bold ${
                    isProfit ? 'text-emerald-700' : 'text-rose-700'
                  }`}
                >
                  <span>Итоговый финансовый результат:</span>
                  <span>
                    {isProfit ? '+' : ''}
                    {netBal.toLocaleString('ru-RU', {
                      minimumFractionDigits: 2,
                      maximumFractionDigits: 2,
                    })}{' '}
                    BYN
                  </span>
                </div>
              </div>
            </div>
          ) : (
            /* ВКЛАДКА 2: Детальный журнал расходов ПолесГУ */
            <div className="p-4 sm:p-5 space-y-4">
              <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
                <div className="flex items-center gap-1.5 bg-slate-100 p-1 rounded-xl text-[11px] font-semibold overflow-x-auto max-w-full">
                  {EXPENSE_FILTER_TABS.map((cat) => (
                    <button
                      key={cat}
                      onClick={() => setExpenseCategoryFilter(cat)}
                      className={`px-3 py-1.5 rounded-lg transition-all cursor-pointer whitespace-nowrap active:scale-95 ${
                        expenseCategoryFilter === cat
                          ? 'bg-white text-slate-800 shadow-xs font-bold'
                          : 'text-slate-500 hover:text-slate-900'
                      }`}
                    >
                      {cat}
                    </button>
                  ))}
                </div>

                <button
                  onClick={() => setIsAddExpenseModalOpen(true)}
                  className="px-4 py-2 rounded-xl bg-rose-600 hover:bg-rose-700 text-white text-xs font-semibold flex items-center justify-center gap-1.5 shadow-xs transition active:scale-95 cursor-pointer shrink-0"
                >
                  <Plus className="w-4 h-4" />
                  <span>Добавить статью расхода</span>
                </button>
              </div>

              {/* Мобильные карточки расходов */}
              <div className="block md:hidden divide-y divide-slate-100 border border-slate-200 rounded-xl overflow-hidden">
                {filteredExpenses.length === 0 ? (
                  <div className="py-8 text-center text-xs text-slate-400">
                    В выбранной категории нет расходов
                  </div>
                ) : (
                  filteredExpenses.map((exp) => (
                    <div key={exp.id} className="p-3.5 space-y-1.5 bg-white">
                      <div className="flex items-start justify-between gap-2">
                        <span className="font-bold text-slate-800 text-xs leading-snug">
                          {exp.title}
                        </span>
                        <span className="font-extrabold text-rose-600 text-xs shrink-0">
                          -{exp.amount.toFixed(2)} BYN
                        </span>
                      </div>
                      <div className="flex flex-wrap items-center gap-1.5 text-[10px]">
                        <span className="px-2 py-0.5 rounded-md bg-rose-50 text-rose-700 font-semibold">
                          {exp.category}
                        </span>
                        <span className="px-2 py-0.5 rounded-md bg-slate-100 text-slate-600">
                          {exp.poolZone}
                        </span>
                      </div>
                      <div className="flex items-center justify-between text-[10px] text-slate-400 pt-1">
                        <span>{exp.vendor || 'ПолесГУ'}</span>
                        <button
                          onClick={() => handleDeleteExpense(exp)}
                          className="text-rose-500 hover:text-rose-700 font-semibold flex items-center gap-1 cursor-pointer"
                        >
                          <Trash2 className="w-3 h-3" />
                          Удалить
                        </button>
                      </div>
                    </div>
                  ))
                )}
              </div>

              {/* Десктопная таблица расходов */}
              <div className="hidden md:block overflow-x-auto border border-slate-200 rounded-xl">
                <table className="w-full text-left border-collapse text-xs">
                  <thead>
                    <tr className="border-b border-slate-100 bg-slate-50 text-slate-500 font-semibold">
                      <th className="py-3 px-4">Дата</th>
                      <th className="py-3 px-4">Статья расхода</th>
                      <th className="py-3 px-4">Категория</th>
                      <th className="py-3 px-4">Объект / Чаша</th>
                      <th className="py-3 px-4">Контрагент</th>
                      <th className="py-3 px-4 text-right">Сумма (BYN)</th>
                      <th className="py-3 px-4 text-right">Действие</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-slate-100 text-slate-600">
                    {filteredExpenses.length === 0 ? (
                      <tr>
                        <td colSpan={7} className="py-8 text-center text-slate-400">
                          В выбранной категории нет расходов
                        </td>
                      </tr>
                    ) : (
                      filteredExpenses.map((exp) => (
                        <tr key={exp.id} className="hover:bg-slate-50/80 transition">
                          <td className="py-3 px-4 whitespace-nowrap text-slate-500">
                            {new Date(exp.expenseDate).toLocaleDateString('ru-RU')}
                          </td>
                          <td className="py-3 px-4 font-semibold text-slate-800 max-w-xs">
                            <div>{exp.title}</div>
                            {exp.description && (
                              <p className="text-[10px] font-normal text-slate-400 truncate mt-0.5">
                                {exp.description}
                              </p>
                            )}
                          </td>
                          <td className="py-3 px-4 whitespace-nowrap">
                            <span className="px-2 py-0.5 rounded-md bg-rose-50 text-rose-700 font-semibold text-[11px]">
                              {exp.category}
                            </span>
                          </td>
                          <td className="py-3 px-4 whitespace-nowrap text-[11px]">
                            {exp.poolZone}
                          </td>
                          <td className="py-3 px-4 text-[11px] text-slate-500">
                            {exp.vendor || '—'}
                          </td>
                          <td className="py-3 px-4 text-right font-extrabold text-rose-600 whitespace-nowrap">
                            -{exp.amount.toLocaleString('ru-RU', { minimumFractionDigits: 2 })} BYN
                          </td>
                          <td className="py-3 px-4 text-right">
                            <button
                              onClick={() => handleDeleteExpense(exp)}
                              title="Удалить статью расхода"
                              className="p-1.5 rounded-lg text-slate-400 hover:text-rose-600 hover:bg-rose-50 transition cursor-pointer"
                            >
                              <Trash2 className="w-4 h-4" />
                            </button>
                          </td>
                        </tr>
                      ))
                    )}
                  </tbody>
                  <tfoot>
                    <tr className="border-t-2 border-slate-200 bg-slate-50 font-bold text-slate-800">
                      <td colSpan={5} className="py-3 px-4 uppercase text-[11px] text-slate-500">
                        Итого по выбранным расходам ({filteredExpenses.length} статей):
                      </td>
                      <td className="py-3 px-4 text-right text-rose-700 font-extrabold text-sm whitespace-nowrap">
                        -
                        {filteredExpenses
                          .reduce((acc, e) => acc + e.amount, 0)
                          .toLocaleString('ru-RU', { minimumFractionDigits: 2 })}{' '}
                        BYN
                      </td>
                      <td className="py-3 px-4"></td>
                    </tr>
                  </tfoot>
                </table>
              </div>
            </div>
          )}
        </div>
      </div>

      <AddClientModal
        isOpen={isAddClientModalOpen}
        onClose={() => setIsAddClientModalOpen(false)}
        onClientCreated={fetchAllFinanceData}
      />

      <AddExpenseModal
        isOpen={isAddExpenseModalOpen}
        onClose={() => setIsAddExpenseModalOpen(false)}
        onExpenseCreated={fetchAllFinanceData}
      />

      <ReportsModal
        isOpen={isReportsModalOpen}
        onClose={() => setIsReportsModalOpen(false)}
        summary={summary}
        transactions={transactions}
      />
    </>
  );
};