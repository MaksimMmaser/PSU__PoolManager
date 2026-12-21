import React, { useState } from 'react';
import {
  Search,
  Printer,
  ChevronsUpDown,
  ArrowDown,
  Download,
  CreditCard,
  Banknote,
  Receipt,
} from 'lucide-react';
import { useTransactions } from '../context/TransactionContext';
import { useToast } from '../context/ToastContext';
import type { Transaction } from '../Types';
import { ReceiptModal } from './ReceiptModal';
import { TransactionRowSkeleton, TransactionCardSkeleton, Skeleton } from './Skeleton';

const formatRuDateTime = (tx: Transaction): string => {
  if (tx.createdAt) {
    const d = new Date(tx.createdAt);
    if (!isNaN(d.getTime())) {
      return d.toLocaleString('ru-RU', {
        day: '2-digit',
        month: '2-digit',
        year: 'numeric',
        hour: '2-digit',
        minute: '2-digit',
      });
    }
  }
  return tx.dateTime || '';
};

const escapeCsvField = (value: string | number): string => {
  const str = String(value ?? '').replace(/"/g, '""');
  return `"${str}"`;
};

export const TransactionsTable: React.FC = () => {
  const { transactions, loading } = useTransactions();
  const { showToast } = useToast();
  const [activeTab, setActiveTab] = useState<'Все' | 'Сегодня' | 'Эта неделя' | 'Этот месяц'>('Все');
  const [searchTerm, setSearchTerm] = useState('');
  const [selectedTxForReceipt, setSelectedTxForReceipt] = useState<Transaction | null>(null);

  const filterByDate = (tx: Transaction) => {
    const rawDate = tx.createdAt ? new Date(tx.createdAt) : new Date(tx.dateTime);
    const txTime = rawDate.getTime();
    if (isNaN(txTime)) return true;

    const now = new Date();
    const startOfToday = new Date(now.getFullYear(), now.getMonth(), now.getDate()).getTime();
    const oneWeekAgo = now.getTime() - 7 * 24 * 60 * 60 * 1000;
    const startOfMonth = new Date(now.getFullYear(), now.getMonth(), 1).getTime();

    if (activeTab === 'Сегодня') return txTime >= startOfToday;
    if (activeTab === 'Эта неделя') return txTime >= oneWeekAgo;
    if (activeTab === 'Этот месяц') return txTime >= startOfMonth;
    return true;
  };

  const filteredTransactions = transactions
    .filter(filterByDate)
    .filter(
      (t) =>
        t.clientName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        t.serviceItem.toLowerCase().includes(searchTerm.toLowerCase()) ||
        t.id.toString().includes(searchTerm)
    );

  const totalAmountFiltered = filteredTransactions.reduce((acc, t) => acc + (t.amount || 0), 0);

  const handleExportCSV = () => {
    const dataToExport = filteredTransactions.length > 0 ? filteredTransactions : transactions;

    if (dataToExport.length === 0) {
      showToast('В базе данных пока нет операций для выгрузки', 'error');
      return;
    }

    const headers = [
      'Чек №',
      'Дата и время',
      'Клиент / Организация',
      'Услуга / Тариф',
      'Кол-во',
      'Сумма (BYN)',
      'Оплата',
      'Статус',
    ];

    const rows = dataToExport.map((t) => [
      t.id,
      escapeCsvField(formatRuDateTime(t)),
      escapeCsvField(t.clientName),
      escapeCsvField(t.serviceItem),
      t.quantity ?? 1,
      (t.amount || 0).toFixed(2).replace('.', ','), // Запятая, чтобы Excel не превращал 8.50 в дату!
      escapeCsvField(t.paymentMethod === 'Card' ? 'Карта' : 'Наличные'),
      escapeCsvField(t.status === 'Completed' ? 'Оплачено' : t.status),
    ]);

    const totalSum = dataToExport
      .reduce((acc, t) => acc + (t.amount || 0), 0)
      .toFixed(2)
      .replace('.', ',');

    const totalRow = [
      '',
      '',
      escapeCsvField('ИТОГО ПО ОТЧЁТУ:'),
      '',
      '',
      totalSum,
      '',
      '',
    ];

    // БЕЗ sep=; — иначе Excel игнорирует UTF-8 BOM и ломает кириллицу!
    const csvString = [
      headers.map(escapeCsvField).join(';'),
      ...rows.map((r) => r.join(';')),
      totalRow.join(';'),
    ].join('\r\n');

    const bom = new Uint8Array([0xef, 0xbb, 0xbf]);
    const encoded = new TextEncoder().encode(csvString);
    const blob = new Blob([bom, encoded], { type: 'text/csv;charset=utf-8;' });

    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.setAttribute(
      'download',
      `reestr_kassy_polessu_${new Date().toISOString().slice(0, 10)}.csv`
    );
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);

    showToast('Отчёт для Excel сформирован (UTF-8, числа с запятой)!', 'success');
  };

  const handlePrint = () => {
    const dataToPrint = filteredTransactions.length > 0 ? filteredTransactions : transactions;

    if (dataToPrint.length === 0) {
      showToast('Нет данных для формирования печатного отчёта', 'error');
      return;
    }

    const iframe = document.createElement('iframe');
    iframe.style.position = 'fixed';
    iframe.style.left = '-9999px';
    iframe.style.top = '0';
    iframe.style.width = '210mm';
    iframe.style.height = '297mm';
    iframe.style.border = '0';
    document.body.appendChild(iframe);

    const doc = iframe.contentWindow?.document;
    if (!doc) {
      document.body.removeChild(iframe);
      return;
    }

    doc.open();
    doc.write(`
      <!DOCTYPE html>
      <html>
        <head>
          <title>Реестр кассовых операций — Бассейн ПолесГУ</title>
          <meta charset="utf-8" />
          <style>
            @page { size: A4 portrait; margin: 15mm; }
            * { -webkit-print-color-adjust: exact !important; print-color-adjust: exact !important; }
            body { font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif; color: #1e293b; margin: 0; }
            .header { display: flex; justify-content: space-between; border-bottom: 2px solid #0284c7; padding-bottom: 12px; margin-bottom: 18px; }
            .title { font-size: 16px; font-weight: bold; color: #0f172a; margin: 0; text-transform: uppercase; }
            .subtitle { font-size: 11px; color: #64748b; margin-top: 4px; }
            .meta { text-align: right; font-size: 11px; color: #475569; }
            table { width: 100%; border-collapse: collapse; margin-top: 10px; font-size: 11px; }
            th { background-color: #f1f5f9; color: #475569; text-align: left; padding: 7px 8px; border-bottom: 1px solid #cbd5e1; font-weight: 600; }
            td { padding: 7px 8px; border-bottom: 1px solid #e2e8f0; color: #334155; }
            tr:nth-child(even) td { background-color: #f8fafc; }
            .amount { font-weight: bold; color: #0f172a; white-space: nowrap; }
            .badge { display: inline-block; padding: 2px 6px; border-radius: 4px; font-size: 10px; font-weight: 600; background: #dcfce7; color: #15803d; }
            .total-box { margin-top: 18px; display: flex; justify-content: flex-end; }
            .total-card { background: #f8fafc; border: 1px solid #e2e8f0; padding: 10px 16px; border-radius: 8px; text-align: right; }
            .total-val { font-size: 16px; font-weight: bold; color: #0284c7; }
          </style>
        </head>
        <body>
          <div class="header">
            <div>
              <h1 class="title">Бассейн ПолесГУ (УСК «Волна») • Финансовый учёт</h1>
              <p class="subtitle">г. Пинск, ул. Иркутско-Пинской дивизии, 46 • УНП 290473286</p>
            </div>
            <div class="meta">
              <p style="margin:0;">Выборка периода: <strong>${activeTab}</strong></p>
              <p style="margin:4px 0 0;">Дата печати: <strong>${new Date().toLocaleString('ru-RU')}</strong></p>
            </div>
          </div>
          <table>
            <thead>
              <tr>
                <th>Чек №</th>
                <th>Дата и время</th>
                <th>Клиент / Организация</th>
                <th>Услуга / Тариф</th>
                <th>Кол-во</th>
                <th>Сумма (BYN)</th>
                <th>Оплата</th>
                <th>Статус</th>
              </tr>
            </thead>
            <tbody>
              ${dataToPrint
                .map(
                  (t) => `
                <tr>
                  <td>#${t.id}</td>
                  <td style="white-space:nowrap;">${formatRuDateTime(t)}</td>
                  <td><strong>${t.clientName}</strong></td>
                  <td>${t.serviceItem}</td>
                  <td>${t.quantity ?? 1} шт.</td>
                  <td class="amount">${(t.amount || 0).toFixed(2)} BYN</td>
                  <td>${t.paymentMethod === 'Card' ? 'Карта' : 'Наличные'}</td>
                  <td><span class="badge">Оплачено</span></td>
                </tr>
              `
                )
                .join('')}
            </tbody>
          </table>
          <div class="total-box">
            <div class="total-card">
              <div style="font-size: 11px; color: #64748b;">Итого по отчёту (${dataToPrint.length} операций):</div>
              <div class="total-val">${dataToPrint.reduce((acc, t) => acc + (t.amount || 0), 0).toFixed(2)} BYN</div>
            </div>
          </div>
        </body>
      </html>
    `);
    doc.close();

    const win = iframe.contentWindow;
    if (!win) return;

    const cleanup = () => {
      if (iframe.parentNode) {
        iframe.parentNode.removeChild(iframe);
      }
    };

    win.onafterprint = cleanup;
    setTimeout(cleanup, 120000);

    setTimeout(() => {
      win.focus();
      win.print();
    }, 250);
  };

  return (
    <>
      <div className="bg-white rounded-2xl border border-slate-200/90 shadow-sm overflow-hidden">
        <div className="p-3.5 sm:p-5 border-b border-slate-100 flex flex-col lg:flex-row lg:items-center justify-between gap-3 sm:gap-4">
          <div>
            <h3 className="text-base sm:text-lg font-bold text-slate-800">Журнал операций</h3>
            <p className="text-[11px] sm:text-xs text-slate-400 mt-0.5 flex items-center gap-1.5">
              Показано операций:{' '}
              {loading && transactions.length === 0 ? (
                <Skeleton className="w-5 h-3 inline-block" />
              ) : (
                <strong className="text-slate-700">{filteredTransactions.length}</strong>
              )}{' '}
              на сумму{' '}
              {loading && transactions.length === 0 ? (
                <Skeleton className="w-12 h-3 inline-block" />
              ) : (
                <strong className="text-sky-600">{totalAmountFiltered.toFixed(2)} BYN</strong>
              )}
            </p>
          </div>

          <div className="flex flex-col sm:flex-row flex-wrap items-stretch sm:items-center gap-2.5 sm:gap-3">
            <div className="relative w-full sm:w-48 md:w-56">
              <Search className="w-3.5 h-3.5 text-slate-400 absolute left-3 top-1/2 -translate-y-1/2 pointer-events-none" />
              <input
                type="text"
                placeholder="Поиск по чеку, клиенту..."
                value={searchTerm}
                onChange={(e) => setSearchTerm(e.target.value)}
                className="w-full pl-8 pr-3 py-1.5 bg-slate-50 border border-slate-200 rounded-xl text-xs text-slate-700 placeholder:text-slate-400 focus:outline-none focus:border-sky-500 transition"
              />
            </div>

            <div className="flex items-center bg-slate-100 p-1 rounded-xl text-xs font-medium text-slate-600 overflow-x-auto max-w-full shrink-0">
              {(['Все', 'Сегодня', 'Эта неделя', 'Этот месяц'] as const).map((tab) => (
                <button
                  key={tab}
                  onClick={() => setActiveTab(tab)}
                  className={`px-3 py-1 rounded-lg transition-all cursor-pointer whitespace-nowrap active:scale-95 ${
                    activeTab === tab
                      ? 'bg-white text-slate-800 shadow-xs font-semibold'
                      : 'hover:text-slate-900 text-slate-500'
                  }`}
                >
                  {tab}
                </button>
              ))}
            </div>

            <div className="flex items-center gap-2 shrink-0 self-end sm:self-auto">
              <button
                onClick={handleExportCSV}
                title="Экспорт в Excel (CSV)"
                className="flex items-center gap-1.5 px-3 py-1.5 border border-slate-200 rounded-xl text-xs font-medium text-slate-600 hover:bg-slate-50 active:scale-95 transition cursor-pointer"
              >
                <Download className="w-3.5 h-3.5 text-slate-500" />
                <span>Экспорт в Excel</span>
              </button>

              <button
                onClick={handlePrint}
                title="Распечатать отчёт"
                className="p-1.5 border border-slate-200 rounded-xl text-slate-600 hover:bg-slate-50 active:scale-95 transition cursor-pointer"
              >
                <Printer className="w-4 h-4" />
              </button>
            </div>
          </div>
        </div>

        {/* Мобильный вид */}
        <div className="block md:hidden divide-y divide-slate-100">
          {loading && transactions.length === 0 ? (
            <TransactionCardSkeleton count={3} />
          ) : filteredTransactions.length === 0 ? (
            <div className="py-10 text-center text-xs text-slate-400">
              За выбранный период операций не найдено
            </div>
          ) : (
            filteredTransactions.map((tx) => (
              <div key={tx.id} className="p-3.5 space-y-2 hover:bg-slate-50/60 transition active:bg-slate-50">
                <div className="flex items-center justify-between gap-2">
                  <div className="flex items-center gap-2 truncate">
                    <span className="font-mono text-[10px] text-slate-400 font-semibold">#{tx.id}</span>
                    <span className="font-bold text-slate-800 text-sm truncate">{tx.clientName}</span>
                  </div>
                  <span className="text-sm font-extrabold text-slate-900 shrink-0">
                    {(tx.amount || 0).toFixed(2)} BYN
                  </span>
                </div>

                <div className="flex items-center justify-between gap-2 text-xs">
                  <span className="text-slate-600 truncate">
                    {tx.serviceItem}
                    {tx.quantity && tx.quantity > 1 ? ` × ${tx.quantity} шт.` : ''}
                  </span>
                  <span className="inline-flex items-center px-2 py-0.5 rounded-full text-[10px] font-semibold bg-emerald-100 text-emerald-800 shrink-0">
                    Оплачено
                  </span>
                </div>

                <div className="flex items-center justify-between text-[11px] text-slate-400 pt-1 border-t border-slate-50">
                  <span>{formatRuDateTime(tx)}</span>
                  <div className="flex items-center gap-2">
                    <span className="inline-flex items-center gap-1 font-medium text-slate-500 bg-slate-100 px-2 py-0.5 rounded-md">
                      {tx.paymentMethod === 'Card' ? (
                        <CreditCard className="w-3 h-3 text-sky-600" />
                      ) : (
                        <Banknote className="w-3 h-3 text-emerald-600" />
                      )}
                      {tx.paymentMethod === 'Card' ? 'Карта' : 'Наличные'}
                    </span>
                    <button
                      onClick={() => setSelectedTxForReceipt(tx)}
                      title="Печать кассового чека"
                      className="px-2 py-0.5 bg-sky-50 text-sky-700 hover:bg-sky-600 hover:text-white rounded-md text-[11px] font-semibold flex items-center gap-1 transition cursor-pointer"
                    >
                      <Receipt className="w-3.5 h-3.5" />
                      <span>Чек</span>
                    </button>
                  </div>
                </div>
              </div>
            ))
          )}

          <div className="p-3.5 bg-slate-50/80 border-t border-slate-200 flex items-center justify-between">
            <span className="text-xs text-slate-500 font-semibold uppercase">Итого за период:</span>
            <span className="text-sm font-extrabold text-sky-600">
              {loading && transactions.length === 0 ? (
                <Skeleton className="w-14 h-4 inline-block" />
              ) : (
                `${totalAmountFiltered.toFixed(2)} BYN`
              )}
            </span>
          </div>
        </div>

        {/* Десктопный вид */}
        <div className="hidden md:block overflow-x-auto">
          <table className="w-full text-left border-collapse text-xs">
            <thead>
              <tr className="border-b border-slate-100 bg-slate-50/70 text-slate-500 font-semibold select-none">
                <th className="py-3 px-3 sm:px-4 w-10">
                  <input type="checkbox" className="rounded border-slate-300 text-sky-600 focus:ring-0 cursor-pointer" />
                </th>
                <th className="py-3 px-3 sm:px-4">
                  <div className="flex items-center gap-1">
                    <span>Чек №</span>
                    <ChevronsUpDown className="w-3 h-3 text-slate-400" />
                  </div>
                </th>
                <th className="py-3 px-3 sm:px-4">
                  <div className="flex items-center gap-1">
                    <span>Дата и время</span>
                    <ArrowDown className="w-3 h-3 text-sky-600" />
                  </div>
                </th>
                <th className="py-3 px-3 sm:px-4">
                  <div className="flex items-center gap-1">
                    <span>Клиент</span>
                    <ChevronsUpDown className="w-3 h-3 text-slate-400" />
                  </div>
                </th>
                <th className="py-3 px-3 sm:px-4">
                  <div className="flex items-center gap-1">
                    <span>Услуга / Тариф</span>
                    <ChevronsUpDown className="w-3 h-3 text-slate-400" />
                  </div>
                </th>
                <th className="py-3 px-3 sm:px-4">
                  <div className="flex items-center gap-1">
                    <span>Сумма</span>
                    <ChevronsUpDown className="w-3 h-3 text-slate-400" />
                  </div>
                </th>
                <th className="py-3 px-3 sm:px-4">
                  <div className="flex items-center gap-1">
                    <span>Оплата</span>
                    <ChevronsUpDown className="w-3 h-3 text-slate-400" />
                  </div>
                </th>
                <th className="py-3 px-3 sm:px-4">
                  <div className="flex items-center gap-1">
                    <span>Статус</span>
                    <ChevronsUpDown className="w-3 h-3 text-slate-400" />
                  </div>
                </th>
                <th className="py-3 px-3 sm:px-4 text-right">Кассовый чек</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100 text-slate-600">
              {loading && transactions.length === 0 ? (
                <TransactionRowSkeleton rows={5} />
              ) : filteredTransactions.length === 0 ? (
                <tr>
                  <td colSpan={9} className="py-10 text-center text-slate-400">
                    За выбранный период операций не найдено
                  </td>
                </tr>
              ) : (
                filteredTransactions.map((tx) => (
                  <tr key={tx.id} className="hover:bg-slate-50/80 transition group">
                    <td className="py-3.5 px-3 sm:px-4">
                      <input type="checkbox" className="rounded border-slate-300 text-sky-600 focus:ring-0 cursor-pointer" />
                    </td>
                    <td className="py-3.5 px-3 sm:px-4 font-mono font-medium text-slate-800">#{tx.id}</td>
                    <td className="py-3.5 px-3 sm:px-4 whitespace-nowrap">{formatRuDateTime(tx)}</td>
                    <td className="py-3.5 px-3 sm:px-4 font-semibold text-slate-700">{tx.clientName}</td>
                    <td className="py-3.5 px-4">
                      <span>{tx.serviceItem}</span>
                      {tx.quantity && tx.quantity > 1 && (
                        <span className="ml-1.5 inline-block px-1.5 py-0.5 rounded bg-sky-50 text-sky-700 text-[10px] font-bold">
                          ×{tx.quantity} шт.
                        </span>
                      )}
                    </td>
                    <td className="py-3.5 px-3 sm:px-4 font-bold text-slate-800">{(tx.amount || 0).toFixed(2)} BYN</td>
                    <td className="py-3.5 px-3 sm:px-4">{tx.paymentMethod === 'Card' ? 'Карта' : 'Наличные'}</td>
                    <td className="py-3.5 px-3 sm:px-4">
                      <span className="inline-flex items-center px-2.5 py-0.5 rounded-full text-[11px] font-medium bg-emerald-100 text-emerald-800 whitespace-nowrap">
                        Оплачено
                      </span>
                    </td>
                    <td className="py-3.5 px-3 sm:px-4 text-right">
                      <button
                        onClick={() => setSelectedTxForReceipt(tx)}
                        title="Распечатать чек клиенту"
                        className="inline-flex items-center gap-1 px-2.5 py-1 rounded-lg border border-slate-200 text-slate-600 hover:text-sky-600 hover:border-sky-300 hover:bg-sky-50 transition active:scale-95 cursor-pointer font-medium"
                      >
                        <Receipt className="w-3.5 h-3.5" />
                        <span className="text-[11px]">Чек</span>
                      </button>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
            <tfoot>
              <tr className="border-t-2 border-slate-200 bg-slate-50/90 font-bold text-slate-800">
                <td className="py-3 px-3 sm:px-4"></td>
                <td colSpan={4} className="py-3 px-3 sm:px-4 text-slate-600 uppercase text-[11px] tracking-wider">
                  Итого по выбранному периоду:
                </td>
                <td className="py-3 px-3 sm:px-4 text-sky-700 font-extrabold text-sm whitespace-nowrap">
                  {loading && transactions.length === 0 ? (
                    <Skeleton className="w-16 h-4 inline-block" />
                  ) : (
                    `${totalAmountFiltered.toFixed(2)} BYN`
                  )}
                </td>
                <td colSpan={3} className="py-3 px-3 sm:px-4"></td>
              </tr>
            </tfoot>
          </table>
        </div>
      </div>

      <ReceiptModal
        isOpen={selectedTxForReceipt !== null}
        onClose={() => setSelectedTxForReceipt(null)}
        transaction={selectedTxForReceipt}
      />
    </>
  );
};