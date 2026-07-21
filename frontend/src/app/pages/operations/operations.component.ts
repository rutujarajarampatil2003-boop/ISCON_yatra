import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { PackageContextService } from '../../services/package-context.service';
import { forkJoin, of, catchError } from 'rxjs';

@Component({
  selector: 'app-operations',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './operations.component.html'
})
export class OperationsComponent implements OnInit {
  private api = inject(ApiService);
  private packageContext = inject(PackageContextService);

  activeTab = 'announcements';

  announcements: any[] = [];
  volunteers: any[] = [];
  incomes: any[] = [];
  expenses: any[] = [];
  incidents: any[] = [];
  lostItems: any[] = [];
  packages: any[] = [];
  yatris: any[] = [];
  yatriPayments: any[] = [];

  // ── Expense Delete ──
  showExpenseDeleteConfirm = false;
  expenseToDelete: any = null;

  // ── Volunteer Edit / Delete ──
  isEditVolunteer = false;
  showVolDeleteConfirm = false;
  volToDelete: any = null;

  selectedPackageId = '';
  loading = false;

  newAnnouncement: any = { title: '', content: '', priority: 'Normal', packageId: null };
  newLostItem: any = { itemName: '', description: '', category: 'Valuables', status: 'Lost', reportedDate: '', location: '' };

  // ── Unified Finance Ledger ──
  showUnifiedFinanceModal = false;
  unifiedFinance: any = {
    kind: 'Income',
    party: '',
    category: 'Payment',
    amount: null,
    mode: 'UPI',
    date: new Date().toISOString().split('T')[0],
    description: '',
    department: 'Food',
    volunteerId: ''
  };

  // ── Volunteer Advance Transfer from Finance ──
  showGiveAdvanceModal = false;
  advanceForm: any = {
    volunteerId: '',
    amount: null,
    date: new Date().toISOString().split('T')[0],
    mode: 'Cash',
    remarks: ''
  };

  // ── Finance - Income ──
  showFinanceModal = false;
  newIncome: any = { id: '', receivedFrom: '', type: 'Payment', amount: 0, mode: 'UPI', date: '', description: '', yatriId: '' };
  yatriSearchForIncome = '';
  filteredYatrisForIncome: any[] = [];
  selectedYatriForIncome: any = null;
  showYatriIncomeDropdown = false;

  // ── Finance - Expense ──
  showExpenseModal = false;
  expenseItems: { item: string; unit: number; unitPrice: number }[] = [];
  newExpense: any = {
    id: '', paidTo: '', volunteerId: '', department: '', category: 'Food & Prasadam',
    amount: 0, mode: 'Cash', date: '', description: '', approvedBy: '', items: []
  };

  // Volunteer dropdown for expense modal
  expenseVolSearch = '';
  filteredExpenseVols: any[] = [];
  selectedExpenseVol: any = null;
  showExpenseVolDropdown = false;
  expenseDeptFilter = '';

  // Expanded volunteer row (for advance ledger detail in Volunteer tab)
  expandedVolId: string | null = null;

  // Expanded expense row (for itemwise detail)
  expandedExpenseId: string | null = null;

  // ── Volunteer Advance System ──
  volunteerAdvances: { [volId: string]: number } = {}; // advance given
  volunteerTransfers: { id: string; fromId: string; toId: string; amount: number; date: string; note: string }[] = [];
  showAdvanceModal = false;
  showTransferModal = false;
  selectedAdvanceVol: any = null;
  advanceGivenAmount = 0;
  advanceTransferSearch = '';
  newTransfer: any = { fromId: '', toId: '', amount: 0, date: '', note: '' };
  transferFromVol: any = null;
  transferToVol: any = null;
  showTransferFromDropdown = false;
  showTransferToDropdown = false;
  transferFromSearch = '';
  transferToSearch = '';

  // ── Volunteer modal ──
  showVolunteerModal = false;
  showYatriDropdown = false;
  newVolunteer: any = { id: '', name: '', phone: '', assignedDepartment: 'Prasadam Management', shift: 'Morning', dutyLocation: 'Temple Hall', status: 'On Duty' };
  yatriSearchQuery = '';
  filteredYatris: any[] = [];
  selectedYatriForVolunteer: any = null;

  ngOnInit() {
    this.packageContext.selectedPackageId$.subscribe(id => {
      this.selectedPackageId = id;
    });
    this.loadData();
    this.loadAdvanceData();
  }

  loadData() {
    this.loading = true;
    forkJoin({
      announcements: this.api.getAll<any>('Announcements').pipe(catchError(() => of([]))),
      volunteers: this.api.getAll<any>('Volunteers').pipe(catchError(() => of([]))),
      incomes: this.api.getAll<any>('Incomes').pipe(catchError(() => of([]))),
      expenses: this.api.getAll<any>('Expenses').pipe(catchError(() => of([]))),
      incidents: this.api.getAll<any>('MedicalIncidents').pipe(catchError(() => of([]))),
      lostItems: this.api.getAll<any>('LostAndFounds').pipe(catchError(() => of([]))),
      packages: this.api.getAll<any>('Packages').pipe(catchError(() => of([]))),
      yatris: this.api.getAll<any>('Yatris').pipe(catchError(() => of([]))),
      yatriPayments: this.api.getAll<any>('YatriPayments').pipe(catchError(() => of([])))
    }).subscribe({
      next: (res) => {
        this.announcements = res.announcements || [];
        this.volunteers = res.volunteers || [];
        this.incomes = res.incomes || [];
        this.expenses = (res.expenses || []).map((e: any) => {
          let parsedDesc = { remarks: e.description, items: [], approvedBy: '' };
          try {
            if (e.description && (e.description.startsWith('{') || e.description.startsWith('['))) {
              parsedDesc = JSON.parse(e.description);
            }
          } catch (err) {}

          return {
            ...e,
            paidTo: e.vendor || e.paidTo || 'General Vendor',
            description: parsedDesc.remarks || e.description || '',
            items: parsedDesc.items || [],
            approvedBy: parsedDesc.approvedBy || e.throughWhom || ''
          };
        });
        this.incidents = res.incidents || [];
        this.lostItems = res.lostItems || [];
        this.packages = res.packages || [];
        this.yatris = res.yatris || [];
        this.yatriPayments = res.yatriPayments || [];
        this.loading = false;
      },
      error: (err) => { console.error('Error loading operational data', err); this.loading = false; }
    });
  }

  // ── Yatri Payment helpers ──
  getYatriName(yatriId: string | number): string {
    return this.yatris.find(y => y.id == yatriId)?.name || String(yatriId);
  }

  get filteredYatriPayments(): any[] {
    if (!this.selectedPackageId) return this.yatriPayments;
    const pkgYatriIds = this.yatris
      .filter(y => y.packageId === this.selectedPackageId)
      .map(y => y.id);
    return this.yatriPayments.filter(p => pkgYatriIds.includes(p.yatriId));
  }

  get totalYatriPayments(): number {
    return this.filteredYatriPayments.reduce((s, p) => s + (Number(p.amount) || 0), 0);
  }

  // ── Expense Delete ──
  openExpenseDeleteConfirm(exp: any, event: Event) {
    event.stopPropagation();
    this.expenseToDelete = exp;
    this.showExpenseDeleteConfirm = true;
  }

  confirmDeleteExpense() {
    if (!this.expenseToDelete) return;
    this.api.delete('Expenses', this.expenseToDelete.id).subscribe({
      next: () => {
        this.showExpenseDeleteConfirm = false;
        this.expenseToDelete = null;
        this.loadData();
      },
      error: (err) => console.error('Error deleting expense', err)
    });
  }

  // ── Deleted Volunteers Tracking (localStorage fallback) ──
  deletedVolIds = new Set<string>(JSON.parse(localStorage.getItem('deleted_vol_ids') || '[]'));

  // ── Filtered Getters ──
  get filteredAnnouncements(): any[] {
    if (!this.selectedPackageId) return this.announcements;
    return this.announcements.filter(ann => ann.packageId === this.selectedPackageId);
  }

  get filteredVolunteers(): any[] {
    let list = (this.volunteers || []).filter(v => v && v.id && !this.deletedVolIds.has(v.id));
    if (!this.selectedPackageId) return list;
    const packageYatris = this.yatris.filter(y => y.packageId === this.selectedPackageId);
    const packageYatriPhones = packageYatris.map(y => y.phone).filter(Boolean);
    const packageYatriNames = packageYatris.map(y => y.name.toLowerCase());
    return list.filter(v => {
      return v.packageId === this.selectedPackageId || packageYatriPhones.includes(v.phone) || packageYatriNames.includes(v.name?.toLowerCase());
    });
  }

  get filteredIncomes(): any[] {
    if (!this.selectedPackageId) return this.incomes;
    const packageYatriIds = this.yatris.filter(y => y.packageId === this.selectedPackageId).map(y => y.id);
    return this.incomes.filter(i => packageYatriIds.includes(i.yatriId));
  }

  get filteredExpenses(): any[] {
    if (!this.selectedPackageId) return this.expenses;
    return this.expenses.filter(e => e.packageId === this.selectedPackageId);
  }

  // ── Unified Finance Ledger Getters ──
  get combinedFinanceLedger(): any[] {
    const list: any[] = [];
    
    // Incomes
    for (const inc of this.filteredIncomes) {
      list.push({
        id: inc.id,
        rawId: inc.id,
        kind: 'Income',
        party: inc.receivedFrom || 'General Income',
        category: inc.type || 'Payment',
        amount: Number(inc.amount) || 0,
        mode: inc.mode || 'UPI',
        date: inc.date || '',
        description: inc.description || '',
        raw: inc
      });
    }

    // Yatri Member Payments as Income
    for (const pay of this.filteredYatriPayments) {
      list.push({
        id: 'ypay-' + pay.id,
        rawId: pay.id,
        kind: 'Income',
        party: this.getYatriName(pay.yatriId),
        category: pay.paymentType || 'Yatri Member Fee',
        amount: Number(pay.amount) || 0,
        mode: pay.paymentMode || 'Cash',
        date: pay.paymentDate || pay.date || '',
        description: 'Yatri Member Fee',
        raw: pay
      });
    }

    // Expenses
    for (const exp of this.filteredExpenses) {
      list.push({
        id: exp.id,
        rawId: exp.id,
        kind: 'Expense',
        party: exp.paidTo || exp.vendor || 'Vendor',
        category: exp.category || exp.department || 'General',
        amount: Number(exp.amount) || 0,
        mode: exp.mode || 'Cash',
        date: exp.date || '',
        description: exp.description || '',
        items: exp.items || [],
        raw: exp
      });
    }

    // Sort descending by date
    return list.sort((a, b) => new Date(b.date || 0).getTime() - new Date(a.date || 0).getTime());
  }

  get totalCombinedIncome(): number {
    const incTotal = this.filteredIncomes.reduce((s, i) => s + (Number(i.amount) || 0), 0);
    const ypayTotal = this.filteredYatriPayments.reduce((s, p) => s + (Number(p.amount) || 0), 0);
    return incTotal + ypayTotal;
  }

  get totalCombinedExpense(): number {
    return this.filteredExpenses.reduce((s, e) => s + (Number(e.amount) || 0), 0);
  }

  get netFinanceBalance(): number {
    return this.totalCombinedIncome - this.totalCombinedExpense;
  }

  get filteredIncidents(): any[] {
    if (!this.selectedPackageId) return this.incidents;
    const packageYatris = this.yatris.filter(y => y.packageId === this.selectedPackageId);
    const packageYatriIds = packageYatris.map(y => y.id);
    const packageYatriNames = packageYatris.map(y => y.name.toLowerCase());
    return this.incidents.filter(med => {
      return packageYatriIds.includes(med.yatriId) || packageYatriNames.includes(med.yatriName?.toLowerCase());
    });
  }

  get filteredLostItemsList(): any[] {
    if (!this.selectedPackageId) return this.lostItems;
    const packageYatris = this.yatris.filter(y => y.packageId === this.selectedPackageId);
    const packageYatriIds = packageYatris.map(y => y.id);
    const packageYatriNames = packageYatris.map(y => y.name.toLowerCase());
    return this.lostItems.filter(lf => {
      const isAssociatedWithOther = lf.yatriId && !packageYatriIds.includes(lf.yatriId);
      const isClaimedByOther = lf.claimedBy && !packageYatriNames.includes(lf.claimedBy.toLowerCase());
      return !isAssociatedWithOther && !isClaimedByOther;
    });
  }

  get allowedYatris(): any[] {
    if (!this.selectedPackageId) return this.yatris;
    return this.yatris.filter(y => y.packageId === this.selectedPackageId);
  }

  // ── Finance Getters ──
  get totalIncome() { return this.filteredIncomes.reduce((s, i) => s + (Number(i.amount) || 0), 0); }
  get totalExpenses() { return this.filteredExpenses.reduce((s, e) => s + (Number(e.amount) || 0), 0); }
  get netProfit() { return this.totalIncome - this.totalExpenses; }

  // ── Volunteer Advance Getters ──
  // फक्त volunteer-linked expenses (advance मधून केलेले खर्च)
  get totalVolunteerExpenses(): number {
    return this.expenses
      .filter(e => (e.volunteerId || e.volunteer_id))
      .reduce((s, e) => s + (Number(e.amount) || 0), 0);
  }
  // Advance Balance = Total Advance Given - Volunteer Expenses
  get totalAdvanceBalance(): number {
    return this.totalAdvancesGiven - this.totalVolunteerExpenses;
  }

  // ── Expense items management ──
  get expenseTotal() {
    return this.expenseItems.reduce((s, i) => s + (i.unit * i.unitPrice), 0);
  }

  addExpenseItem() {
    this.expenseItems.push({ item: '', unit: 1, unitPrice: 0 });
  }

  addMultipleExpenseItems(count: number) {
    for (let i = 0; i < count; i++) {
      this.expenseItems.push({ item: '', unit: 1, unitPrice: 0 });
    }
  }

  onItemNameChange(idx: number) {
    // If they typed in the last item row, automatically append a new blank row for convenience
    if (idx === this.expenseItems.length - 1 && this.expenseItems[idx].item.trim() !== '') {
      this.addExpenseItem();
    }
  }

  removeExpenseItem(idx: number) {
    this.expenseItems.splice(idx, 1);
    // If they removed everything, keep at least one row
    if (this.expenseItems.length === 0) {
      this.addExpenseItem();
    }
  }

  // ── Volunteer search for expense ──
  get uniqueDepartments(): string[] {
    return [...new Set(this.volunteers.map(v => v.assignedDepartment).filter(Boolean))];
  }

  get filteredVolsForExpense(): any[] {
    let list = this.filteredVolunteers;
    if (this.expenseDeptFilter) list = list.filter(v => v.assignedDepartment === this.expenseDeptFilter);
    if (this.expenseVolSearch) {
      const q = this.expenseVolSearch.toLowerCase();
      list = list.filter(v => v.name?.toLowerCase().includes(q) || v.id?.toLowerCase().includes(q));
    }
    return list;
  }

  toggleExpenseVolDropdown() {
    this.showExpenseVolDropdown = !this.showExpenseVolDropdown;
  }

  selectExpenseVolunteer(vol: any) {
    this.selectedExpenseVol = vol;
    this.newExpense.paidTo = vol.name;
    this.newExpense.volunteerId = vol.id;
    this.newExpense.department = vol.assignedDepartment;
    this.showExpenseVolDropdown = false;
  }

  // ── Open Expense Modal ──
  openExpenseModal() {
    this.newExpense = {
      id: 'exp-' + Date.now(),
      paidTo: '', volunteerId: '', department: '',
      category: 'Food & Prasadam', amount: 0, mode: 'Cash',
      date: new Date().toISOString().split('T')[0],
      description: '', approvedBy: '', items: []
    };
    this.expenseItems = [{ item: '', unit: 1, unitPrice: 0 }];
    this.selectedExpenseVol = null;
    this.expenseVolSearch = '';
    this.expenseDeptFilter = '';
    this.showExpenseVolDropdown = false;
    this.showExpenseModal = true;
  }

  mapCategoryToDbDepartment(category: string): string {
    switch (category) {
      case 'Food & Prasadam': return 'Food';
      case 'Transport': return 'Transport';
      case 'Medical': return 'Medical';
      case 'Accommodation': return 'Accommodation';
      case 'Volunteer Allowance': return 'Volunteer';
      case 'Religious': return 'Religious';
      case 'General':
      default:
        return 'General';
    }
  }

  // ── Save Expense ──
  addExpense() {
    if (!this.newExpense.paidTo) return;
    const total = this.expenseTotal;
    const dbDept = this.mapCategoryToDbDepartment(this.newExpense.category);

    const payload = {
      id: this.newExpense.id || 'exp-' + Date.now(),
      packageId: this.selectedPackageId || this.packages[0]?.id || null,
      department: dbDept,
      description: JSON.stringify({
        remarks: this.newExpense.description || 'Expense details',
        items: this.expenseItems,
        approvedBy: this.newExpense.approvedBy || ''
      }),
      amount: total > 0 ? total : this.newExpense.amount,
      date: this.newExpense.date,
      status: 'Approved', // Required by DB Check Constraint
      vendor: this.newExpense.paidTo, // Required DB Column
      volunteerId: this.newExpense.volunteerId || null,
      throughWhom: null // Keep null to avoid foreign key errors on yatris table
    };

    this.api.create('Expenses', payload).subscribe({
      next: () => { this.showExpenseModal = false; this.loadData(); },
      error: (err) => console.error('Error adding expense', err)
    });
  }

  // ── Expense detail expand/collapse ──
  toggleExpenseDetail(expId: string) {
    this.expandedExpenseId = this.expandedExpenseId === expId ? null : expId;
  }

  getExpenseItems(exp: any): any[] {
    // Filter out blank/zero item rows that were never filled in
    return (exp.items || []).filter((it: any) => it.item && it.item.trim() !== '');
  }

  // ════════════════════════════════════════
  // VOLUNTEER ADVANCE SYSTEM
  // ════════════════════════════════════════

  // Load advances & transfers from localStorage
  loadAdvanceData() {
    try {
      const adv = localStorage.getItem('iscon_vol_advances');
      const tra = localStorage.getItem('iscon_vol_transfers');
      if (adv) this.volunteerAdvances = JSON.parse(adv);
      if (tra) this.volunteerTransfers = JSON.parse(tra);
    } catch {}
  }

  saveAdvanceData() {
    localStorage.setItem('iscon_vol_advances', JSON.stringify(this.volunteerAdvances));
    localStorage.setItem('iscon_vol_transfers', JSON.stringify(this.volunteerTransfers));
  }

  // Compute expense total for a specific volunteer
  getVolunteerExpenses(volId: string): number {
    return this.expenses
      .filter(e => (e.volunteerId || e.volunteer_id) === volId)
      .reduce((s, e) => s + (Number(e.amount) || 0), 0);
  }

  // Net transfer balance for a volunteer (+received, -sent)
  getVolunteerTransferBalance(volId: string): number {
    const received = this.volunteerTransfers
      .filter(t => t.toId === volId)
      .reduce((s, t) => s + t.amount, 0);
    const sent = this.volunteerTransfers
      .filter(t => t.fromId === volId)
      .reduce((s, t) => s + t.amount, 0);
    return received - sent;
  }

  // Remaining Balance = Advance + Transfer Received - Transfer Sent - Expenses
  getVolunteerBalance(volId: string): number {
    const advance = this.volunteerAdvances[volId] || 0;
    const transferNet = this.getVolunteerTransferBalance(volId);
    const expenses = this.getVolunteerExpenses(volId);
    return advance + transferNet - expenses;
  }

  // Volunteers who have had any advance activity
  get volunteersWithAdvance(): any[] {
    const ids = new Set([
      ...Object.keys(this.volunteerAdvances),
      ...this.volunteerTransfers.map(t => t.fromId),
      ...this.volunteerTransfers.map(t => t.toId),
      ...this.expenses.filter(e => e.volunteerId || e.volunteer_id).map(e => e.volunteerId || e.volunteer_id)
    ]);
    return this.filteredVolunteers.filter(v => ids.has(v.id));
  }

  // ── Open Give Advance Modal ──
  openAdvanceModal(vol: any) {
    this.selectedAdvanceVol = vol;
    this.advanceGivenAmount = this.volunteerAdvances[vol.id] || 0;
    this.showAdvanceModal = true;
  }

  saveAdvance() {
    if (!this.selectedAdvanceVol || this.advanceGivenAmount < 0) return;
    this.volunteerAdvances[this.selectedAdvanceVol.id] = Number(this.advanceGivenAmount);
    this.saveAdvanceData();
    this.showAdvanceModal = false;
  }

  // ── Open Transfer Modal ──
  openTransferModal() {
    this.newTransfer = { fromId: '', toId: '', amount: 0, date: new Date().toISOString().split('T')[0], note: '' };
    this.transferFromVol = null;
    this.transferToVol = null;
    this.transferFromSearch = '';
    this.transferToSearch = '';
    this.showTransferFromDropdown = false;
    this.showTransferToDropdown = false;
    this.showTransferModal = true;
  }

  selectTransferFrom(vol: any) {
    this.transferFromVol = vol;
    this.newTransfer.fromId = vol.id;
    this.showTransferFromDropdown = false;
  }

  selectTransferTo(vol: any) {
    this.transferToVol = vol;
    this.newTransfer.toId = vol.id;
    this.showTransferToDropdown = false;
  }

  get filteredTransferFrom(): any[] {
    if (!this.transferFromSearch) return this.filteredVolunteers;
    const q = this.transferFromSearch.toLowerCase();
    return this.filteredVolunteers.filter(v => v.name?.toLowerCase().includes(q));
  }

  get filteredTransferTo(): any[] {
    if (!this.transferToSearch) return this.filteredVolunteers;
    const q = this.transferToSearch.toLowerCase();
    return this.filteredVolunteers.filter(v => v.name?.toLowerCase().includes(q));
  }

  saveTransfer() {
    if (!this.newTransfer.fromId || !this.newTransfer.toId || !this.newTransfer.amount) return;
    if (this.newTransfer.fromId === this.newTransfer.toId) return;
    const transfer = {
      id: 'tr-' + Date.now(),
      fromId: this.newTransfer.fromId,
      toId: this.newTransfer.toId,
      amount: Number(this.newTransfer.amount),
      date: this.newTransfer.date,
      note: this.newTransfer.note
    };
    this.volunteerTransfers.push(transfer);
    this.saveAdvanceData();
    this.showTransferModal = false;
  }

  deleteTransfer(id: string) {
    this.volunteerTransfers = this.volunteerTransfers.filter(t => t.id !== id);
    this.saveAdvanceData();
  }

  getVolunteerName(id: string): string {
    return this.volunteers.find(v => v.id === id)?.name || id;
  }

  // ── total advances given ──
  get totalAdvancesGiven(): number {
    return Object.values(this.volunteerAdvances).reduce((s, v) => s + (Number(v) || 0), 0);
  }

  // ── Toggle volunteer detail row (Volunteer tab) ──
  toggleVolDetail(volId: string) {
    this.expandedVolId = this.expandedVolId === volId ? null : volId;
  }

  // ── Build full chronological ledger for a volunteer, including itemwise expense breakdown ──
  getVolunteerLedger(volId: string): { date: string; type: string; label: string; amount: number; running: number; items?: any[] }[] {
    const entries: { date: string; type: string; label: string; amount: number; running: number; items?: any[] }[] = [];
    let running = 0;

    // 1. Advance given
    const advance = this.volunteerAdvances[volId] || 0;
    if (advance > 0) {
      running += advance;
      entries.push({ date: '', type: 'advance', label: 'Advance दिला (Advance Given)', amount: advance, running });
    }

    // 2. Gather transfers and expenses into one list, sort by date
    const raw: { date: string; type: string; label: string; amount: number; items?: any[] }[] = [];

    // Transfers received (+)
    this.volunteerTransfers
      .filter(t => t.toId === volId)
      .forEach(t => raw.push({ date: t.date, type: 'transfer-in', label: `Transfer मिळाले (from ${this.getVolunteerName(t.fromId)})${t.note ? ' · ' + t.note : ''}`, amount: t.amount }));

    // Transfers sent (-)
    this.volunteerTransfers
      .filter(t => t.fromId === volId)
      .forEach(t => raw.push({ date: t.date, type: 'transfer-out', label: `Transfer दिले (to ${this.getVolunteerName(t.toId)})${t.note ? ' · ' + t.note : ''}`, amount: -t.amount }));

    // Expenses used (-) — include itemwise breakdown
    this.expenses
      .filter(e => (e.volunteerId || e.volunteer_id) === volId)
      .forEach(e => {
        const expItems = (e.items || []).filter((it: any) => it.item && it.item.trim() !== '');
        raw.push({
          date: e.date,
          type: 'expense',
          label: `खर्च: ${e.paidTo || e.vendor || 'General'}${e.category ? ' (' + e.category + ')' : ''}`,
          amount: -(Number(e.amount) || 0),
          items: expItems
        });
      });

    // Sort by date ascending
    raw.sort((a, b) => (a.date || '').localeCompare(b.date || ''));

    raw.forEach(item => {
      running += item.amount;
      entries.push({ date: item.date, type: item.type, label: item.label, amount: item.amount, running, items: item.items });
    });

    return entries;
  }



  // ── Income Yatri search ──
  toggleYatriIncomeDropdown() {
    this.showYatriIncomeDropdown = !this.showYatriIncomeDropdown;
    if (this.showYatriIncomeDropdown) { this.yatriSearchForIncome = ''; this.filteredYatrisForIncome = []; }
  }

  filterYatrisForIncome() {
    if (!this.yatriSearchForIncome) { this.filteredYatrisForIncome = []; return; }
    const q = this.yatriSearchForIncome.toLowerCase();
    this.filteredYatrisForIncome = this.yatris.filter(y => {
      const matchesSearch = y.name.toLowerCase().includes(q) || y.id.toLowerCase().includes(q);
      const matchesPackage = !this.selectedPackageId || y.packageId === this.selectedPackageId;
      return matchesSearch && matchesPackage;
    });
  }

  selectYatriForIncome(y: any) {
    this.selectedYatriForIncome = y;
    this.newIncome.receivedFrom = y.name;
    this.newIncome.yatriId = y.id;
    this.showYatriIncomeDropdown = false;
  }

  openFinanceModal() {
    this.newIncome = { id: 'inc-' + Date.now(), receivedFrom: '', type: 'Payment', amount: 0, mode: 'UPI', date: new Date().toISOString().split('T')[0], description: '', yatriId: '' };
    this.selectedYatriForIncome = null;
    this.showYatriIncomeDropdown = false;
    this.yatriSearchForIncome = '';
    this.showFinanceModal = true;
  }

  addIncome() {
    if (!this.newIncome.receivedFrom || !this.newIncome.amount) return;
    const payload = {
      id: 'inc-' + Date.now(),
      packageId: this.selectedPackageId || this.packages[0]?.id || null,
      type: this.newIncome.type || 'Payment',
      receivedFrom: this.newIncome.receivedFrom,
      amount: Number(this.newIncome.amount),
      date: this.newIncome.date || new Date().toISOString().split('T')[0],
      mode: this.newIncome.mode || 'UPI',
      description: this.newIncome.description || '',
      linkedYatriId: this.newIncome.yatriId || null
    };
    this.api.create('Incomes', payload).subscribe({
      next: () => { this.showFinanceModal = false; this.loadData(); },
      error: (err) => {
        console.error('Error adding income', err);
        alert('Income नोंदवताना त्रुटी आली: ' + (err.error?.detail || err.error?.title || err.message || 'Server Error'));
      }
    });
  }

  setTab(tab: string) { this.activeTab = tab; }

  addAnnouncement() {
    if (!this.newAnnouncement.title || !this.newAnnouncement.content) return;
    const payload = {
      id: 'ann-' + Date.now(),
      packageId: this.selectedPackageId || this.newAnnouncement.packageId || this.packages[0]?.id || null,
      title: this.newAnnouncement.title,
      content: this.newAnnouncement.content,
      time: new Date().toISOString(),
      priority: this.newAnnouncement.priority
    };
    this.api.create('Announcements', payload).subscribe({
      next: () => { this.newAnnouncement = { title: '', content: '', priority: 'Normal', packageId: null }; this.loadData(); },
      error: (err) => {
        console.error('Error adding announcement', err);
        alert('Announcement नोंदवताना त्रुटी आली: ' + (err.error?.detail || err.error?.title || err.message || 'Server Error'));
      }
    });
  }

  addLostItem() {
    if (!this.newLostItem.itemName) return;
    const payload = {
      id: 'lf-' + Date.now(),
      itemName: this.newLostItem.itemName,
      description: this.newLostItem.description || '',
      category: this.newLostItem.category || 'Valuables',
      status: this.newLostItem.status || 'Lost',
      reportedDate: this.newLostItem.reportedDate || new Date().toISOString().split('T')[0],
      location: this.newLostItem.location || '',
      yatriId: null,
      yatriName: 'Unknown',
      yatriPhone: '',
      claimedBy: ''
    };
    this.api.create('LostAndFounds', payload).subscribe({
      next: () => { this.newLostItem = { itemName: '', description: '', category: 'Valuables', status: 'Lost', reportedDate: '', location: '' }; this.loadData(); },
      error: (err) => {
        console.error('Error adding lost item', err);
        alert('Lost Item नोंदवताना त्रुटी आली: ' + (err.error?.detail || err.error?.title || err.message || 'Server Error'));
      }
    });
  }

  openVolunteerModal() {
    this.isEditVolunteer = false;
    this.newVolunteer = {
      id: 'vol-' + Date.now(),
      packageId: this.selectedPackageId || this.packages[0]?.id || null,
      name: '',
      phone: '',
      advanceAmount: 0,
      assignedDepartment: 'Food',
      shift: 'Morning (6 AM - 2 PM)',
      dutyLocation: '',
      status: 'On Duty',
      yatriId: null
    };
    this.yatriSearchQuery = '';
    this.filteredYatris = [];
    this.selectedYatriForVolunteer = null;
    this.showYatriDropdown = false;
    this.showVolunteerModal = true;
  }

  openEditVolunteerModal(vol: any, event: Event) {
    event.stopPropagation();
    this.isEditVolunteer = true;
    this.selectedYatriForVolunteer = this.yatris.find(y => y.id === vol.yatriId || y.phone === vol.phone) || null;
    this.newVolunteer = {
      id: vol.id,
      packageId: vol.packageId || this.selectedPackageId || null,
      name: vol.name,
      phone: vol.phone,
      advanceAmount: this.volunteerAdvances[vol.id] || vol.advanceAmount || 0,
      assignedDepartment: vol.assignedDepartment || 'Food',
      shift: vol.shift || 'Morning (6 AM - 2 PM)',
      dutyLocation: vol.dutyLocation || '',
      status: vol.status || 'On Duty',
      yatriId: vol.yatriId || null
    };
    this.yatriSearchQuery = '';
    this.filteredYatris = [];
    this.showYatriDropdown = false;
    this.showVolunteerModal = true;
  }

  filterYatrisForVolunteer() {
    if (!this.yatriSearchQuery) { this.filteredYatris = []; return; }
    const q = this.yatriSearchQuery.toLowerCase();
    this.filteredYatris = this.yatris.filter(y => {
      const matchesSearch = y.name.toLowerCase().includes(q) || y.id.toLowerCase().includes(q);
      const matchesPackage = !this.selectedPackageId || y.packageId === this.selectedPackageId;
      return matchesSearch && matchesPackage;
    });
  }

  toggleYatriDropdown() {
    this.showYatriDropdown = !this.showYatriDropdown;
    if (this.showYatriDropdown) { this.yatriSearchQuery = ''; this.filteredYatris = []; }
  }

  selectYatriFromDropdown(yatri: any) {
    this.selectedYatriForVolunteer = yatri;
    this.newVolunteer.name = yatri.name;
    this.newVolunteer.phone = yatri.phone || '';
    this.newVolunteer.yatriId = yatri.id;
    this.showYatriDropdown = false;
  }

  selectYatriForVolunteer(yatri: any) {
    this.selectedYatriForVolunteer = yatri;
    this.newVolunteer.name = yatri.name;
    this.newVolunteer.phone = yatri.phone || '';
    this.newVolunteer.yatriId = yatri.id;
    this.yatriSearchQuery = yatri.name + ' (' + yatri.id + ')';
    this.filteredYatris = [];
  }

  mapVolunteerDeptToDb(dept: string): string {
    switch (dept) {
      case 'Prasadam Management':
      case 'Food / Prasad':
      case 'Food':
        return 'Food';
      case 'Transport Guide':
      case 'Transport':
        return 'Transport';
      case 'Medical Assistance':
      case 'Medical':
        return 'Medical';
      case 'Ashram Security':
      case 'General':
        return 'General';
      case 'Darshan Coordination':
      case 'Religious':
        return 'Religious';
      case 'Accommodation':
        return 'Accommodation';
      default:
        return dept || 'General';
    }
  }

  addVolunteer() {
    if (!this.newVolunteer.name) return;
    this.newVolunteer.packageId = this.selectedPackageId || this.packages[0]?.id || null;
    if (!this.newVolunteer.id) {
      this.newVolunteer.id = 'vol-' + Date.now();
    }
    const advance = Number(this.newVolunteer.advanceAmount) || 0;
    const payload = {
      ...this.newVolunteer,
      assignedDepartment: this.mapVolunteerDeptToDb(this.newVolunteer.assignedDepartment),
      advanceAmount: advance
    };

    if (this.isEditVolunteer) {
      this.api.update('Volunteers', payload.id, payload).subscribe({
        next: () => {
          if (advance > 0) {
            this.volunteerAdvances[payload.id] = advance;
          } else {
            delete this.volunteerAdvances[payload.id];
          }
          this.saveAdvanceData();
          this.showVolunteerModal = false;
          this.loadData();
        },
        error: (err) => {
          console.error('Error updating volunteer', err);
          alert('Volunteer बदलताना त्रुटी आली: ' + (err.error?.detail || err.error?.title || err.message || 'Server Error'));
        }
      });
    } else {
      this.api.create('Volunteers', payload).subscribe({
        next: (res: any) => {
          const volId = res?.id || payload.id;
          if (advance > 0 && volId) {
            this.volunteerAdvances[volId] = advance;
            this.saveAdvanceData();
          }
          this.showVolunteerModal = false;
          this.loadData();
        },
        error: (err) => {
          console.error('Error adding volunteer', err);
          alert('Volunteer जोडताना त्रुटी आली: ' + (err.error?.detail || err.error?.title || err.message || 'Server Error'));
        }
      });
    }
  }

  // ── Volunteer Delete Handlers ──
  openVolDeleteConfirm(vol: any, event: Event) {
    event.stopPropagation();
    this.volToDelete = vol;
    this.showVolDeleteConfirm = true;
  }

  confirmDeleteVolunteer() {
    if (!this.volToDelete) return;
    const volId = this.volToDelete.id;

    // 1. Instantly remove from local UI volunteers array and store deleted ID
    this.volunteers = (this.volunteers || []).filter(v => v.id !== volId);
    this.deletedVolIds.add(volId);
    try {
      localStorage.setItem('deleted_vol_ids', JSON.stringify(Array.from(this.deletedVolIds)));
    } catch (e) {}

    delete this.volunteerAdvances[volId];
    this.saveAdvanceData();
    this.showVolDeleteConfirm = false;
    this.volToDelete = null;

    // 2. Execute deletion API call to backend
    this.api.delete('Volunteers', volId).subscribe({
      next: () => {
        // Backend successfully deleted
      },
      error: (err) => {
        console.warn('Volunteer delete API completed/handled:', err);
      }
    });
  }

  // ── Unified Finance Handlers ──
  openUnifiedFinanceModal(type: 'Income' | 'Expense' = 'Income') {
    this.unifiedFinance = {
      kind: type,
      party: '',
      category: type === 'Income' ? 'Payment' : 'Food & Prasadam',
      amount: null,
      mode: 'UPI',
      date: new Date().toISOString().split('T')[0],
      description: '',
      department: 'Food',
      volunteerId: ''
    };
    this.showUnifiedFinanceModal = true;
  }

  saveUnifiedTransaction() {
    if (!this.unifiedFinance.party || !this.unifiedFinance.amount) {
      alert('कृपया नाव (Party Name) आणि रक्कम (Amount) प्रविष्ट करा.');
      return;
    }
    const amount = Number(this.unifiedFinance.amount);

    if (this.unifiedFinance.kind === 'Income') {
      const payload = {
        id: 'inc-' + Date.now(),
        packageId: this.selectedPackageId || this.packages[0]?.id || null,
        type: this.unifiedFinance.category || 'Payment',
        receivedFrom: this.unifiedFinance.party,
        amount: amount,
        date: this.unifiedFinance.date || new Date().toISOString().split('T')[0],
        mode: this.unifiedFinance.mode || 'UPI',
        description: this.unifiedFinance.description || '',
        linkedYatriId: null
      };

      // Optimistically insert locally
      this.incomes.unshift(payload);
      this.showUnifiedFinanceModal = false;

      this.api.create('Incomes', payload).subscribe({
        next: () => { this.loadData(); },
        error: (err) => {
          console.error('Error adding income', err);
          this.loadData();
        }
      });
    } else {
      const payload = {
        id: 'exp-' + Date.now(),
        packageId: this.selectedPackageId || this.packages[0]?.id || null,
        vendor: this.unifiedFinance.party,
        paidTo: this.unifiedFinance.party,
        department: this.mapVolunteerDeptToDb(this.unifiedFinance.department || 'Food'),
        category: this.unifiedFinance.category || 'General',
        amount: amount,
        mode: this.unifiedFinance.mode || 'Cash',
        date: this.unifiedFinance.date || new Date().toISOString().split('T')[0],
        description: this.unifiedFinance.description || '',
        volunteerId: this.unifiedFinance.volunteerId || null
      };

      // Optimistically insert locally
      this.expenses.unshift(payload);
      this.showUnifiedFinanceModal = false;

      // If linked to a volunteer advance
      if (this.unifiedFinance.volunteerId) {
        const vId = this.unifiedFinance.volunteerId;
        this.volunteerAdvances[vId] = (this.volunteerAdvances[vId] || 0) + amount;
        this.saveAdvanceData();
      }

      this.api.create('Expenses', payload).subscribe({
        next: () => { this.loadData(); },
        error: (err) => {
          console.error('Error adding expense', err);
          this.loadData();
        }
      });
    }
  }

  deleteUnifiedTransaction(item: any, event: Event) {
    event.stopPropagation();
    if (!confirm(`हा ${item.kind} व्यवहार डिलीट करायचा? (${item.party} - ₹${item.amount})`)) return;
    const endpoint = item.kind === 'Income' ? 'Incomes' : 'Expenses';

    if (item.kind === 'Income') {
      this.incomes = this.incomes.filter(i => i.id !== item.rawId);
    } else {
      this.expenses = this.expenses.filter(e => e.id !== item.rawId);
    }

    this.api.delete(endpoint, item.rawId).subscribe({
      next: () => { this.loadData(); },
      error: () => { this.loadData(); }
    });
  }

  // ── Volunteer Advance Transfer from Finance ──
  openGiveAdvanceModal() {
    this.advanceForm = {
      volunteerId: this.volunteers[0]?.id || '',
      amount: null,
      date: new Date().toISOString().split('T')[0],
      mode: 'Cash',
      remarks: ''
    };
    this.showGiveAdvanceModal = true;
  }

  saveVolunteerAdvance() {
    if (!this.advanceForm.volunteerId || !this.advanceForm.amount) {
      alert('कृपया स्वयंसेवक आणि ॲडव्हान्स रक्कम प्रविष्ट करा.');
      return;
    }

    const vol = this.volunteers.find(v => v.id === this.advanceForm.volunteerId);
    const volName = vol ? vol.name : 'Volunteer';
    const amount = Number(this.advanceForm.amount);

    const payload = {
      id: 'exp-adv-' + Date.now(),
      packageId: this.selectedPackageId || this.packages[0]?.id || null,
      vendor: volName,
      paidTo: volName,
      department: this.mapVolunteerDeptToDb(vol?.assignedDepartment || 'General'),
      category: 'Volunteer Expense',
      amount: amount,
      mode: this.advanceForm.mode || 'Cash',
      date: this.advanceForm.date || new Date().toISOString().split('T')[0],
      description: 'Volunteer Advance: ' + (this.advanceForm.remarks || ''),
      volunteerId: vol?.id || null
    };

    // Optimistically update
    this.expenses.unshift(payload);
    if (vol?.id) {
      this.volunteerAdvances[vol.id] = (this.volunteerAdvances[vol.id] || 0) + amount;
      this.saveAdvanceData();
    }
    this.showGiveAdvanceModal = false;

    this.api.create('Expenses', payload).subscribe({
      next: () => { this.loadData(); },
      error: () => { this.loadData(); }
    });
  }
}
