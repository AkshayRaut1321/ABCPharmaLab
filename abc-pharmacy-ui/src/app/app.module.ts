import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { MedicineListComponent } from './pages/medicine-list/medicine-list.component';
import { MedicineFormComponent } from './pages/medicine-form/medicine-form.component';
import { SaleFormComponent } from './pages/sale-form/sale-form.component';

@NgModule({
  declarations: [
    AppComponent,
    MedicineListComponent,
    MedicineFormComponent,
    SaleFormComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }
