import { HttpClient, HttpParams } from "@angular/common/http";
import { computed, inject, Injectable, signal } from "@angular/core";
import { Router } from "@angular/router";

@Injectable({
    providedIn: 'root'
})
export class PharmacyService {
    private http = inject(HttpClient);
    private router = inject(Router);

    inventory = signal<MedicineResponseDto[]>([]);
    selectedMedicine = signal<FullMedicineResponseDto | null>(null);
    searchTerm = signal<string>('');

    filteredInventory = computed(() => {
        const rawList = this.inventory();
        const query = this.searchTerm().toLowerCase().trim();
        if (!query) {
            return rawList;
        }
        const list = rawList.filter(med =>
            med.fullName.toLowerCase().includes(query)
        );
        return list;
    })

    loadInventory(): void {
        this.http.get<MedicineResponseDto[]>('getAllMedicines').subscribe({
            next: (data) => this.inventory.set(data),
            error: (err) => console.error("Error fetching data", err)
        })
    }

    loadMedicineById(id: number): void {
        this.http.get<FullMedicineResponseDto>(`getMedicine/${id}`).subscribe({
            next: (data) => this.selectedMedicine.set(data),
            error: (err) => console.error("Couldnt fetch medicine data", err)
        })
    }

    selectMedicine(medicine: MedicineResponseDto): void {

        this.loadMedicineById(medicine.medicineId);
        this.router.navigate(['medicineDetails']);
    }

    clearSelection(): void {
        this.selectedMedicine.set(null);
        this.router.navigate(['inventory']);
    }

    addMedicineToState(newMedicine: MedicineResponseDto): void {
        this.inventory.update(currentList => [newMedicine, ...currentList]);
    }
}

export interface MedicineResponseDto {
    medicineId: number;
    fullName: string;
    expiryDate: string;
    quantity: number;
    price: number;
    brand?: string;
}
export interface FullMedicineResponseDto {
    medicineId: number;
    fullName: string;
    expiryDate: string;
    quantity: number;
    price: number;
    brand?: string;
    notes?: string;
}