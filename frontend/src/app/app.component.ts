import { Component, OnInit, inject } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PackageContextService } from './services/package-context.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, CommonModule, FormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent implements OnInit {
  title = 'frontend';
  packageContext = inject(PackageContextService);

  packages: any[] = [];
  selectedPackageId = '';

  ngOnInit() {
    this.packageContext.packages$.subscribe(pkgs => {
      this.packages = pkgs;
    });
    this.packageContext.selectedPackageId$.subscribe(id => {
      this.selectedPackageId = id;
    });
  }

  onPackageChange(id: string) {
    this.packageContext.setSelectedPackageId(id);
  }
}
