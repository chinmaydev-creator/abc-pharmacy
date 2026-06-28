import { HttpClient } from "@angular/common/http";
import { Component, inject } from "@angular/core";
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from "@angular/forms";
import { PharmacyService } from "../pharmacy-service.service";
import { Router } from "@angular/router";

@Component({
    selector: 'app-add-medicine',
    standalone: true,
    imports: [ReactiveFormsModule],
    templateUrl: './add-medicine.component.html',
    styleUrls: ['./add-medicine.component.css']
})
export class AddMedicineComponent {
    public pharmacyService = inject(PharmacyService);
    private http = inject(HttpClient);
    private router = inject(Router);
    public errorMessage = "";

    medicineForm = new FormGroup({
        fullName: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
        brand: new FormControl('', { nonNullable: true }),
        quantity: new FormControl<number>(1, { nonNullable: true, validators: [Validators.required, Validators.min(1)] }),
        price: new FormControl<number>(0.00, { nonNullable: true, validators: [Validators.required, Validators.min(0.00)] }),
        expiryDate: new FormControl('', { nonNullable: true, validators: [Validators.required] })
    })

    onSubmit(): void {
        if (this.medicineForm.invalid) {
            console.error("Please complete all fields"); //Marking to Convert this into a notification later.
        }
        const formValues = this.medicineForm.getRawValue();

        // Send the post request to your C# Controller Endpoint
        this.http.post<any>('addMedicine', formValues).subscribe({
            next: (savedServerEntity) => {
                // Feed the resolved object token directly to your shared signal layer
                this.pharmacyService.addMedicineToState(savedServerEntity);
                this.medicineForm.reset();
                this.router.navigate(['inventory']);
            },
            error: (err) => {
                this.errorMessage = "Failed to execute transactional network save. Try again.";
                console.error(this.errorMessage, err);
            }
        });
    }

    resetFormAndNavigateToInventory(): void {
        this.medicineForm.reset();
        this.router.navigate(["inventory"]);
    }
}