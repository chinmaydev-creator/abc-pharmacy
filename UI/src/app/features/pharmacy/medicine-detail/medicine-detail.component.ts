import { CurrencyPipe, DatePipe } from "@angular/common";
import { Component, inject } from "@angular/core";
import { PharmacyService } from "../pharmacy-service.service";

@Component({
    selector: 'app-medicine-detail',
    standalone: true,
    imports: [DatePipe, CurrencyPipe],
    templateUrl: './medicine-detail.component.html',
    styleUrls: ['./medicine-detail.component.css']
})
export default class MedicineDetailComponent {
    public pharmacyService = inject(PharmacyService);
}