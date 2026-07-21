import { Routes } from '@angular/router';
import { DashboardComponent } from './pages/dashboard/dashboard.component';
import { YatrisComponent } from './pages/yatris/yatris.component';
import { PackagesComponent } from './pages/packages/packages.component';
import { HotelsComponent } from './pages/hotels/hotels.component';
import { TransitComponent } from './pages/transit/transit.component';
import { OperationsComponent } from './pages/operations/operations.component';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  { path: 'dashboard', component: DashboardComponent },
  { path: 'yatris', component: YatrisComponent },
  { path: 'packages', component: PackagesComponent },
  { path: 'hotels', component: HotelsComponent },
  { path: 'transit', component: TransitComponent },
  { path: 'operations', component: OperationsComponent },
  { path: '**', redirectTo: 'dashboard' }
];
