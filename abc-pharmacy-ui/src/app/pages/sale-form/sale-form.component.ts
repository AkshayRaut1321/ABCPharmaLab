import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Medicine } from 'src/app/models/medicine.model';
import { MedicineService } from 'src/app/services/medicine.service';
import { SaleService } from 'src/app/services/sale.service';

@Component({
  selector: 'app-sale-form',
  templateUrl: './sale-form.component.html',
  styleUrls: ['./sale-form.component.scss']
})
export class SaleFormComponent implements OnInit {
  medicines: Medicine[] = [];
  saleForm!: FormGroup;

  constructor(private fb: FormBuilder,
    private medicineService: MedicineService,
    private saleService: SaleService,
    private router: Router) {
  }

  ngOnInit(): void {

    this.loadMedicines();

    this.saleForm = this.fb.group({
      medicineId: ['', Validators.required],
      quantitySold: [1, [Validators.required, Validators.min(1)]]
    });
  }

  loadMedicines(): void {

    this.medicineService
      .getMedicines()
      .subscribe({
        next: medicines => {
          this.medicines = medicines;
        }
      });
  }

  onSubmit(): void {

    if (this.saleForm.invalid) {
      this.saleForm.markAllAsTouched();
      return;
    }

    this.saleService.recordSale(this.saleForm.value)
      .subscribe({
        next: () => {

          alert('Sale recorded');

          this.router.navigate(['/']);
        },
        error: err => {

          console.error(err);
        }
      });
  }

}
