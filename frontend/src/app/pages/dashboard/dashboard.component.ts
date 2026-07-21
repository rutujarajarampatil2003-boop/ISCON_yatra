import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../services/api.service';
import { PackageContextService } from '../../services/package-context.service';
import { forkJoin } from 'rxjs';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.component.html'
})
export class DashboardComponent implements OnInit {
  private api = inject(ApiService);
  private packageContext = inject(PackageContextService);

  // Statistics
  stats = {
    totalYatris: 0,
    totalPackages: 0,
    totalHotels: 0,
    totalVehicles: 0,
    totalIncome: 0,
    totalExpense: 0,
    netProfit: 0
  };

  recentAnnouncements: any[] = [];
  recentIncidents: any[] = [];
  recentPayments: any[] = [];
  loading = true;

  selectedPackageId = '';
  allData: any = null;

  ngOnInit() {
    this.packageContext.selectedPackageId$.subscribe(id => {
      this.selectedPackageId = id;
      if (this.allData) {
        this.updateStats();
      }
    });
    this.loadDashboardData();
  }

  loadDashboardData() {
    this.loading = true;
    forkJoin({
      yatris: this.api.getAll<any>('Yatris'),
      packages: this.api.getAll<any>('Packages'),
      hotels: this.api.getAll<any>('Hotels'),
      vehicles: this.api.getAll<any>('Vehicles'),
      incomes: this.api.getAll<any>('Incomes'),
      expenses: this.api.getAll<any>('Expenses'),
      announcements: this.api.getAll<any>('Announcements'),
      incidents: this.api.getAll<any>('MedicalIncidents'),
      payments: this.api.getAll<any>('YatriPayments'),
      yatriBeds: this.api.getAll<any>('YatriBeds'),
      allocations: this.api.getAll<any>('RoomAllocations'),
      rooms: this.api.getAll<any>('Rooms'),
      seats: this.api.getAll<any>('YatriSeats'),
      trips: this.api.getAll<any>('VehicleTrips')
    }).subscribe({
      next: (res) => {
        this.allData = res;
        this.updateStats();
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading dashboard data', err);
        this.loading = false;
      }
    });
  }

  updateStats() {
    if (!this.allData) return;

    const res = this.allData;
    const selectedPackageId = this.selectedPackageId;

    if (!selectedPackageId) {
      // Counts
      this.stats.totalYatris = res.yatris.length;
      this.stats.totalPackages = res.packages.length;
      this.stats.totalHotels = res.hotels.length;
      this.stats.totalVehicles = res.vehicles.length;

      // Financials
      this.stats.totalIncome = res.incomes.reduce((acc: number, curr: any) => acc + (curr.amount || 0), 0);
      this.stats.totalExpense = res.expenses.reduce((acc: number, curr: any) => acc + (curr.amount || 0), 0);
      this.stats.netProfit = this.stats.totalIncome - this.stats.totalExpense;

      // Recent items
      this.recentAnnouncements = res.announcements.slice(0, 3);
      this.recentIncidents = res.incidents.slice(0, 3);
      this.recentPayments = res.payments.slice(0, 3);
    } else {
      // Filter data by selectedPackageId
      const packageYatris = res.yatris.filter((y: any) => y.packageId === selectedPackageId);
      const yatriIds = packageYatris.map((y: any) => y.id);
      const yatriNames = packageYatris.map((y: any) => y.name.toLowerCase());

      this.stats.totalYatris = packageYatris.length;
      this.stats.totalPackages = res.packages.length; // Keep the actual total packages count in DB or update it. Let's keep it as totalPackages in DB since that is a static stat, or we can set it to 1. Set to 1 because only 1 is active. Let's make it 1 as it represents the active packages list under this filter context.

      // Calculate hotels for this package's yatris
      const roomAllocIds = res.yatriBeds.filter((yb: any) => yatriIds.includes(yb.yatriId)).map((yb: any) => yb.roomAllocationId);
      const roomIds = res.allocations.filter((a: any) => roomAllocIds.includes(a.id)).map((a: any) => a.roomId);
      const hotelIds = res.rooms.filter((r: any) => roomIds.includes(r.id)).map((r: any) => r.hotelId);
      this.stats.totalHotels = res.hotels.filter((h: any) => hotelIds.includes(h.id)).length;

      // Calculate vehicles for this package's yatris
      const tripIds = res.seats.filter((s: any) => yatriIds.includes(s.yatriId)).map((s: any) => s.vehicleTripId);
      const vehicleIds = res.trips.filter((t: any) => tripIds.includes(t.id)).map((t: any) => t.vehicleId);
      this.stats.totalVehicles = res.vehicles.filter((v: any) => vehicleIds.includes(v.id)).length;

      // Financials
      // Incomes related to this package's yatris
      this.stats.totalIncome = res.incomes.filter((i: any) => yatriIds.includes(i.yatriId)).reduce((acc: number, curr: any) => acc + (curr.amount || 0), 0);
      // Expenses related to this package
      this.stats.totalExpense = res.expenses.filter((e: any) => e.packageId === selectedPackageId).reduce((acc: number, curr: any) => acc + (curr.amount || 0), 0);
      this.stats.netProfit = this.stats.totalIncome - this.stats.totalExpense;

      // Recent items
      this.recentAnnouncements = res.announcements.filter((ann: any) => ann.packageId === selectedPackageId).slice(0, 3);
      this.recentIncidents = res.incidents.filter((med: any) => yatriIds.includes(med.yatriId) || yatriNames.includes(med.yatriName?.toLowerCase())).slice(0, 3);
      this.recentPayments = res.payments.filter((p: any) => yatriIds.includes(p.yatriId)).slice(0, 3);
    }
  }
}
