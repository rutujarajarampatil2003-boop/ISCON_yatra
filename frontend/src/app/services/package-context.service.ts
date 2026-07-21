import { Injectable, inject } from '@angular/core';
import { ApiService } from './api.service';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class PackageContextService {
  private api = inject(ApiService);

  private packagesSubject = new BehaviorSubject<any[]>([]);
  packages$ = this.packagesSubject.asObservable();

  private selectedPackageIdSubject = new BehaviorSubject<string>('');
  selectedPackageId$ = this.selectedPackageIdSubject.asObservable();

  constructor() {
    this.loadPackages();
  }

  loadPackages() {
    this.api.getAll<any>('Packages').subscribe({
      next: (pkgs) => {
        this.packagesSubject.next(pkgs);
        const currentSelection = this.selectedPackageIdSubject.value;
        if (currentSelection && !pkgs.find(p => p.id === currentSelection)) {
          this.selectedPackageIdSubject.next('');
        }
      },
      error: (err) => console.error('Failed to load packages in context', err)
    });
  }

  setSelectedPackageId(id: string) {
    this.selectedPackageIdSubject.next(id);
  }

  getSelectedPackageId(): string {
    return this.selectedPackageIdSubject.value;
  }

  getPackages(): any[] {
    return this.packagesSubject.value;
  }
}
