import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { PackageContextService } from '../../services/package-context.service';
import { forkJoin } from 'rxjs';

@Component({
  selector: 'app-transit',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './transit.component.html'
})
export class TransitComponent implements OnInit {
  private api = inject(ApiService);
  private packageContext = inject(PackageContextService);

  vehicles: any[] = [];
  trips: any[] = [];
  seats: any[] = [];
  yatris: any[] = [];

  selectedTrip: any = null;
  selectedTripVehicle: any = null;
  loading = false;

  selectedPackageId = '';

  // Master Modals forms binding
  showVehicleModal = false;
  newVehicle: any = {
    id: '',
    type: 'Bus',
    name: '',
    numberPlate: '',
    capacity: 40,
    driverName: '',
    driverPhone: ''
  };

  ngOnInit() {
    this.packageContext.selectedPackageId$.subscribe(id => {
      this.selectedPackageId = id;
      if (this.trips.length > 0) {
        const ft = this.filteredTrips;
        if (ft.length > 0) {
          const stillValid = this.selectedTrip ? ft.find(t => t.id === this.selectedTrip.id) : null;
          this.selectTrip(stillValid || ft[0]);
        } else {
          this.selectedTrip = null;
          this.selectedTripVehicle = null;
        }
      }
    });
    this.loadData();
  }

  get filteredTrips(): any[] {
    if (!this.selectedPackageId) return this.trips;
    const packageYatriIds = this.yatris.filter(y => y.packageId === this.selectedPackageId).map(y => y.id);
    return this.trips.filter(t => {
      const occupiedSeatsForTrip = this.seats.filter(s => s.vehicleTripId === t.id);
      const hasPackageYatris = occupiedSeatsForTrip.some(s => packageYatriIds.includes(s.yatriId));
      const isEmpty = occupiedSeatsForTrip.length === 0;
      return hasPackageYatris || isEmpty;
    });
  }

  loadData() {
    this.loading = true;
    forkJoin({
      vehicles: this.api.getAll<any>('Vehicles'),
      trips: this.api.getAll<any>('VehicleTrips'),
      seats: this.api.getAll<any>('YatriSeats'),
      yatris: this.api.getAll<any>('Yatris')
    }).subscribe({
      next: (res) => {
        this.vehicles = res.vehicles;
        this.trips = res.trips;
        this.seats = res.seats;
        this.yatris = res.yatris;

        const ft = this.filteredTrips;
        if (ft.length > 0) {
          const matched = this.selectedTrip ? ft.find(t => t.id === this.selectedTrip.id) : null;
          this.selectTrip(matched || ft[0]);
        } else {
          this.selectedTrip = null;
          this.selectedTripVehicle = null;
        }
        this.loading = false;
      },
      error: (err) => {
        console.error('Error fetching transit and bus configurations', err);
        this.loading = false;
      }
    });
  }

  selectTrip(trip: any) {
    this.selectedTrip = trip;
    this.selectedTripVehicle = this.vehicles.find(v => v.id === trip.vehicleId);
  }

  getSeatsForTrip(tripId: string, vehicleCapacity: number) {
    const seatLayout = [];
    const occupiedSeats = this.seats.filter(s => s.vehicleTripId === tripId);
    
    for (let i = 1; i <= vehicleCapacity; i++) {
      const seat = occupiedSeats.find(s => s.seatNumber === i);
      if (seat) {
        const yatri = this.yatris.find(y => y.id === seat.yatriId);
        seatLayout.push({
          seatNumber: i,
          occupied: true,
          yatriName: yatri ? yatri.name : 'Unknown Yatri',
          yatriId: seat.yatriId
        });
      } else {
        seatLayout.push({
          seatNumber: i,
          occupied: false,
          yatriName: '',
          yatriId: ''
        });
      }
    }
    return seatLayout;
  }

  openVehicleModal() {
    this.newVehicle = {
      id: 'vh-' + (this.vehicles.length + 1),
      type: 'Bus',
      name: '',
      numberPlate: '',
      capacity: 40,
      driverName: '',
      driverPhone: ''
    };
    this.showVehicleModal = true;
  }

  createVehicle() {
    if (!this.newVehicle.id || !this.newVehicle.name) return;

    this.api.create('Vehicles', this.newVehicle).subscribe({
      next: () => {
        this.showVehicleModal = false;
        this.loadData();
      },
      error: (err) => console.error('Error registering vehicle', err)
    });
  }
}
