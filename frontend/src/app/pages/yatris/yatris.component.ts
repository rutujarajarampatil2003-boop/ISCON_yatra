import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { PackageContextService } from '../../services/package-context.service';
import { forkJoin } from 'rxjs';

@Component({
  selector: 'app-yatris',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './yatris.component.html'
})
export class YatrisComponent implements OnInit {
  private api = inject(ApiService);
  private packageContext = inject(PackageContextService);

  yatris: any[] = [];
  filteredYatris: any[] = [];
  packages: any[] = [];
  yatriGroups: any[] = [];
  yatriPayments: any[] = [];

  expandedYatriId: string | null = null;
  
  searchText = '';
  selectedPackage = '';
  loading = false;
  
  // Create / Edit modal state
  showModal = false;
  isEdit = false;
  currentYatri: any = {};
  subMembers: any[] = []; // Sub-members list for Family/Group bookings

  // Installment collection modal state
  showInstallmentModal = false;
  installmentYatri: any = null;
  newInstallment: any = { amount: 0, date: '', time: '', method: 'UPI', remarks: '' };
  savingInstallment = false;

  addSubMember() {
    this.subMembers.push({
      name: '',
      age: 35,
      gender: 'Male',
      relationship: 'Spouse', // defaults for family
      initiatedName: '',
      phone: '', // default for group yatri
      amountPaid: 0 // Payment field
    });
  }

  removeSubMember(index: number) {
    this.subMembers.splice(index, 1);
  }

  // Print options modal state
  showPrintModal = false;
  printColumns = [
    { key: 'id', label: 'Yatri ID', selected: true },
    { key: 'name', label: 'Name', selected: true },
    { key: 'ageGender', label: 'Age & Gender', selected: true },
    { key: 'phone', label: 'Phone', selected: true },
    { key: 'bookingType', label: 'Booking Type', selected: true },
    { key: 'paymentStatus', label: 'Payment Status', selected: true },
    { key: 'balance', label: 'Balance', selected: true }
  ];

  ngOnInit() {
    this.packageContext.selectedPackageId$.subscribe(id => {
      this.selectedPackage = id;
      this.applyFilter();
    });
    this.loadData();
  }

  loadData() {
    this.loading = true;
    
    // Load all data including family members
    forkJoin({
      yatris: this.api.getAll<any>('Yatris'),
      packages: this.api.getAll<any>('Packages'),
      groups: this.api.getAll<any>('YatriGroups'),
      payments: this.api.getAll<any>('YatriPayments'),
      familyMembers: this.api.getAll<any>('FamilyMembers')
    }).subscribe({
      next: (res) => {
        const rawYatris = res.yatris || [];
        const familyMembers = res.familyMembers || [];
        
        // Dynamically map family members who don't have separate Yatri records
        const virtualYatris: any[] = [];
        familyMembers.forEach((fm: any) => {
          const exists = rawYatris.some((y: any) => 
            y.name.toLowerCase().trim() === fm.name.toLowerCase().trim() && 
            y.bookingType === 'Family'
          );
          
          if (!exists) {
            const mainYatri = rawYatris.find((y: any) => y.id === fm.yatriId);
            if (mainYatri) {
              virtualYatris.push({
                id: `${fm.yatriId}-fm-${fm.id}`,
                packageId: mainYatri.packageId,
                name: fm.name,
                age: fm.age || 30,
                gender: fm.gender || 'Male',
                phone: mainYatri.phone || '0000000000',
                bookingType: 'Family',
                idType: 'Aadhaar Card',
                idNumber: 'Pending',
                address: mainYatri.address || '',
                emergencyContact: mainYatri.emergencyContact,
                paymentStatus: Number(fm.amountPaid || 0) >= Number(mainYatri.totalAmount || 35000) ? 'Paid' : (Number(fm.amountPaid || 0) > 0 ? 'Partial' : 'Pending'),
                amountPaid: Number(fm.amountPaid || 0),
                totalAmount: Number(mainYatri.totalAmount || 35000),
                busAllocated: null,
                roomAllocated: null,
                checkedIn: false,
                checkedOut: false,
                relationship: fm.relationship || 'Relative',
                roomCostMode: 'Included',
                roomCharges: 0,
                groupId: mainYatri.groupId,
                isGroupLeader: false,
                initiatedName: '',
                medicalConditions: [],
                bloodGroup: 'O+',
                riskLevel: 'Low'
              });
            }
          }
        });

        this.yatris = [...rawYatris, ...virtualYatris];
        this.packages = res.packages || [];
        this.yatriGroups = res.groups || [];
        this.yatriPayments = res.payments || [];
        this.applyFilter();
        this.loading = false;
      },
      error: (err) => {
        console.error('Error fetching yatri data', err);
        this.loading = false;
      }
    });
  }

  toggleYatriRow(yatriId: string) {
    if (this.expandedYatriId === yatriId) {
      this.expandedYatriId = null;
    } else {
      this.expandedYatriId = yatriId;
    }
  }

  getEmergencyContact(y: any): any {
    if (!y.emergencyContact) return { name: '-', phone: '-', relation: '-' };
    if (typeof y.emergencyContact === 'string') {
      try {
        return JSON.parse(y.emergencyContact);
      } catch {
        return { name: y.emergencyContact, phone: '-', relation: '-' };
      }
    }
    return y.emergencyContact;
  }

  getMedicalConditions(y: any): string[] {
    if (!y.medicalConditions) return [];
    if (typeof y.medicalConditions === 'string') {
      try {
        // If it starts with { or [ it's JSON, else treat as single condition or postgres array format
        const clean = y.medicalConditions.trim();
        if (clean.startsWith('[') || clean.startsWith('{')) {
          return JSON.parse(clean);
        }
        if (clean.startsWith('{') && clean.endsWith('}')) {
          // Postgres array string like {Diabetes,BP}
          return clean.substring(1, clean.length - 1).split(',').filter(Boolean);
        }
        return [clean];
      } catch {
        return [y.medicalConditions];
      }
    }
    return y.medicalConditions;
  }

  getYatriPaymentsList(yatriId: string): any[] {
    return this.yatriPayments
      .filter(p => p.yatriId === yatriId)
      .sort((a, b) => new Date(a.date).getTime() - new Date(b.date).getTime());
  }

  get todayDate(): string {
    return new Date().toLocaleDateString();
  }

  getSelectedPackageName(): string {
    const pkg = this.packages.find(p => p.id === this.selectedPackage);
    return pkg ? pkg.name : 'All Devotional Packages';
  }

  printYatriList() {
    const activeCols = this.printColumns.filter(c => c.selected);
    if (activeCols.length === 0) {
      alert('कृपया प्रिंट करण्यासाठी कमीत कमी एक Column निवडा!');
      return;
    }

    // Build headers row
    let headerRow = '';
    activeCols.forEach(col => {
      headerRow += `<th style="border: 1px solid #333; padding: 8px 10px; font-weight: bold; background-color: #f2f2f2;">${col.label}</th>`;
    });

    // Build body rows
    let bodyRows = '';
    this.filteredYatris.forEach(y => {
      let rowHtml = '<tr>';
      activeCols.forEach(col => {
        let val = '';
        if (col.key === 'id') {
          val = y.id;
        } else if (col.key === 'name') {
          val = `<strong>${y.name}</strong>`;
          if (y.initiatedName) {
            val += `<br><small style="color: #555; font-style: italic;">Initiated: ${y.initiatedName}</small>`;
          }
        } else if (col.key === 'ageGender') {
          val = `${y.age} yrs / ${y.gender}`;
        } else if (col.key === 'phone') {
          val = y.phone || '-';
        } else if (col.key === 'bookingType') {
          val = `<span class="badge">${y.bookingType}</span>`;
        } else if (col.key === 'paymentStatus') {
          val = `<span class="badge">${y.paymentStatus}</span>`;
        } else if (col.key === 'balance') {
          const bal = Number(y.totalAmount) - Number(y.amountPaid);
          val = `₹${bal.toLocaleString()}`;
        }
        rowHtml += `<td style="border: 1px solid #333; padding: 8px 10px; font-size: 11px;">${val}</td>`;
      });
      rowHtml += '</tr>';
      bodyRows += rowHtml;
    });

    // Open a blank print window
    const printWindow = window.open('', '_blank', 'width=1000,height=700');
    if (!printWindow) {
      window.print();
      return;
    }

    printWindow.document.write(`
      <html>
        <head>
          <title>Yatri List Print</title>
          <style>
            body {
              font-family: Arial, sans-serif;
              padding: 24px;
              color: #000;
              background-color: #fff;
            }
            h2 {
              font-size: 20px;
              font-weight: bold;
              text-align: center;
              margin: 0 0 10px 0;
            }
            .header-info {
              display: flex;
              justify-content: space-between;
              border-bottom: 2px solid #000;
              padding-bottom: 8px;
              margin-bottom: 20px;
              font-size: 12px;
              font-weight: bold;
            }
            .custom-table {
              width: 100%;
              border-collapse: collapse;
              margin-top: 15px;
            }
            .badge {
              border: 1px solid #333;
              padding: 2px 6px;
              border-radius: 4px;
              font-size: 10px;
              display: inline-block;
              font-weight: bold;
            }
          </style>
        </head>
        <body onload="window.print(); setTimeout(function(){ window.close(); }, 500);">
          <h2>ISCON YATRA - YATRI LIST</h2>
          <div class="header-info">
            <span>Package: ${this.getSelectedPackageName()}</span>
            <span>Date: ${this.todayDate}</span>
            <span>Total Yatris: ${this.filteredYatris.length}</span>
          </div>
          <table class="custom-table">
            <thead>
              <tr>
                ${headerRow}
              </tr>
            </thead>
            <tbody>
              ${bodyRows}
            </tbody>
          </table>
        </body>
      </html>
    `);
    
    printWindow.document.close();
    this.showPrintModal = false; // close the option modal after print starts
  }

  onPackageChange() {
    this.packageContext.setSelectedPackageId(this.selectedPackage);
  }

  applyFilter() {
    this.filteredYatris = this.yatris.filter(y => {
      const matchesSearch = y.name.toLowerCase().includes(this.searchText.toLowerCase()) || 
                            y.id.toLowerCase().includes(this.searchText.toLowerCase()) ||
                            (y.phone && y.phone.includes(this.searchText));
      const matchesPackage = !this.selectedPackage || y.packageId === this.selectedPackage;
      return matchesSearch && matchesPackage;
    });
  }

  openCreateModal() {
    this.isEdit = false;
    this.subMembers = []; // Clear members list

    // Find the next available numeric ID to avoid primary key clashes
    let nextIdNum = 100 + this.yatris.length + 1;
    while (this.yatris.some(y => y.id === 'y-' + nextIdNum)) {
      nextIdNum++;
    }
    const generatedId = 'y-' + nextIdNum;

    // Default package selection based on filter context
    const defaultPackageId = this.selectedPackage || (this.packages[0]?.id || null);

    this.currentYatri = {
      id: generatedId,
      packageId: defaultPackageId,
      name: '',
      age: 60,
      gender: 'Male',
      phone: '',
      bookingType: 'Individual',
      idType: 'Aadhaar Card',
      idNumber: '',
      address: '',
      emergencyContact: { name: '', phone: '', relation: '' },
      paymentStatus: 'Pending',
      amountPaid: 0,
      totalAmount: 35000,
      busAllocated: null,
      roomAllocated: null,
      checkedIn: false,
      checkedOut: false,
      relationship: '',
      roomCostMode: 'Included',
      roomCharges: 0,
      groupId: null,
      isGroupLeader: false,
      initiatedName: '',
      medicalConditions: [],
      bloodGroup: 'O+',
      riskLevel: 'Low'
    };
    this.showModal = true;
  }

  openEditModal(yatri: any) {
    this.isEdit = true;
    this.subMembers = []; // Editing doesn't add submembers directly here
    this.currentYatri = JSON.parse(JSON.stringify(yatri));
    
    // Ensure emergencyContact is an object (not stringified)
    if (typeof this.currentYatri.emergencyContact === 'string') {
      try {
        this.currentYatri.emergencyContact = JSON.parse(this.currentYatri.emergencyContact);
      } catch {
        this.currentYatri.emergencyContact = { name: '', phone: '', relation: '' };
      }
    }
    if (!this.currentYatri.emergencyContact) {
      this.currentYatri.emergencyContact = { name: '', phone: '', relation: '' };
    }

    // Ensure medicalConditions is a proper array
    if (typeof this.currentYatri.medicalConditions === 'string') {
      try {
        this.currentYatri.medicalConditions = JSON.parse(this.currentYatri.medicalConditions);
      } catch {
        this.currentYatri.medicalConditions = [];
      }
    }
    if (!Array.isArray(this.currentYatri.medicalConditions)) {
      this.currentYatri.medicalConditions = [];
    }

    this.showModal = true;
  }

  saveYatri() {
    const payload = JSON.parse(JSON.stringify(this.currentYatri));
    
    // Validate that a package is selected
    if (!payload.packageId || payload.packageId === 'null') {
      alert('कृपया आधी Devotional Tour Package निवडा!');
      return;
    }

    // Do NOT stringify emergencyContact since the API model expects a nested object (EmergencyContactDto)
    if (!payload.emergencyContact) {
      payload.emergencyContact = { name: '', phone: '', relation: '' };
    }

    // Ensure medicalConditions is a clean array
    if (!Array.isArray(payload.medicalConditions)) {
      payload.medicalConditions = [];
    }

    if (this.isEdit) {
      this.api.update('Yatris', payload.id, payload).subscribe({
        next: () => {
          this.showModal = false;
          this.loadData();
        },
        error: (err) => console.error('Error updating yatri', err)
      });
      return;
    }

    // ── NEW YATRI REGISTRATION WORKFLOW ──
    this.loading = true;

    if (payload.bookingType === 'Individual' || this.subMembers.length === 0) {
      // 1. Individual Registration
      this.api.create('Yatris', payload).subscribe({
        next: () => {
          this.showModal = false;
          this.loadData();
        },
        error: (err) => { console.error('Error creating yatri', err); this.loading = false; }
      });
    } 
    else if (payload.bookingType === 'Family') {
      // 2. Family Registration (Main Yatri + FamilyMembers + separate Yatri records)
      this.api.create('Yatris', payload).subscribe({
        next: () => {
          const familyRequests = this.subMembers.map((m, index) => {
            // A. Create as a separate Yatri record so they appear in Yatri List
            const memberYatriId = `y-${Date.now()}-f-${index}`;
            
            const createYatri$ = this.api.create('Yatris', {
              id: memberYatriId,
              packageId: payload.packageId,
              name: m.name || 'Family Member',
              age: Number(m.age) || 30, // Default to 30 to satisfy age > 0 check constraint
              gender: m.gender || 'Male',
              phone: m.phone || payload.phone || '0000000000', // fallback to leader phone
              bookingType: 'Family',
              idType: 'Aadhaar Card',
              idNumber: 'Pending',
              address: payload.address || '',
              emergencyContact: payload.emergencyContact,
              paymentStatus: Number(m.amountPaid || 0) >= Number(payload.totalAmount || 35000) ? 'Paid' : (Number(m.amountPaid || 0) > 0 ? 'Partial' : 'Pending'),
              amountPaid: Number(m.amountPaid || 0),
              totalAmount: Number(payload.totalAmount || 35000), // inherit same cost limit
              busAllocated: null,
              roomAllocated: null,
              checkedIn: false,
              checkedOut: false,
              relationship: m.relationship || 'Relative',
              roomCostMode: 'Included',
              roomCharges: 0,
              groupId: payload.groupId || null,
              isGroupLeader: false,
              initiatedName: m.initiatedName || '',
              medicalConditions: [],
              bloodGroup: 'O+',
              riskLevel: 'Low'
            });

            // B. Also register in FamilyMembers table to link with leader (for nested tree grid view)
            const createFamilyMember$ = this.api.create('FamilyMembers', {
              id: 0,
              yatriId: payload.id, // Using payload.id directly to link with main Yatri
              name: m.name || 'Family Member',
              age: Number(m.age) || 30, // Default to 30 to satisfy age > 0 check constraint
              gender: m.gender || 'Male',
              relationship: m.relationship || 'Relative', // Default to satisfy NOT NULL constraint
              amountPaid: Number(m.amountPaid || 0)
            });

            return [createYatri$, createFamilyMember$];
          }).reduce((acc: any[], val: any[]) => acc.concat(val), []); // Flatten the array of observables

          if (familyRequests.length === 0) {
            this.showModal = false;
            this.loadData();
            return;
          }

          forkJoin(familyRequests).subscribe({
            next: () => {
              this.showModal = false;
              this.loadData();
            },
            error: (err) => { 
              console.error('Error creating family members', err); 
              this.showModal = false;
              this.loadData(); 
            }
          });
        },
        error: (err) => { console.error('Error creating main yatri', err); this.loading = false; }
      });
    } 
    else if (payload.bookingType === 'Group') {
      // 3. Group Registration (Handles circular FK constraints cleanly)
      const generatedGroupId = 'grp-' + Date.now();
      
      // Step A: Create the leader Yatri first with groupId = null (FK safe)
      payload.groupId = null;
      payload.isGroupLeader = true;

      this.api.create('Yatris', payload).subscribe({
        next: (createdLeader: any) => {
          
          // Step B: Now create the Yatri Group referencing the existing leader Yatri ID
          // Use payload.id to be safe from casing variations (createdLeader.id vs createdLeader.Id)
          const groupPayload = {
            id: generatedGroupId,
            packageId: payload.packageId,
            groupName: payload.name + ' Group',
            groupColor: '#6366F1', // Indigo hex
            leaderYatriId: payload.id
          };

          this.api.create('YatriGroups', groupPayload).subscribe({
            next: () => {
              
              // Step C: Link the leader Yatri back to the created group
              // Rebuild clean leader object to update
              const updatePayload = JSON.parse(JSON.stringify(payload));
              updatePayload.groupId = generatedGroupId;
              updatePayload.isGroupLeader = true;
              
              if (typeof updatePayload.emergencyContact === 'string') {
                try { updatePayload.emergencyContact = JSON.parse(updatePayload.emergencyContact); } catch {}
              }
              if (!updatePayload.emergencyContact) {
                updatePayload.emergencyContact = { name: '', phone: '', relation: '' };
              }
              if (!Array.isArray(updatePayload.medicalConditions)) {
                updatePayload.medicalConditions = [];
              }

              // Observable to update the leader
              const updateLeader$ = this.api.update('Yatris', payload.id, updatePayload);

              // Step D: Create other group members as separate linked Yatris
              const memberRequests = this.subMembers.map((m, index) => {
                const memberPaid = Number(m.amountPaid || 0);
                const memberTotal = Number(payload.totalAmount);
                let memberStatus = 'Pending';
                if (memberPaid >= memberTotal) {
                  memberStatus = 'Paid';
                } else if (memberPaid > 0) {
                  memberStatus = 'Partial';
                }

                return this.api.create('Yatris', {
                  id: `y-${Date.now()}-${index}`,
                  packageId: payload.packageId,
                  name: m.name || 'Group Yatri',
                  age: Number(m.age) || 30, // Default to 30 to satisfy age > 0 check constraint
                  gender: m.gender || 'Male',
                  phone: m.phone || payload.phone || '0000000000', // fallback to leader phone
                  bookingType: 'Group',
                  idType: 'Aadhaar Card',
                  idNumber: 'Pending',
                  address: payload.address || '',
                  emergencyContact: payload.emergencyContact,
                  paymentStatus: memberStatus, // dynamic status based on payment
                  amountPaid: memberPaid, // dynamic individual payment
                  totalAmount: memberTotal, // inherit same cost limit
                  busAllocated: null,
                  roomAllocated: null,
                  checkedIn: false,
                  checkedOut: false,
                  relationship: 'Group Member',
                  roomCostMode: 'Included',
                  roomCharges: 0,
                  groupId: generatedGroupId,
                  isGroupLeader: false,
                  initiatedName: m.initiatedName || '',
                  medicalConditions: [],
                  bloodGroup: 'O+',
                  riskLevel: 'Low'
                });
              });

              // Run leader update and all member creations in parallel
              forkJoin([updateLeader$, ...memberRequests]).subscribe({
                next: () => {
                  this.showModal = false;
                  this.loadData();
                },
                error: (err) => {
                  console.error('Error creating group members', err);
                  this.showModal = false;
                  this.loadData();
                }
              });
            },
            error: (err) => {
              console.error('Error creating yatri group', err);
              this.loading = false;
            }
          });
        },
        error: (err) => {
          console.error('Error creating group leader Yatri', err);
          this.loading = false;
        }
      });
    }
  }

  deleteYatri(id: string) {
    if (confirm('Are you sure you want to remove this pilgrim from the Yatra database?')) {
      this.api.delete('Yatris', id).subscribe({
        next: () => this.loadData(),
        error: (err) => console.error('Error deleting yatri', err)
      });
    }
  }

  openInstallmentModal(yatri: any, event: Event) {
    event.stopPropagation();
    this.installmentYatri = yatri;
    
    // Get current date in local YYYY-MM-DD
    const today = new Date();
    const yyyy = today.getFullYear();
    const mm = String(today.getMonth() + 1).padStart(2, '0');
    const dd = String(today.getDate()).padStart(2, '0');
    const dateStr = `${yyyy}-${mm}-${dd}`;

    // Get current time in format e.g. "03:15 PM"
    let hours = today.getHours();
    const minutes = String(today.getMinutes()).padStart(2, '0');
    const ampm = hours >= 12 ? 'PM' : 'AM';
    hours = hours % 12;
    hours = hours ? hours : 12; // 0 should be 12
    const hoursStr = String(hours).padStart(2, '0');
    const timeStr = `${hoursStr}:${minutes} ${ampm}`;

    this.newInstallment = {
      amount: Number(yatri.totalAmount) - Number(yatri.amountPaid), // suggest remaining amount
      date: dateStr,
      time: timeStr,
      method: 'UPI',
      remarks: ''
    };
    this.showInstallmentModal = true;
  }

  saveInstallment() {
    if (!this.installmentYatri || this.newInstallment.amount <= 0) return;
    this.savingInstallment = true;

    const paymentPayload = {
      yatriId: this.installmentYatri.id,
      amount: Number(this.newInstallment.amount),
      date: this.newInstallment.date,
      time: this.newInstallment.time,
      method: this.newInstallment.method,
      remarks: this.newInstallment.remarks
    };

    // 1. Create the YatriPayment installment record
    this.api.create('YatriPayments', paymentPayload).subscribe({
      next: () => {
        // 2. Calculate updated amountPaid and status for Yatri
        const updatedYatri = JSON.parse(JSON.stringify(this.installmentYatri));
        updatedYatri.amountPaid = Number(updatedYatri.amountPaid) + Number(paymentPayload.amount);
        
        if (updatedYatri.amountPaid >= updatedYatri.totalAmount) {
          updatedYatri.paymentStatus = 'Paid';
        } else if (updatedYatri.amountPaid > 0) {
          updatedYatri.paymentStatus = 'Partial';
        } else {
          updatedYatri.paymentStatus = 'Pending';
        }

        // Clean arrays/objects to prevent API validation errors
        if (typeof updatedYatri.emergencyContact === 'string') {
          try {
            updatedYatri.emergencyContact = JSON.parse(updatedYatri.emergencyContact);
          } catch {}
        }
        if (!updatedYatri.emergencyContact) {
          updatedYatri.emergencyContact = { name: '', phone: '', relation: '' };
        }
        if (typeof updatedYatri.medicalConditions === 'string') {
          try {
            updatedYatri.medicalConditions = JSON.parse(updatedYatri.medicalConditions);
          } catch {
            updatedYatri.medicalConditions = [];
          }
        }
        if (!Array.isArray(updatedYatri.medicalConditions)) {
          updatedYatri.medicalConditions = [];
        }

        // 3. Update the Yatri's balance & status on the server
        this.api.update('Yatris', updatedYatri.id, updatedYatri).subscribe({
          next: () => {
            this.showInstallmentModal = false;
            this.savingInstallment = false;
            this.installmentYatri = null;
            this.loadData(); // fully refresh lists
          },
          error: (err) => {
            console.error('Error updating yatri totals', err);
            this.savingInstallment = false;
          }
        });
      },
      error: (err) => {
        console.error('Error creating installment payment', err);
        this.savingInstallment = false;
      }
    });
  }
}
