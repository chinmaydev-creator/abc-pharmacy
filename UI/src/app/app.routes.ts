import { Routes } from '@angular/router';
import InventoryTableComponent from './features/pharmacy/inventory-table/inventory-table.component';
import { WelcomeComponent } from './features/pharmacy/welcome/welcome.component';
import { AddMedicineComponent } from './features/pharmacy/add-medicine/add-medicine.component';

export const routes: Routes = [
    {
        path: '',
        component: WelcomeComponent
    },
    {
        path: 'addMedicine',
        component: AddMedicineComponent
    },
    {
        path: 'inventory',
        component: InventoryTableComponent
    },
    // lets lazy load medicine component as its not required at the begining
    {
        path: 'medicineDetails',
        loadComponent: () => import('./features/pharmacy/medicine-detail/medicine-detail.component'),
        pathMatch: 'full'
      },
      
];
