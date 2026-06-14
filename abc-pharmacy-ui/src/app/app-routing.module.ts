import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { MedicineListComponent } from './pages/medicine-list/medicine-list.component';
import { MedicineFormComponent } from './pages/medicine-form/medicine-form.component';
import { SaleFormComponent } from './pages/sale-form/sale-form.component';

export const routes: Routes = [
  {
    path: '',
    component: MedicineListComponent
  },
  {
    path: 'add',
    component: MedicineFormComponent
  },
  {
    path: 'sale',
    component: SaleFormComponent
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
