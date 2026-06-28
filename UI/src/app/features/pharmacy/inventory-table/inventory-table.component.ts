import { Component, inject } from "@angular/core";
import { CurrencyPipe, DatePipe } from '@angular/common';
import { PharmacyService } from "../pharmacy-service.service";
import { Router } from "@angular/router";

@Component({
    selector: 'app-inventory-table',
    standalone: true,
    imports: [DatePipe, CurrencyPipe],
    templateUrl: './inventory-table.component.html',
    styleUrls: ['./inventory-table.component.css']
})
export default class InventoryTableComponent {
    public pharmacyService = inject(PharmacyService)
    private router = inject(Router);

    ngOnInit(): void {
        this.pharmacyService.loadInventory()
    }

    isMedicineExpired(expiryDateString: string | Date): boolean {
        if (!expiryDateString) return false;

        const itemDate = new Date(expiryDateString);
        const timeDiff = itemDate.getTime() - new Date().getTime(); // in ms
        const timeDiffToDays = Math.ceil(timeDiff / (1000 * 60 * 60 * 24));
        console.log("time diff in days", timeDiffToDays);
        if (timeDiffToDays < 10) {
            return true;
        }
        else {
            return false;
        }
    }

    launchNewMedicinePage(): void {
        this.router.navigate(['addMedicine']);
    }

    onSearchChange(event: Event): void {
        const inputElement = event.target as HTMLInputElement;
        this.pharmacyService.searchTerm.set(inputElement.value);
      }
}